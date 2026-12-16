using System.Formats.Tar;
using System.Text;
using System.Text.Json;
using CodeExecutionWorker.Configuration;
using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.Extensions.Options;

namespace CodeExecutionWorker;

public class DockerService
{
    private const string ContainerWorkingDir = "/app";

    private readonly DockerClient _dockerClient;
    private readonly ILogger<DockerService> _logger;
    private readonly DockerOptions _dockerOptions;
    private readonly SemaphoreSlim _testSemaphore;

    public DockerService(ILogger<DockerService> logger, IOptions<DockerOptions> options)
    {
        _logger = logger;
        _dockerOptions = options.Value;
        _dockerClient = new DockerClientConfiguration(new Uri(_dockerOptions.SocketPath)).CreateClient();
        _testSemaphore = new SemaphoreSlim(_dockerOptions.MaxConcurrentTests);
    }

    public async Task<CodeExecutionResult> ExecuteCodeAsync(CodeExecutionRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Processing request {CorrelationId}", request.CorrelationId);
        
        var tests = DeserializeTests(request.Tests);
        var (dockerImage, codeFileName, executionCommand) = GetLanguageSettings(request.Language);

        await EnsureDockerImageExist(dockerImage, ct);

        var containerId = await CreateContainerAsync(dockerImage, ct);

        try
        {
            await _dockerClient.Containers.StartContainerAsync(containerId, null, ct);
            await UploadCodeAsync(containerId, codeFileName, request.Code, ct);

            var results = await RunTestsAsync(containerId, executionCommand, tests, ct);

            return CreateResult(request, results);
        }
        finally
        {
            await RemoveContainerAsync(containerId, ct);
        }
    }

    private async Task<bool> RunSingleTestWithSemaphoreAsync(string containerId, string command, TestModel test, CancellationToken ct)
    {
        await _testSemaphore.WaitAsync(ct);
        try
        {
            var (stdout, stderr) = await ExecuteCommandInContainerAsync(containerId, command, test.In, ct);

            return IsTestPassed(stdout, stderr, test.Out);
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

    private List<TestModel> DeserializeTests(string testsJson)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var tests = JsonSerializer.Deserialize<List<TestModel>>(testsJson, options) ?? new();
        _logger.LogInformation(tests.Count.ToString());
        return tests;
    }

    private async Task<string> CreateContainerAsync(string dockerImage, CancellationToken ct)
    {
        var createParams = new CreateContainerParameters
        {
            Image = dockerImage,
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
            Cmd = new List<string> { "tail", "-f", "/dev/null" }
        };

        var container = await _dockerClient.Containers.CreateContainerAsync(createParams, ct);
        return container.ID;
    }

    private async Task UploadCodeAsync(string containerId, string codeFileName, string code, CancellationToken ct)
    {
        using var tarStream = CreateTar(codeFileName, code);
        await _dockerClient.Containers.ExtractArchiveToContainerAsync(containerId,
            new ContainerPathStatParameters { Path = ContainerWorkingDir }, tarStream, ct);
    }

    private async Task<bool[]> RunTestsAsync(string containerId, string executionCommand, List<TestModel> tests,
        CancellationToken ct)
    {
        var testTasks = tests.Select(test => RunSingleTestWithSemaphoreAsync(containerId, executionCommand, test, ct));
        return await Task.WhenAll(testTasks);
    }

    private async Task<(string Stdout, string Stderr)> ExecuteCommandInContainerAsync(
        string containerId, string command, string input, CancellationToken ct)
    {
        var execParams = new ContainerExecCreateParameters
        {
            AttachStdin = true,
            AttachStdout = true,
            AttachStderr = true,
            Cmd = new List<string> { "sh", "-c", command }
        };

        var exec = await _dockerClient.Exec.ExecCreateContainerAsync(containerId, execParams, ct);

        using var stream = await _dockerClient.Exec.StartAndAttachContainerExecAsync(exec.ID, false, ct);

        var inputBytes = Encoding.UTF8.GetBytes(input + "\n");
        await stream.WriteAsync(inputBytes, 0, inputBytes.Length, ct);

        return await stream.ReadOutputToEndAsync(ct);
    }

    private bool IsTestPassed(string stdout, string stderr, string expectedOutput)
    {
        if (!string.IsNullOrWhiteSpace(stderr))
        {
            _logger.LogWarning("Error: {stderr}", stderr);
        }

        return string.IsNullOrWhiteSpace(stderr) && stdout.Trim() == expectedOutput.Trim();
    }

    private static CodeExecutionResult CreateResult(CodeExecutionRequest request, bool[] results)
    {
        return new CodeExecutionResult
        {
            CorrelationId = request.CorrelationId,
            PackageId = request.PackageId,
            PassedTests = results.Count(r => r == true),
            FailedTests = results.Count(r => r == false)
        };
    }

    private async Task RemoveContainerAsync(string containerId, CancellationToken ct)
    {
        await _dockerClient.Containers.RemoveContainerAsync(containerId,
            new ContainerRemoveParameters { Force = true }, ct);
    }

    private (string Image, string FileName, string Command) GetLanguageSettings(string language)
    {
        return language.ToLower() switch
        {
            "python" => ("python:3.9-slim-buster", "main.py", "python /app/main.py"),
            "csharp" => ("mcr.microsoft.com/dotnet/sdk:9.0", "Program.cs", 
                "dotnet new console --force -n app > /dev/null && mv /app/Program.cs app/Program.cs && dotnet run --project app/app.csproj"),
            "java"   => ("amazoncorretto:17-alpine", "app.java", "javac /app/app.java && java -cp /app app"),
            "cpp"    => ("gcc:latest", "main.cpp", "g++ /app/main.cpp -o main && ./main"),
            "go"     => ("golang:latest", "main.go", "go run /app/main.go"),
            _        => throw new NotSupportedException($"Language {language} is not supported")
        };
    }

    private async Task EnsureDockerImageExist(string dockerImage, CancellationToken ct)
    {
        var images = await _dockerClient.Images.ListImagesAsync(new ImagesListParameters
        {
            Filters = new Dictionary<string, IDictionary<string, bool>>
            {
                { "reference", new Dictionary<string, bool> { { dockerImage, true } } }
            }
        }, ct);

        if (images.Count == 0)
        {
            _logger.LogInformation("Pulling image: {dockerImage}", dockerImage);
            var parts = dockerImage.Split(':');
            await _dockerClient.Images.CreateImageAsync(new ImagesCreateParameters
            {
                FromImage = parts[0],
                Tag = parts.Length > 1 ? parts[1] : "latest"
            }, null, new Progress<JSONMessage>(), ct);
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