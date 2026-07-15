namespace Cronos.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Supabase auth.users.id — every row is scoped to the authenticated user.
    /// </summary>
    public Guid UserId { get; init; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
