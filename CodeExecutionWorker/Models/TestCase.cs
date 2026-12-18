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
}
