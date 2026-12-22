namespace CodeExecutionWorker.Languages;

public interface ILanguageRuntime
{
    string Language { get; }
    string DockerImage { get; }
    string CodeFileName { get; }
    string ExecutionCommand { get; }
}
