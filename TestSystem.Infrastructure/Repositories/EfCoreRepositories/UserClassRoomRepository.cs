using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Data;

namespace TestSystem.Infrastructure.Repositories.EfCoreRepositories;

public class UserClassRoomRepository : Repository<UserClassRoom>, IUserClassRoomRepository
{
    public UserClassRoomRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}