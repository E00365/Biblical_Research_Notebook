using System.Text.Json;
using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;
using Sasd.BiblicalResearchNotebook.Infrastructure.FileSystem;

namespace Sasd.BiblicalResearchNotebook.Infrastructure.JsonStorage;

/// <summary>
/// Stores the whole workspace as a local JSON file.
/// </summary>
public sealed class JsonWorkspaceRepository : IWorkspaceRepository
{
    private readonly string _workspaceFilePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly IApplicationLogger _logger;

    /// <summary>Creates a repository using the application data path provider.</summary>
    public JsonWorkspaceRepository(AppDataPathProvider pathProvider, IApplicationLogger? logger = null)
        : this(pathProvider.GetWorkspaceFilePath(), logger)
    {
    }

    /// <summary>Creates a repository for a specific workspace file path.</summary>
    public JsonWorkspaceRepository(string workspaceFilePath, IApplicationLogger? logger = null)
    {
        _workspaceFilePath = workspaceFilePath;
        _jsonOptions = JsonOptionsFactory.Create();
        _logger = logger ?? NullApplicationLogger.Instance;
    }

    /// <inheritdoc />
    public async Task<ResearchWorkspace> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_workspaceFilePath))
        {
            _logger.LogInformation("Workspace file does not exist yet. A new empty workspace will be used.");
            return new ResearchWorkspace();
        }

        try
        {
            await using var stream = File.OpenRead(_workspaceFilePath);
            var workspace = await JsonSerializer.DeserializeAsync<ResearchWorkspace>(stream, _jsonOptions, cancellationToken);
            _logger.LogInformation("Workspace JSON file was read successfully.");
            return workspace ?? new ResearchWorkspace();
        }
        catch (JsonException exception)
        {
            _logger.LogError("Workspace JSON file could not be parsed.", exception);
            throw;
        }
        catch (IOException exception)
        {
            _logger.LogError("Workspace JSON file could not be read.", exception);
            throw;
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogError("Workspace JSON file could not be accessed.", exception);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(ResearchWorkspace workspace, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_workspaceFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryFile = _workspaceFilePath + ".tmp";
        try
        {
            await using (var stream = File.Create(temporaryFile))
            {
                await JsonSerializer.SerializeAsync(stream, workspace, _jsonOptions, cancellationToken);
            }

            File.Copy(temporaryFile, _workspaceFilePath, overwrite: true);
            File.Delete(temporaryFile);
            _logger.LogInformation("Workspace JSON file was written successfully.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            _logger.LogError("Workspace JSON file could not be written.", exception);
            throw;
        }
        finally
        {
            TryDeleteTemporaryFile(temporaryFile);
        }
    }

    private void TryDeleteTemporaryFile(string temporaryFile)
    {
        try
        {
            if (File.Exists(temporaryFile))
            {
                File.Delete(temporaryFile);
            }
        }
        catch (IOException exception)
        {
            _logger.LogWarning($"Temporary workspace file could not be deleted. Exception={exception.GetType().Name}");
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning($"Temporary workspace file could not be deleted. Exception={exception.GetType().Name}");
        }
    }
}
