namespace Cronos.Application.DTOs;

public record SubjectDto(
    Guid Id,
    Guid GoalId,
    string Name,
    string ShortName,
    string Color,
    int Weight,
    int QuestionsAnswered);

public record CreateSubjectRequest(Guid GoalId, string Name, string Color, int Weight);

public record UpdateSubjectRequest(string Name, string Color, int Weight);
