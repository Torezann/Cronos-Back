using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface IStudySessionService
{
    Task<IReadOnlyList<StudySessionDto>> GetByDateAsync(DateOnly date, CancellationToken ct = default);

    Task<IReadOnlyList<StudySessionDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default);

    Task<IReadOnlyList<StudySessionDto>> GetBySubjectIdAsync(Guid subjectId, CancellationToken ct = default);

    Task<IReadOnlyList<PendingSessionDto>> GetPendingAsync(CancellationToken ct = default);

    Task<StudySessionDto> ToggleAsync(Guid id, CancellationToken ct = default);

    Task<StudySessionDto> UpdateNoteAsync(Guid id, UpdateSessionNoteRequest request, CancellationToken ct = default);

    Task<StudySessionDto> RescheduleToTodayAsync(Guid id, CancellationToken ct = default);

    Task<StudySessionDto> DismissAsync(Guid id, CancellationToken ct = default);
}
