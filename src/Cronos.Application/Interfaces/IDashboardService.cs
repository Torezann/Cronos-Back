using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(Guid? goalId, CancellationToken ct = default);
}
