using System.Text.Json.Serialization;

public readonly record struct TestCase
{
    public TestCase()
    {
    }

    [JsonPropertyName("in")]
    public string Input { get; init; } = string.Empty;

    [JsonPropertyName("out")]
    public string ExpectedOutput { get; init; } = string.Empty;

    public bool IsPassed(string stdout, string stderr)
    {
        return string.IsNullOrWhiteSpace(stderr) && stdout.Trim() == ExpectedOutput.Trim();
    }
}
