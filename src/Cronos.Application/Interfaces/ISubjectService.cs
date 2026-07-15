using Cronos.Application.DTOs;

namespace Cronos.Application.Interfaces;

public interface ISubjectService
{
    Task<IReadOnlyList<SubjectDto>> GetByGoalIdAsync(Guid goalId, CancellationToken ct = default);

    Task<SubjectDto> CreateAsync(CreateSubjectRequest request, CancellationToken ct = default);

    Task<SubjectDto> UpdateAsync(Guid id, UpdateSubjectRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<SubjectDto> IncrementQuestionsAsync(Guid id, int delta, CancellationToken ct = default);
}
