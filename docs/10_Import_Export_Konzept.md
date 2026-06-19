# Import- und Exportkonzept

## Ziel

Die Anwendung soll keine Datensackgasse sein. Eigene Inhalte müssen exportierbar, sicherbar und später weiterverwendbar sein.

## Grundprinzip

Exportiert werden vor allem:

- eigene Notizen,
- eigene Zusammenfassungen,
- eigene Reflexionen,
- Quellenangaben,
- Bibelstellenreferenzen,
- Verknüpfungen,
- Statusinformationen.

Nicht Ziel ist das massenhafte Exportieren fremder Publikationstexte.

## Markdown-Export

Markdown ist der wichtigste Basisexport.

### Exportstruktur V1

```text
export/
├── Geistige_Ziele/
├── Grundsaetze/
├── Themen/
├── Bibelstellen/
├── Quellen/
├── Studienprojekte/
├── Lehrplaene/
└── Glossar/
```

### Beispiel: Grundsatz

```markdown
# Gastfreundschaft ist eine praktische Form von Liebe

## Status

In Bearbeitung

## Themen

- Gastfreundschaft
- Liebe

## Was lerne ich über Jehova?

Jehova sieht die Bedürfnisse anderer und handelt großzügig.

## Bibelstellen

- Römer 12:13 – direkte Aufforderung
- Hebräer 13:2 – Beispiel und Ermunterung
- Jesaja 58:7-9 – praktische Hilfe

## Persönliche Anwendung

Ich möchte diese Woche eine konkrete Person identifizieren, die ich ermuntern oder unterstützen kann.

## Quellen

- Arbeitsheft Mai/Juni 2026, Woche 4.–10. Mai
- WOL-Link: ...
```

## Obsidian-Export

Obsidian eignet sich gut, weil es Markdown-Dateien und interne Wiki-Links nutzt.

### Empfohlene Struktur

```text
ObsidianVault/
├── Geistige Ziele/
├── Grundsätze/
├── Themen/
├── Bibelstellen/
├── Quellen/
├── Studienprojekte/
├── Lehrpläne/
├── Glossar/
└── Chronologie/
```

### Wiki-Links

Optional können Links erzeugt werden:

```markdown
Themen: [[Liebe]], [[Gastfreundschaft]]
Bibelstellen: [[Römer 12:13]], [[Jesaja 58:7-9]]
```

### YAML Frontmatter

Optional:

```yaml
---
type: grundsatz
status: in-bearbeitung
themen:
  - Liebe
  - Gastfreundschaft
created: 2026-06-17
---
```

## DokuWiki-Export

DokuWiki ist sinnvoll für spätere SASD-interne Dokumentation, aber nicht V1-Pflicht.

Herausforderung:

- DokuWiki verwendet eigene Syntax.
- Namensräume müssen sauber geplant werden.

Mögliche Struktur:

```text
geistige_ziele:mehr_liebe_praktisch_zeigen
grundsaetze:gastfreundschaft_ist_liebe
bibelstellen:roemer_12_13
themen:liebe
```

## Backup

Backup ist kein Export für Lesbarkeit, sondern eine Sicherung.

### ZIP-Struktur

```text
backup_2026-06-17T1845.zip
├── manifest.json
├── database.sqlite
├── exports/
│   └── markdown-preview/
└── attachments/
```

### Manifest

```json
{
  "application": "SASD Biblical Research Notebook",
  "backupVersion": "1",
  "createdAt": "2026-06-17T18:45:00",
  "databaseSchemaVersion": 1
}
```

## Import

Für V1 ist Import weniger wichtig als Export und Backup.

Mögliche spätere Importe:

- Markdown-Ordner,
- Obsidian-Vault-Ausschnitt,
- CSV für Bibelstellen,
- JSON-Backup,
- manuelle Quellenliste.

## WOL-Link-Assistent

Ein späterer Assistent könnte bei Online-Links helfen:

- URL einfügen,
- Titel manuell oder halbautomatisch übernehmen,
- Quellentyp setzen,
- Abrufdatum speichern,
- Themen zuordnen,
- eigene Zusammenfassung schreiben.

Kein Massendownload.

## Export-Priorität

| Export | Priorität |
|---|---|
| Backup ZIP | V0.4 Muss |
| Markdown-Export | V1.0 Muss |
| Obsidian-Export | V1.0/V1.1 Soll |
| DokuWiki-Export | V2 Soll |
| PDF/Word-Export | V2 Kann |
| HTML-Export | V2 Kann |
