namespace CodeExecutionWorker.Languages;

public class JavaRuntime : ILanguageRuntime
{
    public string Language => "java";
    public string DockerImage => "amazoncorretto:17-alpine";
    public string CodeFileName => "app.java";
    public string ExecutionCommand => "javac /app/app.java && java -cp /app app";
}
