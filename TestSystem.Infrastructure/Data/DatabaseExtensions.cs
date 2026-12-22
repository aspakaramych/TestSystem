using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TestSystem.Core.Constants;

namespace TestSystem.Infrastructure.Data;

public static class DatabaseExtensions
{
    public static IServiceCollection AddApplicationDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options
                .UseNpgsql(configuration.GetConnectionString(ConnectionStringNames.Default))
                .UseSnakeCaseNamingConvention();
        });

        return services;
    }
}
