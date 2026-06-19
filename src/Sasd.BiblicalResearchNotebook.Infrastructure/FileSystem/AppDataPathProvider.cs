namespace Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;

/// <summary>
/// Provides local-first application paths under %LocalAppData%\SASD-GmbH\BiblicalResearchNotebook.
/// </summary>
public sealed class AppDataPathProvider
{
    private readonly string? _baseDirectoryOverride;

    /// <summary>Creates a path provider using the default LocalApplicationData directory.</summary>
    public AppDataPathProvider()
    {
    }

    /// <summary>Creates a path provider with a custom base directory, useful for tests.</summary>
    public AppDataPathProvider(string baseDirectoryOverride)
    {
        _baseDirectoryOverride = baseDirectoryOverride;
    }

    /// <summary>Returns the application data directory.</summary>
    public string GetApplicationDataDirectory()
    {
        if (!string.IsNullOrWhiteSpace(_baseDirectoryOverride))
        {
            return _baseDirectoryOverride;
        }

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "SASD-GmbH", "BiblicalResearchNotebook");
    }

    /// <summary>Returns the workspace JSON file path.</summary>
    public string GetWorkspaceFilePath()
    {
        return Path.Combine(GetApplicationDataDirectory(), "data", "workspace.json");
    }

    /// <summary>Returns the backup directory path.</summary>
    public string GetBackupDirectory()
    {
        return Path.Combine(GetApplicationDataDirectory(), "backup");
    }
}
