using TestSystem.Core.Entity;

namespace TestSystem.Core.Interfaces;

public interface IPackageReadRepository
{
    Task<ICollection<Package>> GetPackagesAsync(int page, int pageSize, Guid userId);
}