namespace CodeExecutionWorker.Languages;

public class PythonRuntime : ILanguageRuntime
{
    public string Language => "python";
    public string DockerImage => "python:3.9-slim-buster";
    public string CodeFileName => "main.py";
    public string ExecutionCommand => "python /app/main.py";
}
