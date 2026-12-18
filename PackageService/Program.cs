using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TestSystem.Core.Configuration;
using TestSystem.Core.Constants;
using TestSystem.Core.Interfaces;
using TestSystem.Core.RabbitModels; 
using TestSystem.Infrastructure.Data;
using TestSystem.Infrastructure.Monitoring;
using TestSystem.Infrastructure.Repositories.DapperRepositories;
using TestSystem.Infrastructure.Repositories.EfCoreRepositories;
using TestSystem.Infrastructure.RabbitMqService; 
using TestSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString(ConnectionStringNames.Default)).UseSnakeCaseNamingConvention();
});

builder.Services.AddScoped<NpgsqlConnectionFactory>();
builder.Services.AddScoped<IPackageReadRepository, DapperPackageRepository>();
builder.Services.AddScoped<ITaskEntityRepository, TaskEntityRepository>();
builder.Services.AddScoped<IPackageRepository, PackageRepository>();

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
builder.Services.Configure<PaginationOptions>(builder.Configuration.GetSection(PaginationOptions.SectionName));

builder.Services.AddSingleton<ConcurrentDictionary<string, TaskCompletionSource<CodeExecutionResult>>>();

builder.Services.AddSingleton<RabbitMqPublisher>();

builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddGlobalMetrics("PackageServiceAPI");

builder.Services.AddHostedService<RabbitMqConsumer>();

builder.Services.AddScoped<IPackageService, TestSystem.Infrastructure.Services.PackageService>();

builder.Services.AddLogging();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthorization();
app.UseGlobalMetrics();
app.MapControllers();

app.Run();