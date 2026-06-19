using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Glossary;

/// <summary>
/// Represents a glossary term and its current research notes.
/// </summary>
public sealed class GlossaryTerm : EntityBase
{
    /// <summary>Gets or sets the term.</summary>
    public string Term { get; set; } = string.Empty;

    /// <summary>Gets or sets a short definition.</summary>
    public string ShortDefinition { get; set; } = string.Empty;

    /// <summary>Gets or sets a detailed definition.</summary>
    public string DetailedDefinition { get; set; } = string.Empty;

    /// <summary>Gets or sets modern usage notes.</summary>
    public string ModernUsage { get; set; } = string.Empty;

    /// <summary>Gets or sets biblical usage notes.</summary>
    public string BiblicalUsage { get; set; } = string.Empty;

    /// <summary>Gets or sets common misunderstanding notes.</summary>
    public string CommonMisunderstandings { get; set; } = string.Empty;

    /// <summary>Gets or sets the term type.</summary>
    public GlossaryTermType Type { get; set; } = GlossaryTermType.Other;

    /// <summary>Gets or sets the research status.</summary>
    public ResearchStatus ResearchStatus { get; set; } = ResearchStatus.Idea;

    /// <summary>Creates a glossary term.</summary>
    public static GlossaryTerm Create(Guid id, string term, string? shortDefinition, GlossaryTermType type, DateTime createdAtUtc)
    {
        var glossaryTerm = new GlossaryTerm
        {
            Term = Guard.AgainstNullOrWhiteSpace(term, nameof(term)),
            ShortDefinition = Guard.OptionalText(shortDefinition),
            Type = type,
            ResearchStatus = ResearchStatus.Idea
        };

        glossaryTerm.Initialize(id, createdAtUtc);
        return glossaryTerm;
    }

    /// <summary>Updates the short definition.</summary>
    public void UpdateShortDefinition(string? shortDefinition, DateTime changedAtUtc)
    {
        ShortDefinition = Guard.OptionalText(shortDefinition);
        Touch(changedAtUtc);
    }

    /// <summary>Updates the detailed definition.</summary>
    public void UpdateDetailedDefinition(string? detailedDefinition, DateTime changedAtUtc)
    {
        DetailedDefinition = Guard.OptionalText(detailedDefinition);
        Touch(changedAtUtc);
    }

    /// <summary>Updates modern and biblical usage notes.</summary>
    public void UpdateUsageNotes(string? modernUsage, string? biblicalUsage, string? commonMisunderstandings, DateTime changedAtUtc)
    {
        ModernUsage = Guard.OptionalText(modernUsage);
        BiblicalUsage = Guard.OptionalText(biblicalUsage);
        CommonMisunderstandings = Guard.OptionalText(commonMisunderstandings);
        Touch(changedAtUtc);
    }

    /// <summary>Changes the research status.</summary>
    public void ChangeResearchStatus(ResearchStatus researchStatus, DateTime changedAtUtc)
    {
        ResearchStatus = researchStatus;
        Touch(changedAtUtc);
    }
}
