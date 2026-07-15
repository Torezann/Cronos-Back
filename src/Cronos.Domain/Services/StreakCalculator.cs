using Cronos.Domain.Entities;

namespace Cronos.Domain.Services;

/// <summary>
/// Pure domain rule: counts consecutive qualifying days ending "today", walking backwards.
/// "Forgiven" days (Sundays, or days with no sessions) are skipped without breaking the streak.
/// </summary>
public static class StreakCalculator
{
    private const int MaxLookbackDays = 60;

    public static int Calculate(
        DateOnly today,
        IReadOnlyCollection<StudySession> sessions,
        bool perfect,
        DateOnly earliestDate)
    {
        var streak = 0;
        var todayStatus = DayStatusCalculator.Calculate(today, sessions);
        if (Qualifies(todayStatus, perfect))
            streak++;

        for (var i = 1; i < MaxLookbackDays; i++)
        {
            var date = today.AddDays(-i);
            if (date < earliestDate)
                break;

            var status = DayStatusCalculator.Calculate(date, sessions);
            if (status == DayStatus.Forgiven)
                continue;

            if (Qualifies(status, perfect))
                streak++;
            else
                break;
        }

        return streak;
    }

    private static bool Qualifies(DayStatus status, bool perfect) =>
        status == DayStatus.Complete || (!perfect && status == DayStatus.Partial);
}
