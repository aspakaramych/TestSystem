using CodeExecutionWorker.Models;
using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class JavaRuntime : ILanguageRuntime
{
    public Language Language => Language.Java;
    public DockerImageReference DockerImage => new("amazoncorretto", "17-alpine");
    public string CodeFileName => "app.java";
    public string ExecutionCommand => "javac /app/app.java && java -cp /app app";
}
