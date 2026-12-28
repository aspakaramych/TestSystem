using System.Text.Json;

namespace TestSystem.Core.ValueObjects;

public sealed class TestSuite
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public IReadOnlyList<TestCase> Cases { get; }

    private TestSuite(IReadOnlyList<TestCase> cases)
    {
        Cases = cases;
    }

    public static TestSuite FromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new TestSuite(Array.Empty<TestCase>());
        }

        var cases = JsonSerializer.Deserialize<List<TestCase>>(json, SerializerOptions)
                    ?? new List<TestCase>();
        return new TestSuite(cases);
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(Cases, SerializerOptions);
    }
}
