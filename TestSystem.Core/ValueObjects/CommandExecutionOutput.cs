namespace TestSystem.Core.ValueObjects;

public readonly record struct CommandExecutionOutput(string Stdout, string Stderr)
{
    public bool HasErrors => !string.IsNullOrWhiteSpace(Stderr);
}
