# Risiken, Nicht-Ziele und offene Fragen

## Zentrale Risiken

### 1. Zu großer Umfang

Das größte Projektrisiko ist, zu viele Funktionen zu früh umzusetzen.

Gegenmaßnahme:

- V0.4 als erstes Nutzbarkeitsziel.
- V1.0 als stabiler Kern.
- Timeline, Urtext, Vorträge und DokuWiki erst später.

### 2. Forschung verdrängt geistige Entwicklung

Die Anwendung könnte zu einer reinen Wissensdatenbank werden.

Gegenmaßnahme:

- Dashboard beginnt mit geistigen Zielen.
- Grundsätze und persönliche Anwendung sind Kernobjekte.
- Forschung wird mit Zielen und Grundsätzen verknüpft.

### 3. Rechtliche Probleme durch fremde Inhalte

Das vollständige Kopieren fremder Publikationen kann rechtlich problematisch sein.

Gegenmaßnahme:

- Quellenverweise statt Kopien.
- Eigene Zusammenfassungen und Kommentare.
- Kurze Zitate nur sparsam und mit Quelle.
- Keine Massendownloads.

### 4. Datenverlust

Persönliche Studiennotizen können sehr wertvoll werden.

Gegenmaßnahme:

- SQLite sauber verwalten.
- Backup früh einbauen.
- Restore validieren.
- Export in Markdown.

### 5. UI wird überladen

Viele Module können die Oberfläche unübersichtlich machen.

Gegenmaßnahme:

- Start mit einfachen Listen und Editoren.
- Details optional.
- Dashboard auf aktuelle Aufgaben fokussieren.

### 6. Theologische oder persönliche Überforderung

Die App darf nicht das Gefühl erzeugen, der Nutzer müsse ständig Ziele erfüllen.

Gegenmaßnahme:

- Ermunternde Formulierungen.
- Status „erneut betrachten“ statt „gescheitert“.
- Keine Punktebewertung.

## Bewusste Nicht-Ziele für V1

Die folgenden Funktionen werden in V1 bewusst nicht umgesetzt:

- JW Library nachbauen,
- WOL spiegeln,
- automatische Massenimporte,
- vollständige Medienverwaltung,
- geschützte Bibeltexte lokal speichern,
- Cloud-Sync,
- mobile App,
- Mehrbenutzerbetrieb,
- KI als Lehrautorität,
- komplexe Urtextanalyse,
- grafische Timeline,
- DokuWiki-Export als Muss,
- PDF-Annotator.

## Spätere Optionen

Später denkbar:

- Obsidian-Export verbessert,
- DokuWiki-Export,
- Vortragsmodul,
- Wachturm-Artikelmodul,
- ausführliches Glossar,
- Urtextfelder,
- Strong-Nummern,
- grafische Timeline,
- Kartenansicht,
- Zotero-Anbindung,
- SWORD-Anbindung für freie Bibeltexte.

## Offene Fragen

### Technische Fragen

- WPF oder Windows Forms?
- SQLite direkt, EF Core oder Micro-ORM?
- Markdown-Editor-Komponente oder einfache Textbox in V1?
- Wie früh soll Restore voll umgesetzt werden?

### Fachliche Fragen

- Welche Statuswerte sind geistlich passend und nicht beschämend?
- Wie detailliert soll die Lehrplanstruktur in V1 sein?
- Welche Bibelstellenrollen werden wirklich gebraucht?
- Wie viele Quellentypen sind in V1 nötig?

### Exportfragen

- Soll Obsidian-Export pro Objekt eine eigene Datei erzeugen?
- Welche Dateinamenkonvention?
- Sollen `[[Wiki Links]]` verwendet werden?
- Soll DokuWiki-Syntax direkt erzeugt werden oder über Markdown-Umwandlung?

### Datenschutzfragen

- Soll die Datenbank in V1 optional verschlüsselt werden?
- Wo werden Backups abgelegt?
- Soll es eine Warnung geben, wenn Backups lange fehlen?

## Entscheidung für jetzt

Für den Start werden folgende Entscheidungen empfohlen:

- WPF oder WinForms lokal.
- SQLite.
- Keine Cloud.
- Markdown als Notizformat.
- geistige Entwicklung als erstes Modul.
- Backup bis V0.4.
- Obsidian-Export bis V1.0/V1.1.
- DokuWiki später.
