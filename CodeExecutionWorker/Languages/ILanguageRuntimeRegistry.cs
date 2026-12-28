using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public interface ILanguageRuntimeRegistry
{
    ILanguageRuntime Get(Language language);
}
