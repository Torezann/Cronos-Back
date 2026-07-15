using Cronos.Domain.Entities;

namespace Cronos.Domain.Repositories;

public interface ITemplateItemRepository : IRepository<TemplateItem>
{
    Task<IReadOnlyList<TemplateItem>> GetByGoalIdAsync(Guid goalId, Guid userId, CancellationToken ct = default);
}
