# Erster Code-Commit

## Ziel

Dieser Commit legt die technische Basis für das **SASD Biblical Research Notebook** an.
Der Schwerpunkt liegt bewusst auf der geistigen Entwicklung:

- geistige Ziele
- biblische Grundsätze
- persönliche Anwendung
- Reflexion
- Bibelstellen mit Rolle und Kommentar
- Quellen und erste Notizen

Die App ist noch keine vollständige Forschungsdatenbank. Sie ist ein erster, lauffähiger Projektstand mit sauberer Schichtenstruktur.

## Enthaltene Projekte

| Projekt | Zweck |
|---|---|
| `Sasd.BiblicalResearchNotebook.Domain` | Fachmodell: Ziele, Grundsätze, Quellen, Notizen, Bibelstellen |
| `Sasd.BiblicalResearchNotebook.Application` | Anwendungslogik, Workspace-Service, Dashboard-Service, Seed-Daten |
| `Sasd.BiblicalResearchNotebook.Infrastructure` | JSON-Speicherung in LocalAppData |
| `Sasd.BiblicalResearchNotebook.App` | WPF-Oberfläche für den ersten Arbeitsstand |
| `Sasd.BiblicalResearchNotebook.Tests` | xUnit-Tests für Domain, Services und JSON-Speicherung |

## Lokale Datenablage

Der erste Prototyp speichert die Arbeitsdaten als JSON-Datei unter:

```text
%LocalAppData%\SASD-GmbH\BiblicalResearchNotebook\data\workspace.json
```

Das ist bewusst einfach gehalten. Eine spätere Migration zu SQLite ist vorbereitet, aber noch nicht umgesetzt.

## Build und Test

Auf Windows im Repository-Root:

```powershell
.\scripts\build.ps1
```

App starten:

```powershell
.\scripts\run-app.ps1
```

Oder direkt:

```powershell
dotnet run --project .\src\Sasd.BiblicalResearchNotebook.App\Sasd.BiblicalResearchNotebook.App.csproj
```

## Commit-Vorschlag

```text
feat: add initial spiritual development application shell
```

## Nächste sinnvolle Commits

1. Bearbeitbare Detailformulare für geistige Ziele ergänzen
2. Bearbeitbare Detailformulare für biblische Grundsätze ergänzen
3. Themen als eigene Entität aus den aktuellen Tags herauslösen
4. Einfache Suche tatsächlich filtern lassen
5. Backup-Export als ZIP ergänzen
6. Erste Lehrplan-Entitäten vorbereiten
