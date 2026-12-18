using Dapper;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;

namespace TestSystem.Infrastructure.Repositories.DapperRepositories;

public class DapperClassRoomsRepository : IClassRoomReadRepository
{
    private readonly NpgsqlConnectionFactory _connectionFactory;

    public DapperClassRoomsRepository(NpgsqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ClassRoom>?> GetClassRoomsAsync(Guid userId)
    {
        // Аудитории, в которых пользователь состоит.
        var sql = @"select cr.*
                    from class_rooms cr
                    join user_class_rooms ucr on cr.Id = ucr.class_room_id
                    where ucr.user_id = @UserId";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ClassRoom>(sql, new { UserId = userId });
    }
}