using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestSystem.Core.Entity;

public class User
{
    [Key]

    public Guid Id { get; set; }

    public string Email { get; set; }

    [Column("hash_password")]
    public string PasswordHash { get; set; }

    public UserRole Role { get; set; }
    
    public IEnumerable<UserClassRoom> UserClassRooms { get; set; }
    public IEnumerable<Package> Packages { get; set; }
}

public enum UserRole
{
    User,
    Admin,
}