using Sasd.BiblicalResearchNotebook.Application.Abstractions;
using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Sources;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Sources;

/// <summary>
/// Application service for source references and source connections.
/// </summary>
public sealed class SourceService
{
    private readonly IClock _clock;
    private readonly IIdGenerator _idGenerator;

    /// <summary>Creates a source service.</summary>
    public SourceService(IClock clock, IIdGenerator idGenerator)
    {
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>Creates a source reference.</summary>
    public SourceReference CreateSource(ResearchWorkspace workspace, SourceType type, string title, string? publisher, string? url, string? languageCode)
    {
        var source = SourceReference.Create(_idGenerator.NewId(), type, title, publisher, url, languageCode, _clock.UtcNow);
        workspace.SourceReferences.Add(source);
        return source;
    }

    /// <summary>Connects a source reference to another object.</summary>
    public SourceConnection ConnectSource(ResearchWorkspace workspace, Guid sourceReferenceId, SourceConnectionOwnerType ownerType, Guid ownerId, string? locationNote, string? comment)
    {
        if (!workspace.SourceReferences.Any(source => source.Id == sourceReferenceId))
        {
            throw new DomainException("The referenced source does not exist.");
        }

        EnsureSourceOwnerExists(workspace, ownerType, ownerId);

        var connection = SourceConnection.Create(_idGenerator.NewId(), sourceReferenceId, ownerType, ownerId, locationNote, comment, _clock.UtcNow);
        workspace.SourceConnections.Add(connection);
        return connection;
    }

    private static void EnsureSourceOwnerExists(ResearchWorkspace workspace, SourceConnectionOwnerType ownerType, Guid ownerId)
    {
        var exists = ownerType switch
        {
            SourceConnectionOwnerType.SpiritualGoal => workspace.SpiritualGoals.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.BiblicalPrinciple => workspace.BiblicalPrinciples.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.Topic => workspace.Topics.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.StudyProject => workspace.StudyProjects.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.CurriculumLesson => workspace.CurriculumLessons.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.GlossaryTerm => workspace.GlossaryTerms.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.ChronologyEvent => workspace.ChronologyEvents.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.ArchaeologicalFind => workspace.ArchaeologicalFinds.Any(item => item.Id == ownerId),
            SourceConnectionOwnerType.ReflectionNote => workspace.ReflectionNotes.Any(item => item.Id == ownerId),
            _ => false
        };

        if (!exists)
        {
            throw new DomainException("The source connection owner does not exist.");
        }
    }
}
