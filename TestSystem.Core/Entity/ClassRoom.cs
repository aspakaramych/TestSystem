using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestSystem.Core.Entity;

public class ClassRoom
{
    [Key]
    public Guid Id { get; init; }
    public string Title { get; init; }

    public ICollection<UserClassRoom> UserClassRooms { get; private set; } = new List<UserClassRoom>();
    public ICollection<TaskEntity> Tasks { get; private set; } = new List<TaskEntity>();
}
