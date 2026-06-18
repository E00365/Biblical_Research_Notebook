using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Application.Models;

namespace Sasd.BiblicalResearchNotebook.Application.Services;

/// <summary>
/// Coordinates loading and saving the local workspace.
/// </summary>
public sealed class WorkspaceService
{
    private readonly IWorkspaceRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkspaceService"/> class.
    /// </summary>
    /// <param name="repository">The workspace repository.</param>
    public WorkspaceService(IWorkspaceRepository repository)
    {
        this.repository = repository;
    }

    /// <summary>
    /// Loads the local workspace. If no data exists yet, a small starter workspace is returned.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The loaded or initial workspace state.</returns>
    public async Task<BiblicalResearchNotebookState> LoadOrCreateInitialAsync(CancellationToken cancellationToken = default)
    {
        var state = await repository.LoadAsync(cancellationToken).ConfigureAwait(false);
        if (state.SpiritualGoals.Count == 0 && state.BiblicalPrinciples.Count == 0 && state.Sources.Count == 0 && state.Notes.Count == 0)
        {
            return SeedDataFactory.CreateInitialState();
        }

        return state;
    }

    /// <summary>
    /// Saves the workspace.
    /// </summary>
    /// <param name="state">The workspace state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task SaveAsync(BiblicalResearchNotebookState state, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(state);
        return repository.SaveAsync(state, cancellationToken);
    }
}
