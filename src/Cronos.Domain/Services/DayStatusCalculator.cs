using Cronos.Domain.Entities;
using Cronos.Domain.Enums;

namespace Cronos.Domain.Services;

public enum DayStatus
{
    Complete,
    Partial,
    Missed,
    Forgiven,
}

/// <summary>
/// Pure domain rule: computes the aggregate status of a calendar day from its sessions.
/// Sundays are always "Forgiven" (no sessions expected), mirroring the study-plan's forgiveness rule.
/// </summary>
public static class DayStatusCalculator
{
    public static DayStatus Calculate(DateOnly date, IReadOnlyCollection<StudySession> sessions)
    {
        if (date.DayOfWeek == DayOfWeek.Sunday)
            return DayStatus.Forgiven;

        var daySessions = sessions.Where(s => s.Date == date).ToList();
        if (daySessions.Count == 0)
            return DayStatus.Forgiven;

        var completed = daySessions.Count(s => s.Status == SessionStatus.Completed);
        if (completed == daySessions.Count)
            return DayStatus.Complete;

        return completed > 0 ? DayStatus.Partial : DayStatus.Missed;
    }
}
