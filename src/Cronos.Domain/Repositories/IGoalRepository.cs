using Cronos.Domain.Entities;

namespace Cronos.Domain.Repositories;

public interface IGoalRepository : IRepository<Goal>
{
    Task<IReadOnlyList<Goal>> GetAllWithSubjectsAsync(Guid userId, CancellationToken ct = default);
}
