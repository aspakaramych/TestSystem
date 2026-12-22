using TestSystem.Core.Entity;

namespace TestSystem.Core.DTOs.ClassRoomService;

public class ClassRoomResponse
{
    public Guid Id { get; init; }   
    public string Title { get; init; }

    public static ClassRoomResponse FromEntity(ClassRoom classRoom)
    {
        return new ClassRoomResponse
        {
            Id = classRoom.Id,
            Title = classRoom.Title
        };
    }
}