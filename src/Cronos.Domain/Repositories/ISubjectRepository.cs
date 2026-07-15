using Cronos.Domain.Entities;

namespace Cronos.Domain.Repositories;

public interface ISubjectRepository : IRepository<Subject>
{
    Task<IReadOnlyList<Subject>> GetByGoalIdAsync(Guid goalId, Guid userId, CancellationToken ct = default);
}
