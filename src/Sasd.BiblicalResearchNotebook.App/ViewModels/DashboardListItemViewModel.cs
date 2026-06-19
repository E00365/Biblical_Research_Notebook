namespace Sasd.BiblicalResearchNotebook.App.ViewModels;

/// <summary>
/// Simple dashboard list item for WPF display.
/// </summary>
public sealed class DashboardListItemViewModel
{
    /// <summary>Creates a dashboard list item.</summary>
    public DashboardListItemViewModel(string title, string subtitle)
    {
        Title = title;
        Subtitle = subtitle;
    }

    /// <summary>Gets the main title.</summary>
    public string Title { get; }

    /// <summary>Gets the secondary text.</summary>
    public string Subtitle { get; }
}
