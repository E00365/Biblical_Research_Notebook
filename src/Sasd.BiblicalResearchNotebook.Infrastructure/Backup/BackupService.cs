using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.Backup;

/// <summary>
/// Creates simple file-based backups of the JSON workspace.
/// </summary>
public sealed class BackupService
{
    private readonly AppDataPathProvider _pathProvider;

    /// <summary>Creates a backup service.</summary>
    public BackupService(AppDataPathProvider pathProvider)
    {
        _pathProvider = pathProvider;
    }

    /// <summary>
    /// Creates a timestamped backup of the workspace JSON file and returns the backup file path.
    /// </summary>
    public Task<string?> CreateWorkspaceBackupAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var workspaceFile = _pathProvider.GetWorkspaceFilePath();
        if (!File.Exists(workspaceFile))
        {
            return Task.FromResult<string?>(null);
        }

        var backupDirectory = _pathProvider.GetBackupDirectory();
        Directory.CreateDirectory(backupDirectory);
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmss");
        var backupFile = Path.Combine(backupDirectory, $"workspace-{timestamp}.json");
        File.Copy(workspaceFile, backupFile, overwrite: false);
        return Task.FromResult<string?>(backupFile);
    }
}
