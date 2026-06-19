using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Application.Logging;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Workspace;

/// <summary>
/// Coordinates loading and saving of the local research workspace.
/// </summary>
public sealed class WorkspaceService
{
    private readonly IWorkspaceRepository _repository;
    private readonly IApplicationLogger _logger;

    /// <summary>Creates a new workspace service.</summary>
    public WorkspaceService(IWorkspaceRepository repository, IApplicationLogger? logger = null)
    {
        _repository = repository;
        _logger = logger ?? NullApplicationLogger.Instance;
    }

    /// <summary>Loads the current workspace.</summary>
    public async Task<ResearchWorkspace> LoadWorkspaceAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Loading research workspace.");

        try
        {
            var workspace = await _repository.LoadAsync(cancellationToken);
            _logger.LogInformation("Research workspace loaded.");
            return workspace;
        }
        catch (Exception exception)
        {
            _logger.LogError("Failed to load research workspace.", exception);
            throw;
        }
    }

    /// <summary>Saves the current workspace.</summary>
    public async Task SaveWorkspaceAsync(ResearchWorkspace workspace, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Saving research workspace.");

        try
        {
            await _repository.SaveAsync(workspace, cancellationToken);
            _logger.LogInformation("Research workspace saved.");
        }
        catch (Exception exception)
        {
            _logger.LogError("Failed to save research workspace.", exception);
            throw;
        }
    }
}
