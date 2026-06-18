using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

/// <summary>
/// Connects a biblical principle with a scripture reference and explains the purpose of the link.
/// </summary>
public sealed class PrincipleScriptureLink
{
    /// <summary>
    /// Gets or sets the scripture reference.
    /// </summary>
    public ScriptureReference Scripture { get; set; } = new();

    /// <summary>
    /// Gets or sets the role of the scripture in this principle.
    /// </summary>
    public ScriptureReferenceRole Role { get; set; } = ScriptureReferenceRole.Unclassified;

    /// <summary>
    /// Gets or sets a short personal comment explaining the connection.
    /// </summary>
    public string Comment { get; set; } = string.Empty;
}
