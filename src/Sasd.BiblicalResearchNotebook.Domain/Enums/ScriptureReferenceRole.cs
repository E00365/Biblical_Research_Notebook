namespace Sasd.BiblicalResearchNotebook.Domain.Enums;

/// <summary>
/// Explains why a scripture reference is linked to a principle, topic or note.
/// </summary>
public enum ScriptureReferenceRole
{
    /// <summary>
    /// The role has not been classified yet.
    /// </summary>
    Unclassified = 0,

    /// <summary>
    /// Main supporting scripture.
    /// </summary>
    MainSupport = 1,

    /// <summary>
    /// Additional support.
    /// </summary>
    AdditionalSupport = 2,

    /// <summary>
    /// Context that helps understand the subject.
    /// </summary>
    Context = 3,

    /// <summary>
    /// Practical application of a principle.
    /// </summary>
    Application = 4,

    /// <summary>
    /// Warning example or caution.
    /// </summary>
    Warning = 5,

    /// <summary>
    /// Encouraging scripture.
    /// </summary>
    Encouragement = 6,

    /// <summary>
    /// Scripture that teaches something about Jehovah's qualities.
    /// </summary>
    JehovahsExample = 7,
}
