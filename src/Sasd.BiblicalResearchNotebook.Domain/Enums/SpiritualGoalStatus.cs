namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Status of a personal spiritual development goal.
/// </summary>
public enum SpiritualGoalStatus
{
    /// <summary>
    /// The goal is only an idea and has not been started.
    /// </summary>
    Idea = 0,

    /// <summary>
    /// The goal is currently being worked on.
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// The user wants to reflect on this goal again later.
    /// </summary>
    ReviewLater = 2,

    /// <summary>
    /// The goal is currently resting but should not be deleted.
    /// </summary>
    Paused = 3,

    /// <summary>
    /// The goal has been completed or sufficiently processed for now.
    /// </summary>
    Completed = 4,

    /// <summary>
    /// The goal was intentionally discarded.
    /// </summary>
    Discarded = 5,
}
