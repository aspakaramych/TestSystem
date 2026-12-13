using CodeExecutionWorker.Configuration;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CodeExecutionWorker.Tests.Configuration;

public class DockerOptionsTests
{
    private const string WorkerDirectory = "CodeExecutionWorker";

    [Fact]
    public void Bind_FromWorkerAppSettings_ReadsDockerSection()
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(WorkerDirectory);

        var options = ConfigurationHelper.Bind<DockerOptions>(configuration, DockerOptions.SectionName);

        options.SocketPath.Should().Be("unix:///var/run/docker.sock");
        options.NetworkMode.Should().Be("none");
        options.MemoryLimitBytes.Should().Be(256 * 1024 * 1024);
        options.CpuQuota.Should().Be(10000);
        options.MaxConcurrentTests.Should().Be(5);
    }

    [Fact]
    public void WorkerAppSettings_ContainsKeyForEachOptionProperty()
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(WorkerDirectory);

        var keys = ConfigurationHelper.GetSectionKeys(configuration, DockerOptions.SectionName);

        keys.Should().BeEquivalentTo(
            nameof(DockerOptions.SocketPath),
            nameof(DockerOptions.NetworkMode),
            nameof(DockerOptions.MemoryLimitBytes),
            nameof(DockerOptions.CpuQuota),
            nameof(DockerOptions.MaxConcurrentTests));
    }

    [Fact]
    public void Bind_WithoutSection_KeepsDefaultValues()
    {
        var options = ConfigurationHelper.Bind<DockerOptions>(
            ConfigurationHelper.Empty(), DockerOptions.SectionName);

        options.SocketPath.Should().Be("unix:///var/run/docker.sock");
        options.NetworkMode.Should().Be("none");
        options.MemoryLimitBytes.Should().Be(256 * 1024 * 1024);
        options.CpuQuota.Should().Be(10000);
        options.MaxConcurrentTests.Should().Be(5);
    }

    [Fact]
    public void Bind_WithCustomValues_OverridesDefaults()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Docker:SocketPath"] = "tcp://docker:2375",
                ["Docker:NetworkMode"] = "bridge",
                ["Docker:MemoryLimitBytes"] = "536870912",
                ["Docker:CpuQuota"] = "20000",
                ["Docker:MaxConcurrentTests"] = "8",
            })
            .Build();

        var options = ConfigurationHelper.Bind<DockerOptions>(configuration, DockerOptions.SectionName);

        options.SocketPath.Should().Be("tcp://docker:2375");
        options.NetworkMode.Should().Be("bridge");
        options.MemoryLimitBytes.Should().Be(536870912);
        options.CpuQuota.Should().Be(20000);
        options.MaxConcurrentTests.Should().Be(8);
    }
}
