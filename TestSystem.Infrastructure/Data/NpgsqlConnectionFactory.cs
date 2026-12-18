using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TestSystem.Core.Constants;

namespace TestSystem.Infrastructure.Data;

public class NpgsqlConnectionFactory
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public NpgsqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString(ConnectionStringNames.Default);
    }

    /// <summary>Создаёт закрытое соединение: Dapper открывает его сам перед выполнением запроса.</summary>
    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
    
    public IDbConnection CreateOpenConnection()
    {
        var connection = CreateConnection();
        connection.Open();
        return connection;
    }
}