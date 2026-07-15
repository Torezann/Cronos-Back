using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public class StudySessionRepository(CronosDbContext context) : RepositoryBase<StudySession>(context), IStudySessionRepository
{
    public override async Task<StudySession?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        await Set.Include(s => s.Subject).FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);

    public async Task<IReadOnlyList<StudySession>> GetByDateRangeAsync(
        Guid userId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default) =>
        await Set
            .Where(s => s.UserId == userId && s.Date >= from && s.Date <= to)
            .Include(s => s.Subject)
            .OrderBy(s => s.Date).ThenBy(s => s.Time)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<StudySession>> GetBySubjectIdAsync(Guid subjectId, Guid userId, CancellationToken ct = default) =>
        await Set
            .Where(s => s.SubjectId == subjectId && s.UserId == userId)
            .Include(s => s.Subject)
            .OrderByDescending(s => s.Date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<StudySession>> GetExistingKeysAsync(Guid userId, CancellationToken ct = default) =>
        await Set
            .Where(s => s.UserId == userId)
            .Include(s => s.Subject)
            .ToListAsync(ct);
}
