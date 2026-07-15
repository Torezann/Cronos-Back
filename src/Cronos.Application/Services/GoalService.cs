using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;

namespace Cronos.Application.Services;

public sealed class GoalService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : IGoalService
{
    public async Task<IReadOnlyList<GoalDto>> GetAllAsync(CancellationToken ct = default)
    {
        var goals = await unitOfWork.Goals.GetAllWithSubjectsAsync(currentUser.UserId, ct);
        return goals.Select(g => g.ToDto()).ToList();
    }

    public async Task<GoalDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var goal = await GetOwnedGoalAsync(id, ct);
        return goal.ToDto();
    }

    public async Task<GoalDto> CreateAsync(CreateGoalRequest request, CancellationToken ct = default)
    {
        var goal = new Goal
        {
            UserId = currentUser.UserId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            TargetDate = request.TargetDate,
        };

        await unitOfWork.Goals.AddAsync(goal, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return goal.ToDto();
    }

    public async Task<GoalDto> UpdateAsync(Guid id, UpdateGoalRequest request, CancellationToken ct = default)
    {
        var goal = await GetOwnedGoalAsync(id, ct);
        goal.Name = request.Name.Trim();
        goal.Description = request.Description?.Trim() ?? string.Empty;
        goal.TargetDate = request.TargetDate;
        goal.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Goals.Update(goal);
        await unitOfWork.SaveChangesAsync(ct);
        return goal.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var goal = await GetOwnedGoalAsync(id, ct);
        unitOfWork.Goals.Remove(goal);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<GoalDto> PinAsync(Guid id, CancellationToken ct = default)
    {
        var goals = await unitOfWork.Goals.GetAllAsync(currentUser.UserId, ct);
        var target = goals.FirstOrDefault(g => g.Id == id) ?? throw new NotFoundException(nameof(Goal), id);

        foreach (var goal in goals)
        {
            var shouldBePinned = goal.Id == id;
            if (goal.IsPinned == shouldBePinned) continue;
            goal.IsPinned = shouldBePinned;
            goal.UpdatedAt = DateTime.UtcNow;
            unitOfWork.Goals.Update(goal);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return target.ToDto();
    }

    private async Task<Goal> GetOwnedGoalAsync(Guid id, CancellationToken ct) =>
        await unitOfWork.Goals.GetByIdAsync(id, currentUser.UserId, ct)
        ?? throw new NotFoundException(nameof(Goal), id);
}
