using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TestSystem.Core.RabbitModels;

namespace TestSystem.Core.Entity;

public class Package
{
    public Guid Id { get; init; }

    public PackageStatus Status { get; private set; }
    public DateTime CreatedAt { get; init; }
    public Guid TaskId { get; init; }

    public Guid UserId { get; init; }

    public Language Language { get; init; }
    public string Code { get; init; }

    public TaskEntity Task { get; internal set; }
    public User User { get; private set; }

    public static Package Create(Guid taskId, Guid userId, string code, Language language)
    {
        return new Package
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Status = PackageStatus.Pending,
            Code = code,
            Language = language
        };
    }

    // Пакет принят, только если все тесты пройдены.
    public void ApplyExecutionResult(CodeExecutionResult result)
    {
        Status = result.FailedTests == 0 ? PackageStatus.Accepted : PackageStatus.Rejected;
    }
}

public enum PackageStatus
{
    Pending,
    Accepted,
    Rejected,
}

public enum Language
{
    Cpp,
    CSharp,
    Python,
    Java,
    C,
    Go,
}
