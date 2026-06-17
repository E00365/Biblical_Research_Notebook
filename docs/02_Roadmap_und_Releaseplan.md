# Roadmap und Releaseplan

## Grundentscheidung

Die Entwicklung wird so geplant, dass möglichst früh ein persönlich nutzbares Produkt entsteht. Der Screenshot-Stand mit Dashboard, Panels, Ribbon und mehreren Modulen ist ein gutes Zielbild, aber nicht der Startpunkt.

Die erste produktive Version soll nicht perfekt aussehen, sondern zuverlässig helfen:

```text
Geistiges Ziel → Grundsatz → Bibelstellen → Quellen → Anwendung → Reflexion → Suche → Backup
```

## Commit-Schätzung im Überblick

| Zielstand | Beschreibung | Realistische Commit-Zahl |
|---|---|---:|
| V0.1 | Projektfundament | 10–15 |
| V0.2 | Geistige Ziele und Grundsätze | 25–40 gesamt |
| V0.3 | Bibelstellen, Quellen, Notizen | 45–65 gesamt |
| V0.4 | Dashboard einfach, Suche, Backup | 70–95 gesamt |
| V1.0 | Lehrplan einfach, Export, Stabilisierung | 95–125 gesamt |
| V1.1 | UI nahe Screenshot | 130–160 gesamt |
| V1.2 | Chronologie/Ereignisse/Funde einfach | 150–190 gesamt |
| V2.0 | Semiprofessionelle Forschung | 180–240+ gesamt |

## V0.1 – Projektfundament

### Ziel

Eine saubere technische Grundlage, auf der alle späteren Module aufgebaut werden können.

### Enthalten

- Solution und Projektstruktur
- Domain/Application/Infrastructure/UI-Trennung
- lokale SQLite-Grundlage
- erste Repositories
- erste Tests
- README und Entwicklernotizen

### Nicht enthalten

- vollständige UI
- Import/Export
- Lehrplan
- Timeline
- Glossar

### Commit-Schätzung

10–15 Commits

## V0.2 – Geistige Ziele und Grundsätze

### Ziel

Der geistliche Kern wird erfasst.

### Enthalten

- geistige Ziele
- biblische Grundsätze
- persönliche Anwendung
- nächste Schritte
- Reflexionsnotizen
- Status und Priorität
- einfache UI-Listen und Editoren

### Commit-Schätzung

25–40 Commits gesamt

### Nutzen

Ab hier sieht man den eigentlichen Charakter des Programms.

## V0.3 – Bibelstellen, Quellen und Notizen

### Ziel

Geistige Ziele und Grundsätze werden mit Bibelstellen, Themen, Quellen und eigenen Notizen verbunden.

### Enthalten

- Themen
- einfache Themenhierarchie
- Bibelstellenreferenzen
- Bibelstellenrollen
- Quellen und WOL-/Weblinks
- Markdown-Notizen
- einfache Verknüpfungen

### Commit-Schätzung

45–65 Commits gesamt

### Erste produktive Nutzung

Ab V0.3 kann der Nutzer anfangen, echte Inhalte zu erfassen.

## V0.4 – Dashboard, Suche und Backup

### Ziel

Die Anwendung wird alltagstauglich.

### Enthalten

- Dashboard mit aktuellen geistigen Zielen
- nächste Schritte
- offene Reflexionen
- aktive Studienfragen
- einfache Suche
- Filter
- Backup als ZIP
- Restore-Vorbereitung

### Commit-Schätzung

70–95 Commits gesamt

### Produktivität

Ab V0.4 sollte die App regelmäßig nutzbar sein.

## V1.0 – Produktiver Kern

### Ziel

Eine runde erste Version, die stabil genug für den persönlichen Alltag ist.

### Enthalten

- alle V0.4-Funktionen
- einfache Lehrplanverwaltung
- einfache Studienprojekte
- Markdown-Export
- Obsidian-Grundexport
- Validierung
- Fehlermeldungen
- grundlegende Dokumentation
- Testdaten

### Commit-Schätzung

95–125 Commits gesamt

### V1.0-Kriterium

Der Nutzer kann geistige Ziele, Grundsätze, Bibelstellen, Quellen, Lehrplanlektionen und Studienprojekte zuverlässig erfassen, suchen, sichern und exportieren.

## V1.1 – UI nahe Screenshot

### Ziel

Die Anwendung sieht professioneller aus und fühlt sich wie ein echtes Arbeitswerkzeug an.

### Enthalten

- linke Hauptnavigation
- Ribbon oder moderne Toolbar
- Dashboard mit Karten
- Detailansicht mit Tabs
- rechte Kontextleisten für Bibelstellen, Quellen und Zeitstrahlauszug
- Statusfarben und Badges
- gespeicherte Fensteraufteilung
- Suchfeld im Hauptfenster
- UI-Feinschliff

### Commit-Schätzung

130–160 Commits gesamt

## V1.2 – Chronologie, Ereignisse und Funde einfach

### Ziel

Historische und biblische Ereignisse sowie archäologische Funde werden strukturiert erfassbar.

### Enthalten

- Ereignisse
- archäologische Funde einfach
- flexible Datierung
- Verknüpfung mit Themen, Bibelstellen und Quellen
- tabellarischer Zeitstrahl
- Markdown-Zeitstrahl

### Commit-Schätzung

150–190 Commits gesamt

## V2.0 – Semiprofessionelle Forschungsumgebung

### Ziel

Die Anwendung wird deutlich forschungsstärker.

### Enthalten

- erweitertes Glossar
- Urtextfelder
- Artikelmodul
- Vortragsmodul
- erweiterte Quellenbewertung
- Claims/Belege/Schlussfolgerungen
- grafische Timeline
- DokuWiki-Export
- HTML/PDF/DOCX-Export
- gespeicherte Suchabfragen
- Graphansicht

### Commit-Schätzung

180–240+ Commits gesamt

## Was bewusst nach hinten geschoben wird

Diese Funktionen blockieren V1 nicht:

- grafische Timeline,
- automatischer WOL-Import,
- PDF-Annotation,
- DokuWiki-Export,
- Urtextsuche,
- Strong-Nummern,
- Interlinearansicht,
- mobile App,
- Cloud-Synchronisation,
- Mehrbenutzerbetrieb,
- KI-Analyse.

## Empfehlung

Die Entwicklung sollte zunächst auf V0.4 zielen. Das ist der erste Punkt, an dem das Programm für den Nutzer wirklich nützlich wird.

Danach kann V1.0 als stabile persönliche Arbeitsversion gebaut werden. Der Screenshot-Stand ist realistisch für V1.1.
