using Cronos.Domain.Enums;

namespace Cronos.Application.DTOs;

public record StudySessionDto(
    Guid Id,
    Guid SubjectId,
    string SubjectName,
    string SubjectShortName,
    string SubjectColor,
    DateOnly Date,
    DateOnly? OriginalDate,
    TimeOnly Time,
    int DurationMinutes,
    SessionStatus Status,
    string Note);

public record UpdateSessionNoteRequest(string Note);

public record PendingSessionDto(
    Guid Id,
    string SubjectName,
    string SubjectColor,
    DateOnly Date,
    TimeOnly Time,
    int DurationMinutes,
    int DaysLate);
