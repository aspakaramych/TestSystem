namespace TestSystem.Core.RabbitModels;

public class CodeExecutionRequest
{
    public string Code { get; init; }
    public string Language { get; init; }
    public string Tests { get; init; }
    public string CorrelationId { get; init; }
    public Guid PackageId { get; init; }
}