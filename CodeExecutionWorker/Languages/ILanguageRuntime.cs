using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public interface ILanguageRuntime
{
    Language Language { get; }
    DockerImageReference DockerImage { get; }
    string CodeFileName { get; }
    string ExecutionCommand { get; }
}
