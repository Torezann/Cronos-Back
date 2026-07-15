using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Domain.Services;

namespace Cronos.Application.Services;

public sealed class DashboardService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, TimeProvider timeProvider)
    : IDashboardService
{
    private const int HeatmapDays = 14;

    public async Task<DashboardDto> GetAsync(Guid? goalId, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var earliestDate = today.AddDays(-90);

        var allSessions = await unitOfWork.StudySessions.GetByDateRangeAsync(currentUser.UserId, earliestDate, today, ct);

        var streak = StreakCalculator.Calculate(today, allSessions, perfect: true, earliestDate);
        var partialStreak = StreakCalculator.Calculate(today, allSessions, perfect: false, earliestDate);

        var pending = PendingSessionsCalculator.FindPending(today, allSessions);

        var subjects = goalId.HasValue
            ? await unitOfWork.Subjects.GetByGoalIdAsync(goalId.Value, currentUser.UserId, ct)
            : (await unitOfWork.Goals.GetAllWithSubjectsAsync(currentUser.UserId, ct))
                .SelectMany(g => g.Subjects)
                .ToList();

        var subjectStats = BuildSubjectStats(subjects, allSessions);
        var heatDays = BuildHeatmap(today, allSessions);

        var pinnedGoal = (await unitOfWork.Goals.GetAllAsync(currentUser.UserId, ct)).FirstOrDefault(g => g.IsPinned);
        int? daysToTarget = pinnedGoal?.TargetDate is { } target
            ? Math.Max(0, target.DayNumber - today.DayNumber)
            : null;

        return new DashboardDto(
            streak,
            partialStreak,
            daysToTarget,
            pending.Count,
            PendingSessionsCalculator.TotalMinutes(pending),
            subjectStats,
            heatDays);
    }

    private static List<SubjectStatDto> BuildSubjectStats(
        IReadOnlyList<Subject> subjects,
        IReadOnlyList<StudySession> sessions)
    {
        var completedBySubject = sessions
            .Where(s => s.Status == Domain.Enums.SessionStatus.Completed)
            .GroupBy(s => s.SubjectId)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.DurationMinutes));

        return subjects
            .Select(s => new SubjectStatDto(s.Id, s.ShortName, s.Color, completedBySubject.GetValueOrDefault(s.Id)))
            .ToList();
    }

    private static List<HeatmapDayDto> BuildHeatmap(DateOnly today, IReadOnlyList<StudySession> sessions)
    {
        var days = new List<HeatmapDayDto>();
        for (var i = HeatmapDays - 1; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            var status = DayStatusCalculator.Calculate(date, sessions);
            days.Add(new HeatmapDayDto(date, status.ToString()));
        }

        return days;
    }
}
