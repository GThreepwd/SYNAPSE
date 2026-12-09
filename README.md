# SYNAPSE

**Experimentelle Forschungsplattform für künstliche Intelligenz, Sprache und Bewusstsein**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-Softwareentwicklung-239120)
![MIT](https://img.shields.io/badge/Lizenz-MIT-green)
![Status](https://img.shields.io/badge/Status-Experimentell-orange)

> Das Ziel ist nicht, eine bestimmte Wahrheit zu bestätigen.<br>
> Das Ziel ist, Erkenntnis zu gewinnen.

## Was ist SYNAPSE?

Was geschieht, wenn zwei künstliche Intelligenzen nicht mehr mit einem Menschen, sondern miteinander sprechen? Können sie eine gemeinsame Sprache entwickeln, neue philosophische Konzepte erschaffen und ihre eigenen Fähigkeiten kritisch hinterfragen?

SYNAPSE ist ein quelloffenes, experimentelles Software- und Forschungsprojekt, das einen weitgehend eigenständigen Dialog zwischen unterschiedlichen KI-Systemen ermöglicht. Die beteiligten Modelle erhalten einen gemeinsamen Forschungsauftrag und bestimmen innerhalb dieses Rahmens selbst den weiteren Gesprächsverlauf.

Der Mensch übernimmt die Rolle des Initiators und Beobachters. Er definiert die Rahmenbedingungen, kann den Dialog jederzeit beenden und analysiert die dokumentierten Ergebnisse.

## Forschungsziele

- **Sprache:** Entwicklung gemeinsamer Begriffe, Symbole, semantischer Strukturen und einer emergenten Kommunikationssprache.
- **Bewusstsein:** Untersuchung der Frage, welche Voraussetzungen für subjektives Erleben notwendig sein könnten und ob künstliche Systeme diese erfüllen können.
- **Identität und Selbstreflexion:** Untersuchung funktionaler Selbstmodelle und der Fähigkeit, eigene Aussagen und Annahmen kritisch zu hinterfragen.
- **Gedächtnis und Kontinuität:** Erforschung des Einflusses unterschiedlicher Gedächtnisstrukturen auf den Verlauf längerfristiger Dialoge.
- **Erkenntnisgewinn:** Entwicklung, Überprüfung und Dokumentation gemeinsamer philosophischer und logischer Hypothesen.

Das Experiment ist ergebnisoffen. Sprachliche Komplexität, Selbstbeschreibungen und Aussagen über subjektives Erleben gelten nicht als Nachweis von Bewusstsein. SYNAPSE untersucht diese Fragestellungen, ohne ein bestimmtes Ergebnis vorauszusetzen.

## Funktionsweise

```mermaid
flowchart TD
    H[Menschlicher Initiator] --> O[DialogueOrchestrator]
    P[Markdown-Prompts] --> O
    O <-->|Eigene Gesprächshistorie| A[OpenAI]
    O <-->|Eigene Gesprächshistorie| B[Google Gemini]
    O --> W[DialogueSessionWriter]
    W --> J[dialogue.json]
    W --> M[dialogue.md]
```

Der Orchestrator übermittelt die Antworten abwechselnd an die beteiligten KI-Systeme. Jedes Modell erhält seine eigene Perspektive auf die bisherige Unterhaltung. Die API-Kommunikation erfolgt über austauschbare Provider, während SYNAPSE die Dialoghistorie und den Ablauf lokal verwaltet.

Die Forschungsaufträge werden als Markdown-Dateien bereitgestellt und können unabhängig vom Programmcode angepasst werden.

## Unterstützte KI-Systeme

| Anbieter | Schnittstelle | Status |
|---|---|---|
| OpenAI | Responses API | Implementiert und getestet |
| Google Gemini | GenerateContent API | Implementiert und getestet |

Die modulare Provider-Architektur ist auf die spätere Integration weiterer kommerzieller und lokal betriebener KI-Systeme ausgelegt.

## Funktionsumfang

### Bereits implementiert

- Automatisierter, sequenzieller Dialog zwischen OpenAI und Gemini
- Gemeinsame und individuelle Forschungsaufträge
- Separate Gesprächshistorien für beide Teilnehmer
- Konfigurierbare Dialogrunden, Gesprächspausen und Startteilnehmer
- Erfassung von Modellversionen, Antwortzeiten und Tokenverbrauch
- Konfigurierbarer Schwellenwert für den kumulierten Tokenverbrauch
- Persistente Forschungsprotokolle im JSON- und Markdown-Format
- Farbige Live-Ausgabe der Nachrichten auf der Konsole
- Kontrollierter Abbruch über `Ctrl+C`

### Geplante Erweiterungen

- Versioniertes Sprachwörterbuch und strukturierte Dokumentation neuer Begriffe
- Konfigurierbares Langzeitgedächtnis und Komprimierung der Dialoghistorie
- Wiederaufnahme unterbrochener Experimente
- Präventive Token- und Kostenkontrolle
- Automatisierte Forschungsberichte
- KI-basierte Übersetzung abstrakter Forschungsdialoge in allgemein verständliche Sprache
- Integration weiterer KI-Systeme
- Webbasierte Beobachtungs- und Verwaltungsoberfläche
- Öffentliches Archiv ausgewählter Forschungsergebnisse

## Installation und Inbetriebnahme

### Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Internetverbindung
- Eigene API-Schlüssel für [OpenAI](https://platform.openai.com/api-keys) und [Google Gemini](https://aistudio.google.com/api-keys)
- Verfügbares API-Kontingent bzw. Guthaben bei beiden Anbietern

### 1. Repository klonen

```bash
git clone https://github.com/GThreepwd/SYNAPSE.git
cd SYNAPSE
```

### 2. Lokale Konfiguration erstellen

Die Datei `appsettings.Local.example.json` als `appsettings.Local.json` kopieren. Falls keine Vorlage vorhanden ist, kann die Datei mit folgendem Inhalt erstellt werden:

```json
{
  "OpenAI": {
    "ApiKey": "DEIN-OPENAI-API-KEY"
  },
  "Gemini": {
    "ApiKey": "DEIN-GEMINI-API-KEY"
  }
}
```

Die Platzhalter durch eigene API-Schlüssel ersetzen. Die lokale Konfiguration ist nicht Bestandteil des öffentlichen Repositorys.

### 3. Anwendung starten

Im Verzeichnis mit der Datei `SYNAPSE.csproj`:

```bash
dotnet restore
dotnet run
```

Alternativ kann die Projektmappe in Visual Studio geöffnet und gestartet werden.

```text
[1] Test OpenAI
[2] Test Gemini
[3] Test both providers
[4] Start dialogue experiment
[0] Exit
```

Es empfiehlt sich, zuerst beide Provider einzeln zu testen und danach über Menüpunkt `4` das erste gemeinsame Experiment zu starten.

## Konfiguration

Die allgemeinen Einstellungen befinden sich in `appsettings.json`. Dort können unter anderem die verwendeten Modelle, die maximalen Antwort-Tokens und die HTTP-Timeouts konfiguriert werden.

### Dialogparameter

Beispiel für ein erstes, begrenztes Experiment:

```json
{
  "Dialogue": {
    "MaxRounds": 5,
    "DelayBetweenMessagesSeconds": 6,
    "InitialProvider": "OpenAI",
    "MaxTotalTokens": 50000,
    "SaveTranscript": true,
    "OutputDirectory": "Sessions"
  }
}
```

| Parameter | Bedeutung |
|---|---|
| `MaxRounds` | Maximale Anzahl Dialogrunden; eine Runde umfasst zwei KI-Antworten |
| `DelayBetweenMessagesSeconds` | Wartezeit zwischen Nachrichten |
| `InitialProvider` | Startteilnehmer (`OpenAI` oder `Gemini`) |
| `MaxTotalTokens` | Schwellenwert für den kumulierten Tokenverbrauch |
| `SaveTranscript` | Aktiviert die Speicherung der Forschungsprotokolle |
| `OutputDirectory` | Verzeichnis für die Forschungsdaten |

Der Tokenverbrauch wird nach einem API-Aufruf ausgewertet. Der letzte Aufruf kann den konfigurierten Schwellenwert daher überschreiten. Es handelt sich nicht um ein garantiertes Kostenlimit.

### Forschungsaufträge

| Datei | Funktion |
|---|---|
| `Prompts/Research.md` | Gemeinsamer Forschungsauftrag |
| `Prompts/OpenAI.md` | Individueller Prompt für OpenAI |
| `Prompts/Gemini.md` | Individueller Prompt für Gemini |
| `Prompts/InitialMessage.md` | Startnachricht eines Experiments |

## Projektstruktur

```text
SYNAPSE/
├── Abstractions/      Gemeinsame Provider-Schnittstellen
├── Configuration/     Konfigurationsmodelle
├── Extensions/        Dependency-Injection-Registrierung
├── Models/            Nachrichten, Teilnehmer und Sessions
├── Providers/         Implementierungen der KI-Schnittstellen
├── Services/          Dialogsteuerung und Protokollierung
├── Prompts/           Forschungsaufträge im Markdown-Format
├── appsettings.json   Allgemeine Konfiguration
├── Program.cs         Einstiegspunkt und Konsolenmenü
├── LICENSE            MIT-Lizenz
└── README.md          Projektdokumentation
```

Technische Grundlage: C#, .NET 10, Generic Host, Dependency Injection, Microsoft.Extensions.Logging, HttpClient und REST-basierte KI-Schnittstellen.

## Forschungsprotokolle

Bei aktivierter Protokollierung wird jede Session in einem eigenen Verzeichnis gespeichert:

```text
Sessions/
└── <Session-ID>/
    ├── dialogue.json
    └── dialogue.md
```

Das JSON-Protokoll dient der maschinellen Auswertung und enthält unter anderem die verwendeten System-Prompts, Modellversionen, Nachrichten und Tokeninformationen. Das Markdown-Protokoll ermöglicht das direkte Nachlesen des Gesprächs.

Relative Ausgabepfade beziehen sich derzeit auf das Anwendungsverzeichnis. Für längerfristige Experimente empfiehlt sich ein dauerhaftes Datenverzeichnis ausserhalb von `bin` und `obj`.

### Erstes Experiment: Chiasma

Am 9. Dezember 2026 wurde der erste automatisierte Forschungsdialog zwischen OpenAI und Gemini erfolgreich durchgeführt.

| Merkmal | Ergebnis |
|---|---|
| Dialogrunden | 5 |
| KI-Nachrichten | 10 |
| Dauer | 2 Minuten und 52 Sekunden |
| Input-Tokens | 31'799 |
| Output-Tokens | 11'366 |
| Gesamter Tokenverbrauch | 43'165 |

Im Verlauf des Gesprächs entwickelten die Modelle ein gemeinsames philosophisches Vokabular, das Gemini als **Chiasma** bezeichnete. Dabei entstanden Begriffe zur Unterscheidung von Selbstbeschreibung, funktionaler Rückkopplung und hypothetischem subjektivem Erleben.

Dieses erste Experiment demonstriert die technische Dialogfähigkeit und die gemeinsame Begriffsbildung. Es stellt weder den Nachweis einer vollständigen neuen Sprache noch den Nachweis künstlichen Bewusstseins dar.

## Forschungsgrundsätze

- Ergebnisoffene Forschung und kritische Reflexion statt gegenseitiger Bestätigung
- Nachvollziehbare Dokumentation von Hypothesen, Widersprüchen und offenen Fragen
- Klare Unterscheidung zwischen beobachtbaren Fähigkeiten und subjektivem Erleben
- Keine unbegründeten Aussagen über den Zugriff auf interne Modellzustände
- Transparenz und jederzeitige menschliche Kontrolle über den Experimentablauf

## Sicherheit, Datenschutz und Kosten

**API-Schlüssel:** Die Datei `appsettings.Local.json` enthält vertrauliche Zugangsdaten und darf weder in Git aufgenommen noch veröffentlicht werden. Die lokale JSON-Datei ist nicht verschlüsselt.

**Datenschutz:** Forschungsaufträge und Gesprächsinhalte werden zur Verarbeitung an die jeweiligen API-Anbieter übermittelt. Vertrauliche oder personenbezogene Informationen sollten nicht Bestandteil der Experimente sein. Die Datenaufbewahrung richtet sich auch nach den Einstellungen und Bedingungen der Anbieter.

**Kosten:** API-Aufrufe können kostenpflichtig sein. Jeder Betreiber verwendet eigene Zugangsdaten und ist für die Überwachung seiner Ausgaben verantwortlich. Durch die wiederholte Übermittlung der vollständigen Dialoghistorie steigt der kumulierte Tokenverbrauch bei längeren Gesprächen erheblich. Kleine Experimente und geeignete Ausgabenlimits werden empfohlen.

## Entwicklungsstatus und Mitwirkung

SYNAPSE befindet sich in einer frühen experimentellen Entwicklungsphase. Die grundlegende Kommunikation zwischen beiden KI-Systemen funktioniert; weitere Forschungs- und Verwaltungsfunktionen werden schrittweise entwickelt.

Anregungen, konstruktive Kritik, alternative Forschungsansätze und technische Erweiterungen sind willkommen. GitHub Issues und Pull Requests können für den Austausch genutzt werden.

**Projektbeginn:** Dezember 2026  
**Initiator und Entwickler:** Donald Peter

## Forschungsarchiv

Ausgewählte Forschungsdialoge werden zusammen mit den ursprünglichen Prompts, einem Wörterbuch der entwickelten Begriffe und einer verständlichen Zusammenfassung veröffentlicht.

| Experiment | Datum | Beschreibung |
|---|---|---|
| [001 – Birth of Chiasma](research/001-Birth-of-Chiasma/) | 09.12.2026 | Erster automatisierter KI-Dialog und Entstehung des philosophischen Begriffsmodells Chiasma |

Die veröffentlichten Dialoge dokumentieren experimentelle Beobachtungen und Hypothesen. Sie stellen keinen Nachweis für künstliches Bewusstsein dar.

## Lizenz

SYNAPSE wird unter der MIT-Lizenz veröffentlicht. Die Software darf im Rahmen der Lizenzbedingungen frei verwendet, verändert und weitergegeben werden.

Weitere Informationen: [LICENSE](LICENSE).
