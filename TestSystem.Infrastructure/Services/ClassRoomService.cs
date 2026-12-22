using TestSystem.Core.DTOs.ClassRoomService;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;

namespace TestSystem.Infrastructure.Services;

public class ClassRoomService : IClassRoomService
{
    private readonly IClassRoomReadRepository _classRoomReadRepository;
    private readonly IRepository<ClassRoom> _classRoomsRepository;
    private readonly IRepository<UserClassRoom> _userClassRoomRepository;

    public ClassRoomService(IClassRoomReadRepository classRoomReadRepository, IRepository<ClassRoom> classRoomsRepository, IRepository<UserClassRoom> userClassRoomRepository)
    {
        _classRoomReadRepository = classRoomReadRepository;
        _classRoomsRepository = classRoomsRepository;
        _userClassRoomRepository = userClassRoomRepository;
    }
    
    public async Task<IEnumerable<ClassRoomResponse>> GetClassRoomsAsync(Guid userId)
    {
        var classRooms = await _classRoomReadRepository.GetClassRoomsAsync(userId);
        if (classRooms == null)
            return Enumerable.Empty<ClassRoomResponse>();

        return classRooms.Select(classRoom => new ClassRoomResponse
        {
            Id = classRoom.Id,
            Title = classRoom.Title,
        });
    }

    public async Task CreateClassRoomAsync(ClassRoomCreateRequest request, Guid userId)
    {
        var newClassRoom = new ClassRoom
        {
            Id = Guid.NewGuid(),
            Title = request.Title
        };
        await _classRoomsRepository.AddAsync(newClassRoom);
        // Создатель аудитории становится её преподавателем.
        var userClassRoom = new UserClassRoom
        {
            UserId = userId,
            ClassRoomId = newClassRoom.Id,
            Role = UserRoleInClassRoom.Teacher
        };
        await _userClassRoomRepository.AddAsync(userClassRoom);
    }
}