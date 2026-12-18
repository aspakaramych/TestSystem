using Dapper;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;

namespace TestSystem.Infrastructure.Repositories.DapperRepositories;

public class DapperPackageRepository : IPackageReadRepository
{
    private readonly NpgsqlConnectionFactory _connectionFactory;

    public DapperPackageRepository(NpgsqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    
    public async Task<ICollection<Package>> GetPackagesAsync(int page, int pageSize, Guid userId)
    {
        // Выбирает пакеты пользователя вместе с названием задачи.
        // splitOn = "id" отмечает начало колонок задачи: у обеих таблиц первая колонка называется id.
        var offset = (page - 1) * pageSize;
        var sql = @"
        select 
            p.id, p.status, p.created_at, p.language, p.code, p.task_id, p.user_id,
            t.id, t.title 
        from packages p
        join tasks t on p.task_id = t.id
        where p.user_id = @userId
        order by p.created_at desc
        OFFSET @offset ROWS 
        FETCH NEXT @pageSize ROWS ONLY";
        using var connection = _connectionFactory.CreateConnection();
        var packages = await connection.QueryAsync<Package, TaskEntity, Package>(
            sql,
            (package, task) =>
            {
                package.Task = task;
                return package;
            },
            new { userId, offset, pageSize },
            splitOn: "id"
        );
        return packages.ToList();
    }
}