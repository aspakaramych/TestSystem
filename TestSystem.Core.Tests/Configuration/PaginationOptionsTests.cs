using FluentAssertions;
using Microsoft.Extensions.Configuration;
using TestSystem.Core.Configuration;
using Xunit;

namespace TestSystem.Core.Tests.Configuration;

public class PaginationOptionsTests
{
    [Theory]
    [InlineData("PackageService")]
    [InlineData("TaskService.API")]
    public void Bind_FromServiceAppSettings_ReadsPaginationSection(string serviceDirectory)
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(serviceDirectory);

        var options = ConfigurationHelper.Bind<PaginationOptions>(configuration, PaginationOptions.SectionName);

        options.DefaultPage.Should().Be(1);
        options.DefaultPageSize.Should().Be(10);
    }

    [Theory]
    [InlineData("PackageService")]
    [InlineData("TaskService.API")]
    public void ServiceAppSettings_ContainsKeyForEachOptionProperty(string serviceDirectory)
    {
        var configuration = ConfigurationHelper.LoadServiceAppSettings(serviceDirectory);

        var keys = ConfigurationHelper.GetSectionKeys(configuration, PaginationOptions.SectionName);

        keys.Should().BeEquivalentTo(
            nameof(PaginationOptions.DefaultPage),
            nameof(PaginationOptions.DefaultPageSize));
    }

    [Fact]
    public void Bind_WithoutSection_KeepsDefaultValues()
    {
        var options = ConfigurationHelper.Bind<PaginationOptions>(
            ConfigurationHelper.Empty(), PaginationOptions.SectionName);

        options.DefaultPage.Should().Be(1);
        options.DefaultPageSize.Should().Be(10);
    }

    [Fact]
    public void Bind_WithCustomValues_OverridesDefaults()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Pagination:DefaultPage"] = "3",
                ["Pagination:DefaultPageSize"] = "25",
            })
            .Build();

        var options = ConfigurationHelper.Bind<PaginationOptions>(configuration, PaginationOptions.SectionName);

        options.DefaultPage.Should().Be(3);
        options.DefaultPageSize.Should().Be(25);
    }
}
