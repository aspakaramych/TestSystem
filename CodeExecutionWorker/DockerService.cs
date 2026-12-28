using System.Formats.Tar;
using System.Text;
using CodeExecutionWorker.Configuration;
using CodeExecutionWorker.Languages;
using CodeExecutionWorker.Models;
using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.Extensions.Options;
using TestSystem.Core.RabbitModels;
using TestSystem.Core.ValueObjects;

namespace CodeExecutionWorker;

public class DockerService
{
    private const string ContainerWorkingDir = "/app";

    private readonly DockerClient _dockerClient;
    private readonly ILogger<DockerService> _logger;
    private readonly DockerOptions _dockerOptions;
    private readonly SemaphoreSlim _testSemaphore;
    private readonly ILanguageRuntimeRegistry _languageRuntimeRegistry;

    public DockerService(
        ILogger<DockerService> logger,
        IOptions<DockerOptions> options,
        ILanguageRuntimeRegistry languageRuntimeRegistry)
    {
        _logger = logger;
        _dockerOptions = options.Value;
        _languageRuntimeRegistry = languageRuntimeRegistry;
        _dockerClient = new DockerClientConfiguration(new Uri(_dockerOptions.SocketPath)).CreateClient();
        _testSemaphore = new SemaphoreSlim(_dockerOptions.MaxConcurrentTests);
    }

    public async Task<CodeExecutionResult> ExecuteCodeAsync(CodeExecutionRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Processing request {CorrelationId}", request.CorrelationId);
        
        var tests = request.Tests;
        _logger.LogInformation(tests.Count.ToString());
        var runtime = _languageRuntimeRegistry.Get(request.Language);

        await EnsureDockerImageExists(runtime.DockerImage, cancellationToken);

        var containerId = await CreateContainerAsync(runtime.DockerImage, cancellationToken);

        try
        {
            await _dockerClient.Containers.StartContainerAsync(containerId, null, cancellationToken);
            await UploadCodeAsync(containerId, runtime.CodeFileName, request.Code, cancellationToken);

            var results = await RunTestsAsync(containerId, runtime.ExecutionCommand, tests, cancellationToken);

            return CodeExecutionResult.FromTestResults(request, results);
        }
        finally
        {
            await RemoveContainerAsync(containerId, cancellationToken);
        }
    }

    private async Task<bool> RunTestAsync(string containerId, string command, TestCase test, CancellationToken cancellationToken)
    {
        await _testSemaphore.WaitAsync(cancellationToken);
        try
        {
            var output = await ExecuteCommandInContainerAsync(containerId, command, test.Input, cancellationToken);
            if (output.HasErrors)
            {
                _logger.LogWarning("Error: {stderr}", output.Stderr);
            }

            return test.IsPassed(output);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during single test execution");
            return false;
        }
        finally
        {
            _testSemaphore.Release();
        }
    }

    private async Task<string> CreateContainerAsync(DockerImageReference dockerImage, CancellationToken cancellationToken)
    {
        var createParams = new CreateContainerParameters
        {
            Image = dockerImage.FullName,
            AttachStderr = true,
            AttachStdin = true,
            AttachStdout = true,
            WorkingDir = ContainerWorkingDir,
            HostConfig = new HostConfig
            {
                NetworkMode = _dockerOptions.NetworkMode,
                Memory = _dockerOptions.MemoryLimitBytes,
                CPUQuota = _dockerOptions.CpuQuota,
            },
            // Контейнер держится запущенным: тесты выполняются в нём отдельными командами.
            Cmd = new List<string> { "tail", "-f", "/dev/null" }
        };

        var container = await _dockerClient.Containers.CreateContainerAsync(createParams, cancellationToken);
        return container.ID;
    }

    private async Task UploadCodeAsync(string containerId, string codeFileName, string code, CancellationToken cancellationToken)
    {
        using var tarStream = CreateTar(codeFileName, code);
        await _dockerClient.Containers.ExtractArchiveToContainerAsync(containerId,
            new ContainerPathStatParameters { Path = ContainerWorkingDir }, tarStream, cancellationToken);
    }

    private async Task<bool[]> RunTestsAsync(string containerId, string executionCommand, IReadOnlyList<TestCase> tests,
        CancellationToken cancellationToken)
    {
        // Тесты выполняются параллельно; число одновременно выполняемых ограничено семафором.
        var testTasks = tests.Select(test => RunTestAsync(containerId, executionCommand, test, cancellationToken));
        return await Task.WhenAll(testTasks);
    }

    private async Task<CommandExecutionOutput> ExecuteCommandInContainerAsync(
        string containerId, string command, string input, CancellationToken cancellationToken)
    {
        var execParams = new ContainerExecCreateParameters
        {
            AttachStdin = true,
            AttachStdout = true,
            AttachStderr = true,
            Cmd = new List<string> { "sh", "-c", command }
        };

        var exec = await _dockerClient.Exec.ExecCreateContainerAsync(containerId, execParams, cancellationToken);

        using var stream = await _dockerClient.Exec.StartAndAttachContainerExecAsync(exec.ID, false, cancellationToken);

        var inputBytes = Encoding.UTF8.GetBytes(input + "\n");
        await stream.WriteAsync(inputBytes, 0, inputBytes.Length, cancellationToken);

        var (stdout, stderr) = await stream.ReadOutputToEndAsync(cancellationToken);
        return new CommandExecutionOutput(stdout, stderr);
    }

    private async Task RemoveContainerAsync(string containerId, CancellationToken cancellationToken)
    {
        await _dockerClient.Containers.RemoveContainerAsync(containerId,
            new ContainerRemoveParameters { Force = true }, cancellationToken);
    }

    private async Task EnsureDockerImageExists(DockerImageReference dockerImage, CancellationToken cancellationToken)
    {
        var images = await _dockerClient.Images.ListImagesAsync(new ImagesListParameters
        {
            Filters = new Dictionary<string, IDictionary<string, bool>>
            {
                { "reference", new Dictionary<string, bool> { { dockerImage.FullName, true } } }
            }
        }, cancellationToken);

        if (images.Count == 0)
        {
            _logger.LogInformation("Pulling image: {dockerImage}", dockerImage.FullName);
            await _dockerClient.Images.CreateImageAsync(new ImagesCreateParameters
            {
                FromImage = dockerImage.Repository,
                Tag = dockerImage.Tag
            }, null, new Progress<JSONMessage>(), cancellationToken);
        }
    }

    private Stream CreateTar(string filename, string content)
    {
        var tarStream = new MemoryStream();
        using (var tarArchive = new TarWriter(tarStream, TarEntryFormat.Pax, leaveOpen: true))
        {
            var entry = new PaxTarEntry(TarEntryType.RegularFile, filename)
            {
                DataStream = new MemoryStream(Encoding.UTF8.GetBytes(content))
            };
            tarArchive.WriteEntry(entry);
        }
        tarStream.Position = 0;
        return tarStream;
    }
}