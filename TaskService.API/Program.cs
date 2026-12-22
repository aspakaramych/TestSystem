using TestSystem.Core.Configuration;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;
using TestSystem.Infrastructure.Monitoring;
using TestSystem.Infrastructure.Repositories.DapperRepositories;
using TestSystem.Infrastructure.Repositories.EfCoreRepositories;
using TestSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplicationDbContext(builder.Configuration);
builder.Services.AddScoped<NpgsqlConnectionFactory>();
builder.Services.AddScoped<ITaskEntityReadRepository, DapperTaskEntityRepository>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.Configure<PaginationOptions>(builder.Configuration.GetSection(PaginationOptions.SectionName));
builder.Services.AddScoped<ITaskService, TestSystem.Infrastructure.Services.TaskService>();
builder.Services.AddLogging();
builder.Services.AddOpenApi();
builder.Services.AddGlobalMetrics("TaskServiceAPI");

var app = builder.Build();


app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseGlobalMetrics();
app.MapControllers();

app.Run();