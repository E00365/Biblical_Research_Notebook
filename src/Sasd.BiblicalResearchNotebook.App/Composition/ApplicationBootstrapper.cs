using Sasd.BiblicalResearchNotebook.App.ViewModels;
using Sasd.BiblicalResearchNotebook.Application.Dashboard;
using Sasd.BiblicalResearchNotebook.Application.Search;
using Sasd.BiblicalResearchNotebook.Application.Workspace;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;

namespace Sasd.BiblicalResearchNotebook.App.Composition;

/// <summary>
/// Manual composition root for the first WPF version.
/// </summary>
public static class ApplicationBootstrapper
{
    /// <summary>Creates the main window view model and all required services.</summary>
    public static MainWindowViewModel CreateMainWindowViewModel()
    {
        var pathProvider = new AppDataPathProvider();
        var repository = new JsonWorkspaceRepository(pathProvider);
        var workspaceService = new WorkspaceService(repository);
        var dashboardService = new DashboardService();
        var searchService = new SearchService();
        return new MainWindowViewModel(workspaceService, dashboardService, searchService);
    }
}
