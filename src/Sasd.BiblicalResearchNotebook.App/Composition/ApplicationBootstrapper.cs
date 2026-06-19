using Sasd.BiblicalResearchNotebook.App.ViewModels;
using Sasd.BiblicalResearchNotebook.Application.Dashboard;
using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Application.Search;
using Sasd.BiblicalResearchNotebook.Application.Workspace;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;
using Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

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
        var loggingOptions = new LoggingConfigurationRepository(pathProvider).LoadOrCreate();
        var logger = new ConfigurableApplicationLogger(loggingOptions, pathProvider);

        logger.LogInformation("Starting SASD Biblical Research Notebook.");

        var repository = new JsonWorkspaceRepository(pathProvider, logger);
        var workspaceService = new WorkspaceService(repository, logger);
        var dashboardService = new DashboardService();
        var searchService = new SearchService();
        return new MainWindowViewModel(workspaceService, dashboardService, searchService, logger);
    }
}
