using TestSystem.Core.Entity;

namespace TestSystem.Core.DTOs.PackageService;

public class PackageResponse
{
    public Guid Id { get; init; }
    public string TaskTitle { get; init; }
    public DateTime CreatedAt { get; init; }
    public string Language { get; init; }
    public string Status { get; init; }

    public static PackageResponse FromEntity(Package package)
    {
        return new PackageResponse
        {
            Id = package.Id,
            CreatedAt = package.CreatedAt,
            Status = package.Status.ToString(),
            TaskTitle = package.Task.Title,
            Language = package.Language.ToString()
        };
    }
}