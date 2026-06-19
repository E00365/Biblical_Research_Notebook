using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Represents a normalized manual scripture reference. A full parser can be added later.
/// </summary>
public sealed class ScriptureReference : EntityBase
{
    /// <summary>Gets or sets the display text, for example "Römer 12:13".</summary>
    public string DisplayReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the book name.</summary>
    public string BookName { get; set; } = string.Empty;

    /// <summary>Gets or sets the start chapter.</summary>
    public int ChapterFrom { get; set; }

    /// <summary>Gets or sets the optional start verse.</summary>
    public int? VerseFrom { get; set; }

    /// <summary>Gets or sets the optional end chapter.</summary>
    public int? ChapterTo { get; set; }

    /// <summary>Gets or sets the optional end verse.</summary>
    public int? VerseTo { get; set; }

    /// <summary>Creates a scripture reference from manual values.</summary>
    public static ScriptureReference Create(
        Guid id,
        string displayReference,
        string bookName,
        int chapterFrom,
        int? verseFrom,
        int? chapterTo,
        int? verseTo,
        DateTime createdAtUtc)
    {
        var reference = new ScriptureReference
        {
            DisplayReference = Guard.AgainstNullOrWhiteSpace(displayReference, nameof(displayReference)),
            BookName = Guard.AgainstNullOrWhiteSpace(bookName, nameof(bookName)),
            ChapterFrom = Guard.Positive(chapterFrom, nameof(chapterFrom)),
            VerseFrom = verseFrom,
            ChapterTo = chapterTo,
            VerseTo = verseTo
        };

        reference.Initialize(id, createdAtUtc);
        return reference;
    }

    /// <summary>Updates only the display reference text.</summary>
    public void UpdateDisplayReference(string displayReference, DateTime changedAtUtc)
    {
        DisplayReference = Guard.AgainstNullOrWhiteSpace(displayReference, nameof(displayReference));
        Touch(changedAtUtc);
    }
}
