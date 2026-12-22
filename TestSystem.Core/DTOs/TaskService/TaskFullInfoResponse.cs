using TestSystem.Core.Entity;

namespace TestSystem.Core.DTOs.TaskService;

public class TaskFullInfoResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string Description { get; init; }
    public string? InputSample { get; init; }
    public string? OutputSample { get; init; }

    public static TaskFullInfoResponse FromEntity(TaskEntity task)
    {
        return new TaskFullInfoResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            InputSample = task.InputSample,
            OutputSample = task.OutputSample
        };
    }
}