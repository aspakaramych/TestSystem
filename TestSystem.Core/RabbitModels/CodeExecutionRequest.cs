using TestSystem.Core.DTOs.PackageService;
using TestSystem.Core.Entity;

namespace TestSystem.Core.RabbitModels;

public class CodeExecutionRequest
{
    public string Code { get; init; }
    public string Language { get; init; }
    public string Tests { get; init; }
    public string CorrelationId { get; init; }
    public Guid PackageId { get; init; }

    public static CodeExecutionRequest Create(
        Package package,
        TaskEntity? task,
        PackageRequest packageRequest,
        string correlationId)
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
}