using System.Text.Json.Serialization;

namespace TestSystem.Core.ValueObjects;

public readonly record struct TestCase
{
    public TestCase()
    {
    }

    [JsonPropertyName("in")]
    public string Input { get; init; } = string.Empty;

    [JsonPropertyName("out")]
    public string ExpectedOutput { get; init; } = string.Empty;

    public bool IsPassed(CommandExecutionOutput output)
    {
        return !output.HasErrors && output.Stdout.Trim() == ExpectedOutput.Trim();
    }
}
