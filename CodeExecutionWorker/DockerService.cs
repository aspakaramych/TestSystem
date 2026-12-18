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

    public async Task<CodeExecutionResult> ExecuteCodeAsync(CodeExecutionRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Processing request {CorrelationId}", request.CorrelationId);
        
        var tests = DeserializeTests(request.Tests);
        var (dockerImage, codeFileName, executionCommand) = GetLanguageSettings(request.Language);

        await EnsureDockerImageExists(dockerImage, cancellationToken);

        var containerId = await CreateContainerAsync(dockerImage, cancellationToken);

        try
        {
            await _dockerClient.Containers.StartContainerAsync(containerId, null, cancellationToken);
            await UploadCodeAsync(containerId, codeFileName, request.Code, cancellationToken);

            var results = await RunTestsAsync(containerId, executionCommand, tests, cancellationToken);

            return CreateResult(request, results);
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
            var (stdout, stderr) = await ExecuteCommandInContainerAsync(containerId, command, test.Input, cancellationToken);

            return IsTestPassed(stdout, stderr, test.ExpectedOutput);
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

    private List<TestCase> DeserializeTests(string testsJson)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var tests = JsonSerializer.Deserialize<List<TestCase>>(testsJson, options) ?? new();
        _logger.LogInformation(tests.Count.ToString());
        return tests;
    }

    private async Task<string> CreateContainerAsync(string dockerImage, CancellationToken cancellationToken)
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

    private async Task<bool[]> RunTestsAsync(string containerId, string executionCommand, List<TestCase> tests,
        CancellationToken cancellationToken)
    {
        // Тесты выполняются параллельно; число одновременно выполняемых ограничено семафором.
        var testTasks = tests.Select(test => RunTestAsync(containerId, executionCommand, test, cancellationToken));
        return await Task.WhenAll(testTasks);
    }

    private async Task<(string Stdout, string Stderr)> ExecuteCommandInContainerAsync(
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

        return await stream.ReadOutputToEndAsync(cancellationToken);
    }

    private bool IsTestPassed(string stdout, string stderr, string expectedOutput)
    {
        if (!string.IsNullOrWhiteSpace(stderr))
        {
            _logger.LogWarning("Error: {stderr}", stderr);
        }

        // Тест пройден, если программа ничего не писала в stderr и вывод совпал с ожидаемым;
        // пробелы по краям не учитываются.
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

    private async Task RemoveContainerAsync(string containerId, CancellationToken cancellationToken)
    {
        await _dockerClient.Containers.RemoveContainerAsync(containerId,
            new ContainerRemoveParameters { Force = true }, cancellationToken);
    }

    private (string Image, string FileName, string Command) GetLanguageSettings(string language)
    {
        return language.ToLower() switch
        {
            // Образ, имя файла с решением и команда запуска: компиляция и запуск выполняются одной командой.
            "python" => ("python:3.9-slim-buster", "main.py", "python /app/main.py"),
            // Создаёт проект из шаблона и заменяет Program.cs решением пользователя.
            "csharp" => ("mcr.microsoft.com/dotnet/sdk:9.0", "Program.cs", 
                "dotnet new console --force -n app > /dev/null && mv /app/Program.cs app/Program.cs && dotnet run --project app/app.csproj"),
            // Компилирует app.java и запускает класс app.
            "java"   => ("amazoncorretto:17-alpine", "app.java", "javac /app/app.java && java -cp /app app"),
            // Компилирует main.cpp и запускает получившийся бинарник.
            "cpp"    => ("gcc:latest", "main.cpp", "g++ /app/main.cpp -o main && ./main"),
            "go"     => ("golang:latest", "main.go", "go run /app/main.go"),
            _        => throw new NotSupportedException($"Language {language} is not supported")
        };
    }

    private async Task EnsureDockerImageExists(string dockerImage, CancellationToken cancellationToken)
    {
        var images = await _dockerClient.Images.ListImagesAsync(new ImagesListParameters
        {
            Filters = new Dictionary<string, IDictionary<string, bool>>
            {
                { "reference", new Dictionary<string, bool> { { dockerImage, true } } }
            }
        }, cancellationToken);

        if (images.Count == 0)
        {
            _logger.LogInformation("Pulling image: {dockerImage}", dockerImage);
            var parts = dockerImage.Split(':');
            await _dockerClient.Images.CreateImageAsync(new ImagesCreateParameters
            {
                FromImage = parts[0],
                Tag = parts.Length > 1 ? parts[1] : "latest"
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