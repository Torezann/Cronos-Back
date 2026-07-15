using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface IProfileService
{
    /// <summary>Returns the current user's profile, provisioning one on first access.</summary>
    Task<ProfileDto> GetOrCreateAsync(CancellationToken ct = default);

    Task<ProfileDto> UpdateAsync(UpdateProfileRequest request, CancellationToken ct = default);
}
