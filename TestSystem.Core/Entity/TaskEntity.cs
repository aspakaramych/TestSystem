using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestSystem.Core.Entity;

public class TaskEntity
{
    [Key]
    public Guid Id { get; init; }

    public string Title { get; init; }

    public string Description { get; init; }

    public string? InputSample { get; init; }

    public string? OutputSample { get; init; }

    /// <summary>
    /// Тесты задачи в формате JSON: массив объектов [{ "in": "входные данные", "out": "ожидаемый вывод" }].
    /// </summary>
    public string Tests { get; init; }

    public Guid ClassRoomId { get; init; }
    public ClassRoom ClassRoom { get; private set; }
    public ICollection<Package> Packages { get; private set; } = new List<Package>();
}
