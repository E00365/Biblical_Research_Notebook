# Datenmodell-Konzept

## Grundidee

Das Datenmodell muss zwei Anforderungen gleichzeitig erfüllen:

1. Es muss früh einfach genug sein, um schnell nutzbar zu werden.
2. Es muss flexibel genug sein, damit spätere Module wie Lehrplan, Glossar, Timeline und Obsidian-Export nicht alles umbauen.

## Zentrale Entitäten

### SpiritualGoal

Ein geistiges Ziel.

Felder:

```text
Id
Title
Description
Status
Priority
NextStepText
CreatedAt
UpdatedAt
CompletedAt optional
```

Beispiele:

- Mehr Liebe praktisch zeigen.
- Heiligkeit besser verstehen.
- Vertrauen auf Jehova stärken.

### BiblicalPrinciple

Ein biblischer Grundsatz.

Felder:

```text
Id
Title
ShortStatement
DetailedDescription
WhatDoILearnAboutJehovah
PersonalApplication
Status
CreatedAt
UpdatedAt
```

Beispiel:

```text
Gastfreundschaft ist eine praktische Form von Liebe.
```

### Topic

Ein Thema.

Felder:

```text
Id
Title
Summary
ParentTopicId optional
Status
CreatedAt
UpdatedAt
```

Beispiele:

- Liebe
- Gastfreundschaft
- Heiligkeit
- Königreich Gottes

### TopicRelation

Querverbindung zwischen Themen.

Felder:

```text
Id
FromTopicId
ToTopicId
RelationType
Comment
```

Relationstypen:

- gehört zu
- ist Ausdruck von
- hängt zusammen mit
- Gegensatz zu
- Anwendung von
- unterstützt

### ScriptureReference

Eine Bibelstellenreferenz.

Felder V1:

```text
Id
DisplayReference
BookName optional
ChapterFrom optional
VerseFrom optional
ChapterTo optional
VerseTo optional
NormalizedKey optional
CreatedAt
```

V1 darf mit `DisplayReference` starten. Parser-Felder können später gefüllt werden.

### SourceReference

Eine Quelle.

Felder:

```text
Id
Title
SourceType
PublicationCode optional
IssueDate optional
Language
Url optional
LocalFilePath optional
AccessedAt optional
Summary
Comment
CreatedAt
UpdatedAt
```

Quellentypen:

- Book
- Workbook
- Article
- Watchtower
- Awake
- WolLink
- DailyText
- Talk
- Video
- PersonalNote
- ExternalHistoricalSource

### StudyNote

Eine Notiz.

Felder:

```text
Id
Title
NoteType
BodyMarkdown
CreatedAt
UpdatedAt
```

Notiztypen:

- Observation
- Question
- Application
- Reflection
- Argument
- Context
- HistoricalBackground
- TalkPoint
- OpenCheckPoint

### PersonalAction

Konkrete persönliche Anwendung oder nächster Schritt.

Felder:

```text
Id
Title
Description
Status
DueDate optional
RelatedGoalId optional
RelatedPrincipleId optional
CreatedAt
UpdatedAt
CompletedAt optional
```

### StudyProject

Langfristige Studienfrage.

Felder:

```text
Id
Title
GuidingQuestion
Description
Status
Priority
NextStep
InterimConclusion
CreatedAt
UpdatedAt
```

Beispiele:

- Was ist das Königreich?
- Wann wurde das Königreich aufgerichtet?
- Was bedeutet heilig?

### StudyQuestion

Teilfrage in einem Studienprojekt.

```text
Id
StudyProjectId
QuestionText
Status
Comment
SortOrder
```

### GlossaryTerm

Begriff.

```text
Id
Term
DisplayTitle
TermType
ShortDefinition
DetailedDefinition
ModernUsage
BiblicalUsage
CommonMisunderstandings
OriginalLanguageNote optional
Status
CreatedAt
UpdatedAt
```

### Curriculum

Lehrplan.

```text
Id
Title
Subtitle
Description
SourceId optional
Status
Language
CreatedAt
UpdatedAt
```

### CurriculumPart

Teil eines Lehrplans.

```text
Id
CurriculumId
Number
Title
Focus
SortOrder
```

### CurriculumLesson

Lektion.

```text
Id
CurriculumPartId
LessonNumber
Title
Summary
LearningGoal
Status
PlannedDate optional
CompletedDate optional
SortOrder
```

### TimelineEvent

Biblisches oder historisches Ereignis.

```text
Id
Title
EventType
DateLabel
StartYearSort optional
EndYearSort optional
DatingPrecision
DatingNote
LocationText optional
ShortSummary
DetailedDescription
InterpretationNote
ConfidenceLevel
ResearchStatus
CreatedAt
UpdatedAt
```

### ArchaeologicalFind

Archäologischer Fund.

```text
Id
Title
FindType
DateLabel
FindLocation
CurrentLocation optional
Description
RelevanceNote
ConfidenceLevel
OfficialUrl optional
SourceNote
CreatedAt
UpdatedAt
```

## Verknüpfungstabellen

Da viele Objekte miteinander verknüpft werden können, sind Verbindungstabellen notwendig.

Beispiele:

```text
GoalPrinciples
GoalTopics
GoalNotes

PrincipleTopics
PrincipleScriptures
PrincipleSources
PrincipleNotes

TopicScriptures
TopicSources
TopicNotes
TopicGlossaryTerms

SourceTopics
SourceScriptures
SourceNotes

StudyProjectTopics
StudyProjectScriptures
StudyProjectSources
StudyProjectNotes
StudyProjectPrinciples

CurriculumLessonTopics
CurriculumLessonScriptures
CurriculumLessonSources
CurriculumLessonNotes

TimelineEventScriptures
TimelineEventTopics
TimelineEventSources
TimelineEventFinds
```

## Wichtiges Designprinzip

Nicht jede Bibelstelle gehört absolut zu einem Thema. Entscheidend ist die konkrete Verwendung.

Daher braucht eine Verbindung wie `PrincipleScripture` eigene Felder:

```text
Id
PrincipleId
ScriptureReferenceId
Role
Comment
SortOrder
```

Beispiel:

```text
Römer 12:13 → Rolle: direkte Aufforderung → Kommentar: Gastfreundschaft ist Ausdruck praktischer Liebe.
```

## SQLite-Empfehlung

SQLite eignet sich gut für V1:

- lokal,
- robust,
- einfach zu sichern,
- gut testbar,
- später migrierbar.

Empfehlung:

- Datenbankdatei unter `%LOCALAPPDATA%\SASD-GmbH\BiblicalResearchNotebook\`.
- Backup als ZIP.
- Migrationen versionieren.
- Keine sensiblen Daten in Logs schreiben.

## V1-Vereinfachung

Für V1 können einige Felder optional bleiben:

- Bibelstellenparser erst später,
- Urtextfelder erst später,
- komplexe Quellenbewertung erst später,
- grafische Timeline erst später,
- Claims/Belege erst später.

Wichtig ist, dass die Grundstruktur nicht spätere Erweiterungen verhindert.
