using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;

namespace Cronos.Application.Services;

public sealed class SubjectService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : ISubjectService
{
    public async Task<IReadOnlyList<SubjectDto>> GetByGoalIdAsync(Guid goalId, CancellationToken ct = default)
    {
        var subjects = await unitOfWork.Subjects.GetByGoalIdAsync(goalId, currentUser.UserId, ct);
        return subjects.Select(s => s.ToDto()).ToList();
    }

    public async Task<SubjectDto> CreateAsync(CreateSubjectRequest request, CancellationToken ct = default)
    {
        var goal = await unitOfWork.Goals.GetByIdAsync(request.GoalId, currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(Goal), request.GoalId);

        var name = request.Name.Trim();
        var subject = new Subject
        {
            UserId = currentUser.UserId,
            GoalId = goal.Id,
            Name = name,
            ShortName = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name,
            Color = request.Color,
            Weight = Math.Clamp(request.Weight, 1, 5),
        };

        await unitOfWork.Subjects.AddAsync(subject, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return subject.ToDto();
    }

    public async Task<SubjectDto> UpdateAsync(Guid id, UpdateSubjectRequest request, CancellationToken ct = default)
    {
        var subject = await GetOwnedSubjectAsync(id, ct);
        var name = request.Name.Trim();

        subject.Name = name;
        subject.ShortName = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name;
        subject.Color = request.Color;
        subject.Weight = Math.Clamp(request.Weight, 1, 5);
        subject.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Subjects.Update(subject);
        await unitOfWork.SaveChangesAsync(ct);
        return subject.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var subject = await GetOwnedSubjectAsync(id, ct);
        unitOfWork.Subjects.Remove(subject);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<SubjectDto> IncrementQuestionsAsync(Guid id, int delta, CancellationToken ct = default)
    {
        var subject = await GetOwnedSubjectAsync(id, ct);
        subject.QuestionsAnswered = Math.Max(0, subject.QuestionsAnswered + delta);
        subject.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Subjects.Update(subject);
        await unitOfWork.SaveChangesAsync(ct);
        return subject.ToDto();
    }

    private async Task<Subject> GetOwnedSubjectAsync(Guid id, CancellationToken ct) =>
        await unitOfWork.Subjects.GetByIdAsync(id, currentUser.UserId, ct)
        ?? throw new NotFoundException(nameof(Subject), id);
}
