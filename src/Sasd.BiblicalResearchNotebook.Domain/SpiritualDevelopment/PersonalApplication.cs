using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

/// <summary>
/// Represents a concrete personal application step connected to a goal or principle.
/// </summary>
public sealed class PersonalApplication : EntityBase
{
    /// <summary>Gets or sets the optional spiritual goal id.</summary>
    public Guid? SpiritualGoalId { get; set; }

    /// <summary>Gets or sets the optional biblical principle id.</summary>
    public Guid? BiblicalPrincipleId { get; set; }

    /// <summary>Gets or sets the concrete action text.</summary>
    public string ActionText { get; set; } = string.Empty;

    /// <summary>Gets or sets the current status.</summary>
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Idea;

    /// <summary>Gets or sets an optional planned date.</summary>
    public DateTime? PlannedForUtc { get; set; }

    /// <summary>Gets or sets an optional completion date.</summary>
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>Gets or sets a personal result reflection.</summary>
    public string ResultReflection { get; set; } = string.Empty;

    /// <summary>Creates an application step for a spiritual goal.</summary>
    public static PersonalApplication CreateForGoal(Guid id, Guid spiritualGoalId, string actionText, DateTime createdAtUtc)
    {
        Guard.NonEmptyGuid(spiritualGoalId, nameof(spiritualGoalId));
        var application = CreateCore(id, actionText, createdAtUtc);
        application.SpiritualGoalId = spiritualGoalId;
        return application;
    }

    /// <summary>Creates an application step for a biblical principle.</summary>
    public static PersonalApplication CreateForPrinciple(Guid id, Guid biblicalPrincipleId, string actionText, DateTime createdAtUtc)
    {
        Guard.NonEmptyGuid(biblicalPrincipleId, nameof(biblicalPrincipleId));
        var application = CreateCore(id, actionText, createdAtUtc);
        application.BiblicalPrincipleId = biblicalPrincipleId;
        return application;
    }

    private static PersonalApplication CreateCore(Guid id, string actionText, DateTime createdAtUtc)
    {
        var application = new PersonalApplication
        {
            ActionText = Guard.AgainstNullOrWhiteSpace(actionText, nameof(actionText)),
            Status = ApplicationStatus.Idea
        };

        application.Initialize(id, createdAtUtc);
        return application;
    }

    /// <summary>Updates the application text.</summary>
    public void UpdateActionText(string actionText, DateTime changedAtUtc)
    {
        ActionText = Guard.AgainstNullOrWhiteSpace(actionText, nameof(actionText));
        Touch(changedAtUtc);
    }

    /// <summary>Plans the application for a specific date.</summary>
    public void PlanFor(DateTime plannedForUtc, DateTime changedAtUtc)
    {
        PlannedForUtc = plannedForUtc;
        Status = ApplicationStatus.Planned;
        Touch(changedAtUtc);
    }

    /// <summary>Marks the application as in progress.</summary>
    public void MarkInProgress(DateTime changedAtUtc)
    {
        Status = ApplicationStatus.InProgress;
        Touch(changedAtUtc);
    }

    /// <summary>Marks the application as completed and stores a gentle reflection.</summary>
    public void MarkCompleted(string? resultReflection, DateTime completedAtUtc)
    {
        ResultReflection = Guard.OptionalText(resultReflection);
        CompletedAtUtc = completedAtUtc;
        Status = ApplicationStatus.Completed;
        Touch(completedAtUtc);
    }

    /// <summary>Moves the application to a later review without any negative judgment.</summary>
    public void MoveToReviewLater(DateTime changedAtUtc)
    {
        Status = ApplicationStatus.ReviewLater;
        Touch(changedAtUtc);
    }
}
