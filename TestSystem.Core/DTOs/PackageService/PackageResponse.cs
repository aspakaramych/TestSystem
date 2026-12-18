namespace TestSystem.Core.DTOs.PackageService;

public class PackageResponse
{
    public Guid Id { get; init; }
    public string TaskTitle { get; init; }
    public DateTime CreatedAt { get; init; }
    public string Language { get; init; }
    public string Status { get; init; }
}