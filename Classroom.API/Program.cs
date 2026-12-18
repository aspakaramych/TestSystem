using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TestSystem.Core.Constants;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;
using TestSystem.Infrastructure.Monitoring;
using TestSystem.Infrastructure.Repositories.DapperRepositories;
using TestSystem.Infrastructure.Repositories.EfCoreRepositories;
using TestSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString(ConnectionStringNames.Default)).UseSnakeCaseNamingConvention();
});
builder.Services.AddScoped<NpgsqlConnectionFactory>();
builder.Services.AddScoped<IClassRoomsRepository, ClassRoomsRepository>();
builder.Services.AddScoped<IUserClassRoomRepository, UserClassRoomRepository>();
builder.Services.AddScoped<IClassRoomReadRepository, DapperClassRoomsRepository>();
builder.Services.AddScoped<IClassRoomService, ClassRoomService>();
builder.Services.AddLogging();
builder.Services.AddOpenApi();
builder.Services.AddGlobalMetrics("ClassroomAPI");

var app = builder.Build();

app.UseHttpsRedirection();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseAuthorization();
app.UseGlobalMetrics();
app.MapControllers();

app.Run();