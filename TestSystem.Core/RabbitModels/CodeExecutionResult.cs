namespace TestSystem.Core.RabbitModels;

public class CodeExecutionResult
{
    public int PassedTests { get; init; }
    public int FailedTests { get; init; }
    public string CorrelationId { get; init; }
    public Guid PackageId { get; init; }
}