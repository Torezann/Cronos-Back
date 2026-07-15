using System.Security.Claims;
using Cronos.Application.Common;
using Microsoft.AspNetCore.Http;

namespace Cronos.Infrastructure.Auth;

/// <summary>
/// Resolves the current user from the Supabase-issued JWT's "sub" claim,
/// which is validated by the JwtBearer handler configured in the Api layer.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid UserId
    {
        get
        {
            var subjectClaim = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? httpContextAccessor.HttpContext?.User.FindFirstValue("sub");

            return Guid.TryParse(subjectClaim, out var userId)
                ? userId
                : throw new UnauthorizedAccessException("Usuário não autenticado ou token inválido.");
        }
    }

    public string? Email =>
        httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email)
        ?? httpContextAccessor.HttpContext?.User.FindFirstValue("email");
}
