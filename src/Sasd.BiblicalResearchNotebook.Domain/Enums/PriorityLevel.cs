namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Describes how important an item currently is for the user.
/// </summary>
public enum PriorityLevel
{
    /// <summary>
    /// No priority was assigned yet.
    /// </summary>
    None = 0,

    /// <summary>
    /// Low priority; useful, but not urgent.
    /// </summary>
    Low = 1,

    /// <summary>
    /// Medium priority; normal working priority.
    /// </summary>
    Medium = 2,

    /// <summary>
    /// High priority; should be handled soon.
    /// </summary>
    High = 3,
}
