using TestSystem.Core.Entity;
using TestSystem.Core.ValueObjects;

namespace TestSystem.Core.RabbitModels;

public class CodeExecutionRequest
{
    public string Code { get; init; }
    public Language Language { get; init; }
    public IReadOnlyList<TestCase> Tests { get; init; } = Array.Empty<TestCase>();
    public string CorrelationId { get; init; }
    public Guid PackageId { get; init; }

    public static CodeExecutionRequest Create(
        Package package,
        TaskEntity? task,
        string correlationId)
    {
        var testSuite = TestSuite.FromJson(task?.Tests);
        return new CodeExecutionRequest
        {
            Code = package.Code,
            Language = package.Language,
            CorrelationId = correlationId,
            Tests = testSuite.Cases,
            PackageId = package.Id
        };
    }
}