using System.Text.Json;
using Sasd.BiblicalResearchNotebook.Application.Abstractions;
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

    /// <summary>Creates a repository using the application data path provider.</summary>
    public JsonWorkspaceRepository(AppDataPathProvider pathProvider)
        : this(pathProvider.GetWorkspaceFilePath())
    {
    }

    /// <summary>Creates a repository for a specific workspace file path.</summary>
    public JsonWorkspaceRepository(string workspaceFilePath)
    {
        _workspaceFilePath = workspaceFilePath;
        _jsonOptions = JsonOptionsFactory.Create();
    }

    /// <inheritdoc />
    public async Task<ResearchWorkspace> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_workspaceFilePath))
        {
            return new ResearchWorkspace();
        }

        await using var stream = File.OpenRead(_workspaceFilePath);
        var workspace = await JsonSerializer.DeserializeAsync<ResearchWorkspace>(stream, _jsonOptions, cancellationToken);
        return workspace ?? new ResearchWorkspace();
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
        await using (var stream = File.Create(temporaryFile))
        {
            await JsonSerializer.SerializeAsync(stream, workspace, _jsonOptions, cancellationToken);
        }

        File.Copy(temporaryFile, _workspaceFilePath, overwrite: true);
        File.Delete(temporaryFile);
    }
}
