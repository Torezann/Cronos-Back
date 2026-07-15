using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;
using Cronos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cronos.Infrastructure.Repositories;

public class UserProfileRepository(CronosDbContext context) : RepositoryBase<UserProfile>(context), IUserProfileRepository
{
    public async Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await Set.FirstOrDefaultAsync(p => p.UserId == userId, ct);
}
