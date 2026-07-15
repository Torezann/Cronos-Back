using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public class GoalRepository(CronosDbContext context) : RepositoryBase<Goal>(context), IGoalRepository
{
    public async Task<IReadOnlyList<Goal>> GetAllWithSubjectsAsync(Guid userId, CancellationToken ct = default) =>
        await Set
            .Where(g => g.UserId == userId)
            .Include(g => g.Subjects)
            .OrderBy(g => g.CreatedAt)
            .ToListAsync(ct);
}
