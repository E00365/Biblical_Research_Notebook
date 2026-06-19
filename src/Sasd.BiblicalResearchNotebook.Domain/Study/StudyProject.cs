using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Represents a longer-term study project with a guiding question.
/// </summary>
public sealed class StudyProject : EntityBase
{
    /// <summary>Gets or sets the project title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the guiding question.</summary>
    public string GuidingQuestion { get; set; } = string.Empty;

    /// <summary>Gets or sets a current summary.</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Gets or sets the project status.</summary>
    public StudyProjectStatus Status { get; set; } = StudyProjectStatus.Idea;

    /// <summary>Gets or sets the priority.</summary>
    public GoalPriority Priority { get; set; } = GoalPriority.Normal;

    /// <summary>Gets or sets the next step.</summary>
    public string NextStep { get; set; } = string.Empty;

    /// <summary>Creates a study project.</summary>
    public static StudyProject Create(Guid id, string title, string? guidingQuestion, string? summary, GoalPriority priority, string? nextStep, DateTime createdAtUtc)
    {
        var project = new StudyProject
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            GuidingQuestion = Guard.OptionalText(guidingQuestion),
            Summary = Guard.OptionalText(summary),
            Priority = priority,
            NextStep = Guard.OptionalText(nextStep),
            Status = StudyProjectStatus.Idea
        };

        project.Initialize(id, createdAtUtc);
        return project;
    }

    /// <summary>Renames the project.</summary>
    public void Rename(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the guiding question.</summary>
    public void UpdateGuidingQuestion(string? guidingQuestion, DateTime changedAtUtc)
    {
        GuidingQuestion = Guard.OptionalText(guidingQuestion);
        Touch(changedAtUtc);
    }

    /// <summary>Updates the current summary.</summary>
    public void UpdateSummary(string? summary, DateTime changedAtUtc)
    {
        Summary = Guard.OptionalText(summary);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the project status.</summary>
    public void ChangeStatus(StudyProjectStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }

    /// <summary>Sets the next step.</summary>
    public void SetNextStep(string? nextStep, DateTime changedAtUtc)
    {
        NextStep = Guard.OptionalText(nextStep);
        Touch(changedAtUtc);
    }
}
