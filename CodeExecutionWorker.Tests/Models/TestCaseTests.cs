using System.Text.Json;
using FluentAssertions;
using TestSystem.Core.ValueObjects;
using Xunit;

namespace CodeExecutionWorker.Tests.Models;

public class TestCaseTests
{
    [Fact]
    public void Deserialize_FromTaskTestsFormat_ReadsInputAndExpectedOutput()
    {
        const string tests = "[{ \"in\": \"\", \"out\": \"Hello world\" }, { \"in\": \"2 3\", \"out\": \"5\" }]";

        var cases = JsonSerializer.Deserialize<List<TestCase>>(tests,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        cases.Should().HaveCount(2);
        cases![0].Input.Should().BeEmpty();
        cases[0].ExpectedOutput.Should().Be("Hello world");
        cases[1].Input.Should().Be("2 3");
        cases[1].ExpectedOutput.Should().Be("5");
    }
}
