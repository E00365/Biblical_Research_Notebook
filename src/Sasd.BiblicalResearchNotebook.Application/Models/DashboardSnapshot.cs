namespace Sasd.BiblicalResearchNotebook.Application.Models;

/// <summary>
/// Read-only dashboard data calculated from the current workspace.
/// </summary>
public sealed class DashboardSnapshot
{
    /// <summary>
    /// Gets or sets the number of active spiritual goals.
    /// </summary>
    public int ActiveGoalCount { get; set; }

    /// <summary>
    /// Gets or sets the number of captured or active biblical principles.
    /// </summary>
    public int PrincipleCount { get; set; }

    /// <summary>
    /// Gets or sets the number of source references.
    /// </summary>
    public int SourceCount { get; set; }

    /// <summary>
    /// Gets or sets the number of notes.
    /// </summary>
    public int NoteCount { get; set; }

    /// <summary>
    /// Gets or sets the next open action texts.
    /// </summary>
    public List<string> NextSteps { get; set; } = new();
}
