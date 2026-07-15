using Cronos.Domain.Common;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public abstract class RepositoryBase<T>(CronosDbContext context) : IRepository<T> where T : BaseEntity
{
    protected readonly CronosDbContext Context = context;

    protected DbSet<T> Set => Context.Set<T>();

    public virtual async Task<T?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        await Set.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId, ct);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(Guid userId, CancellationToken ct = default) =>
        await Set.Where(e => e.UserId == userId).ToListAsync(ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default) => await Set.AddAsync(entity, ct);

    public virtual void Update(T entity) => Set.Update(entity);

    public virtual void Remove(T entity) => Set.Remove(entity);
}
