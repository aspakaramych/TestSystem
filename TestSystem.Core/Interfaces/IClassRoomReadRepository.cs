using TestSystem.Core.Entity;

namespace TestSystem.Core.Interfaces;

public interface IClassRoomReadRepository
{
    Task<IEnumerable<ClassRoom>?> GetClassRoomsAsync(Guid userId);
}