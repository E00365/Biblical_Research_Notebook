using Sasd.BiblicalResearchNotebook.Application.Models;
using Sasd.BiblicalResearchNotebook.Domain.Entities;
using Sasd.BiblicalResearchNotebook.Domain.Enums;
using Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

namespace Sasd.BiblicalResearchNotebook.Application.Services;

/// <summary>
/// Creates the first example data shown when no local workspace exists yet.
/// </summary>
public static class SeedDataFactory
{
    /// <summary>
    /// Creates a small starter workspace that mirrors the project's spiritual-development-first idea.
    /// </summary>
    /// <returns>A starter workspace state.</returns>
    public static BiblicalResearchNotebookState CreateInitialState()
    {
        var goal = SpiritualGoal.Create(
            "Mehr Liebe praktisch zeigen",
            "Ich möchte lernen, Liebe nicht nur in Worten, sondern durch konkrete Hilfe und Aufmerksamkeit zu zeigen.");
        goal.Priority = PriorityLevel.High;
        goal.SetNextStep("Eine Person auswählen, der ich diese Woche Aufmerksamkeit schenken kann.");
        goal.LearningAboutJehovah = "Jehova sieht Bedürfnisse und handelt großzügig.";

        var principle = BiblicalPrinciple.Create(
            "Gastfreundschaft ist eine praktische Form von Liebe",
            "Gastfreundschaft zeigt Liebe durch Aufmerksamkeit, praktische Hilfe und echtes Interesse an anderen.");
        principle.WhatDoILearnAboutJehovah = "Jehova achtet auf Menschen und sorgt großzügig für sie.";
        principle.PersonalApplication = "Ich möchte nicht nur enge Freunde beachten, sondern auch Menschen, die Ermunterung brauchen.";
        principle.NextStep = "Eine konkrete Person identifizieren, der ich helfen oder die ich ermuntern kann.";
        principle.AddTopicTag("Liebe");
        principle.AddTopicTag("Gastfreundschaft");
        principle.AddScripture(
            ScriptureReference.FromDisplayReference("Römer 12:13"),
            ScriptureReferenceRole.MainSupport,
            "Direkte Aufforderung, gastfreundlich zu sein.");
        principle.AddScripture(
            ScriptureReference.FromDisplayReference("Hebräer 13:2"),
            ScriptureReferenceRole.AdditionalSupport,
            "Zeigt, dass Gastfreundschaft bewusst gepflegt werden soll.");
        principle.AddScripture(
            ScriptureReference.FromDisplayReference("1. Petrus 4:9"),
            ScriptureReferenceRole.Application,
            "Gastfreundschaft soll ohne Murren gezeigt werden.");

        goal.LinkPrinciple(principle.Id);

        var source = SourceReference.Create("WOL – Gastfreundschaft", SourceType.WebLink);
        source.Url = "https://wol.jw.org/de/wol/h/r10/lp-x";
        source.Citation = "Beispiel für eine kommentierbare Online-Quelle";
        source.Comment = "Der Link dient als Beispiel für spätere WOL-/Online-Rechercheeinträge.";
        source.AccessedOn = DateOnly.FromDateTime(DateTime.Today);

        var note = StudyNote.Create(
            "Erste Reflexion zu Gastfreundschaft",
            NoteType.Reflection,
            "Es kostet manchmal Überwindung, besonders gegenüber Menschen, die mir fremd sind. Ich möchte mich mehr auf Jehovas Beispiel stützen.");
        note.SpiritualGoalId = goal.Id;
        note.BiblicalPrincipleId = principle.Id;

        return new BiblicalResearchNotebookState
        {
            SpiritualGoals = new List<SpiritualGoal> { goal },
            BiblicalPrinciples = new List<BiblicalPrinciple> { principle },
            Sources = new List<SourceReference> { source },
            Notes = new List<StudyNote> { note },
        };
    }
}
