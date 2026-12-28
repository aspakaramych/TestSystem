using TestSystem.Core.DTOs.TaskService;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Core.ValueObjects;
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
        return tasks.Select(TaskResponse.FromEntity);
    }

    public async Task<TaskFullInfoResponse> GetFullInfoAsync(Guid taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null)
        {
            throw new KeyNotFoundException($"Task with id {taskId} not found");
        }

        return TaskFullInfoResponse.FromEntity(task);
    }

    public async Task CreateAsync(Guid classroomId, TaskRequest taskRequest)
    {
        var testSuite = TestSuite.FromJson(taskRequest.Tests);
        var task = new TaskEntity
        {
            Id = Guid.NewGuid(),
            Title = taskRequest.Title,
            Description = taskRequest.Description,
            InputSample = taskRequest.InputSample,
            OutputSample = taskRequest.OutputSample,
            Tests = testSuite.ToJson(),
            ClassRoomId = classroomId,
        };
        await _taskRepository.AddAsync(task);
    }
}