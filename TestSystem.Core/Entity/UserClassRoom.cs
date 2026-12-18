using System.ComponentModel.DataAnnotations.Schema;

namespace TestSystem.Core.Entity;

public class UserClassRoom
{
    public Guid UserId { get; init; }
    public Guid ClassRoomId { get; init; }

    public UserRoleInClassRoom Role { get; init; }

    public User User { get; private set; }
    public ClassRoom ClassRoom { get; private set; }
}

public enum UserRoleInClassRoom
{
    Student,
    Teacher,
}
