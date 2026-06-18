using System.Windows;
using Sasd.BiblicalResearchNotebook.Application.Services;
using Sasd.BiblicalResearchNotebook.App.ViewModels;
using Sasd.BiblicalResearchNotebook.Infrastructure;

namespace Sasd.BiblicalResearchNotebook.App;

/// <summary>
/// WPF application entry point.
/// </summary>
public partial class App : Application
{
    /// <inheritdoc />
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Minimal manual composition root. A dependency injection container can be introduced later
        // when the number of services grows.
        var pathProvider = new LocalAppDataPathProvider();
        var repository = new JsonWorkspaceRepository(pathProvider.GetWorkspaceFilePath());
        var workspaceService = new WorkspaceService(repository);
        var dashboardService = new DashboardService();

        var viewModel = new MainWindowViewModel(workspaceService, dashboardService);

        var window = new MainWindow
        {
            DataContext = viewModel,
        };

        window.Show();
        _ = viewModel.LoadAsync();
    }
}
