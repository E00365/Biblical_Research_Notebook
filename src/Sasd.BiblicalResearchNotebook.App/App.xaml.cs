using System.Windows;
using System.Windows.Threading;
using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

namespace Sasd.BiblicalResearchNotebook.App;

/// <summary>
/// WPF application entry point.
/// </summary>
public partial class App : System.Windows.Application
{
    private IApplicationLogger _logger = NullApplicationLogger.Instance;

    /// <inheritdoc />
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var pathProvider = new AppDataPathProvider();
        var loggingOptions = new LoggingConfigurationRepository(pathProvider).LoadOrCreate();
        _logger = new ConfigurableApplicationLogger(loggingOptions, pathProvider);
        DispatcherUnhandledException += App_DispatcherUnhandledException;

        _logger.LogInformation("WPF application startup initialized.");
    }

    /// <inheritdoc />
    protected override void OnExit(ExitEventArgs e)
    {
        _logger.LogInformation("WPF application is shutting down.");
        DispatcherUnhandledException -= App_DispatcherUnhandledException;
        base.OnExit(e);
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _logger.LogCritical("Unexpected UI error occurred.", e.Exception);
    }
}
