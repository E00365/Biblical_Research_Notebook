using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Search;

/// <summary>
/// Provides a simple case-insensitive in-memory search over the JSON workspace.
/// </summary>
public sealed class SearchService
{
    /// <summary>Searches the workspace for the supplied text.</summary>
    public IReadOnlyList<SearchResult> Search(ResearchWorkspace workspace, string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return Array.Empty<SearchResult>();
        }

        var results = new List<SearchResult>();
        AddMatchingGoals(workspace, searchText, results);
        AddMatchingPrinciples(workspace, searchText, results);
        AddMatchingTopics(workspace, searchText, results);
        AddMatchingScriptures(workspace, searchText, results);
        AddMatchingSources(workspace, searchText, results);
        AddMatchingProjects(workspace, searchText, results);
        AddMatchingGlossaryTerms(workspace, searchText, results);
        AddMatchingChronologyEvents(workspace, searchText, results);
        AddMatchingArchaeologicalFinds(workspace, searchText, results);
        AddMatchingReflections(workspace, searchText, results);
        return results;
    }

    private static void AddMatchingGoals(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var goal in workspace.SpiritualGoals.Where(goal => Contains(goal.Title, searchText) || Contains(goal.Description, searchText) || Contains(goal.NextStep, searchText)))
        {
            results.Add(new SearchResult(goal.Id, SearchResultType.SpiritualGoal, goal.Title));
        }
    }

    private static void AddMatchingPrinciples(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var principle in workspace.BiblicalPrinciples.Where(principle => Contains(principle.Title, searchText) || Contains(principle.ShortStatement, searchText) || Contains(principle.Explanation, searchText)))
        {
            results.Add(new SearchResult(principle.Id, SearchResultType.BiblicalPrinciple, principle.Title));
        }
    }

    private static void AddMatchingTopics(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var topic in workspace.Topics.Where(topic => Contains(topic.Title, searchText) || Contains(topic.Summary, searchText)))
        {
            results.Add(new SearchResult(topic.Id, SearchResultType.Topic, topic.Title));
        }
    }

    private static void AddMatchingScriptures(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var scripture in workspace.ScriptureReferences.Where(scripture => Contains(scripture.DisplayReference, searchText) || Contains(scripture.BookName, searchText)))
        {
            results.Add(new SearchResult(scripture.Id, SearchResultType.ScriptureReference, scripture.DisplayReference));
        }
    }

    private static void AddMatchingSources(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var source in workspace.SourceReferences.Where(source => Contains(source.Title, searchText) || Contains(source.Url, searchText) || Contains(source.Comment, searchText)))
        {
            results.Add(new SearchResult(source.Id, SearchResultType.SourceReference, source.Title));
        }
    }

    private static void AddMatchingProjects(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var project in workspace.StudyProjects.Where(project => Contains(project.Title, searchText) || Contains(project.GuidingQuestion, searchText) || Contains(project.Summary, searchText)))
        {
            results.Add(new SearchResult(project.Id, SearchResultType.StudyProject, project.Title));
        }
    }

    private static void AddMatchingGlossaryTerms(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var term in workspace.GlossaryTerms.Where(term => Contains(term.Term, searchText) || Contains(term.ShortDefinition, searchText) || Contains(term.DetailedDefinition, searchText)))
        {
            results.Add(new SearchResult(term.Id, SearchResultType.GlossaryTerm, term.Term));
        }
    }

    private static void AddMatchingChronologyEvents(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var item in workspace.ChronologyEvents.Where(item => Contains(item.Title, searchText) || Contains(item.Summary, searchText) || Contains(item.DateLabel, searchText)))
        {
            results.Add(new SearchResult(item.Id, SearchResultType.ChronologyEvent, item.Title));
        }
    }

    private static void AddMatchingArchaeologicalFinds(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var item in workspace.ArchaeologicalFinds.Where(item => Contains(item.Title, searchText) || Contains(item.Description, searchText) || Contains(item.RelevanceNote, searchText)))
        {
            results.Add(new SearchResult(item.Id, SearchResultType.ArchaeologicalFind, item.Title));
        }
    }

    private static void AddMatchingReflections(ResearchWorkspace workspace, string searchText, List<SearchResult> results)
    {
        foreach (var note in workspace.ReflectionNotes.Where(note => Contains(note.Title, searchText) || Contains(note.BodyMarkdown, searchText)))
        {
            results.Add(new SearchResult(note.Id, SearchResultType.ReflectionNote, note.Title));
        }
    }

    private static bool Contains(string? value, string searchText)
    {
        return value?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true;
    }
}
