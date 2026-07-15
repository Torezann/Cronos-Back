using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Enums;
using Cronos.Domain.Repositories;
using Cronos.Domain.Services;

namespace Cronos.Application.Services;

public sealed class StudySessionService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, TimeProvider timeProvider)
    : IStudySessionService
{
    public async Task<IReadOnlyList<StudySessionDto>> GetByDateAsync(DateOnly date, CancellationToken ct = default)
    {
        var sessions = await unitOfWork.StudySessions.GetByDateRangeAsync(currentUser.UserId, date, date, ct);
        return sessions.Select(s => s.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<StudySessionDto>> GetByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var sessions = await unitOfWork.StudySessions.GetByDateRangeAsync(currentUser.UserId, from, to, ct);
        return sessions.Select(s => s.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<StudySessionDto>> GetBySubjectIdAsync(Guid subjectId, CancellationToken ct = default)
    {
        var sessions = await unitOfWork.StudySessions.GetBySubjectIdAsync(subjectId, currentUser.UserId, ct);
        return sessions.Select(s => s.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<PendingSessionDto>> GetPendingAsync(CancellationToken ct = default)
    {
        var today = Today();
        var all = await unitOfWork.StudySessions.GetExistingKeysAsync(currentUser.UserId, ct);
        var pending = PendingSessionsCalculator.FindPending(today, all);

        return pending
            .Select(s => new PendingSessionDto(
                s.Id,
                s.Subject?.Name ?? string.Empty,
                s.Subject?.Color ?? string.Empty,
                s.Date,
                s.Time,
                s.DurationMinutes,
                PendingSessionsCalculator.DaysLate(today, s.Date)))
            .ToList();
    }

    public async Task<StudySessionDto> ToggleAsync(Guid id, CancellationToken ct = default)
    {
        var session = await GetOwnedSessionAsync(id, ct);
        session.Status = session.Status == SessionStatus.Completed ? SessionStatus.Pending : SessionStatus.Completed;
        session.UpdatedAt = DateTime.UtcNow;

        unitOfWork.StudySessions.Update(session);
        await unitOfWork.SaveChangesAsync(ct);
        return session.ToDto();
    }

    public async Task<StudySessionDto> UpdateNoteAsync(Guid id, UpdateSessionNoteRequest request, CancellationToken ct = default)
    {
        var session = await GetOwnedSessionAsync(id, ct);
        session.Note = request.Note;
        session.UpdatedAt = DateTime.UtcNow;

        unitOfWork.StudySessions.Update(session);
        await unitOfWork.SaveChangesAsync(ct);
        return session.ToDto();
    }

    public async Task<StudySessionDto> RescheduleToTodayAsync(Guid id, CancellationToken ct = default)
    {
        var session = await GetOwnedSessionAsync(id, ct);
        session.OriginalDate = session.Date;
        session.Date = Today();
        session.Status = SessionStatus.Pending;
        session.UpdatedAt = DateTime.UtcNow;

        unitOfWork.StudySessions.Update(session);
        await unitOfWork.SaveChangesAsync(ct);
        return session.ToDto();
    }

    public async Task<StudySessionDto> DismissAsync(Guid id, CancellationToken ct = default)
    {
        var session = await GetOwnedSessionAsync(id, ct);
        session.Status = SessionStatus.Dismissed;
        session.UpdatedAt = DateTime.UtcNow;

        unitOfWork.StudySessions.Update(session);
        await unitOfWork.SaveChangesAsync(ct);
        return session.ToDto();
    }

    private async Task<StudySession> GetOwnedSessionAsync(Guid id, CancellationToken ct) =>
        await unitOfWork.StudySessions.GetByIdAsync(id, currentUser.UserId, ct)
        ?? throw new NotFoundException(nameof(StudySession), id);

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
}
