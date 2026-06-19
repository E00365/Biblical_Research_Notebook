using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Connects a scripture reference to another domain object and explains its contextual role.
/// </summary>
public sealed class ScriptureConnection : EntityBase
{
    /// <summary>Gets or sets the connected scripture reference id.</summary>
    public Guid ScriptureReferenceId { get; set; }

    /// <summary>Gets or sets the owner type.</summary>
    public ScriptureConnectionOwnerType OwnerType { get; set; }

    /// <summary>Gets or sets the owner id.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the scripture role in this context.</summary>
    public ScriptureRole Role { get; set; }

    /// <summary>Gets or sets a contextual note.</summary>
    public string ContextNote { get; set; } = string.Empty;

    /// <summary>Creates a scripture connection.</summary>
    public static ScriptureConnection Create(
        Guid id,
        Guid scriptureReferenceId,
        ScriptureConnectionOwnerType ownerType,
        Guid ownerId,
        ScriptureRole role,
        string? contextNote,
        DateTime createdAtUtc)
    {
        var connection = new ScriptureConnection
        {
            ScriptureReferenceId = Guard.NonEmptyGuid(scriptureReferenceId, nameof(scriptureReferenceId)),
            OwnerType = ownerType,
            OwnerId = Guard.NonEmptyGuid(ownerId, nameof(ownerId)),
            Role = role,
            ContextNote = Guard.OptionalText(contextNote)
        };

        connection.Initialize(id, createdAtUtc);
        return connection;
    }

    /// <summary>Changes the scripture role.</summary>
    public void ChangeRole(ScriptureRole role, DateTime changedAtUtc)
    {
        Role = role;
        Touch(changedAtUtc);
    }

    /// <summary>Updates the contextual note.</summary>
    public void UpdateContextNote(string? contextNote, DateTime changedAtUtc)
    {
        ContextNote = Guard.OptionalText(contextNote);
        Touch(changedAtUtc);
    }
}
