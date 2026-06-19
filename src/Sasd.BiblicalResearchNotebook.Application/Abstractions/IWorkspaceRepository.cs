using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Abstractions;

/// <summary>
/// Repository abstraction for loading and saving the local research workspace.
/// </summary>
public interface IWorkspaceRepository
{
    /// <summary>Loads the workspace or creates an empty one when no file exists.</summary>
    Task<ResearchWorkspace> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>Saves the workspace.</summary>
    Task SaveAsync(ResearchWorkspace workspace, CancellationToken cancellationToken = default);
}
