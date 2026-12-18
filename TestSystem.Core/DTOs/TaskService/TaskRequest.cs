using System.ComponentModel.DataAnnotations;

namespace TestSystem.Core.DTOs.TaskService;

public class TaskRequest
{
    [Required]
    public string Title { get; init; }
    [Required]
    public string Description { get; init; }
    public string? InputSample { get; init; }
    public string? OutputSample { get; init; }
    public string Tests { get; init; }
}