using Cronos.Domain.Common;
using Cronos.Domain.Enums;

namespace Cronos.Domain.Entities;

public class StudySession : BaseEntity
{
    public Guid SubjectId { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>Set when the session was rescheduled; holds the date it was originally on.</summary>
    public DateOnly? OriginalDate { get; set; }

    public TimeOnly Time { get; set; }

    public int DurationMinutes { get; set; } = 60;

    public SessionStatus Status { get; set; } = SessionStatus.Pending;

    public string Note { get; set; } = string.Empty;

    public Subject? Subject { get; init; }
}
