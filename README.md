# SYNAPSE

**Projektmappen für KI-Dialoge und Forschungsaufträge**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120)
![Lizenz MIT](https://img.shields.io/badge/Lizenz-MIT-green)
![Status](https://img.shields.io/badge/Status-In%20Entwicklung-orange)

SYNAPSE ist eine quelloffene Windows-Anwendung, mit der sich Forschungsaufträge vorbereiten und Dialoge zwischen KI-Modellen dokumentieren lassen. Im Mittelpunkt steht eine Frage, die in mehreren unabhängigen Gesprächen untersucht werden kann. So lässt sich später nachvollziehen, welche Startnachricht, welche Teilnehmer und welche Argumente zu einem Ergebnis geführt haben.

**Ein Projekt entspricht genau einem Forschungsauftrag.** Eine Projektmappe bündelt zusammengehörige Projekte. Zu jedem Projekt können mehrere Dialoge mit jeweils eigenem Nachrichtenverlauf gehören.

## Was funktioniert bereits?

| Bereich | Aktueller Stand |
|---|---|
| Windows-Oberfläche | Der Projektmappen-Explorer öffnet einen Ordner. Mehrere Text- und Markdown-Dateien lassen sich in Tabs bearbeiten. Eigenschaften und Ausgabe sind einblendbar. |
| Arbeitsumgebung | Beim regulären Beenden merkt sich SYNAPSE unter anderem den Ordner, geöffnete Dateien, Cursorpositionen und die Fensteraufteilung. |
| KI-Dialoge | Die Dialogsteuerung unterstützt den abwechselnden Austausch zwischen OpenAI und Google Gemini. Sie führt getrennte Gesprächsverläufe und erfasst Antwortzeiten und Tokenverbrauch. |
| Protokolle | Bei aktivierter Speicherung entstehen für jeden Dialog eine JSON-Datei und eine lesbare Markdown-Fassung. |
| Projektmappen und Projekte | Die C#-Datenmodelle für `.synws` und `.synproj` liegen vor. Das Öffnen und Verwalten mehrerer Projekte über die Oberfläche ist in Vorbereitung. |
| Weitere Teilnehmer und Fortsetzung | Das Datenmodell erlaubt frei definierte KI-Teilnehmer und einen Zwischenstand pro Dialog. Die Ausführung mit mehr als zwei Teilnehmern und das Fortsetzen pausierter Dialoge sind geplant. |

Die Windows-Oberfläche und die bestehende Dialogsteuerung werden schrittweise verbunden. Der aktuelle Explorer arbeitet mit Ordnern. Wer heute einen Projektordner öffnet, kann die Texte darin bearbeiten. Ein KI-Dialog startet dadurch nicht.

## Von der Projektmappe zur einzelnen Nachricht

Das folgende Beispiel zeigt, wie das Projektmodell die Arbeit an zwei Forschungsaufträgen organisiert.

```mermaid
flowchart TD
    W["Projektmappe · KI-Forschung.synws"]
    W --> P["Aktives Projekt · Q-Lingua.synproj"]
    W --> G["Projekt · Governance.synproj"]
    P --> R["Forschungsauftrag · Research.md"]
    P --> T["KI-Teilnehmer und Anweisungen"]
    P --> A["Dialog 1 · Begriffe definieren"]
    P --> B["Dialog 2 · Gegenbeispiele prüfen"]
    A --> M["Nachrichten und Protokoll"]
    B --> N["Nachrichten und Protokoll"]
```

- Die **Projektmappe** (`.synws`) enthält Verweise auf die Projekte. Sobald sie mindestens ein Projekt enthält, ist genau eines aktiv. Seine ID legt fest, zu welchem Projekt ein neuer Dialog standardmässig gehört.
- Das **Projekt** (`.synproj`) beschreibt den Forschungsauftrag, die zugehörigen Dateien, die Teilnehmer und die Dialogeinstellungen. Dateipfade im Projekt beziehen sich auf das Verzeichnis der Projektdatei.
- Ein **Dialog** (Session) ist ein einzelner Gesprächsverlauf. Ein zweiter Versuch zum selben Auftrag erhält eine eigene Session-ID. Der erste Verlauf bleibt erhalten.
- Eine **Nachricht** ist ein einzelner Beitrag innerhalb eines Dialogs. Das Protokoll hält unter anderem Reihenfolge, Zeitpunkt, Modell und Inhalt fest.

Die persönliche Arbeitsumgebung liegt separat unter `%LocalAppData%\SYNAPSE\Workspace.json`. Dort speichert SYNAPSE etwa die geöffneten Tabs und die Fensterposition. Diese Datei hat eine andere Aufgabe als die gemeinsam nutzbare Projektmappe `.synws`.

## Beispielprojekt Q-Lingua

Wie unterscheiden KI-Modelle eine falsche Aussage von einer Aussage, die sich mit den vorhandenen Informationen noch gar nicht beurteilen lässt?

In **Research.md** steht der gemeinsame Auftrag für alle Dialoge des Projekts.

> Entwickelt für Q-Lingua eine eindeutige Darstellung dafür, ob eine Aussage wahr, falsch oder noch ungeklärt ist. Prüft die Darstellung an einem gemeinsamen Beispiel.

**InitialMessage.md** eröffnet das erste Gespräch mit einer konkreten Frage.

> Ein Sensor meldet seit zehn Minuten keinen Wert. Wie beschreibt Q-Lingua die Aussage «Der Raum ist leer»? Beginnt mit einem konkreten Vorschlag.

Ein zweiter Dialog könnte denselben Auftrag mit einem anderen Fall prüfen. Was ändert sich, wenn zwei funktionierende Sensoren einander widersprechen? Die getrennten Protokolle machen sichtbar, ob die vorgeschlagene Regel in beiden Fällen trägt.

### Teilnehmer und Rollen

Im Projektmodell hat jeder Teilnehmer eine eigene ID. Damit können mehrere Teilnehmer denselben Anbieter und dasselbe Modell verwenden. Die **Rolle** ist eine frei wählbare Bezeichnung für die Anzeige. Die Anweisungen an das Modell stehen in einer eigenen Markdown-Datei.

| Teilnehmer | Anbieter | Rolle | Systemanweisungen |
|---|---|---|---|
| Einstein | OpenAI | Gedankenexperimente | `Participants/Einstein.md` |
| Spock | Gemini | Logik und Widersprüche | `Participants/Spock.md` |
| Data | Gemini | Formale Prüfung | `Participants/Data.md` |
| Q | OpenAI | Unbequeme Gegenfragen | `Participants/Q.md` |

So kann Spock die fehlende Annahme in einem Argument benennen, während Data dieselbe Aussage anhand konkreter Testfälle prüft. Diese Vierergruppe veranschaulicht das Projektformat. Die bisherige Dialogsteuerung arbeitet mit zwei Teilnehmern.

### Forschungsauftrag und Zwischenstand

`Research.md` bleibt der gemeinsame Bezugspunkt. Erkenntnisse eines einzelnen Dialogs sollen den Auftrag für andere Gespräche nicht unbemerkt verändern.

Für die geplante Wiederaufnahme hält das Modell `ResearchCheckpoint` den ursprünglichen Auftrag, die Startnachricht, die verwendeten Modelle und Systemanweisungen sowie den nächsten Sprecher fest. Im jeweiligen Session-Ordner ist zusätzlich `ResearchProgress.md` für Erkenntnisse, Abweichungen und offene Fragen vorgesehen. Ein Verweis auf die letzte berücksichtigte Nachricht zeigt, wie aktuell diese Notizen sind.

## Installation und erster Start

Für die Desktopanwendung werden Windows und das [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) benötigt. Zur Entwicklung eignet sich Visual Studio mit der Workload **.NET-Desktopentwicklung**.

1. Repository klonen.

   ```powershell
   git clone https://github.com/GThreepwd/SYNAPSE.git
   cd SYNAPSE
   ```

2. Das Windows-Projekt in Visual Studio öffnen und starten. Alternativ im Verzeichnis mit `SYNAPSE.csproj` die folgenden Befehle ausführen.

   ```powershell
   dotnet restore
   dotnet run
   ```

3. Über **Datei → Projektordner öffnen …** oder **Strg+Umschalt+O** einen Ordner auswählen.
4. `Research.md` und `InitialMessage.md` im Explorer öffnen. Fehlende Dateien lassen sich mit **Strg+N** anlegen und mit **Strg+S** unter dem gewünschten Namen speichern.
5. Die Anwendung regulär beenden und erneut starten. SYNAPSE stellt die zuletzt geöffneten Dateien und die Ansicht wieder her.

## KI-Anbieter und Konfiguration

Die vorhandene Dialogsteuerung verwendet die **OpenAI Responses API** und die **Google Gemini GenerateContent API**. Für einen gemeinsamen Dialog werden eine Internetverbindung, eigene Zugangsdaten für [OpenAI](https://platform.openai.com/api-keys) und [Google Gemini](https://aistudio.google.com/api-keys) sowie verfügbares API-Kontingent benötigt.

### Lokale Zugangsdaten

Die Anwendung lädt `appsettings.Local.json` aus dem Anwendungsverzeichnis. Falls eine Vorlage `appsettings.Local.example.json` vorhanden ist, kann sie als Ausgangspunkt dienen. Die folgende Konfiguration zeigt die benötigten Einträge.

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

Die Datei enthält die Schlüssel im Klartext. Sie gehört weder ins Git-Repository noch in eine Projektmappe, eine Projektdatei oder ein Dialogprotokoll.

### Bestehende Dialogsteuerung

Die allgemeinen Einstellungen stehen in `appsettings.json`. Ein kurzer Testlauf mit maximal fünf Runden kann so konfiguriert werden.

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

In diesem Beispiel erhält OpenAI die Startnachricht. SYNAPSE wartet nach jeder Antwort sechs Sekunden, bevor es den nächsten Beitrag beim jeweils anderen Anbieter anfordert. Eine vollständige Runde umfasst zwei KI-Antworten. Fünf Runden ergeben somit höchstens zehn KI-Nachrichten.

Die Dialogsteuerung kombiniert derzeit `Prompts/Research.md` mit `Prompts/OpenAI.md` oder `Prompts/Gemini.md`. Der erste Teilnehmer erhält `Prompts/InitialMessage.md`. Im neuen Projektmodell übernimmt die individuelle Datei jedes Teilnehmers die Funktion des bisherigen Anbieter-Prompts.

**Kosten und Datenschutz.** SYNAPSE prüft den kumulierten Tokenverbrauch nach einem API-Aufruf. Eine Antwort kann den Wert von `MaxTotalTokens` überschreiten. Der Wert garantiert daher keine Kostenobergrenze. Mit längeren Verläufen steigen die erneut übertragenen Textmengen. Forschungsauftrag, Anweisungen und Gesprächsinhalte werden an die beteiligten Anbieter übermittelt. Vor einem Test sollten vertrauliche Inhalte entfernt werden.

## Dialogprotokolle und Forschungsarchiv

Bei aktivierter Protokollierung legt SYNAPSE pro Dialog ein eigenes Verzeichnis unter `OutputDirectory` an. Relative Ausgabepfade beziehen sich derzeit auf das Anwendungsverzeichnis. Für dauerhafte Forschungsdaten empfiehlt sich ein Speicherort ausserhalb von `bin` und `obj`.

| Datei | Inhalt |
|---|---|
| `Sessions/<Session-ID>/dialogue.md` | Lesbarer Gesprächsverlauf mit den einzelnen Beiträgen |
| `Sessions/<Session-ID>/dialogue.json` | Strukturierte Daten für die Auswertung, einschliesslich Systemanweisungen, Modellangaben, Antwortzeiten und Tokenverbrauch |

### Erstes Experiment – Chiasma

Am 9. Dezember 2026 führten OpenAI und Gemini den ersten automatisierten Forschungsdialog in SYNAPSE. In fünf Runden entstanden zehn KI-Nachrichten. Das Gespräch dauerte 2 Minuten und 52 Sekunden und umfasste 31’799 Eingabe- und 11’366 Ausgabetokens, insgesamt 43’165 Tokens.

Die Modelle entwickelten ein gemeinsames Vokabular für Selbstbeschreibung, funktionale Rückkopplung und hypothetisches subjektives Erleben. Gemini gab diesem Begriffsmodell den Namen **Chiasma**. Der Dialog dokumentiert, wie die Modelle Begriffe gemeinsam entwickeln. Daraus lässt sich kein Nachweis für künstliches Bewusstsein ableiten.

[Experiment 001 – Birth of Chiasma im Forschungsarchiv](research/001-Birth-of-Chiasma/)

## Weitere Entwicklung

1. Projektdateien und Projektmappen erstellen, laden, prüfen und speichern.
2. Mehrere Projekte im Explorer anzeigen und das aktive Projekt auswählen.
3. Dialoge aus der Oberfläche starten und Nachrichten anhand der Teilnehmer-ID zuordnen.
4. Dialoge nach einem vollständigen Beitrag pausieren und mit dem gespeicherten Kontext fortsetzen.

Anregungen, Fehlerberichte und Beiträge sind über GitHub Issues und Pull Requests willkommen.

## Projekt und Lizenz

Donald Peter entwickelt SYNAPSE seit Dezember 2026 in C# mit .NET 10 und Windows Forms. Der Quellcode steht unter der [MIT-Lizenz](LICENSE).
