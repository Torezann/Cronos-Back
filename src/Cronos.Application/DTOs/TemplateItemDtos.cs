namespace Cronos.Application.DTOs;

public record TemplateItemDto(
    Guid Id,
    Guid SubjectId,
    int DayOfWeek,
    TimeOnly Time,
    int DurationMinutes);

public record CreateTemplateItemRequest(Guid SubjectId, int DayOfWeek, TimeOnly Time, int DurationMinutes);

public record ReplicateScheduleRequest(DateOnly From, DateOnly To);
