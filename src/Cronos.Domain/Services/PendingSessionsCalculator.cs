using Cronos.Domain.Entities;
using Cronos.Domain.Enums;

namespace Cronos.Domain.Services;

/// <summary>Pure domain rule: a session is "pending" once its date has passed without resolution.</summary>
public static class PendingSessionsCalculator
{
    public static IReadOnlyList<StudySession> FindPending(DateOnly today, IEnumerable<StudySession> sessions) =>
        sessions
            .Where(s => s.Date < today && s.Status is not (SessionStatus.Completed or SessionStatus.Dismissed))
            .OrderBy(s => s.Date)
            .ToList();

    public static int TotalMinutes(IEnumerable<StudySession> sessions) => sessions.Sum(s => s.DurationMinutes);

    public static int DaysLate(DateOnly today, DateOnly sessionDate) => today.DayNumber - sessionDate.DayNumber;
}
