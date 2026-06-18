using System.Text.Json;
using System.Text.Json.Serialization;
using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Application.Models;

namespace Sasd.BiblicalResearchNotebook.Infrastructure;

/// <summary>
/// Stores the complete workspace in a readable JSON file.
/// </summary>
/// <remarks>
/// JSON is deliberately used for the first commit because it is easy to inspect and safe for a first
/// local prototype. Later milestones can migrate this state into SQLite while keeping the public
/// application service contract stable.
/// </remarks>
public sealed class JsonWorkspaceRepository : IWorkspaceRepository
{
    private readonly string filePath;
    private readonly JsonSerializerOptions jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonWorkspaceRepository"/> class.
    /// </summary>
    /// <param name="filePath">The JSON file path.</param>
    public JsonWorkspaceRepository(string filePath)
    {
        this.filePath = filePath;
        jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() },
        };
    }

    /// <inheritdoc />
    public async Task<BiblicalResearchNotebookState> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            return new BiblicalResearchNotebookState();
        }

        await using var stream = File.OpenRead(filePath);
        var state = await JsonSerializer.DeserializeAsync<BiblicalResearchNotebookState>(
            stream,
            jsonOptions,
            cancellationToken).ConfigureAwait(false);

        return state ?? new BiblicalResearchNotebookState();
    }

    /// <inheritdoc />
    public async Task SaveAsync(BiblicalResearchNotebookState state, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(state);

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryFile = filePath + ".tmp";
        await using (var stream = File.Create(temporaryFile))
        {
            await JsonSerializer.SerializeAsync(stream, state, jsonOptions, cancellationToken).ConfigureAwait(false);
        }

        File.Move(temporaryFile, filePath, overwrite: true);
    }
}
