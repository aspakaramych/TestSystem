namespace CodeExecutionWorker.Languages;

public class GoRuntime : ILanguageRuntime
{
    public string Language => "go";
    public string DockerImage => "golang:latest";
    public string CodeFileName => "main.go";
    public string ExecutionCommand => "go run /app/main.go";
}
