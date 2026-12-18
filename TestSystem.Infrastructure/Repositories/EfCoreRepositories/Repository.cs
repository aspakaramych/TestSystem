using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;

namespace TestSystem.Infrastructure.Repositories.EfCoreRepositories;

public abstract class Repository<T> : IRepository<T> where T : class
{
    // У сущностей нет общего интерфейса с Id, поэтому имя свойства задаётся строкой.
    private const string IdPropertyName = "Id";

    private readonly ApplicationDbContext _dbContext;

    public Repository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    protected Task<T?> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return _dbContext.Set<T>().FirstOrDefaultAsync(predicate);
    }

    public async Task AddAsync(T entity)
    {
        await _dbContext.Set<T>().AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var result = await _dbContext.Set<T>().FirstOrDefaultAsync(entity => EF.Property<Guid>(entity, IdPropertyName) == id);
        return result;
    }

    public async Task<ICollection<T>> GetAllAsync()
    {
        var result = await _dbContext.Set<T>().ToListAsync();
        return result;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbContext.Set<T>().Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbContext.Set<T>().Remove(entity);
        await _dbContext.SaveChangesAsync();
    }
}