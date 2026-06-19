# Chronologie, Ereignisse und archäologische Funde

## Zweck

Das Modul „Chronologie & Evidenz“ verwaltet biblische Ereignisse, historische Ereignisse und archäologische Funde. Daraus sollen später Zeitstrahlen erzeugt werden können.

## Warum dieses Modul?

Viele biblische Themen sind mit Geschichte, Orten, Reichen, Herrschern und archäologischen Hinweisen verbunden.

Beispiele:

- Babylon,
- Cyrus,
- Jerusalem,
- Exil,
- Rückkehr aus dem Exil,
- römische Herrschaft,
- erste Christenversammlung,
- prophetische Zeiträume.

## Ereignistypen

| Typ | Beispiel |
|---|---|
| Biblisches Ereignis | David und Goliath, Daniel in der Löwengrube |
| Historisches Ereignis | Eroberung Babylons durch Cyrus |
| Politisches Ereignis | Herrschaft eines Reiches |
| Kulturelles Ereignis | religiöse oder gesellschaftliche Entwicklung |
| Archäologischer Hinweis | Fund einer Inschrift, Ruinen, Tontafeln |

## Ereignisfelder

```text
Titel
Ereignistyp
Datum als Anzeige
Sortierjahr
Datierungsart
Datierungsnotiz
Ort
Kurzbeschreibung
ausführliche Beschreibung
Faktennotiz
Deutungsnotiz
Verlässlichkeit
Forschungsstatus
verknüpfte Bibelstellen
verknüpfte Themen
verknüpfte Quellen
```

## Flexible Datierung

Biblische und historische Daten sind nicht immer exakt.

Unterstützte Datierungen:

- exakt,
- ungefähr,
- Zeitraum,
- berechnet,
- umstritten,
- traditionell,
- offen.

Beispiel:

```text
Datum: 539 v. u. Z.
Sortierjahr: -539
Datierung: historisch geprüft
```

## Archäologische Funde

Felder:

```text
Titel
Fundtyp
Datierung
Fundort
aktueller Aufbewahrungsort
Beschreibung
Relevanz für Bibelthema
Quellen
Unsicherheiten
verknüpfte Ereignisse
verknüpfte Bibelstellen
```

Beispiele:

- Kyros-Zylinder,
- Ruinen von Babylon,
- Inschriften,
- Tontafeln,
- Siegelabdrücke,
- Münzen.

## Trennung von Fakt und Deutung

Wichtig:

```text
Fakt: Babylon wurde 539 v. u. Z. von Cyrus erobert.
Quelle: historische oder religiöse Quelle.
Biblischer Bezug: Jesaja 44:27–45:2.
Deutung: Warum ist dieses Ereignis für das Thema Prophetie/Bibelvertrauen wichtig?
```

Die Anwendung soll Fakt, Quelle und persönliche Deutung getrennt speichern.

## Zeitstrahl

### V1.2: tabellarischer Zeitstrahl

```text
539 v. u. Z. | Eroberung Babylons durch Cyrus | Prophetie / Babylon
33 u. Z.     | Pfingsten                      | Christenversammlung
70 u. Z.     | Zerstörung Jerusalems          | Geschichte / Prophetie
```

### Export als Markdown

```markdown
# Zeitstrahl: Babylon und Persien

| Datum | Ereignis | Bibelstellen | Themen | Notizen |
|---|---|---|---|---|
| 539 v. u. Z. | Eroberung Babylons durch Cyrus | Jesaja 44:27–45:2 | Prophetie, Babylon | Historischer Bezugspunkt |
```

### V2: grafische Timeline

Später möglich:

- Zoomen,
- mehrere Spuren,
- Filter nach Thema,
- Klick auf Ereignis,
- Export als Bild/PDF.

## Verbindung zu Studienprojekten

Besonders wichtig für Themen wie:

- Wann wurde das Königreich aufgerichtet?
- Wie vertrauenswürdig sind biblische Prophezeiungen?
- Welche historischen Ereignisse sind für Babylon relevant?

## V1-Entscheidung

Historische Fakten können in V1 einfach erfasst werden. Das vollständige Ereignis-/Fundmodul wird für V1.2 empfohlen.
