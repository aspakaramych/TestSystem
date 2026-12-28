using CodeExecutionWorker;
using CodeExecutionWorker.Configuration;
using CodeExecutionWorker.Languages;
using Microsoft.Extensions.Options;
using TestSystem.Core.Configuration;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.RabbitMqService;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
builder.Services.Configure<DockerOptions>(builder.Configuration.GetSection(DockerOptions.SectionName));
builder.Services.AddSingleton<ILanguageRuntime, PythonRuntime>();
builder.Services.AddSingleton<ILanguageRuntime, CSharpRuntime>();
builder.Services.AddSingleton<ILanguageRuntime, JavaRuntime>();
builder.Services.AddSingleton<ILanguageRuntime, CppRuntime>();
builder.Services.AddSingleton<ILanguageRuntime, GoRuntime>();
builder.Services.AddSingleton<ILanguageRuntimeRegistry, LanguageRuntimeRegistry>();
builder.Services.AddSingleton<DockerService>();
builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
    var logger = sp.GetRequiredService<ILogger<RabbitMqPublisher>>();
    return new RabbitMqPublisher(options.HostName, options.ResultQueue, logger);
});
builder.Services.AddSingleton<IMessagePublisher>(sp => sp.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddHostedService<CodeExecutionBackgroundService>();

var host = builder.Build();
host.Run();