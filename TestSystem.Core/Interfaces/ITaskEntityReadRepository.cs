using TestSystem.Core.Entity;

namespace TestSystem.Core.Interfaces;

public interface ITaskEntityReadRepository
{
    Task<IEnumerable<TaskEntity>> GetByClassRoomIdAsync(Guid classroomId);
    Task<IEnumerable<TaskEntity>> GetPaginatedByClassRoomIdAsync(Guid classroomId, int page, int pageSize);
}