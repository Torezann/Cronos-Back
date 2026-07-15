using Cronos.Domain.Entities;

namespace Cronos.Domain.Repositories;

public interface IStudySessionRepository : IRepository<StudySession>
{
    Task<IReadOnlyList<StudySession>> GetByDateRangeAsync(
        Guid userId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default);

    Task<IReadOnlyList<StudySession>> GetBySubjectIdAsync(Guid subjectId, Guid userId, CancellationToken ct = default);

    Task<IReadOnlyList<StudySession>> GetExistingKeysAsync(Guid userId, CancellationToken ct = default);
}
