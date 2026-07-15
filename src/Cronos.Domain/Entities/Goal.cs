using Cronos.Domain.Common;

namespace Cronos.Domain.Entities;

public class Goal : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Optional target date (e.g. exam date). Null for continuous/ongoing goals.</summary>
    public DateOnly? TargetDate { get; set; }

    public bool IsPinned { get; set; }

    public ICollection<Subject> Subjects { get; init; } = new List<Subject>();
}
