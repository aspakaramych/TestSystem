namespace CodeExecutionWorker.Languages;

public class LanguageRuntimeRegistry : ILanguageRuntimeRegistry
{
    private readonly Dictionary<string, ILanguageRuntime> _runtimes;

    public LanguageRuntimeRegistry(IEnumerable<ILanguageRuntime> runtimes)
    {
        _runtimes = runtimes.ToDictionary(
            runtime => runtime.Language,
            StringComparer.OrdinalIgnoreCase);
    }

    public ILanguageRuntime Get(string language)
    {
        if (string.IsNullOrWhiteSpace(language) || !_runtimes.TryGetValue(language, out var runtime))
        {
            throw new NotSupportedException($"Language {language} is not supported");
        }

        return runtime;
    }
}
