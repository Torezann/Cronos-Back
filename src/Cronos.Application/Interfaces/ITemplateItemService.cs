using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface ITemplateItemService
{
    Task<IReadOnlyList<TemplateItemDto>> GetByGoalIdAsync(Guid goalId, CancellationToken ct = default);

    Task<TemplateItemDto> CreateAsync(CreateTemplateItemRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>Generates pending sessions from the template for every day in [request.From, request.To].</summary>
    Task<int> ReplicateScheduleAsync(ReplicateScheduleRequest request, CancellationToken ct = default);
}
