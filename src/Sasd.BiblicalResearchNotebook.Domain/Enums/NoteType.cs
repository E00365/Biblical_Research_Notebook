namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Describes the purpose of a note.
/// </summary>
public enum NoteType
{
    /// <summary>
    /// General note.
    /// </summary>
    General = 0,

    /// <summary>
    /// Personal reflection on spiritual development.
    /// </summary>
    Reflection = 1,

    /// <summary>
    /// Practical application or action step.
    /// </summary>
    Application = 2,

    /// <summary>
    /// Open question for later research.
    /// </summary>
    Question = 3,

    /// <summary>
    /// Historical or archaeological context.
    /// </summary>
    HistoricalContext = 4,

    /// <summary>
    /// Comment that may later be useful for a talk or meeting answer.
    /// </summary>
    TalkOrComment = 5,
}
