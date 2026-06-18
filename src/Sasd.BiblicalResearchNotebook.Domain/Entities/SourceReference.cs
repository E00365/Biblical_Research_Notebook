using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Domain.Entities;

/// <summary>
/// Describes a source such as a book, workbook, article, WOL link or personal note.
/// </summary>
public sealed class SourceReference : Entity
{
    /// <summary>
    /// Gets or sets the source title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source type.
    /// </summary>
    public SourceType Type { get; set; } = SourceType.Unknown;

    /// <summary>
    /// Gets or sets an optional URL.
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// Gets or sets a human-readable citation, for example lesson, page or issue.
    /// </summary>
    public string Citation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date on which the source was accessed or captured.
    /// </summary>
    public DateOnly? AccessedOn { get; set; }

    /// <summary>
    /// Gets or sets the user's own comment about why this source was stored.
    /// </summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>
    /// Creates a source reference.
    /// </summary>
    /// <param name="title">The source title.</param>
    /// <param name="type">The source type.</param>
    /// <returns>A new source reference.</returns>
    public static SourceReference Create(string title, SourceType type)
    {
        return new SourceReference
        {
            Title = Guard.NotWhiteSpace(title, nameof(title)),
            Type = type,
        };
    }
}
