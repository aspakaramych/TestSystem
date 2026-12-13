using CodeExecutionWorker;
using CodeExecutionWorker.Configuration;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
builder.Services.Configure<DockerOptions>(builder.Configuration.GetSection(DockerOptions.SectionName));
builder.Services.AddSingleton<DockerService>();
builder.Services.AddSingleton<RabbitMqPublisher>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddHostedService<CodeExecutionWorker.CodeExecutionWorker>();

var host = builder.Build();
host.Run();