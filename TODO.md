# SYNAPSE – Offene Pendenzen

Stand 19.12.2026 · [Projektübersicht und Installation](README.md)

**Nächster Meilenstein** – Eine Projektmappe mit zwei Forschungsprojekten in der Windows-Oberfläche öffnen, das aktive Projekt wechseln und die Auswahl nach einem Neustart wiederherstellen.

Der Explorer arbeitet heute mit einem Ordner und mehreren Dokument-Tabs. Die Datenmodelle für Projekte, Projektmappen, KI-Teilnehmer und Zwischenstände liegen vor. Die bestehende Dialogsteuerung verbindet OpenAI und Gemini. Die folgenden Aufgaben führen diese Teile zusammen.

Die Kennungen bleiben für Verweise in Issues und Commits erhalten. Die Reihenfolge folgt den nächsten Entwicklungsschritten. Ein Punkt gilt nach erfolgreicher Prüfung als erledigt.

## P06 – Projekte und Projektmappen verwalten

**Priorität hoch · Nächster Schritt**

- [ ] `ProjectService` für das Erstellen, Laden, Prüfen und Speichern von `.synproj` entwickeln. Beim Anlegen eines Projekts vorhandene Markdown-Dateien erhalten.
- [ ] `WorkspaceService` für `.synws` entwickeln. Relative Projektverweise vom Speicherort der Mappe aus auflösen und die gespeicherte ID mit der Projektdatei vergleichen.
- [ ] Leere Mappen zulassen. Beim ersten Projekt die aktive ID setzen und beim Entfernen des aktiven Projekts die Auswahl aktualisieren. Das Entfernen eines Verweises lässt die Dateien auf dem Datenträger unberührt.
- [ ] Ein einzelnes Projekt auch ohne gespeicherte Projektmappe öffnen. Fehlende Projektdateien im Explorer kennzeichnen und eine Neuzuordnung ermöglichen.
- [ ] Projekt und Mappe über eine temporäre Datei speichern. Unbekannte Formatversionen, doppelte IDs und fehlerhafte Pfade vor dem Überschreiben melden.

**Abnahme** – Eine Mappe mit Q-Lingua und Governance speichern, den gemeinsamen Ordner verschieben und die Mappe erneut öffnen. Beide relativen Verweise bleiben gültig. Ein abgebrochener Speichervorgang lässt die letzte gültige Datei lesbar.

## P07 – Projektmappen-Explorer in Windows Forms

**Priorität hoch · Baut auf P06 auf**

- [ ] Befehle für neue und bestehende Projektmappen, Projekte hinzufügen, aus der Mappe entfernen und als aktiv festlegen einbauen.
- [ ] Aktives Projekt fett darstellen. Forschungsauftrag, Startnachricht, Teilnehmer, Dialoge und Ergebnisse unter dem jeweiligen Projekt anzeigen.
- [ ] Aktives Projekt, aktives Dokument und angezeigten Dialog getrennt verwalten. Den Projektbezug eines laufenden Dialogs beim Start festhalten.
- [ ] Den zuletzt geöffneten Mappenpfad in `WorkspaceSettings` aufnehmen. Offene Tabs, Cursorpositionen und aufgeklappte Ordner lokal wiederherstellen. Die bisherige Ordneransicht weiterhin unterstützen.

**Abnahme** – Q-Lingua ist aktiv. Eine Datei aus Governance öffnen und SYNAPSE neu starten. Die Datei ist wieder sichtbar und Q-Lingua bleibt für neue Dialoge ausgewählt.

## P08 – KI-Teilnehmer und Dialogsteuerung

**Priorität hoch**

- [ ] Pro Projekt genau einen Forschungsauftrag in `Research.md`, eine Startnachricht in `InitialMessage.md` und individuelle Anweisungen in `Participants/*.md` zuordnen.
- [ ] Teilnehmer über ihre ID unterscheiden. Name, freie Rollenbezeichnung, Anbieter, Modell, Systemanweisungen, Reihenfolge und Aktivierung bearbeiten. Die Rolle dient der Anzeige.
- [ ] Anbieter und Zugangsdaten zentral konfigurieren. Beim Dialogstart die tatsächlich verwendeten Modelle, Texte und Einstellungen in der Session festhalten.
- [ ] Die feste Zweierfolge im `DialogueOrchestrator` ablösen. Eine Runde endet, wenn alle für diese Runde vorgesehenen Teilnehmer einen vollständigen Beitrag geliefert haben.
- [ ] Festlegen, welche Beiträge jeder Teilnehmer sieht. Zuerst alle öffentlichen Beiträge seit dem jeweils letzten eigenen Zug in der richtigen Reihenfolge zustellen.
- [ ] In der Oberfläche Start, Pause nach der laufenden Antwort und sofortigen Abbruch unterscheiden. Vor dem Start Zielprojekt, Teilnehmer und Budget anzeigen.
- [ ] Später Moderationsbeiträge an alle oder ausgewählte Teilnehmer zwischen zwei Zügen ermöglichen. Empfänger und Zustellzeitpunkt protokollieren.

**Abnahme** – Spock und Data verwenden denselben Anbieter mit unterschiedlichen Anweisungen. Zwei Runden mit Einstein, Spock, Data und Q ergeben acht eindeutig zugeordnete Beiträge. Ein Projektwechsel verändert den laufenden Dialog nicht.

## P02 – Tokenverbrauch und Antwortstatus

**Priorität hoch · Grundlage für P01**

- [ ] `DialogueEntry` um Abschlussgrund, Vollständigkeit, sichtbare Ausgabetokens, Thinking-Tokens und gemeldete Gesamttokens ergänzen. Bereits enthaltene Teilmengen nicht doppelt addieren.
- [ ] Unbekannte Verbrauchswerte ausdrücklich kennzeichnen. API-Aufrufe, Fortsetzungssegmente, vollständige Beiträge und Runden getrennt zählen.
- [ ] JSON- und Markdown-Protokolle sowie die Anzeige in der Oberfläche abgleichen.
- [ ] `MAX_TOKENS`, `CONTINUATION` und `ThinkingLevel` anhand aufgezeichneter API-Antworten prüfen.

**Abnahme** – Bei einer Antwort aus zwei Segmenten zählt der Verbrauch beider Aufrufe. Erst die vollständige Antwort zählt als ein Beitrag. Die Summe bleibt nach dem erneuten Öffnen identisch.

## P01 – Unterbrochene Dialoge fortsetzen

**Priorität hoch**

- [ ] `DialogueSessionLoader` entwickeln. Formatversion, Projektzuordnung, Reihenfolge und Vollständigkeit prüfen. Für ältere oder beschädigte Protokolle verständliche Hinweise anzeigen.
- [ ] `ResearchCheckpoint` zusammen mit dem letzten vollständigen Beitrag sichern. Ursprüngliche Anweisungen, Startnachricht, Messberichte und verwendete Dateiversionen je Session festhalten.
- [ ] `ResearchProgress.md` pro Session für Erkenntnisse, Abweichungen und offene Fragen vorsehen. Die letzte berücksichtigte Nachricht vermerken. `Research.md` bleibt unverändert.
- [ ] Gesprächsverlauf je Teilnehmer rekonstruieren. Nächsten Sprecher, Sequenznummer und Runde bestimmen. Unvollständige Antworten dokumentieren und vom nächsten regulären Beitrag trennen.
- [ ] Vor der Fortsetzung Änderungen am Auftrag, Modell oder an der Konfiguration anzeigen. Verbrauch einschliesslich verfügbarer Thinking-Tokens, verbleibende Runden und erneute Kontextübertragung berücksichtigen.
- [ ] Im Explorer «Dialog fortsetzen» anbieten. Erst nach Bestätigung eine kostenpflichtige Anfrage senden. Im ursprünglichen Session-Verzeichnis ohne doppelte Einträge weiterprotokollieren.
- [ ] Deutsche XML-Dokumentation und automatisierte Tests für Pause, Abbruch, API-Fehler und ausgeschöpftes Budget ergänzen.

**Abnahme** – Nach drei vollständigen Beiträgen wird Q während seiner Antwort unterbrochen. Nach dem Neustart ist Q wieder an der Reihe. Die drei Beiträge bleiben erhalten. Ein inzwischen geänderter Forschungsauftrag ersetzt den ursprünglichen Kontext nicht. Solange das Budget erschöpft oder der Verbrauch ungeklärt ist, pausiert der Dialog.

## P09 – Gemeinsame Dateien für KI-Teilnehmer

**Priorität hoch für den lokalen Versuch · Internetanbindung optional**

**Beispiel** – Data legt `Messwerte.csv` ab und verweist in seiner Nachricht auf Version 1. Spock liest die Tabelle und schreibt eine Prüfung in `Pruefung.md`. Q meldet einen Widerspruch mit Verweis auf Zeile 7. Data erstellt Version 2. Die frühere Diskussion bleibt anhand von Version 1 nachvollziehbar.

### Erster Schritt – lokaler Projektordner

- [ ] Einen gemeinsamen Ordner `Shared/` pro Projekt vorsehen. Alle Teilnehmer eines Dialogs arbeiten gemeinsam auf demselben Stand. Beim Start eines zweiten Dialogs dessen Ausgangsversion festhalten und spätere Änderungen aus anderen Dialogen gezielt übernehmen.
- [ ] Über `IProjectFileStore` Dateien auflisten, eine bestimmte Version lesen, neue Dateien anlegen und Änderungen mit Angabe der gelesenen Version speichern. Zuerst einen lokalen Speicher implementieren.
- [ ] SYNAPSE führt die angeforderten Dateiaktionen aus. Projekt, Session und Teilnehmer ergeben sich aus dem laufenden Dialog. Das Modell erhält nur die freigegebenen Werkzeuge und Ergebnisse.
- [ ] Mit Markdown, CSV, JSON und Quellcode als Text beginnen. Nachrichten mit Dateiverweisen im Dialogprotokoll führen. Für längere Mitteilungen kann eine Markdown-Datei referenziert werden.
- [ ] Änderungen im Explorer mit Autor, Zeitpunkt, Version und zugehörigem Beitrag anzeigen. Bei einer veralteten Ausgangsversion den Schreibvorgang ablehnen und einen Vergleich anbieten.
- [ ] Nur angeforderte Inhalte oder Ausschnitte in den Modellkontext übernehmen. Datei- und Aufrufgrössen sowie die Anzahl der Werkzeugaufrufe pro Zug begrenzen.
- [ ] Zugriffe auf freigegebene Dateien beschränken. Fremde Projekte, Pfade ausserhalb des Ordners, Verweise auf externe Ziele und Konfigurationsdateien sperren. Lese- und Schreibrechte getrennt vergeben.
- [ ] Dateiinhalte als Daten behandeln. Enthaltene Anweisungen dürfen keine Rechte erweitern. Quellcode bleibt Text. In der ersten Version dürfen die Teilnehmer Dateien weder ausführen noch löschen.

**Abnahme** – Zwei Teilnehmer lesen Version 1. Data speichert Version 2. Spocks anschliessender Schreibversuch auf Basis von Version 1 meldet einen Konflikt und erhält seinen Entwurf. Nach einem Neustart lässt sich die zitierte Version 1 weiterhin lesen. Ein Zugriff auf ein anderes Projekt wird abgewiesen.

### Zweiter Schritt – Ablage über das Internet

- [ ] Bedarf anhand eines Tests mit zwei SYNAPSE-Installationen prüfen. Für Dialoge auf einem Rechner genügt der lokale Speicher.
- [ ] Eine authentifizierte HTTPS-API als weitere Implementierung von `IProjectFileStore` erproben. SFTP als Alternative für den reinen Dateitransfer bewerten. Zugangsdaten verbleiben bei SYNAPSE.
- [ ] Projektberechtigungen und Versionsprüfung auf dem Server durchsetzen. Bei HTTP Änderungen mit [ETag und If-Match](https://www.rfc-editor.org/rfc/rfc9110.html#section-13.1.1) absichern.
- [ ] Netzunterbrüche, wiederholte Anfragen und widerrufene Rechte testen. Unklare Speicherergebnisse vor einem erneuten Schreibversuch abgleichen.

**Abnahme** – Zwei Rechner sehen denselben freigegebenen Stand. Ein Verbindungsabbruch nach dem Speichern erzeugt beim Wiederholen keine doppelte Version. Zugangsdaten erscheinen weder im Modellkontext noch in den Dialogprotokollen.

## P03 – Lange Gesprächsverläufe zusammenfassen

**Priorität mittel**

- [ ] Strategie zur kontrollierten Kontextkomprimierung entwickeln. Belegte, widerlegte und offene Aussagen getrennt erhalten.
- [ ] Ursprüngliche Messberichte, zentrale Definitionen und zitierte Dateiversionen unverändert referenzieren.
- [ ] Das vollständige Originalprotokoll unabhängig vom gekürzten Modellkontext erhalten.
- [ ] Tokenverbrauch und Informationsverlust anhand desselben Gesprächs mit und ohne Zusammenfassung vergleichen.

**Abnahme** – Eine Stichprobe aus Aussagen und Gegenbeispielen lässt sich aus der Zusammenfassung auf die ursprünglichen Beiträge und Belege zurückführen.

## P04 – BalancedBoundaryCarryScaling

**Priorität:** Mittel | **Status:** Offen  
**Bereich:** Computational Laboratory

- [ ] Reproduzierbare Stichproben mit gleich langen Primfaktoren (10, 14 und 18 Bit) erstellen.
- [ ] Je 2000 Primzahlpaare mit festem Zufallsseed untersuchen.
- [ ] Balancierte Basen 3, 5, 7, 9, 11 und 13 vergleichen.
- [ ] Globale Carry-Komplexität sowie untere, mittlere und obere Carry-Positionen auswerten.
- [ ] Feste Basisstrategien, insbesondere Basis 3 balanciert, als Referenz verwenden.
- [ ] Asymptotische Hypothesen kritisch prüfen; keine Extrapolation als Beweis ausgeben.
- [ ] Experiment in das Menü und die Markdown-/JSON-Berichterstellung integrieren.

## P05 – Weitere Forschungsfunktionen

**Priorität:** Niedrig | **Status:** Offen

- [ ] Strukturierte Hypothesenverwaltung mit Status und Belegreferenzen.
- [ ] Faktorisierungs-Benchmarks mit bekannten Referenzverfahren.
- [ ] Unabhängige Testdaten und Vergleich der Vorhersageheuristiken mit festen Basisstrategien.
