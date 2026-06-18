using Sasd.BiblicalResearchNotebook.Domain.Entities;

namespace Sasd.BiblicalResearchNotebook.Application.Models;

/// <summary>
/// Root state object for the first local-first implementation.
/// </summary>
/// <remarks>
/// Later versions may move from JSON to SQLite. Keeping the first state object explicit makes
/// the data easy to inspect, backup and migrate.
/// </remarks>
public sealed class BiblicalResearchNotebookState
{
    /// <summary>
    /// Gets or sets the stored spiritual goals.
    /// </summary>
    public List<SpiritualGoal> SpiritualGoals { get; set; } = new();

    /// <summary>
    /// Gets or sets the stored biblical principles.
    /// </summary>
    public List<BiblicalPrinciple> BiblicalPrinciples { get; set; } = new();

    /// <summary>
    /// Gets or sets the stored source references.
    /// </summary>
    public List<SourceReference> Sources { get; set; } = new();

    /// <summary>
    /// Gets or sets the stored study notes.
    /// </summary>
    public List<StudyNote> Notes { get; set; } = new();
}
