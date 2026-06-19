using Sasd.BiblicalResearchNotebook.Application.Search;

namespace Sasd.BiblicalResearchNotebook.App.ViewModels;

/// <summary>
/// View model for one search result line.
/// </summary>
public sealed class SearchResultViewModel
{
    /// <summary>Creates a search result view model.</summary>
    public SearchResultViewModel(SearchResult result)
    {
        Title = result.Title;
        Type = result.Type.ToString();
    }

    /// <summary>Gets the result title.</summary>
    public string Title { get; }

    /// <summary>Gets the result type.</summary>
    public string Type { get; }
}
