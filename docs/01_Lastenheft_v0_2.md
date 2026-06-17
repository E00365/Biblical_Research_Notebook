# Lastenheft v0.2 – SASD Biblical Research Notebook

## 1. Einleitung

Dieses Lastenheft beschreibt die fachlichen Anforderungen an das geplante **SASD Biblical Research Notebook**. Es ersetzt die bisherige rein forschungsorientierte Sicht durch eine stärker geistlich-praktische Ausrichtung.

Die Anwendung soll zuerst dabei helfen, geistige Entwicklung zu dokumentieren und zu unterstützen. Forschungsfunktionen bleiben wichtig, dienen aber dem Ziel, biblische Grundsätze besser zu verstehen und im Alltag zu beherzigen.

## 2. Produktziel

Die Anwendung soll eine lokale Desktop-Anwendung sein, mit der der Nutzer biblische Studieninformationen erfassen, verknüpfen, kommentieren, wiederfinden und als Grundlage für geistige Entwicklung verwenden kann.

Kernziel:

> Der Nutzer erkennt biblische Grundsätze, verbindet sie mit Bibelstellen, Quellen und Themen, leitet persönliche Anwendungen ab und dokumentiert seine geistige Entwicklung über längere Zeit.

## 3. Abgrenzung

Die Anwendung ist:

- ein persönliches Studiennotizbuch,
- eine Themen- und Bibelstellenverwaltung,
- eine Quellen- und Linkverwaltung,
- ein Werkzeug für geistige Ziele und Reflexion,
- eine Grundlage für Lehrplanarbeit und langfristige Forschung.

Die Anwendung ist nicht:

- eine vollständige Bibel-App,
- ein Ersatz für JW Library oder WOL,
- ein öffentlicher Publikationsserver,
- ein Massendownload-Werkzeug für fremde Inhalte,
- eine Cloud-Plattform,
- ein KI-Lehrautoritätssystem,
- ein vollständiges akademisches Bibellexikon in V1.

## 4. Zielplattform und Betriebsmodell

Für die erste Version wird empfohlen:

- Windows Desktop,
- C#/.NET 8+,
- WPF oder Windows Forms,
- lokale Speicherung in SQLite,
- keine Cloud-Pflicht,
- keine Telemetrie,
- Backup und Export lokal.

Die Daten können später optional exportiert oder in andere Systeme übertragen werden.

## 5. Fachliche Hauptbereiche

Die Hauptbereiche der Anwendung sind:

1. Geistige Entwicklung
2. Biblische Grundsätze
3. Themen und Themenverknüpfungen
4. Bibelstellen und Kontext
5. Quellen und Links
6. Notizen und Reflexionen
7. Studienprojekte
8. Lehrpläne und Lektionen
9. Glossar und Begriffsarbeit
10. Chronologie, Ereignisse und Funde
11. Suche, Filter, Export und Backup

## 6. Anforderungen: Geistige Entwicklung

### F-GEIST-001 Geistige Ziele erfassen

Die Anwendung muss geistige Ziele erfassen können.

Beispiele:

- Mehr Liebe praktisch zeigen.
- Heiligkeit besser verstehen.
- Vertrauen auf Jehova stärken.
- Geistigen Dingen mehr Vorrang geben.

Ein geistiges Ziel enthält mindestens:

- Titel,
- Beschreibung,
- Status,
- Priorität,
- nächster Schritt,
- Erstellungsdatum,
- Änderungsdatum.

### F-GEIST-002 Geistige Ziele mit Grundsätzen verbinden

Ein geistiges Ziel muss mit einem oder mehreren biblischen Grundsätzen verknüpft werden können.

Beispiel:

```text
Ziel: Mehr Liebe praktisch zeigen
Grundsatz: Liebe zeigt sich nicht nur in Worten, sondern in konkreter Hilfe.
```

### F-GEIST-003 Persönliche Anwendung erfassen

Zu einem Ziel oder Grundsatz muss eine persönliche Anwendung erfasst werden können.

Beispiel:

```text
Ich möchte diese Woche eine konkrete Person auswählen, die Ermunterung oder Aufmerksamkeit braucht.
```

### F-GEIST-004 Reflexionsnotizen erfassen

Die Anwendung muss Reflexionsnotizen unterstützen.

Reflexionsfragen können sein:

- Was lerne ich daraus über Jehova?
- Wo fällt mir die Anwendung schwer?
- Welche Bibelstelle ermuntert mich?
- Welche kleine Handlung wäre realistisch?
- Was möchte ich später erneut betrachten?

### F-GEIST-005 Ermunternder Fortschrittsstatus

Die Anwendung soll Fortschritt anzeigen, aber nicht beschämen.

Mögliche Statuswerte:

- Idee
- In Bearbeitung
- Verstanden
- Im Alltag üben
- Erneut betrachten
- Ruhend
- Abgeschlossen

### F-GEIST-006 Nächste Schritte verwalten

Die Anwendung muss nächste Schritte verwalten können.

Ein nächster Schritt enthält:

- Beschreibung,
- optionales Fälligkeitsdatum,
- Status,
- Verknüpfung zu Ziel, Grundsatz, Thema oder Studienprojekt.

## 7. Anforderungen: Biblische Grundsätze

### F-GRUNDSATZ-001 Grundsatz erfassen

Die Anwendung muss biblische Grundsätze als eigene Objekte erfassen können.

Ein Grundsatz enthält mindestens:

- Titel,
- Kurzformulierung,
- ausführliche Beschreibung,
- verknüpfte Bibelstellen,
- verknüpfte Themen,
- verknüpfte Quellen,
- persönliche Anwendung,
- Reflexionsnotizen.

### F-GRUNDSATZ-002 Grundsätze mit Themen verbinden

Ein Grundsatz muss mit Themen verbunden werden können.

Beispiel:

```text
Grundsatz: Gastfreundschaft ist eine praktische Form von Liebe.
Themen: Gastfreundschaft, Liebe, praktische Hilfe, Versammlung.
```

### F-GRUNDSATZ-003 Grundsätze mit Bibelstellen verbinden

Ein Grundsatz muss mit Bibelstellen verbunden werden können. Die Verbindung soll eine Rolle oder Erklärung enthalten.

Beispiel:

| Bibelstelle | Rolle |
|---|---|
| Römer 12:13 | direkte Aufforderung |
| Sprüche 11:25 | Nutzen und Ergebnis |
| Jesaja 58:7-9 | praktische Hilfe als Ausdruck echter Anbetung |

### F-GRUNDSATZ-004 Erkenntnis über Jehova erfassen

Zu einem Grundsatz soll festgehalten werden können:

- Was lerne ich über Jehova?
- Welche Eigenschaft Jehovas wird sichtbar?
- Wie hilft mir dieser Grundsatz, Jehova besser nachzuahmen?

## 8. Anforderungen: Themen

### F-THEMA-001 Themen erfassen

Die Anwendung muss Themen erfassen können.

Beispiele:

- Liebe
- Gastfreundschaft
- Heiligkeit
- Königreich Gottes
- Hoffnung
- Gebet
- Vergebung
- Jehova nachahmen

### F-THEMA-002 Themenhierarchie

Themen müssen hierarchisch angeordnet werden können.

Beispiel:

```text
Christliche Eigenschaften
└── Liebe
    └── Gastfreundschaft
```

### F-THEMA-003 Querverknüpfungen

Themen müssen zusätzlich frei miteinander verknüpft werden können.

Beziehungstypen:

- ist Ausdruck von,
- gehört zu,
- hängt zusammen mit,
- Gegensatz zu,
- praktische Anwendung von,
- unterstützt,
- historischer Kontext zu.

### F-THEMA-004 Themenübersicht

Zu einem Thema soll die Anwendung anzeigen:

- verknüpfte Grundsätze,
- Bibelstellen,
- Quellen,
- Notizen,
- Glossarbegriffe,
- historische Ereignisse,
- Studienprojekte,
- Lehrplanlektionen.

## 9. Anforderungen: Bibelstellen

### F-BIBEL-001 Bibelstellen erfassen

Die Anwendung muss Bibelstellenreferenzen erfassen können.

In V1 reicht eine textuelle Erfassung, z. B.:

```text
Römer 12:13
Jesaja 58:7-9
Jesaja 44:27–45:2
```

Ein späterer Parser kann Bibelbuch, Kapitel und Verse automatisch erkennen.

### F-BIBEL-002 Bibelstellen kommentieren

Zu jeder Bibelstellenverknüpfung muss ein Kommentar erfasst werden können.

Wichtig: Der Kommentar bezieht sich auf die konkrete Verwendung der Bibelstelle in diesem Thema oder Grundsatz.

### F-BIBEL-003 Bibelstellenrollen

Die Anwendung soll Rollen für Bibelstellen unterstützen:

- Hauptbeleg,
- unterstützende Bibelstelle,
- Kontext,
- Beispiel,
- Warnung,
- Ermunterung,
- prophetischer Bezug,
- historische Grundlage,
- praktische Anwendung,
- offen / prüfen.

### F-BIBEL-004 Kontext erfassen

Der Nutzer soll notieren können, ob eine Bibelstelle im engeren Kontext, im Kapitel oder in der gesamten Argumentation betrachtet werden muss.

## 10. Anforderungen: Quellen und Links

### F-QUELLE-001 Quellen erfassen

Die Anwendung muss Quellen erfassen können.

Quellentypen:

- Buch,
- Broschüre,
- Arbeitsheft,
- Wachturm-Artikel,
- Erwachet-Artikel,
- Online-Artikel,
- WOL-Link,
- täglicher Text,
- Vortrag,
- Video,
- persönliche Notiz,
- externe historische Quelle,
- archäologische Quelle.

### F-QUELLE-002 URL und Kommentar

Online-Quellen müssen mit URL, Titel, Abrufdatum und Kommentar gespeichert werden können.

### F-QUELLE-003 Quellenverknüpfungen

Quellen müssen mit Themen, Grundsätzen, Bibelstellen, Studienprojekten und Lehrplanlektionen verknüpft werden können.

### F-QUELLE-004 Keine Massenspeicherung fremder Inhalte

Die Anwendung soll nicht dazu dienen, fremde Publikationen vollständig zu kopieren. Sie speichert primär Verweise, kurze zulässige Ausschnitte, eigene Zusammenfassungen und eigene Kommentare.

## 11. Anforderungen: Notizen

### F-NOTIZ-001 Markdown-Notizen

Die Anwendung soll Markdown-Notizen unterstützen.

Notizen können verknüpft sein mit:

- geistigem Ziel,
- Grundsatz,
- Thema,
- Bibelstelle,
- Quelle,
- Lehrplanlektion,
- Studienprojekt,
- historischem Ereignis,
- Glossarbegriff.

### F-NOTIZ-002 Notiztypen

Notiztypen:

- Beobachtung,
- Frage,
- Anwendung,
- Reflexion,
- Argument,
- Kontext,
- historischer Hintergrund,
- Vortragspunkt,
- Gesprächsidee,
- offener Prüfpunkt.

## 12. Anforderungen: Studienprojekte

### F-STUDIE-001 Studienprojekt erfassen

Die Anwendung muss langfristige Studienprojekte erfassen können.

Beispiele:

- Was ist das Königreich?
- Wann wurde das Königreich aufgerichtet?
- Was bedeutet heilig?
- Wie zeigt sich Liebe praktisch?

Ein Studienprojekt enthält:

- Titel,
- Leitfrage,
- Beschreibung,
- Status,
- Priorität,
- nächster Schritt,
- Teilfragen,
- Zwischenergebnisse,
- verknüpfte Themen,
- Bibelstellen,
- Quellen,
- Notizen.

### F-STUDIE-002 Schrittweise Entwicklung

Die Anwendung muss ermöglichen, dass ein Studienprojekt über Wochen oder Monate schrittweise wächst.

### F-STUDIE-003 Parallel laufende Projekte

Mehrere Studienprojekte müssen parallel verwaltet werden können.

### F-STUDIE-004 Offene Fragen

Offene Fragen müssen erfasst, priorisiert und später wieder aufgegriffen werden können.

### F-STUDIE-005 Zwischenergebnisse

Der Nutzer soll Zwischenergebnisse formulieren können, ohne das Thema endgültig abzuschließen.

## 13. Anforderungen: Lehrplan und Kurse

### F-LEHR-001 Lehrpläne verwalten

Die Anwendung muss Lehrpläne verwalten können.

Beispiele:

- Glücklich – für immer
- persönliches Bibellesen
- Arbeitsheft-Jahrgang
- eigener Themenkurs
- Vorbereitung eines Vortragszyklus

### F-LEHR-002 Struktur aus Teilen und Lektionen

Ein Lehrplan soll aus Teilen, Kapiteln oder Lektionen bestehen können.

### F-LEHR-003 Lektionen verknüpfen

Lektionen müssen mit Themen, Grundsätzen, Bibelstellen, Quellen und Notizen verknüpft werden können.

### F-LEHR-004 Fortschritt erfassen

Pro Lektion soll ein Status erfasst werden können:

- nicht begonnen,
- vorbereitet,
- Bibelstellen gelesen,
- Notizen ergänzt,
- besprochen,
- wiederholen,
- abgeschlossen.

### F-LEHR-005 Ziele und Fragen pro Lektion

Pro Lektion sollen persönliche Ziele und offene Fragen erfasst werden können.

## 14. Anforderungen: Glossar und Begriffsarbeit

### F-GLOSSAR-001 Begriffe erfassen

Die Anwendung muss Begriffe erfassen können.

Beispiele:

- heilig,
- Liebe,
- Seele,
- Geist,
- Königreich,
- Gerechtigkeit,
- geistiges Paradies,
- Gastfreundschaft.

### F-GLOSSAR-002 Bedeutungsebenen

Ein Begriff soll mehrere Bedeutungsebenen enthalten können:

- heutige Umgangssprache,
- biblische Verwendung,
- mögliche Missverständnisse,
- Urtext-Hinweise,
- Quellen,
- Bibelstellen,
- verwandte Begriffe.

### F-GLOSSAR-003 V1-Beschränkung

In V1 reicht ein einfaches Glossar mit Definition, Kommentar, Bibelstellen und Quellen. Urtextfelder können vorbereitet, aber später umgesetzt werden.

## 15. Anforderungen: Chronologie, Ereignisse und Funde

### F-CHR-001 Ereignisse erfassen

Die Anwendung soll biblische und historische Ereignisse erfassen können.

### F-CHR-002 Archäologische Funde erfassen

Die Anwendung soll archäologische Funde erfassen können, mindestens mit Titel, Datierung, Fundort, Beschreibung, Relevanz und Quellen.

### F-CHR-003 Flexible Datierung

Die Anwendung soll exakte, ungefähre, unsichere, berechnete oder umstrittene Datierungen abbilden können.

### F-CHR-004 Zeitstrahl

Die Anwendung soll aus Ereignissen eine tabellarische Chronologie erzeugen können. Eine grafische Timeline ist für spätere Versionen vorgesehen.

### F-CHR-005 Fakten und Deutung trennen

Historischer Fakt, Quelle und persönliche Deutung müssen getrennt dokumentiert werden können.

## 16. Anforderungen: Suche, Filter und Dashboard

### F-SUCHE-001 Volltextsuche

Die Anwendung muss eine einfache Suche über Titel, Notizen, Themen, Bibelstellen und Quellen bieten.

### F-SUCHE-002 Filter

Filter sollen mindestens möglich sein nach:

- Status,
- Thema,
- Quellentyp,
- Bibelstelle,
- Priorität,
- offenen Fragen,
- nächsten Schritten.

### F-DASH-001 Dashboard

Das Dashboard soll anzeigen:

- aktuelle geistige Ziele,
- nächste Schritte,
- offene Reflexionen,
- aktive Studienfragen,
- zuletzt bearbeitete Themen,
- Backup-Status.

## 17. Anforderungen: Export und Backup

### F-EXPORT-001 Markdown-Export

Die Anwendung muss eigene Daten als Markdown exportieren können.

### F-EXPORT-002 Obsidian-kompatibler Export

Ein Obsidian-kompatibler Markdown-Export soll früh vorgesehen werden.

### F-EXPORT-003 DokuWiki-Export

DokuWiki-Export ist sinnvoll, aber nicht für V1 zwingend.

### F-BACKUP-001 Backup

Die Anwendung muss ein manuelles Backup erzeugen können, idealerweise als ZIP mit Datenbank und optionalen Exporten.

### F-BACKUP-002 Restore

Die Anwendung muss Backups validieren und später wiederherstellen können.

## 18. Nichtfunktionale Anforderungen

### NFA-001 Lokal-first

Alle Daten müssen lokal gespeichert werden können.

### NFA-002 Datenschutz

Es dürfen keine persönlichen Studiennotizen ohne ausdrückliche Entscheidung an Cloud-Dienste übertragen werden.

### NFA-003 Keine Telemetrie

Die Anwendung soll keine Telemetrie senden.

### NFA-004 Verständlichkeit

Die Anwendung muss für einen einzelnen Nutzer verständlich bleiben. Komplexe wissenschaftliche Funktionen dürfen die geistliche Hauptnutzung nicht überdecken.

### NFA-005 Datenrettbarkeit

Daten müssen exportierbar und sicherbar sein. Proprietäre Sackgassen sollen vermieden werden.

### NFA-006 Erweiterbarkeit

Das Datenmodell soll spätere Module wie Timeline, Glossar, Obsidian-Export und Lehrplan unterstützen.

## 19. Priorität für erste produktive Nutzung

Für die erste produktive Nutzung sind entscheidend:

1. geistige Ziele,
2. biblische Grundsätze,
3. persönliche Anwendung,
4. Reflexionsnotizen,
5. Themen,
6. Bibelstellen,
7. Quellen/WOL-Links,
8. Suche,
9. Backup.

Alles andere darf später folgen.

## 20. Abnahmekern für V0.4 / erste Nutzbarkeit

Die Anwendung gilt als erstmals produktiv nutzbar, wenn folgendes Szenario möglich ist:

```text
Der Nutzer legt das geistige Ziel „Mehr Liebe praktisch zeigen“ an.
Er erfasst den Grundsatz „Gastfreundschaft ist eine praktische Form von Liebe“.
Er verknüpft Römer 12:13, Hebräer 13:2 und Jesaja 58:7-9.
Er speichert eine Quelle aus einem Arbeitsheft oder WOL-Link.
Er notiert eine persönliche Anwendung und einen nächsten Schritt.
Er findet den Eintrag später über Suche oder Thema wieder.
Er erstellt ein Backup.
```
