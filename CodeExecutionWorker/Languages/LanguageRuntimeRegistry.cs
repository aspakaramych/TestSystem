using TestSystem.Core.Entity;

namespace CodeExecutionWorker.Languages;

public class LanguageRuntimeRegistry : ILanguageRuntimeRegistry
{
    private readonly Dictionary<Language, ILanguageRuntime> _runtimes;

    public LanguageRuntimeRegistry(IEnumerable<ILanguageRuntime> runtimes)
    {
        _runtimes = runtimes.ToDictionary(runtime => runtime.Language);
    }

    public ILanguageRuntime Get(Language language)
    {
        if (!_runtimes.TryGetValue(language, out var runtime))
        {
            throw new NotSupportedException($"Language {language} is not supported");
        }

        return runtime;
    }
}
