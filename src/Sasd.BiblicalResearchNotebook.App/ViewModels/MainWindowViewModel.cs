using System.Collections.ObjectModel;
using System.Windows.Input;
using Sasd.BiblicalResearchNotebook.App.Commands;
using Sasd.BiblicalResearchNotebook.Application.Dashboard;
using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Application.Search;
using Sasd.BiblicalResearchNotebook.Application.Workspace;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.App.ViewModels;

/// <summary>
/// Main window view model for the first WPF shell.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly WorkspaceService _workspaceService;
    private readonly DashboardService _dashboardService;
    private readonly SearchService _searchService;
    private readonly IApplicationLogger _logger;
    private ResearchWorkspace _workspace = new();
    private DashboardViewModel _dashboard = DashboardViewModel.Empty();
    private string _statusMessage = "Bereit.";
    private string _searchText = string.Empty;

    /// <summary>Creates the main window view model.</summary>
    public MainWindowViewModel(
        WorkspaceService workspaceService,
        DashboardService dashboardService,
        SearchService searchService,
        IApplicationLogger? logger = null)
    {
        _workspaceService = workspaceService;
        _dashboardService = dashboardService;
        _searchService = searchService;
        _logger = logger ?? NullApplicationLogger.Instance;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        SearchCommand = new RelayCommand(_ => Search());
        ResetSeedCommand = new RelayCommand(_ => ResetToSeedData());
    }

    /// <summary>Gets the dashboard view model.</summary>
    public DashboardViewModel Dashboard
    {
        get => _dashboard;
        private set => SetProperty(ref _dashboard, value);
    }

    /// <summary>Gets or sets the status message.</summary>
    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>Gets or sets the search text.</summary>
    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    /// <summary>Gets search results.</summary>
    public ObservableCollection<SearchResultViewModel> SearchResults { get; } = new();

    /// <summary>Gets the load command.</summary>
    public ICommand LoadCommand { get; }

    /// <summary>Gets the save command.</summary>
    public ICommand SaveCommand { get; }

    /// <summary>Gets the search command.</summary>
    public ICommand SearchCommand { get; }

    /// <summary>Gets the command to reset demo seed data.</summary>
    public ICommand ResetSeedCommand { get; }

    /// <summary>Loads the workspace and initializes seed data if the workspace is empty.</summary>
    public async Task LoadAsync()
    {
        _logger.LogInformation("Main window started workspace loading.");
        _workspace = await _workspaceService.LoadWorkspaceAsync();
        if (_workspace.IsEmpty())
        {
            _workspace = SeedWorkspaceFactory.Create();
            StatusMessage = "Leerer Workspace erkannt. Ermunternde Startdaten wurden vorbereitet.";
            _logger.LogInformation("Empty workspace detected. Seed workspace prepared in memory.");
        }
        else
        {
            StatusMessage = "Workspace geladen.";
            _logger.LogInformation("Existing workspace loaded into the main view model.");
        }

        RefreshDashboard();
        Search();
    }

    /// <summary>Saves the current workspace.</summary>
    public async Task SaveAsync()
    {
        _logger.LogInformation("Main window started workspace saving.");
        await _workspaceService.SaveWorkspaceAsync(_workspace);
        StatusMessage = "Workspace gespeichert.";
    }

    /// <summary>Refreshes the dashboard.</summary>
    public void RefreshDashboard()
    {
        Dashboard = DashboardViewModel.FromSnapshot(_dashboardService.CreateSnapshot(_workspace));
        _logger.LogDebug("Dashboard refreshed.");
    }

    private void Search()
    {
        SearchResults.Clear();
        foreach (var result in _searchService.Search(_workspace, SearchText).Take(50))
        {
            SearchResults.Add(new SearchResultViewModel(result));
        }

        _logger.LogDebug("Search results refreshed.");
    }

    private void ResetToSeedData()
    {
        _workspace = SeedWorkspaceFactory.Create();
        RefreshDashboard();
        Search();
        StatusMessage = "Startdaten neu geladen. Speichern schreibt sie in die lokale workspace.json.";
        _logger.LogInformation("Seed workspace was reset in memory.");
    }
}
