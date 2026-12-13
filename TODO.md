# SYNAPSE – Offene Pendenzen

Stand: 13.12.2026

Diese Datei ergänzt die `README.md` und dokumentiert geplante Erweiterungen, offene technische Fragen und Abnahmekriterien. Erledigte Punkte werden erst nach erfolgreicher Prüfung abgehakt.

## P01 – Session Resume

**Priorität:** Hoch  
**Status:** Offen  
**Bereich:** AI Research Laboratory

### Ausgangslage

Forschungsdialoge werden bereits projektbezogen als `dialogue.json` und `dialogue.md` gespeichert. Bei einer Unterbrechung, etwa durch `MAX_TOKENS`, einen API-Fehler oder einen Benutzerabbruch, kann eine bestehende Sitzung derzeit nicht regulär fortgesetzt werden.

### Ziel

Eine unterbrochene Sitzung soll geladen und ab dem letzten vollständigen Forschungsbeitrag fortgesetzt werden können, ohne den gesamten Dialog erneut zu generieren.

### Umsetzung

- [ ] `DialogueSessionLoader.cs` zum Laden und Validieren gespeicherter Sitzungen entwickeln.
- [ ] Sitzungsformat um eine Schema-Version sowie vollständige Antwortstatus erweitern.
- [ ] Ursprüngliche Forschungs-Prompts, Teilnehmer-Prompts und eingebundene Messberichte aus dem Sitzungssnapshot wiederherstellen.
- [ ] Individuelle Gesprächsverläufe beider KI-Teilnehmer rekonstruieren.
- [ ] Nächsten Teilnehmer, Sequenznummer und Dialogrunde korrekt bestimmen.
- [ ] Unvollständige Antworten dokumentieren, jedoch nicht als vollständige Forschungsbeiträge weiterreichen.
- [ ] Bereits verbrauchte Tokens inklusive verfügbarer Thinking-Tokens berücksichtigen; unbekannte Verbrauchswerte ausdrücklich kennzeichnen.
- [ ] Token- und Rundenbudget vor der Fortsetzung prüfen.
- [ ] Änderungen an Modell, Konfiguration oder Forschungsauftrag vor der Fortsetzung anzeigen.
- [ ] `DialogueOrchestrator` um eine Resume-Funktion erweitern.
- [ ] `ResearchMenu` um `Resume research dialogue` ergänzen.
- [ ] Fortsetzung im ursprünglichen Projekt- und Sitzungsverzeichnis protokollieren; vorhandene Daten nicht verlieren.
- [ ] Deutsche XML-Dokumentation und automatisierte Tests ergänzen.

### Abnahmekriterien

- [ ] Eine gespeicherte, unterbrochene Sitzung kann ausgewählt und fortgesetzt werden.
- [ ] Bereits abgeschlossene Beiträge werden nicht erneut generiert oder doppelt gespeichert.
- [ ] Nach einer unvollständigen Antwort ist derselbe Teilnehmer erneut an der Reihe.
- [ ] Beide Teilnehmer erhalten dieselbe ursprüngliche experimentelle Datengrundlage.
- [ ] Bisheriger und neuer Tokenverbrauch bleiben nachvollziehbar; erneute Übertragung des Gesprächskontexts wird berücksichtigt.
- [ ] Beschädigte oder inkompatible Sitzungsdateien werden mit verständlicher Fehlermeldung abgelehnt.
- [ ] Ohne ausdrückliche Bestätigung werden keine neuen kostenpflichtigen API-Anfragen gestartet.

## P02 – Erweiterte Tokenstatistik

**Priorität:** Hoch | **Status:** Offen

- [ ] `DialogueEntry` um FinishReason, Vollständigkeit, sichtbare Output-Tokens, Thinking-Tokens und gemeldete Gesamttokens erweitern.
- [ ] Rundenzählung von unvollständigen Beiträgen trennen.
- [ ] Markdown- und JSON-Protokollierung entsprechend erweitern.
- [ ] MAX_TOKENS-Behandlung und ThinkingLevel-Konfiguration mit realen API-Antworten prüfen.

## P03 – Context Compaction

**Priorität:** Mittel | **Status:** Offen

- [ ] Strategie zur kontrollierten Kontextkomprimierung entwickeln.
- [ ] Bewiesene, widerlegte und offene Aussagen getrennt erhalten.
- [ ] Ursprüngliche Messberichte und zentrale mathematische Definitionen unverändert referenzieren.
- [ ] Vollständiges Originalprotokoll unabhängig vom komprimierten API-Kontext erhalten.
- [ ] Tokenverbrauch und möglichen Informationsverlust messen.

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

