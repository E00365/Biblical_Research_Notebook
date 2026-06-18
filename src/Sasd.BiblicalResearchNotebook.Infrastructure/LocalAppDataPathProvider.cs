namespace Sasd.BiblicalResearchNotebook.Infrastructure;

/// <summary>
/// Provides paths below the SASD local AppData directory.
/// </summary>
public sealed class LocalAppDataPathProvider
{
    /// <summary>
    /// Gets the application root directory below LocalAppData.
    /// </summary>
    public string ApplicationDirectory { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="LocalAppDataPathProvider"/> class.
    /// </summary>
    public LocalAppDataPathProvider()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        ApplicationDirectory = Path.Combine(localAppData, "SASD-GmbH", "BiblicalResearchNotebook");
    }

    /// <summary>
    /// Gets the full path of the first JSON workspace file.
    /// </summary>
    /// <returns>The workspace JSON path.</returns>
    public string GetWorkspaceFilePath()
    {
        return Path.Combine(ApplicationDirectory, "data", "workspace.json");
    }
}
