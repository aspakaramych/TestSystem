using TestSystem.Core.Entity;

namespace TestSystem.Core.DTOs.TaskService;

public class TaskResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }

    public static TaskResponse FromEntity(TaskEntity task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title
        };
    }
}