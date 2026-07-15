using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface IGoalService
{
    Task<IReadOnlyList<GoalDto>> GetAllAsync(CancellationToken ct = default);

    Task<GoalDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<GoalDto> CreateAsync(CreateGoalRequest request, CancellationToken ct = default);

    Task<GoalDto> UpdateAsync(Guid id, UpdateGoalRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<GoalDto> PinAsync(Guid id, CancellationToken ct = default);
}
