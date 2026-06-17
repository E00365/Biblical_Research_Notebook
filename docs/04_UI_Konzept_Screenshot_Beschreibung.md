# UI-Konzept und Screenshot-Beschreibung

## Zielbild

Der erzeugte Konzept-Screenshot zeigt eine Desktop-Anwendung mit ruhiger, heller Oberfläche, linkem Navigationsbereich, Ribbon/Toolbar, zentralem Dashboard, Detailansicht und rechter Kontextleiste.

Das Zielbild ist nicht die erste Version, sondern eher V1.1. Es zeigt, wie die Anwendung aussehen könnte, wenn der V1-Kern bereits steht.

![Konzept-Screenshot](assets/screenshot_concept.png)

## Grundlayout

Die Oberfläche besteht aus fünf Hauptbereichen:

```text
┌───────────────────────────────────────────────────────────────┐
│ Menü / Ribbon / Suche                                          │
├───────────────┬───────────────────────┬───────────────────────┤
│ Navigation    │ Dashboard / Liste      │ Detailansicht          │
│ links         │ Mitte links            │ Mitte rechts           │
├───────────────┴───────────────────────┼───────────────────────┤
│ Statuszeile                            │ Kontextleiste rechts   │
└────────────────────────────────────────┴───────────────────────┘
```

## Linke Navigation

Die Navigation ist thematisch gruppiert.

### Übersicht

- Dashboard
- Aktuelle Ziele
- Nächste Schritte
- Offene Fragen

### Meine Studien

- Themen
- Bibelstellen
- Grundsätze
- Quellen
- Notizen
- Studienprojekte

### Lehrplan

- Lehrpläne
- Lektionen

### Wissen

- Glossar
- Zeitstrahl
- Ereignisse & Funde

### Inhalte

- Vorträge
- Artikel
- eigene Dateien

### Verwaltung

- Suche
- Papierkorb

## Dashboard

Das Dashboard soll nicht als reine Statistikseite verstanden werden. Es ist der tägliche Einstieg in das persönliche Studienwerkzeug.

Es zeigt:

- aktuelle geistige Ziele,
- Fortschritt oder Bearbeitungsstand,
- nächste Schritte,
- offene Reflexionen,
- aktive Studienfragen,
- zuletzt bearbeitete Inhalte.

Wichtig: Der Ton bleibt ermunternd. Es werden keine negativen Bewertungen angezeigt.

## Detailansicht

Die Detailansicht zeigt ein ausgewähltes Objekt, z. B. einen Grundsatz.

Beispiel im Screenshot:

```text
Grundsatz: Gastfreundschaft ist eine praktische Form von Liebe
Themen: Gastfreundschaft, Liebe
Status: In Bearbeitung
Priorität: Mittel
```

Tabs:

- Übersicht
- Bibelstellen
- Quellen
- Notizen
- Anwendung
- Reflexion

## Rechte Kontextleiste

Die rechte Leiste zeigt kontextabhängige Informationen zum ausgewählten Objekt.

Im Beispiel:

- Bibelstellen
- Quellen
- Zeitstrahlauszug

Diese Leiste soll später helfen, beim Schreiben oder Nachdenken den Zusammenhang nicht zu verlieren.

## Ribbon / Toolbar

Der Screenshot zeigt eine Ribbon-artige Toolbar.

Mögliche Aktionen:

- Neues Ziel
- Neue Notiz
- Neue Bibelstelle
- Neue Quelle
- Neues Thema
- Neue Forschung
- Neue Lektion
- Neues Ereignis
- Speichern
- Rückgängig
- Dashboard
- Kalender
- Zeitstrahl
- Suche
- Einstellungen
- Backup

Für V0.x ist eine einfache Toolbar ausreichend. Das vollständige Ribbon ist V1.1.

## Wichtige UI-Prinzipien

### Ruhige Oberfläche

Die Anwendung soll nicht überladen wirken. Themen, Bibelstellen, Quellen und Notizen können komplex werden; daher muss die UI ruhig und strukturiert bleiben.

### Geistiger Fokus

Auf dem Startbildschirm sollen nicht zuerst Quellen oder Datenbanktabellen stehen, sondern geistige Ziele, nächste Schritte und Reflexion.

### Kontext statt Datenflut

Wenn ein Grundsatz ausgewählt ist, soll die UI genau die dazugehörigen Bibelstellen, Quellen, Notizen und Anwendungen anzeigen.

### Schrittweise Vertiefung

Der Nutzer soll zuerst eine einfache Notiz erfassen können. Weitere Details wie Quellenrolle, Datierung, Glossarbegriff oder Zeitstrahl sollen optional ergänzt werden.

## V0.x UI

Für die ersten Versionen reicht eine einfachere Oberfläche:

- linke Navigation,
- Listenansicht,
- Editorbereich,
- einfache Suchleiste,
- einfache Statuszeile.

## V1.1 UI

Der Screenshot-Stand wird für V1.1 angesetzt:

- Dashboard mit Karten,
- linke Navigation mit Gruppen,
- Detailansicht mit Tabs,
- rechte Kontextleiste,
- Ribbon/Toolbar,
- farbige Status- und Themen-Badges,
- Backup- und Suchhinweise.
