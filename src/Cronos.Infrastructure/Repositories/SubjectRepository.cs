using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public class SubjectRepository(CronosDbContext context) : RepositoryBase<Subject>(context), ISubjectRepository
{
    public async Task<IReadOnlyList<Subject>> GetByGoalIdAsync(Guid goalId, Guid userId, CancellationToken ct = default) =>
        await Set
            .Where(s => s.GoalId == goalId && s.UserId == userId)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);
}
