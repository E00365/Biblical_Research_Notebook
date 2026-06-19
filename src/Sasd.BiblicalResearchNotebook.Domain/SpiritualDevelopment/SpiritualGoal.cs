using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

/// <summary>
/// Represents a personal spiritual development goal.
/// </summary>
public sealed class SpiritualGoal : EntityBase
{
    /// <summary>Gets or sets the goal title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets a longer description of the goal.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the current encouraging status.</summary>
    public SpiritualGoalStatus Status { get; set; } = SpiritualGoalStatus.Idea;

    /// <summary>Gets or sets the personal priority.</summary>
    public GoalPriority Priority { get; set; } = GoalPriority.Normal;

    /// <summary>Gets or sets the quality that should be developed.</summary>
    public string DesiredQuality { get; set; } = string.Empty;

    /// <summary>Gets or sets the next realistic small step.</summary>
    public string NextStep { get; set; } = string.Empty;

    /// <summary>
    /// Creates a new spiritual goal.
    /// </summary>
    public static SpiritualGoal Create(
        Guid id,
        string title,
        string? description,
        GoalPriority priority,
        string? desiredQuality,
        string? nextStep,
        DateTime createdAtUtc)
    {
        var goal = new SpiritualGoal
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Description = Guard.OptionalText(description),
            Priority = priority,
            DesiredQuality = Guard.OptionalText(desiredQuality),
            NextStep = Guard.OptionalText(nextStep),
            Status = SpiritualGoalStatus.Idea
        };

        goal.Initialize(id, createdAtUtc);
        return goal;
    }

    /// <summary>Renames the goal.</summary>
    public void Rename(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the goal description.</summary>
    public void UpdateDescription(string? description, DateTime changedAtUtc)
    {
        Description = Guard.OptionalText(description);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the goal status.</summary>
    public void ChangeStatus(SpiritualGoalStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }

    /// <summary>Changes the goal priority.</summary>
    public void ChangePriority(GoalPriority priority, DateTime changedAtUtc)
    {
        Priority = priority;
        Touch(changedAtUtc);
    }

    /// <summary>Sets the desired quality for this goal.</summary>
    public void SetDesiredQuality(string? desiredQuality, DateTime changedAtUtc)
    {
        DesiredQuality = Guard.OptionalText(desiredQuality);
        Touch(changedAtUtc);
    }

    /// <summary>Sets the next small practical step.</summary>
    public void SetNextStep(string? nextStep, DateTime changedAtUtc)
    {
        NextStep = Guard.OptionalText(nextStep);
        Touch(changedAtUtc);
    }
}
