using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestSystem.Core.Entity;

public class User
{
    [Key]

    public Guid Id { get; init; }

    public string Email { get; init; }

    [Column("hash_password")]
    public string PasswordHash { get; init; }

    public UserRole Role { get; init; }

    public ICollection<UserClassRoom> UserClassRooms { get; private set; } = new List<UserClassRoom>();
    public ICollection<Package> Packages { get; private set; } = new List<Package>();
}

public enum UserRole
{
    User,
    Admin,
}
