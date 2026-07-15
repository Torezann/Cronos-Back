namespace Cronos.Application.Common;

/// <summary>
/// Abstracts the identity of the caller (Supabase auth "sub"/"email" claims) away from the
/// Application layer, which must never depend on ASP.NET's HttpContext directly.
/// </summary>
public interface ICurrentUserService
{
    Guid UserId { get; }

    string? Email { get; }
}
