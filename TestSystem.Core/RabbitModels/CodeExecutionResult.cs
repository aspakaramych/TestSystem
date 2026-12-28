namespace TestSystem.Core.RabbitModels;

public class CodeExecutionResult
{
    public int PassedTests { get; init; }
    public int FailedTests { get; init; }
    public string CorrelationId { get; init; }
    public Guid PackageId { get; init; }

    public static CodeExecutionResult FromTestResults(CodeExecutionRequest request, bool[] results)
    {
        return new CodeExecutionResult
        {
            CorrelationId = request.CorrelationId,
            PackageId = request.PackageId,
            PassedTests = results.Count(passed => passed),
            FailedTests = results.Count(passed => !passed)
        };
    }
}