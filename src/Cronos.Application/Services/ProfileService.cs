using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;

namespace Cronos.Application.Services;

public sealed class ProfileService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : IProfileService
{
    public async Task<ProfileDto> GetOrCreateAsync(CancellationToken ct = default)
    {
        var profile = await unitOfWork.Profiles.GetByUserIdAsync(currentUser.UserId, ct);
        if (profile is not null) return profile.ToDto();

        var email = currentUser.Email ?? string.Empty;
        profile = new UserProfile
        {
            UserId = currentUser.UserId,
            Email = email,
            DisplayName = email.Contains('@') ? email[..email.IndexOf('@')] : "Estudante",
        };

        await unitOfWork.Profiles.AddAsync(profile, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return profile.ToDto();
    }

    public async Task<ProfileDto> UpdateAsync(UpdateProfileRequest request, CancellationToken ct = default)
    {
        var profile = await unitOfWork.Profiles.GetByUserIdAsync(currentUser.UserId, ct);
        if (profile is null)
        {
            await GetOrCreateAsync(ct);
            profile = await unitOfWork.Profiles.GetByUserIdAsync(currentUser.UserId, ct);
        }

        profile!.DisplayName = string.IsNullOrWhiteSpace(request.DisplayName)
            ? profile.DisplayName
            : request.DisplayName.Trim();
        profile.TimeZone = string.IsNullOrWhiteSpace(request.TimeZone) ? profile.TimeZone : request.TimeZone.Trim();
        profile.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Profiles.Update(profile);
        await unitOfWork.SaveChangesAsync(ct);
        return profile.ToDto();
    }
}
