using Sasd.BiblicalResearchNotebook.Domain.Sources;
using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;
using Sasd.BiblicalResearchNotebook.Domain.Study;
using Sasd.BiblicalResearchNotebook.Domain.Workspace;

namespace Sasd.BiblicalResearchNotebook.Application.Workspace;

/// <summary>
/// Creates a small, non-authoritative demo workspace for first startup and manual testing.
/// </summary>
public static class SeedWorkspaceFactory
{
    /// <summary>
    /// Creates seed data around hospitality as practical love.
    /// The seed contains only links and own placeholder notes, not copied protected content.
    /// </summary>
    public static ResearchWorkspace Create()
    {
        var now = DateTime.UtcNow;
        var workspace = new ResearchWorkspace { SchemaVersion = 1 };

        var goal = SpiritualGoal.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "Gastfreundschaft bewusster üben",
            "Ein ruhiges geistiges Ziel: praktische Liebe im Alltag stärker wahrnehmen und einüben.",
            GoalPriority.High,
            "Praktische Liebe",
            "Römer 12:13 erneut lesen und eine kleine konkrete Handlung für diese Woche notieren.",
            now);
        goal.ChangeStatus(SpiritualGoalStatus.Active, now);
        workspace.SpiritualGoals.Add(goal);

        var principle = BiblicalPrinciple.Create(
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "Gastfreundschaft ist praktische Liebe",
            "Liebe wird durch konkrete Hilfe und offene Zuwendung sichtbar.",
            "Dieser Grundsatz soll helfen, nicht nur über Liebe nachzudenken, sondern kleine praktische Gelegenheiten wahrzunehmen.",
            now);
        principle.ChangeStatus(PrincipleStatus.UnderStudy, now);
        workspace.BiblicalPrinciples.Add(principle);

        var application = PersonalApplication.CreateForGoal(
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
            goal.Id,
            "Eine Person bewusst ermuntern oder praktisch unterstützen.",
            now);
        application.PlanFor(now.Date.AddDays(7), now);
        workspace.PersonalApplications.Add(application);

        var reflection = ReflectionNote.Create(
            Guid.Parse("44444444-4444-4444-4444-444444444444"),
            ReflectionOwnerType.SpiritualGoal,
            goal.Id,
            ReflectionKind.Question,
            "Was bedeutet Gastfreundschaft für mich praktisch?",
            "Welche kleine Handlung wäre realistisch, ohne mich zu überfordern?",
            now);
        workspace.ReflectionNotes.Add(reflection);

        var topic = Topic.Create(
            Guid.Parse("55555555-5555-5555-5555-555555555555"),
            null,
            "Gastfreundschaft",
            "Thema zur praktischen Liebe im Alltag.",
            now);
        topic.ChangeStatus(TopicStatus.Active, now);
        workspace.Topics.Add(topic);

        var scripture = ScriptureReference.Create(
            Guid.Parse("66666666-6666-6666-6666-666666666666"),
            "Römer 12:13",
            "Römer",
            12,
            13,
            null,
            null,
            now);
        workspace.ScriptureReferences.Add(scripture);

        workspace.ScriptureConnections.Add(ScriptureConnection.Create(
            Guid.Parse("77777777-7777-7777-7777-777777777777"),
            scripture.Id,
            ScriptureConnectionOwnerType.BiblicalPrinciple,
            principle.Id,
            ScriptureRole.MainText,
            "Haupttext für den Grundsatz. Den Bibeltext bitte in der eigenen Bibel oder JW Library lesen.",
            now));

        var source = SourceReference.Create(
            Guid.Parse("88888888-8888-8888-8888-888888888888"),
            SourceType.WolLink,
            "Watchtower Online Library – persönlicher Linkhalter",
            "Jehovas Zeugen",
            "https://wol.jw.org/",
            "de",
            now);
        source.UpdateComment("Nur Link und eigene Notiz speichern; keine Inhalte spiegeln.", now);
        workspace.SourceReferences.Add(source);

        workspace.SourceConnections.Add(SourceConnection.Create(
            Guid.Parse("99999999-9999-9999-9999-999999999999"),
            source.Id,
            SourceConnectionOwnerType.BiblicalPrinciple,
            principle.Id,
            "Eigene Suche nach Römer 12:13 und Gastfreundschaft",
            "Fundstelle später konkretisieren.",
            now));

        var project = StudyProject.Create(
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            "Wie zeigt sich Liebe praktisch?",
            "Welche biblischen Beispiele helfen mir, Liebe im Alltag konkreter zu zeigen?",
            "Startpunkt für ein längerfristiges Studienprojekt.",
            GoalPriority.Normal,
            "Drei passende Bibelstellen sammeln.",
            now);
        project.ChangeStatus(StudyProjectStatus.Active, now);
        workspace.StudyProjects.Add(project);

        workspace.StudyQuestions.Add(StudyQuestion.Create(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            project.Id,
            "Welche Situationen eignen sich für einfache, nicht überfordernde Gastfreundschaft?",
            string.Empty,
            now));

        return workspace;
    }
}
