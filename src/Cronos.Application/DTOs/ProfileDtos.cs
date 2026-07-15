namespace Cronos.Application.DTOs;

public record ProfileDto(Guid Id, string DisplayName, string Email, string TimeZone);

public record UpdateProfileRequest(string DisplayName, string TimeZone);
