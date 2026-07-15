using Cronos.Domain.Common;

namespace Cronos.Domain.Entities;

public class Subject : BaseEntity
{
    public Guid GoalId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Short label used in compact UI (e.g. week grid cells).</summary>
    public string ShortName { get; set; } = string.Empty;

    /// <summary>Hex color, e.g. "#E85D4A".</summary>
    public string Color { get; set; } = "#E85D4A";

    /// <summary>Weight/importance in the exam syllabus, 1-5.</summary>
    public int Weight { get; set; } = 3;

    public int QuestionsAnswered { get; set; }

    public Goal? Goal { get; init; }

    public ICollection<TemplateItem> TemplateItems { get; init; } = new List<TemplateItem>();

    public ICollection<StudySession> Sessions { get; init; } = new List<StudySession>();
}
