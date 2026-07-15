namespace Cronos.Application.DTOs;

public record GoalDto(
    Guid Id,
    string Name,
    string Description,
    DateOnly? TargetDate,
    bool IsPinned,
    int SubjectCount);

public record CreateGoalRequest(string Name, string? Description, DateOnly? TargetDate);

public record UpdateGoalRequest(string Name, string? Description, DateOnly? TargetDate);
