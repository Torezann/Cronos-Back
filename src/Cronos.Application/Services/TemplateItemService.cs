using Cronos.Application.Common;
using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Cronos.Domain.Entities;
using Cronos.Domain.Repositories;

namespace Cronos.Application.Services;

public sealed class TemplateItemService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : ITemplateItemService
{
    public async Task<IReadOnlyList<TemplateItemDto>> GetByGoalIdAsync(Guid goalId, CancellationToken ct = default)
    {
        var items = await unitOfWork.TemplateItems.GetByGoalIdAsync(goalId, currentUser.UserId, ct);
        return items.Select(i => i.ToDto()).ToList();
    }

    public async Task<TemplateItemDto> CreateAsync(CreateTemplateItemRequest request, CancellationToken ct = default)
    {
        var subject = await unitOfWork.Subjects.GetByIdAsync(request.SubjectId, currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(Subject), request.SubjectId);

        var item = new TemplateItem
        {
            UserId = currentUser.UserId,
            SubjectId = subject.Id,
            DayOfWeek = Math.Clamp(request.DayOfWeek, 1, 7),
            Time = request.Time,
            DurationMinutes = request.DurationMinutes > 0 ? request.DurationMinutes : 60,
        };

        await unitOfWork.TemplateItems.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var item = await unitOfWork.TemplateItems.GetByIdAsync(id, currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(TemplateItem), id);

        unitOfWork.TemplateItems.Remove(item);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<int> ReplicateScheduleAsync(ReplicateScheduleRequest request, CancellationToken ct = default)
    {
        var templates = await unitOfWork.Goals.GetAllAsync(currentUser.UserId, ct);
        var allTemplates = new List<TemplateItem>();
        foreach (var goal in templates)
            allTemplates.AddRange(await unitOfWork.TemplateItems.GetByGoalIdAsync(goal.Id, currentUser.UserId, ct));

        var existingSessions = await unitOfWork.StudySessions.GetExistingKeysAsync(currentUser.UserId, ct);
        var existingKeys = existingSessions
            .Select(s => (s.Date, s.SubjectId, s.Time))
            .ToHashSet();

        var generated = 0;
        for (var date = request.From; date <= request.To; date = date.AddDays(1))
        {
            var isoDayOfWeek = (int)date.DayOfWeek == 0 ? 7 : (int)date.DayOfWeek;
            foreach (var template in allTemplates.Where(t => t.DayOfWeek == isoDayOfWeek))
            {
                var key = (date, template.SubjectId, template.Time);
                if (!existingKeys.Add(key)) continue;

                await unitOfWork.StudySessions.AddAsync(
                    new StudySession
                    {
                        UserId = currentUser.UserId,
                        SubjectId = template.SubjectId,
                        Date = date,
                        Time = template.Time,
                        DurationMinutes = template.DurationMinutes,
                    },
                    ct);
                generated++;
            }
        }

        if (generated > 0)
            await unitOfWork.SaveChangesAsync(ct);

        return generated;
    }
}
