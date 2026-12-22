using Microsoft.Extensions.Logging;
using TestSystem.Core.DTOs.PackageService;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;
using TestSystem.Core.RabbitModels;
using TestSystem.Infrastructure.RabbitMqService;

namespace TestSystem.Infrastructure.Services;

public class PackageService : IPackageService
{
    private readonly IRepository<Package> _packageRepository;
    private readonly ILogger<PackageService> _logger;
    private readonly RabbitMqPublisher _rabbitPublisher;
    private readonly IPackageReadRepository _packageReadRepository;
    private readonly IRepository<TaskEntity> _taskRepository;
    private readonly ExecutionCallbackRegistry _executionCallbacks;

    public PackageService(
        IRepository<Package> packageRepository, 
        ILogger<PackageService> logger, 
        RabbitMqPublisher rabbitPublisher,
        IRepository<TaskEntity> taskRepository, 
        IPackageReadRepository packageReadRepository,
        ExecutionCallbackRegistry executionCallbacks) 
    {
        _packageRepository = packageRepository;
        _logger = logger;
        _rabbitPublisher = rabbitPublisher;
        _taskRepository = taskRepository;
        _packageReadRepository = packageReadRepository;
        _executionCallbacks = executionCallbacks;
    }
    
    public async Task CreatePackage(Guid taskId, Guid userId, PackageRequest packageRequest)
    {
        if (!Enum.TryParse(packageRequest.Language, out Language language))
        {
            throw new ArgumentException("Invalid programming language specified.");
        }

        var package = Package.Create(taskId, userId, packageRequest.Code, language);

        await _packageRepository.AddAsync(package);
    
        var task = await _taskRepository.GetByIdAsync(taskId);
        var correlationId = Guid.NewGuid().ToString();
    
        _executionCallbacks.Register(correlationId);

        var message = CreateExecutionRequest(package, task, packageRequest, correlationId);

        await PublishExecutionRequestAsync(message, correlationId);
    }

    private static CodeExecutionRequest CreateExecutionRequest(
        Package package, TaskEntity? task, PackageRequest packageRequest, string correlationId)
    {
        return new CodeExecutionRequest
        {
            Code = packageRequest.Code,
            Language = packageRequest.Language,
            CorrelationId = correlationId,
            Tests = task.Tests,
            PackageId = package.Id
        };
    }

    private async Task PublishExecutionRequestAsync(CodeExecutionRequest message, string correlationId)
    {
        try
        {
            await _rabbitPublisher.PublishAsync(message);
            _logger.LogInformation("Message sent to RabbitMQ for package {PackageId} with CorrelationId {CorrId}", message.PackageId, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send message to RabbitMQ");
            _executionCallbacks.Remove(correlationId);
            throw;
        }
    }

    public async Task<ICollection<PackageResponse>> GetPaginatedPackages(int page, int pageSize, Guid userId)
    {
        var packages = await _packageReadRepository.GetPackagesAsync(page, pageSize, userId);
        return packages.Select(package => new PackageResponse
        {
            Id = package.Id,
            CreatedAt = package.CreatedAt,
            Status = package.Status.ToString(),
            TaskTitle = package.Task.Title,
            Language = package.Language.ToString(),
        }).ToList();
    }
}