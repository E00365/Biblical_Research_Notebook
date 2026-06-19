# 050 – Configurable Logging

## Ziel

Dieser Schritt führt eine einfache, lokale und konfigurierbare Logging-Grundlage ein.

## Grundentscheidung

Die Anwendung verwendet bewusst keine Cloud- oder Telemetrie-Funktion. Logging bleibt lokal.

Default-Verhalten:

- Logging ist aktiviert.
- Mindestlevel ist `Information`.
- Ausgabe erfolgt in die Konsole.
- Datei-Logging ist standardmäßig deaktiviert.
- Exception-Details werden standardmäßig nicht ausführlich geschrieben.

## Konfigurationsdatei

Beim ersten Start wird diese Datei angelegt:

```text
%LocalAppData%\SASD-GmbH\BiblicalResearchNotebook\config\logging.json
```

Beispiel:

```json
{
  "Enabled": true,
  "MinimumLevel": "Information",
  "EnableConsole": true,
  "EnableFile": false,
  "FilePath": null,
  "IncludeExceptionDetails": false
}
```

## Optionales Datei-Logging

Für lokale Fehlersuche kann Datei-Logging aktiviert werden:

```json
{
  "Enabled": true,
  "MinimumLevel": "Debug",
  "EnableConsole": true,
  "EnableFile": true,
  "FilePath": null,
  "IncludeExceptionDetails": false
}
```

Ohne expliziten `FilePath` schreibt die Anwendung nach:

```text
%LocalAppData%\SASD-GmbH\BiblicalResearchNotebook\logs\app.log
```

## Datenschutzregel

Logeinträge sollen technische Abläufe beschreiben, aber keine persönlichen Studieninhalte, Bibelnotizen, Reflexionen oder Quellenauszüge protokollieren.
