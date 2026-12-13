using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CodeExecutionWorker.Tests;

internal static class ConfigurationHelper
{
    private const string AppSettingsFileName = "appsettings.json";

    public static IConfiguration LoadServiceAppSettings(string serviceDirectory)
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(Path.Combine(serviceDirectory, AppSettingsFileName))
            .Build();
    }

    public static IConfiguration Empty()
    {
        return new ConfigurationBuilder().Build();
    }

    public static IReadOnlyList<string> GetSectionKeys(IConfiguration configuration, string sectionName)
    {
        return configuration.GetSection(sectionName).GetChildren()
            .Select(child => child.Key)
            .ToList();
    }

    public static T Bind<T>(IConfiguration configuration, string sectionName) where T : class
    {
        var services = new ServiceCollection();
        services.Configure<T>(configuration.GetSection(sectionName));
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptions<T>>().Value;
    }
}
