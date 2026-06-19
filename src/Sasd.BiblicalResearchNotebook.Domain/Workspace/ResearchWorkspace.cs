using Sasd.BiblicalResearchNotebook.Domain.Chronology;
using Sasd.BiblicalResearchNotebook.Domain.Curriculum;
using CurriculumEntity = Sasd.BiblicalResearchNotebook.Domain.Curriculum.Curriculum;
using Sasd.BiblicalResearchNotebook.Domain.Glossary;
using Sasd.BiblicalResearchNotebook.Domain.Sources;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Study;

namespace Sasd.BiblicalResearchNotebook.Domain.Workspace;

/// <summary>
/// Central local workspace document for the first JSON-based version.
/// </summary>
public sealed class ResearchWorkspace
{
    /// <summary>Gets or sets the JSON schema version.</summary>
    public int SchemaVersion { get; set; } = 1;

    /// <summary>Gets or sets spiritual goals.</summary>
    public List<SpiritualGoal> SpiritualGoals { get; set; } = new();

    /// <summary>Gets or sets biblical principles.</summary>
    public List<BiblicalPrinciple> BiblicalPrinciples { get; set; } = new();

    /// <summary>Gets or sets personal applications.</summary>
    public List<PersonalApplication> PersonalApplications { get; set; } = new();

    /// <summary>Gets or sets reflection notes.</summary>
    public List<ReflectionNote> ReflectionNotes { get; set; } = new();

    /// <summary>Gets or sets topics.</summary>
    public List<Topic> Topics { get; set; } = new();

    /// <summary>Gets or sets topic relations.</summary>
    public List<TopicRelation> TopicRelations { get; set; } = new();

    /// <summary>Gets or sets scripture references.</summary>
    public List<ScriptureReference> ScriptureReferences { get; set; } = new();

    /// <summary>Gets or sets scripture connections.</summary>
    public List<ScriptureConnection> ScriptureConnections { get; set; } = new();

    /// <summary>Gets or sets source references.</summary>
    public List<SourceReference> SourceReferences { get; set; } = new();

    /// <summary>Gets or sets source connections.</summary>
    public List<SourceConnection> SourceConnections { get; set; } = new();

    /// <summary>Gets or sets study projects.</summary>
    public List<StudyProject> StudyProjects { get; set; } = new();

    /// <summary>Gets or sets study questions.</summary>
    public List<StudyQuestion> StudyQuestions { get; set; } = new();

    /// <summary>Gets or sets curricula.</summary>
    public List<CurriculumEntity> Curricula { get; set; } = new();

    /// <summary>Gets or sets curriculum lessons.</summary>
    public List<CurriculumLesson> CurriculumLessons { get; set; } = new();

    /// <summary>Gets or sets glossary terms.</summary>
    public List<GlossaryTerm> GlossaryTerms { get; set; } = new();

    /// <summary>Gets or sets chronology events.</summary>
    public List<ChronologyEvent> ChronologyEvents { get; set; } = new();

    /// <summary>Gets or sets archaeological finds.</summary>
    public List<ArchaeologicalFind> ArchaeologicalFinds { get; set; } = new();

    /// <summary>
    /// Returns true if the workspace contains no user data yet.
    /// </summary>
    public bool IsEmpty()
    {
        return SpiritualGoals.Count == 0
            && BiblicalPrinciples.Count == 0
            && PersonalApplications.Count == 0
            && ReflectionNotes.Count == 0
            && Topics.Count == 0
            && ScriptureReferences.Count == 0
            && SourceReferences.Count == 0
            && StudyProjects.Count == 0;
    }
}
