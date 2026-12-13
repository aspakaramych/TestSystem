using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TestSystem.Core.Configuration;
using TestSystem.Core.Constants;
using TestSystem.Core.DTOs.TaskService;
using TestSystem.Core.Interfaces;

namespace TaskService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskServiceController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TaskServiceController> _logger;
    private readonly PaginationOptions _paginationOptions;

    public TaskServiceController(ITaskService taskService, ILogger<TaskServiceController> logger,
        IOptions<PaginationOptions> paginationOptions)
    {
        _taskService = taskService;
        _logger = logger;
        _paginationOptions = paginationOptions.Value;
    }

    [HttpGet("health")]
    public Task<IActionResult> Health()
    {
        _logger.LogInformation("Health check endpoint called.");
        return Task.FromResult<IActionResult>(Ok(new { status = HealthStatus.Healthy }));
    }

    [HttpGet("{classroomId}/tasks/{id}")]
    public async Task<IActionResult> GetTask(Guid classroomId, Guid id)
    {
        var task = await _taskService.GetFullInfoAsync(id);
        return Ok(task);
    }

    [HttpPost("{classroomId}/tasks")]
    public async Task<IActionResult> CreateTask(Guid classroomId, [FromBody] TaskRequest request)
    {
        await _taskService.CreateAsync(classroomId, request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{classroomId}/tasks")]
    public async Task<IActionResult> GetTasks(Guid classroomId, [FromQuery] int? page = null, [FromQuery] int? pageSize = null)
    {
        var tasks = await _taskService.GetPaginatedAsync(
            classroomId,
            page ?? _paginationOptions.DefaultPage,
            pageSize ?? _paginationOptions.DefaultPageSize);
        return Ok(tasks);
    }
}