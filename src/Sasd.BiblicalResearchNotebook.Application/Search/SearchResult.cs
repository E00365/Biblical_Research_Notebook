namespace Sasd.BiblicalResearchNotebook.Application.Search;

/// <summary>
/// Represents a simple search result for the WPF UI.
/// </summary>
public sealed record SearchResult(Guid EntityId, SearchResultType Type, string Title);
