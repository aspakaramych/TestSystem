namespace TestSystem.Core.DTOs.TaskService;

public class TaskFullInfoResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string Description { get; init; }
    public string? InputSample { get; init; }
    public string? OutputSample { get; init; }
}