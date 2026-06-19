using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Sources;

/// <summary>
/// Represents a source, link or bibliographic reference without copying protected content.
/// </summary>
public sealed class SourceReference : EntityBase
{
    /// <summary>Gets or sets the source type.</summary>
    public SourceType Type { get; set; } = SourceType.Other;

    /// <summary>Gets or sets the source title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the publisher name.</summary>
    public string Publisher { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional publication code.</summary>
    public string PublicationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional URL.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets the language code.</summary>
    public string LanguageCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional source date.</summary>
    public DateTime? SourceDateUtc { get; set; }

    /// <summary>Gets or sets the optional access date.</summary>
    public DateTime? AccessedAtUtc { get; set; }

    /// <summary>Gets or sets a personal comment.</summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>Creates a source reference.</summary>
    public static SourceReference Create(Guid id, SourceType type, string title, string? publisher, string? url, string? languageCode, DateTime createdAtUtc)
    {
        var source = new SourceReference
        {
            Type = type,
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Publisher = Guard.OptionalText(publisher),
            Url = Guard.OptionalText(url),
            LanguageCode = Guard.OptionalText(languageCode)
        };

        source.Initialize(id, createdAtUtc);
        return source;
    }

    /// <summary>Updates the source title.</summary>
    public void UpdateTitle(string title, DateTime changedAtUtc)
    {
        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Touch(changedAtUtc);
    }

    /// <summary>Updates the URL.</summary>
    public void UpdateUrl(string? url, DateTime changedAtUtc)
    {
        Url = Guard.OptionalText(url);
        Touch(changedAtUtc);
    }

    /// <summary>Sets the publication code.</summary>
    public void SetPublicationCode(string? publicationCode, DateTime changedAtUtc)
    {
        PublicationCode = Guard.OptionalText(publicationCode);
        Touch(changedAtUtc);
    }

    /// <summary>Sets the source date.</summary>
    public void SetSourceDate(DateTime? sourceDateUtc, DateTime changedAtUtc)
    {
        SourceDateUtc = sourceDateUtc;
        Touch(changedAtUtc);
    }

    /// <summary>Marks the source as accessed at a specific time.</summary>
    public void MarkAccessed(DateTime accessedAtUtc)
    {
        AccessedAtUtc = accessedAtUtc;
        Touch(accessedAtUtc);
    }

    /// <summary>Updates the personal comment.</summary>
    public void UpdateComment(string? comment, DateTime changedAtUtc)
    {
        Comment = Guard.OptionalText(comment);
        Touch(changedAtUtc);
    }
}
