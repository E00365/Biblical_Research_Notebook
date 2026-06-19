using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

/// <summary>
/// Represents a recognized biblical principle as a separate domain object.
/// </summary>
public sealed class BiblicalPrinciple : EntityBase
{
    /// <summary>Gets or sets the principle title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets a short memorable statement.</summary>
    public string ShortStatement { get; set; } = string.Empty;

    /// <summary>Gets or sets a longer explanation.</summary>
    public string Explanation { get; set; } = string.Empty;

    /// <summary>Gets or sets the current principle status.</summary>
    public PrincipleStatus Status { get; set; } = PrincipleStatus.Draft;

    /// <summary>Creates a new biblical principle.</summary>
    public static BiblicalPrinciple Create(
        Guid id,
        string title,
        string? shortStatement,
        string? explanation,
        DateTime createdAtUtc)
    {
        var principle = new BiblicalPrinciple
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            ShortStatement = Guard.OptionalText(shortStatement),
            Explanation = Guard.OptionalText(explanation),
            Status = PrincipleStatus.Draft
        };

        principle.Initialize(id, createdAtUtc);
        return principle;
    }

    /// <summary>Renames the principle.</summary>
    public void Rename(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the short statement.</summary>
    public void UpdateShortStatement(string? shortStatement, DateTime changedAtUtc)
    {
        ShortStatement = Guard.OptionalText(shortStatement);
        Touch(changedAtUtc);
    }

    /// <summary>Updates the principle explanation.</summary>
    public void UpdateExplanation(string? explanation, DateTime changedAtUtc)
    {
        Explanation = Guard.OptionalText(explanation);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the principle status.</summary>
    public void ChangeStatus(PrincipleStatus status, DateTime changedAtUtc)
    {
        Status = status;
        Touch(changedAtUtc);
    }
}
