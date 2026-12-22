namespace CodeExecutionWorker.Languages;

public class CppRuntime : ILanguageRuntime
{
    public string Language => "cpp";
    public string DockerImage => "gcc:latest";
    public string CodeFileName => "main.cpp";
    public string ExecutionCommand => "g++ /app/main.cpp -o main && ./main";
}
