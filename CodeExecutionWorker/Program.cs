using CodeExecutionWorker;
using CodeExecutionWorker.Configuration;
using CodeExecutionWorker.Languages;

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
builder.Services.AddSingleton<RabbitMqPublisher>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddHostedService<CodeExecutionBackgroundService>();

var host = builder.Build();
host.Run();