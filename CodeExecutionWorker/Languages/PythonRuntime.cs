using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class PythonRuntime : ILanguageRuntime
{
    public Language Language => Language.Python;
    public DockerImageReference DockerImage => new("python", "3.9-slim-buster");
    public string CodeFileName => "main.py";
    public string ExecutionCommand => "python /app/main.py";
}
