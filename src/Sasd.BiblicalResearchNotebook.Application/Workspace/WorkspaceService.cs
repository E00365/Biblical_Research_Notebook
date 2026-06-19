using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Workspace;

/// <summary>
/// Coordinates loading and saving of the local research workspace.
/// </summary>
public sealed class WorkspaceService
{
    private readonly IWorkspaceRepository _repository;

    /// <summary>Creates a new workspace service.</summary>
    public WorkspaceService(IWorkspaceRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Loads the current workspace.</summary>
    public Task<ResearchWorkspace> LoadWorkspaceAsync(CancellationToken cancellationToken = default)
    {
        return _repository.LoadAsync(cancellationToken);
    }

    /// <summary>Saves the current workspace.</summary>
    public Task SaveWorkspaceAsync(ResearchWorkspace workspace, CancellationToken cancellationToken = default)
    {
        return _repository.SaveAsync(workspace, cancellationToken);
    }
}
