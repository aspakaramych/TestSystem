using System.Text.Json.Serialization;

public struct TestCase
{
    [JsonPropertyName("in")]
    public string Input { get; set; }

    [JsonPropertyName("out")]
    public string ExpectedOutput { get; set; }
}
