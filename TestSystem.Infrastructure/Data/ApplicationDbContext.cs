using Microsoft.EntityFrameworkCore;
using TestSystem.Core.Entity;

namespace TestSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<ClassRoom> ClassRooms { get; set; }
    public DbSet<UserClassRoom> UserClassRooms { get; set; }
    public DbSet<TaskEntity> Tasks { get; set; }
    public DbSet<Package> Packages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUser(modelBuilder);
        ConfigureClassRoom(modelBuilder);
        ConfigureUserClassRoom(modelBuilder);
        ConfigureTask(modelBuilder);
        ConfigurePackage(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(user => user.UserClassRooms)
            .WithOne(userClassRoom => userClassRoom.User)
            .HasForeignKey(userClassRoom => userClassRoom.UserId);
    }

    private static void ConfigureClassRoom(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClassRoom>()
            .HasMany(classRoom => classRoom.UserClassRooms)
            .WithOne(userClassRoom => userClassRoom.ClassRoom)
            .HasForeignKey(userClassRoom => userClassRoom.ClassRoomId);

        modelBuilder.Entity<ClassRoom>()
            .HasMany(classRoom => classRoom.Tasks)
            .WithOne(task => task.ClassRoom)
            .HasForeignKey(task => task.ClassRoomId);
    }

    private static void ConfigureUserClassRoom(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserClassRoom>()
            .HasKey(userClassRoom => new { userClassRoom.UserId, userClassRoom.ClassRoomId });

        modelBuilder.Entity<UserClassRoom>()
            .Property(userClassRoom => userClassRoom.UserId)
            .IsRequired();

        modelBuilder.Entity<UserClassRoom>()
            .Property(userClassRoom => userClassRoom.ClassRoomId)
            .IsRequired();
    }

    private static void ConfigureTask(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskEntity>()
            .Property(task => task.ClassRoomId)
            .IsRequired();
    }

    private static void ConfigurePackage(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Package>()
            .HasKey(package => new { package.Id, package.UserId, package.TaskId });

        modelBuilder.Entity<Package>()
            .Property(package => package.TaskId)
            .IsRequired();

        modelBuilder.Entity<Package>()
            .Property(package => package.UserId)
            .IsRequired();

        modelBuilder.Entity<Package>()
            .HasOne<TaskEntity>(package => package.Task)
            .WithMany(task => task.Packages)
            .HasForeignKey(package => package.TaskId);

        modelBuilder.Entity<Package>()
            .HasOne<User>(package => package.User)
            .WithMany(user => user.Packages)
            .HasForeignKey(package => package.UserId);
    }
}