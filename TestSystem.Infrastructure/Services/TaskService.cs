using TestSystem.Core.DTOs.TaskService;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Repositories.DapperRepositories;

namespace TestSystem.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly ITaskEntityReadRepository _taskEntityReadRepository;
    private readonly IRepository<TaskEntity> _taskRepository;
    
    public TaskService(ITaskEntityReadRepository taskEntityReadRepository, IRepository<TaskEntity> taskRepository)
    {
        _taskEntityReadRepository = taskEntityReadRepository;
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskResponse>> GetPaginatedAsync(Guid classroomId, int page, int pageSize)
    {
        var tasks = await _taskEntityReadRepository.GetPaginatedByClassRoomIdAsync(classroomId, page, pageSize);
        return tasks.Select(task => new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
        });
    }

    public async Task<TaskFullInfoResponse> GetFullInfoAsync(Guid taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null)
        {
            throw new KeyNotFoundException($"Task with id {taskId} not found");
        }

        return new TaskFullInfoResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            InputSample = task.InputSample,
            OutputSample = task.OutputSample,
        };
    }

    public async Task CreateAsync(Guid classroomId, TaskRequest taskRequest)
    {
        var task = new TaskEntity
        {
            Id = Guid.NewGuid(),
            Title = taskRequest.Title,
            Description = taskRequest.Description,
            InputSample = taskRequest.InputSample,
            OutputSample = taskRequest.OutputSample,
            Tests = taskRequest.Tests,
            ClassRoomId = classroomId,
        };
        await _taskRepository.AddAsync(task);
    }
}