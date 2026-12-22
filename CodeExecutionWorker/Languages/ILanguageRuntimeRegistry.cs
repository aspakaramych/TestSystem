namespace CodeExecutionWorker.Languages;

public interface ILanguageRuntimeRegistry
{
    ILanguageRuntime Get(string language);
}
