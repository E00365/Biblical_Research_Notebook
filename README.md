# SASD Biblical Research Notebook

> Local-first Studiennotizbuch für geistige Entwicklung und Bibelforschung: biblische Grundsätze, Bibelstellen, Quellen, Lehrpläne, Glossar, Ereignisse, Funde und persönliche Reflexionen strukturiert verwalten.

Das **SASD Biblical Research Notebook** ist als lokal arbeitende Desktop-Anwendung geplant. Im Mittelpunkt steht nicht zuerst eine kalte Forschungsdatenbank, sondern die persönliche geistige Entwicklung: biblische Grundsätze erkennen, Bibelstellen im Kontext erfassen, Quellen nachvollziehbar dokumentieren, eigene Reflexionen festhalten und daraus konkrete nächste Schritte ableiten.

![Dashboard-Konzept: SASD Biblical Research Notebook](assets/screenshots/dashboard-concept-v0-1.png)

## Projektstatus

Dieses Repository ist zunächst als **Konzept-, Planungs- und Dokumentationsrepository** vorbereitet. Die Umsetzung der Anwendung ist noch nicht enthalten. Die Dokumentation beschreibt Zielbild, Roadmap, Scope, Datenmodell, UI-Konzept und erste Abnahmekriterien.

## Produktidee

Die Anwendung soll dabei helfen, Informationen aus persönlichem Bibelstudium, Lehrplänen, WOL-/JW.org-Links, Arbeitsheften, Artikeln, Vorträgen und eigenen Recherchen strukturiert zu sammeln und miteinander zu verknüpfen.

Der Fokus liegt auf folgenden Fragen:

- Was lerne ich über Jehova?
- Welchen biblischen Grundsatz erkenne ich?
- Welche Bibelstellen stützen diesen Gedanken?
- Welche Quelle oder Lektion gehört dazu?
- Welche persönliche Anwendung ergibt sich daraus?
- Welche offenen Fragen oder nächsten Schritte möchte ich weiterverfolgen?

## Geplante Kernmodule

- **Geistige Entwicklung**: Ziele, Grundsätze, persönliche Anwendung, Reflexion, nächste Schritte
- **Themen & Bibelstellen**: Themenbaum, Bibelstellen, Kontext, Rollen und Kommentare
- **Quellen & Links**: Bücher, Arbeitshefte, WOL-/JW.org-Links, Artikel, Vorträge, Videos
- **Studienprojekte**: langfristige Forschungsfragen wie „Was ist das Königreich?“
- **Lehrpläne & Kurse**: Lektionen, Fortschritt, offene Fragen, Wiederholung
- **Glossar & Begriffsarbeit**: biblische Begriffe, Urtextbezug, heutige Umgangssprache, Missverständnisse
- **Chronologie & Evidenz**: biblische/historische Ereignisse, archäologische Funde, Zeitstrahlen
- **Import/Export**: Markdown, Obsidian-kompatibler Export, spätere DokuWiki-Option
- **Datenschutz**: local-first, keine Cloud-Pflicht, keine Telemetrie, Backup/Restore

## Screenshot / Zielbild

Der Screenshot in `assets/screenshots/dashboard-concept-v0-1.png` ist ein **UI-Konzeptbild**. Er zeigt den gewünschten Zielzustand für eine spätere Version mit Dashboard, Navigationsleiste, geistigen Zielen, Grundsätzen, Bibelstellen, Quellen und Zeitstrahl-Auszug.

## Dokumentation

Die wichtigste Projektdokumentation liegt im Ordner [`docs/`](docs/):

| Datei | Inhalt |
|---|---|
| `00_Produktvision.md` | Produktvision und geistige Hauptausrichtung |
| `01_Lastenheft_v0_2.md` | fachliches Lastenheft |
| `02_Roadmap_und_Releaseplan.md` | Versionen, Meilensteine und Commit-Schätzung |
| `03_Feature_Scope_Matrix.md` | Feature-Priorisierung und Abgrenzung |
| `04_UI_Konzept_Screenshot_Beschreibung.md` | Beschreibung des UI-Zielbilds |
| `05_Datenmodell_Konzept.md` | fachliches Datenmodell |
| `06_Architektur_Entwicklungsleitlinien.md` | Architektur- und Entwicklungsregeln |
| `07_Backlog_Commit_Plan.md` | erster Commit- und Backlog-Plan |
| `08_Abnahmekriterien.md` | Abnahmekriterien für frühe Versionen |
| `09_Risiken_Nichtziele_Offene_Fragen.md` | Risiken, Nicht-Ziele und offene Entscheidungen |
| `10_Import_Export_Konzept.md` | Import-/Export- und Backup-Ideen |
| `11_Beispieldaten_und_Workflows.md` | Beispielworkflows |
| `12_Glossar_und_Begriffsarbeit.md` | Glossar- und Wortstudienmodul |
| `13_Lehrplan_und_Kursmodul.md` | Lehrplan-/Kursmodul |
| `14_Chronologie_Ereignisse_Funde.md` | Chronologie, Ereignisse und archäologische Funde |

## Vorläufige Roadmap

### V0.1 – Projektfundament

- Solution- und Projektstruktur
- lokale Datenhaltung vorbereiten
- erste Domainmodelle
- README und Entwicklernotizen

### V0.2 – Geistige Ziele und Grundsätze

- geistige Ziele erfassen
- biblische Grundsätze erfassen
- persönliche Anwendung und Reflexion
- nächste Schritte verwalten

### V0.3 – Erste produktive Erfassung

- Themen
- Bibelstellen
- Quellen/WOL-Links
- Markdown-Notizen
- einfache Suche

### V0.4 – Stabilisierung

- Dashboard
- Backup/Restore
- Filter
- Validierung
- Export als Markdown

### V1.0 – Produktiver Kern

- Lehrplanmodul einfach
- Studienprojekte
- bessere Suche
- Obsidian-kompatibler Export
- Dokumentation und Abnahmekriterien stabilisieren

### V1.1 – Zielbild aus dem Screenshot

- modernere Oberfläche
- Seitenleisten für Bibelstellen, Quellen und Zeitstrahl
- bessere Detailansicht mit Tabs
- UI-Feinschliff

## Nicht-Ziele der ersten Version

Die Anwendung soll in V1 ausdrücklich **nicht**:

- JW Library ersetzen
- WOL/JW.org spiegeln oder massenhaft herunterladen
- urheberrechtlich geschützte Publikationen kopieren oder nachveröffentlichen
- Cloud-Sync erzwingen
- KI-generierte Lehraussagen als Autorität verwenden
- komplette Urtext-/Interlinear-Software nachbauen
- ein öffentliches Publishing-System sein

## Lokaler Start

Aktuell enthält das Repository noch keinen Quellcode. Nach dem Entpacken kann der Inhalt direkt als initialer Dokumentationsstand committet werden:

```bash
git init
git add .
git commit -m "docs: add initial project documentation"
```

## Hinweise zu Quellen und Rechtlichem

Die Anwendung soll Quellen, Bibelstellen, Links und eigene Notizen verwalten. Sie soll keine vollständigen fremden Publikationen replizieren. Für WOL-/JW.org-Inhalte sind bevorzugt Links, Quellenangaben, eigene Zusammenfassungen und persönliche Kommentare vorgesehen.

## Lizenz

Noch keine Lizenz festgelegt. Vor einer öffentlichen Open-Source-Veröffentlichung sollte bewusst entschieden werden, ob und unter welcher Lizenz der Quellcode veröffentlicht wird.


## Erster Code-Stand

Der erste Code-Commit enthält eine .NET/WPF-Basis mit Schichtenstruktur:

```text
src/
  Sasd.BiblicalResearchNotebook.Domain
  Sasd.BiblicalResearchNotebook.Application
  Sasd.BiblicalResearchNotebook.Infrastructure
  Sasd.BiblicalResearchNotebook.App
tests/
  Sasd.BiblicalResearchNotebook.Tests
```

Build und Tests auf Windows:

```powershell
.\scripts\build.ps1
```

App starten:

```powershell
.\scripts\run-app.ps1
```

Die App speichert den ersten Arbeitsbereich lokal unter:

```text
%LocalAppData%\SASD-GmbH\BiblicalResearchNotebook\data\workspace.json
```

Der erste Code-Stand ist bewusst klein gehalten: geistige Ziele, biblische Grundsätze, Bibelstellen, Quellen und Notizen werden als Grundlage für die spätere Entwicklung eingeführt.
