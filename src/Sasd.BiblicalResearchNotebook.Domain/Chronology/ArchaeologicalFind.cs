using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Glossary;

namespace Sasd.BiblicalResearchNotebook.Domain.Chronology;

/// <summary>
/// Represents an archaeological find or context note.
/// </summary>
public sealed class ArchaeologicalFind : EntityBase
{
    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the find type.</summary>
    public ArchaeologicalFindType Type { get; set; } = ArchaeologicalFindType.Other;

    /// <summary>Gets or sets a human-readable date label.</summary>
    public string DateLabel { get; set; } = string.Empty;

    /// <summary>Gets or sets the find location.</summary>
    public string FindLocation { get; set; } = string.Empty;

    /// <summary>Gets or sets the current location.</summary>
    public string CurrentLocation { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets a relevance note.</summary>
    public string RelevanceNote { get; set; } = string.Empty;

    /// <summary>Gets or sets the research status.</summary>
    public ResearchStatus ResearchStatus { get; set; } = ResearchStatus.Idea;

    /// <summary>Creates an archaeological find.</summary>
    public static ArchaeologicalFind Create(Guid id, string title, ArchaeologicalFindType type, string? dateLabel, string? description, DateTime createdAtUtc)
    {
        var find = new ArchaeologicalFind
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Type = type,
            DateLabel = Guard.OptionalText(dateLabel),
            Description = Guard.OptionalText(description),
            ResearchStatus = ResearchStatus.Idea
        };

        find.Initialize(id, createdAtUtc);
        return find;
    }

    /// <summary>Updates the description.</summary>
    public void UpdateDescription(string? description, DateTime changedAtUtc)
    {
        Description = Guard.OptionalText(description);
        Touch(changedAtUtc);
    }

    /// <summary>Updates find and current locations.</summary>
    public void UpdateLocations(string? findLocation, string? currentLocation, DateTime changedAtUtc)
    {
        FindLocation = Guard.OptionalText(findLocation);
        CurrentLocation = Guard.OptionalText(currentLocation);
        Touch(changedAtUtc);
    }

    /// <summary>Updates the relevance note.</summary>
    public void UpdateRelevanceNote(string? relevanceNote, DateTime changedAtUtc)
    {
        RelevanceNote = Guard.OptionalText(relevanceNote);
        Touch(changedAtUtc);
    }
}
