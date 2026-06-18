namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Status of a biblical principle in the personal study workflow.
/// </summary>
public enum PrincipleStatus
{
    /// <summary>
    /// The principle was captured but not yet studied.
    /// </summary>
    Captured = 0,

    /// <summary>
    /// The principle is currently studied and refined.
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// The principle is understood well enough to be applied.
    /// </summary>
    Understood = 2,

    /// <summary>
    /// The principle is being practiced in daily life.
    /// </summary>
    Practicing = 3,

    /// <summary>
    /// The principle should be reviewed again later.
    /// </summary>
    ReviewLater = 4,
}
