using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Domain.Entities;

/// <summary>
/// A personal spiritual development goal.
/// </summary>
/// <remarks>
/// This is the heart of the application. The goal is not to create a pressure-oriented
/// performance tracker, but to provide a gentle place to keep spiritual intentions,
/// reflections and realistic next steps.
/// </remarks>
public sealed class SpiritualGoal : Entity
{
    /// <summary>
    /// Gets or sets the goal title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a short explanation of the goal.
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the current status of the goal.
    /// </summary>
    public SpiritualGoalStatus Status { get; set; } = SpiritualGoalStatus.Idea;

    /// <summary>
    /// Gets or sets the priority of the goal.
    /// </summary>
    public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

    /// <summary>
    /// Gets or sets the next small, realistic action step.
    /// </summary>
    public string NextStep { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets what the user wants to learn about Jehovah through this goal.
    /// </summary>
    public string LearningAboutJehovah { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional completion date.
    /// </summary>
    public DateOnly? CompletedOn { get; set; }

    /// <summary>
    /// Gets linked biblical principle identifiers.
    /// </summary>
    public List<Guid> PrincipleIds { get; set; } = new();

    /// <summary>
    /// Creates a new spiritual goal and validates the required title.
    /// </summary>
    /// <param name="title">The goal title.</param>
    /// <param name="summary">The goal summary.</param>
    /// <returns>A new goal.</returns>
    public static SpiritualGoal Create(string title, string summary)
    {
        return new SpiritualGoal
        {
            Title = Guard.NotWhiteSpace(title, nameof(title)),
            Summary = summary?.Trim() ?? string.Empty,
            Status = SpiritualGoalStatus.InProgress,
        };
    }

    /// <summary>
    /// Links a biblical principle to this goal.
    /// </summary>
    /// <param name="principleId">The principle identifier.</param>
    public void LinkPrinciple(Guid principleId)
    {
        if (!PrincipleIds.Contains(principleId))
        {
            PrincipleIds.Add(principleId);
            Touch();
        }
    }

    /// <summary>
    /// Updates the next step text.
    /// </summary>
    /// <param name="nextStep">The next realistic action step.</param>
    public void SetNextStep(string nextStep)
    {
        NextStep = nextStep?.Trim() ?? string.Empty;
        Touch();
    }

    /// <summary>
    /// Marks the goal as completed and stores the completion date.
    /// </summary>
    /// <param name="completedOn">The completion date.</param>
    public void Complete(DateOnly completedOn)
    {
        Status = SpiritualGoalStatus.Completed;
        CompletedOn = completedOn;
        Touch();
    }
}
