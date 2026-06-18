using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Domain.Entities;

/// <summary>
/// A Markdown note linked to a goal, principle, source or future study project.
/// </summary>
public sealed class StudyNote : Entity
{
    /// <summary>
    /// Gets or sets the note title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the note type.
    /// </summary>
    public NoteType Type { get; set; } = NoteType.General;

    /// <summary>
    /// Gets or sets the Markdown body of the note.
    /// </summary>
    public string BodyMarkdown { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional linked spiritual goal identifier.
    /// </summary>
    public Guid? SpiritualGoalId { get; set; }

    /// <summary>
    /// Gets or sets an optional linked biblical principle identifier.
    /// </summary>
    public Guid? BiblicalPrincipleId { get; set; }

    /// <summary>
    /// Creates a note.
    /// </summary>
    /// <param name="title">The note title.</param>
    /// <param name="type">The note type.</param>
    /// <param name="bodyMarkdown">The Markdown body.</param>
    /// <returns>A new note.</returns>
    public static StudyNote Create(string title, NoteType type, string bodyMarkdown)
    {
        return new StudyNote
        {
            Title = Guard.NotWhiteSpace(title, nameof(title)),
            Type = type,
            BodyMarkdown = bodyMarkdown?.Trim() ?? string.Empty,
        };
    }
}
