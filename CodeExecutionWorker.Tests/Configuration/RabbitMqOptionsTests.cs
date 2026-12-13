using CodeExecutionWorker.Configuration;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CodeExecutionWorker.Tests.Configuration;

public class RabbitMqOptionsTests
{
    private const string WorkerDirectory = "CodeExecutionWorker";

    [Fact]
    public void Bind_FromWorkerAppSettings_ReadsRabbitMqSection()
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(WorkerDirectory);

        var options = ConfigurationHelper.Bind<RabbitMqOptions>(configuration, RabbitMqOptions.SectionName);

        options.HostName.Should().Be("rabbitmq");
        options.RequestQueue.Should().Be("code_execution_requests");
        options.ResultQueue.Should().Be("code_execution_results");
    }

    [Fact]
    public void WorkerAppSettings_ContainsKeyForEachOptionProperty()
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(WorkerDirectory);

        var keys = ConfigurationHelper.GetSectionKeys(configuration, RabbitMqOptions.SectionName);

        keys.Should().BeEquivalentTo(
            nameof(RabbitMqOptions.HostName),
            nameof(RabbitMqOptions.RequestQueue),
            nameof(RabbitMqOptions.ResultQueue));
    }

    [Fact]
    public void Bind_WithoutSection_KeepsDefaultValues()
    {
        var options = ConfigurationHelper.Bind<RabbitMqOptions>(
            ConfigurationHelper.Empty(), RabbitMqOptions.SectionName);

        options.HostName.Should().Be("rabbitmq");
        options.RequestQueue.Should().Be("code_execution_requests");
        options.ResultQueue.Should().Be("code_execution_results");
    }

    [Fact]
    public void Bind_WithCustomValues_OverridesDefaults()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RabbitMQ:HostName"] = "rabbit.example.com",
                ["RabbitMQ:RequestQueue"] = "custom_requests",
                ["RabbitMQ:ResultQueue"] = "custom_results",
            })
            .Build();

        var options = ConfigurationHelper.Bind<RabbitMqOptions>(configuration, RabbitMqOptions.SectionName);

        options.HostName.Should().Be("rabbit.example.com");
        options.RequestQueue.Should().Be("custom_requests");
        options.ResultQueue.Should().Be("custom_results");
    }
}
