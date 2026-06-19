# Abnahmekriterien

## Zweck

Dieses Dokument beschreibt, woran erkennbar ist, dass eine Version fachlich nutzbar ist.

## Abnahme V0.2 – Geistige Ziele und Grundsätze

V0.2 ist abnahmefähig, wenn:

- die Anwendung startet,
- eine lokale Datenbank anlegt,
- geistige Ziele erstellt, bearbeitet und gespeichert werden können,
- biblische Grundsätze erstellt, bearbeitet und gespeichert werden können,
- ein Ziel mit einem Grundsatz verknüpft werden kann,
- persönliche Anwendung und Reflexion gespeichert werden können,
- Daten nach Neustart erhalten bleiben,
- Validierungsfehler verständlich angezeigt werden.

### Testszenario

```text
1. Neues Ziel „Mehr Liebe praktisch zeigen“ anlegen.
2. Grundsatz „Gastfreundschaft ist eine praktische Form von Liebe“ anlegen.
3. Ziel mit Grundsatz verknüpfen.
4. Persönliche Anwendung eintragen.
5. Reflexionsnotiz eintragen.
6. Anwendung schließen und neu starten.
7. Prüfen, ob alle Daten vorhanden sind.
```

## Abnahme V0.3 – Inhalte erfassen

V0.3 ist abnahmefähig, wenn zusätzlich:

- Themen erfasst werden können,
- ein Thema als Oberthema/Unterthema angeordnet werden kann,
- Bibelstellenreferenzen erfasst werden können,
- Bibelstellen mit Grundsätzen und Themen verknüpft werden können,
- eine Rolle für Bibelstellen angegeben werden kann,
- Quellen und WOL-/Weblinks erfasst werden können,
- Quellen mit Grundsätzen oder Themen verknüpft werden können,
- Markdown-Notizen erfasst werden können.

### Testszenario

```text
1. Thema „Liebe“ anlegen.
2. Thema „Gastfreundschaft“ als Unterthema anlegen.
3. Bibelstelle „Römer 12:13“ erfassen.
4. Bibelstelle mit Grundsatz verbinden, Rolle „direkte Aufforderung“.
5. WOL-Link als Quelle erfassen.
6. Quelle mit Grundsatz verbinden.
7. Markdown-Notiz ergänzen.
8. Anwendung neu starten und Daten prüfen.
```

## Abnahme V0.4 – Erste produktive Nutzung

V0.4 ist abnahmefähig, wenn zusätzlich:

- ein Dashboard aktuelle Ziele anzeigt,
- nächste Schritte angezeigt werden,
- offene Reflexionen angezeigt werden,
- aktive Studienfragen angezeigt werden,
- einfache Suche funktioniert,
- Filter nach Status oder Typ funktionieren,
- ein manuelles Backup erzeugt werden kann,
- ein Markdown-Export mindestens für Ziele und Grundsätze möglich ist.

### Produktivitäts-Szenario

```text
Der Nutzer legt ein geistiges Ziel, einen Grundsatz, zwei Bibelstellen, eine Quelle, eine persönliche Anwendung und eine Reflexion an. Danach findet er den Eintrag über die Suche wieder und erstellt ein Backup.
```

Wenn dieses Szenario zuverlässig funktioniert, ist die Anwendung erstmals produktiv nutzbar.

## Abnahme V1.0 – Produktiver Kern

V1.0 ist abnahmefähig, wenn zusätzlich:

- Studienprojekte mit Leitfrage und Teilfragen möglich sind,
- Lehrpläne mit Teilen und Lektionen möglich sind,
- Lektionen mit Themen, Bibelstellen und Quellen verknüpft werden können,
- einfache Glossarbegriffe erfasst werden können,
- Obsidian-kompatibler Export vorbereitet oder verfügbar ist,
- Backup und Restore validiert sind,
- alle Kernfunktionen dokumentiert sind,
- Testdaten vorhanden sind,
- wichtige Services automatisierte Tests haben.

## Abnahme V1.1 – Screenshot-nahe Oberfläche

V1.1 ist abnahmefähig, wenn:

- linke Navigation nach Bereichen gruppiert ist,
- Dashboard mit Karten funktioniert,
- Detailansicht mit Tabs verfügbar ist,
- rechte Kontextleiste Bibelstellen, Quellen und optional Zeitstrahlauszug zeigt,
- Toolbar/Ribbon die wichtigsten Aktionen anbietet,
- UI bei Fenstergrößenänderung stabil bleibt,
- Farb- und Statuskennzeichnungen konsistent sind,
- die App nicht wie ein Prototyp wirkt.

## Qualitätskriterien über alle Versionen

- Kein stiller Datenverlust.
- Verständliche Fehlermeldungen.
- Keine sensiblen Notizinhalte in Logs.
- Backup früh und regelmäßig möglich.
- Export bleibt lesbar.
- UI bleibt ruhig und nicht beschämend.
- Funktionen dienen dem Hauptziel geistiger Entwicklung.
