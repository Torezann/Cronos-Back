using Cronos.Domain.Common;

namespace Cronos.Domain.Repositories;

/// <summary>
/// Generic persistence contract. All queries are implicitly scoped to <paramref name="userId"/>
/// so callers can never leak data across tenants.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(Guid userId, CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);

    void Update(T entity);

    void Remove(T entity);
}
