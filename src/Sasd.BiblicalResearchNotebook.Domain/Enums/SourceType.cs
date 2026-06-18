namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Types of sources that can be referenced by a note, principle or study project.
/// </summary>
public enum SourceType
{
    /// <summary>
    /// Unspecified or not yet classified source.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Book or brochure.
    /// </summary>
    Book = 1,

    /// <summary>
    /// Workbook, for example a meeting workbook.
    /// </summary>
    Workbook = 2,

    /// <summary>
    /// Watchtower or magazine article.
    /// </summary>
    Article = 3,

    /// <summary>
    /// WOL or web link.
    /// </summary>
    WebLink = 4,

    /// <summary>
    /// Christian talk or outline.
    /// </summary>
    Talk = 5,

    /// <summary>
    /// Video or audio media.
    /// </summary>
    Media = 6,

    /// <summary>
    /// External historical, linguistic or archaeological reference.
    /// </summary>
    ExternalResearch = 7,

    /// <summary>
    /// Personal observation or note without an external source.
    /// </summary>
    Personal = 8,
}
