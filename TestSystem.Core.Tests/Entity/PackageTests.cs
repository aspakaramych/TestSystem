using FluentAssertions;
using TestSystem.Core.Entity;
using TestSystem.Core.RabbitModels;
using Xunit;

namespace TestSystem.Core.Tests.Entity;

public class PackageTests
{
    [Fact]
    public void Create_SetsPendingStatusAndGeneratesId()
    {
        var package = Package.Create(Guid.NewGuid(), Guid.NewGuid(), "print(1)", Language.Python);

        package.Id.Should().NotBeEmpty();
        package.Status.Should().Be(PackageStatus.Pending);
        package.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ApplyExecutionResult_WhenAllTestsPassed_AcceptsPackage()
    {
        var package = Package.Create(Guid.NewGuid(), Guid.NewGuid(), "print(1)", Language.Python);

        package.ApplyExecutionResult(new CodeExecutionResult { PassedTests = 3, FailedTests = 0 });

        package.Status.Should().Be(PackageStatus.Accepted);
    }

    [Fact]
    public void ApplyExecutionResult_WhenAnyTestFailed_RejectsPackage()
    {
        var package = Package.Create(Guid.NewGuid(), Guid.NewGuid(), "print(1)", Language.Python);

        package.ApplyExecutionResult(new CodeExecutionResult { PassedTests = 2, FailedTests = 1 });

        package.Status.Should().Be(PackageStatus.Rejected);
    }
}
