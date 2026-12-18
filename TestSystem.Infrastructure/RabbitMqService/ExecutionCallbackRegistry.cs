using System.Collections.Concurrent;
using TestSystem.Core.RabbitModels;

namespace TestSystem.Infrastructure.RabbitMqService;

public class ExecutionCallbackRegistry
{
    // Отложенные результаты выполнения по CorrelationId; заполняются, когда воркер присылает результат.
    private readonly ConcurrentDictionary<string, TaskCompletionSource<CodeExecutionResult>> _callbacks = new();

    public void Register(string correlationId)
    {
        _callbacks.TryAdd(correlationId, new TaskCompletionSource<CodeExecutionResult>());
    }

    public void Remove(string correlationId)
    {
        _callbacks.TryRemove(correlationId, out _);
    }

    public void Complete(CodeExecutionResult result)
    {
        if (_callbacks.TryRemove(result.CorrelationId, out var completionSource))
        {
            completionSource.SetResult(result);
        }
    }
}
