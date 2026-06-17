# Architektur und Entwicklungsleitlinien

## Zielarchitektur

Empfohlene technische Grundlage:

```text
SASD.BiblicalResearchNotebook.sln
├── src/
│   ├── SASD.BiblicalResearchNotebook.Domain
│   ├── SASD.BiblicalResearchNotebook.Application
│   ├── SASD.BiblicalResearchNotebook.Infrastructure
│   └── SASD.BiblicalResearchNotebook.App
└── tests/
    ├── SASD.BiblicalResearchNotebook.Domain.Tests
    ├── SASD.BiblicalResearchNotebook.Application.Tests
    └── SASD.BiblicalResearchNotebook.Infrastructure.Tests
```

## Schichten

### Domain

Enthält reine Fachobjekte und einfache Fachlogik.

Beispiele:

- SpiritualGoal
- BiblicalPrinciple
- Topic
- ScriptureReference
- SourceReference
- StudyProject
- GlossaryTerm
- TimelineEvent

Keine UI, keine Datenbankzugriffe.

### Application

Enthält Anwendungslogik und Services.

Beispiele:

- SpiritualGoalService
- PrincipleService
- TopicService
- ScriptureService
- SourceService
- DashboardService
- BackupService
- ExportService

### Infrastructure

Enthält technische Speicherung und externe Details.

Beispiele:

- SQLite-Repositories
- Datenbankmigrationen
- Dateiablage
- Backup/Restore
- Markdown-Export

### App / UI

WPF oder WinForms.

Aufgaben:

- Navigation,
- Listen,
- Editoren,
- Dashboard,
- Dialoge,
- Validierungshinweise,
- Nutzerinteraktion.

Keine komplexe Fachlogik in der UI.

## Entwicklungsprinzipien

### Kleine Klassen

Klassen sollen verständlich und überschaubar bleiben.

### Keine Geschäftslogik in der UI

UI ruft Services auf. Services verwenden Repositories. Fachentscheidungen liegen nicht in Button-Click-Handlern.

### Lokal-first

Die Anwendung funktioniert vollständig ohne Internet.

### Keine Telemetrie

Es werden keine Nutzungsdaten übertragen.

### Keine stillen Datenverluste

Löschungen sollen entweder bestätigt werden oder zunächst archivieren. Backups sind früh vorzusehen.

### Keine Massenspeicherung fremder Inhalte

Die App speichert primär eigene Notizen und Quellenverweise.

### Tests für Kernlogik

Mindestens testen:

- Statusübergänge,
- Verknüpfungen,
- Speicherung/Laden,
- Backup-Validierung,
- Exportstruktur,
- Suchlogik.

## Commit-Stil

Empfohlene Commit-Messages:

```text
feat(domain): add spiritual goal model
feat(app): add spiritual goal editor
feat(storage): persist biblical principles
fix(ui): improve validation message for empty title
docs: add roadmap for spiritual development workflow
test(domain): add principle scripture linking tests
```

## Dokumentationsstil

Alle wichtigen fachlichen Entscheidungen sollen in Markdown dokumentiert werden.

Empfohlene Ordner:

```text
docs/
├── concept/
├── architecture/
├── roadmap/
├── phases/
├── user-guide/
└── decisions/
```

## Logging

Logs dürfen keine sensiblen persönlichen Studiennotizen enthalten.

Erlaubt:

- Start/Ende der Anwendung,
- technische Fehler,
- Datenbankmigrationen,
- Backup-Erfolg/Fehler.

Nicht in Logs:

- vollständige Notizinhalte,
- persönliche Reflexionen,
- private Kommentare.

## Backup-Konzept

Früh einbauen:

- manuelles Backup,
- ZIP-Datei,
- Datenbankdatei,
- Manifest,
- Version,
- Erstellungsdatum.

Später:

- Restore-Dialog,
- automatische Backup-Erinnerung,
- Export in Markdown.

## Fehlerbehandlung

Fehler sollen verständlich sein.

Nicht:

```text
Unhandled exception: SqliteException 19
```

Sondern:

```text
Der Eintrag konnte nicht gespeichert werden. Bitte prüfe, ob ein Titel eingetragen ist. Technische Details wurden im Log vermerkt.
```

## UI-Leitlinien

- ruhiges Layout,
- klare Gruppierung,
- keine überladenen Masken,
- zuerst einfache Erfassung,
- Details optional aufklappbar,
- Statusanzeigen ermunternd formulieren,
- klare Suchfunktion.

## Datenmigration

Die Datenbank erhält eine Schema-Version. Änderungen werden über Migrationen durchgeführt.

## Spätere Erweiterbarkeit

Die Architektur soll spätere Module erlauben:

- Obsidian-Export,
- DokuWiki-Export,
- Timeline,
- Glossar-Erweiterung,
- Vortragsmodul,
- Artikelmodul,
- Import-Assistenten.
