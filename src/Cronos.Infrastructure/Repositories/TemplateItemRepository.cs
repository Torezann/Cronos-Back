using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public class TemplateItemRepository(CronosDbContext context) : RepositoryBase<TemplateItem>(context), ITemplateItemRepository
{
    public async Task<IReadOnlyList<TemplateItem>> GetByGoalIdAsync(Guid goalId, Guid userId, CancellationToken ct = default) =>
        await Set
            .Where(t => t.UserId == userId && t.Subject!.GoalId == goalId)
            .Include(t => t.Subject)
            .OrderBy(t => t.DayOfWeek).ThenBy(t => t.Time)
            .ToListAsync(ct);
}
