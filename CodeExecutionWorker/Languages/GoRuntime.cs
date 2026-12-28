using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class GoRuntime : ILanguageRuntime
{
    public Language Language => Language.Go;
    public DockerImageReference DockerImage => new("golang", "latest");
    public string CodeFileName => "main.go";
    public string ExecutionCommand => "go run /app/main.go";
}
