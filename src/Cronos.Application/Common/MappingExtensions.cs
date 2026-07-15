using Cronos.Application.DTOs;
using Cronos.Domain.Entities;

namespace Cronos.Application.Common;

public static class MappingExtensions
{
    public static GoalDto ToDto(this Goal goal) => new(
        goal.Id,
        goal.Name,
        goal.Description,
        goal.TargetDate,
        goal.IsPinned,
        goal.Subjects.Count);

    public static SubjectDto ToDto(this Subject subject) => new(
        subject.Id,
        subject.GoalId,
        subject.Name,
        subject.ShortName,
        subject.Color,
        subject.Weight,
        subject.QuestionsAnswered);

    public static TemplateItemDto ToDto(this TemplateItem item) => new(
        item.Id,
        item.SubjectId,
        item.DayOfWeek,
        item.Time,
        item.DurationMinutes);

    public static StudySessionDto ToDto(this StudySession session) => new(
        session.Id,
        session.SubjectId,
        session.Subject?.Name ?? string.Empty,
        session.Subject?.ShortName ?? string.Empty,
        session.Subject?.Color ?? string.Empty,
        session.Date,
        session.OriginalDate,
        session.Time,
        session.DurationMinutes,
        session.Status,
        session.Note);

    public static ProfileDto ToDto(this UserProfile profile) => new(
        profile.Id,
        profile.DisplayName,
        profile.Email,
        profile.TimeZone);
}
