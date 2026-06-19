using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;
using Sasd.BiblicalResearchNotebook.Infrastructure.Logging;

namespace Sasd.BiblicalResearchNotebook.Tests.Infrastructure;

/// <summary>
/// Tests for the local logging configuration repository.
/// </summary>
public sealed class LoggingConfigurationRepositoryTests
{
    [Fact]
    public void LoadOrCreate_WhenConfigurationIsMissing_CreatesDefaultConsoleConfiguration()
    {
        var baseDirectory = CreateTemporaryDirectory();
        var pathProvider = new AppDataPathProvider(baseDirectory);
        var repository = new LoggingConfigurationRepository(pathProvider);

        var options = repository.LoadOrCreate();

        Assert.True(options.Enabled);
        Assert.Equal(ApplicationLogLevel.Information, options.MinimumLevel);
        Assert.True(options.EnableConsole);
        Assert.False(options.EnableFile);
        Assert.True(File.Exists(pathProvider.GetLoggingConfigurationFilePath()));
    }

    private static string CreateTemporaryDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SasdBiblicalResearchNotebookTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }
}
