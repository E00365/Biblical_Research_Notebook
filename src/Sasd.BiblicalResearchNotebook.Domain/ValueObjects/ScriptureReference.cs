using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

/// <summary>
/// Represents a human-readable Bible reference such as "Römer 12:13".
/// </summary>
/// <remarks>
/// The first commit intentionally stores the display reference as the most important value.
/// A more advanced parser for German Bible book names and verse ranges can be added later
/// without changing existing notes.
/// </remarks>
public sealed class ScriptureReference
{
    /// <summary>
    /// Gets or sets the original reference text as entered or confirmed by the user.
    /// </summary>
    public string DisplayReference { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional Bible book name, if it was parsed or entered separately.
    /// </summary>
    public string? Book { get; set; }

    /// <summary>
    /// Gets or sets the optional starting chapter.
    /// </summary>
    public int? ChapterFrom { get; set; }

    /// <summary>
    /// Gets or sets the optional starting verse.
    /// </summary>
    public int? VerseFrom { get; set; }

    /// <summary>
    /// Gets or sets the optional ending chapter.
    /// </summary>
    public int? ChapterTo { get; set; }

    /// <summary>
    /// Gets or sets the optional ending verse.
    /// </summary>
    public int? VerseTo { get; set; }

    /// <summary>
    /// Creates a simple scripture reference from a display string.
    /// </summary>
    /// <param name="displayReference">The reference text, for example "Römer 12:13".</param>
    /// <returns>A scripture reference object.</returns>
    public static ScriptureReference FromDisplayReference(string displayReference)
    {
        return new ScriptureReference
        {
            DisplayReference = Guard.NotWhiteSpace(displayReference, nameof(displayReference)),
        };
    }

    /// <inheritdoc />
    public override string ToString() => DisplayReference;
}
