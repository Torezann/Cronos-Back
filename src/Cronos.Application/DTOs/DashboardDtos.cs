namespace Cronos.Application.DTOs;

public record SubjectStatDto(Guid SubjectId, string Name, string Color, int MinutesStudied);

public record HeatmapDayDto(DateOnly Date, string Status);

public record DashboardDto(
    int Streak,
    int PartialStreak,
    int? DaysToTarget,
    int PendingCount,
    int PendingMinutes,
    IReadOnlyList<SubjectStatDto> SubjectStats,
    IReadOnlyList<HeatmapDayDto> HeatDays);
