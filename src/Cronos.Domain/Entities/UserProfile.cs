using Cronos.Domain.Common;

namespace Cronos.Domain.Entities;

/// <summary>
/// App-level profile data for an authenticated Supabase user, provisioned automatically
/// on first authenticated request (see ProfileService.GetOrCreateAsync).
/// </summary>
public class UserProfile : BaseEntity
{
    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string TimeZone { get; set; } = "America/Sao_Paulo";
}
