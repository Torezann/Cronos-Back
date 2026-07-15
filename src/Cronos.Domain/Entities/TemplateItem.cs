using Cronos.Domain.Common;

namespace Cronos.Domain.Entities;

/// <summary>
/// A recurring weekly slot in the base schedule. Used to generate <see cref="StudySession"/> rows.
/// </summary>
public class TemplateItem : BaseEntity
{
    public Guid SubjectId { get; set; }

    /// <summary>1 = Monday ... 7 = Sunday (ISO 8601).</summary>
    public int DayOfWeek { get; set; }

    public TimeOnly Time { get; set; }

    public int DurationMinutes { get; set; } = 60;

    public Subject? Subject { get; init; }
}
