using Sasd.BiblicalResearchNotebook.Application.Models;

namespace Sasd.BiblicalResearchNotebook.Application.Abstractions;

/// <summary>
/// Loads and saves the complete local workspace.
/// </summary>
public interface IWorkspaceRepository
{
    /// <summary>
    /// Loads the workspace state.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored workspace state or an empty state if no data exists yet.</returns>
    Task<BiblicalResearchNotebookState> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the workspace state.
    /// </summary>
    /// <param name="state">The state to save.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SaveAsync(BiblicalResearchNotebookState state, CancellationToken cancellationToken = default);
}
