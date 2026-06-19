using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

namespace Sasd.BiblicalResearchNotebook.Tests.Infrastructure;

/// <summary>
/// Tests for configurable local application logging.
/// </summary>
public sealed class ConfigurableApplicationLoggerTests
{
    [Fact]
    public void Log_WithFileEnabled_WritesEntryToFile()
    {
        var baseDirectory = CreateTemporaryDirectory();
        var pathProvider = new AppDataPathProvider(baseDirectory);
        var options = new LoggingOptions
        {
            Enabled = true,
            MinimumLevel = ApplicationLogLevel.Information,
            EnableConsole = false,
            EnableFile = true
        };

        var logger = new ConfigurableApplicationLogger(options, pathProvider);

        logger.LogInformation("Test log entry.");

        var logFilePath = pathProvider.GetDefaultLogFilePath();
        Assert.True(File.Exists(logFilePath));
        Assert.Contains("[Information] Test log entry.", File.ReadAllText(logFilePath));
    }

    [Fact]
    public void Log_BelowMinimumLevel_DoesNotWriteEntryToFile()
    {
        var baseDirectory = CreateTemporaryDirectory();
        var pathProvider = new AppDataPathProvider(baseDirectory);
        var options = new LoggingOptions
        {
            Enabled = true,
            MinimumLevel = ApplicationLogLevel.Warning,
            EnableConsole = false,
            EnableFile = true
        };

        var logger = new ConfigurableApplicationLogger(options, pathProvider);

        logger.LogInformation("This entry should be filtered.");

        Assert.False(File.Exists(pathProvider.GetDefaultLogFilePath()));
    }

    private static string CreateTemporaryDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SasdBiblicalResearchNotebookTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }
}
