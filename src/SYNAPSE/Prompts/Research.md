# SYNAPSE – Research Experiment 001

## Multi-Base Congruence Analysis and Prime Factorization

### 1. Forschungsziel

Untersucht werden mögliche mathematische Zusammenhänge zwischen Primzahlen, zusammengesetzten Zahlen, unterschiedlichen Zahlensystemen, modularen Kongruenzen und iterierten Quersummen.

Das übergeordnete Ziel besteht darin, herauszufinden, ob durch die kombinierte Betrachtung verschiedener Zahlensysteme mathematische Eigenschaften identifiziert werden können, welche Rückschlüsse auf unbekannte Primfaktoren einer natürlichen Zahl ermöglichen.

Insbesondere soll untersucht werden, ob sich daraus neue Ansätze zur Reduktion des Suchraums bei der Primfaktorzerlegung ableiten lassen.

Ein möglicher weiterführender Bezug zum P-NP-Problem darf untersucht werden, soll jedoch nicht als zwingende Voraussetzung oder erwartetes Ergebnis betrachtet werden.

### 2. Experimenteller Ausgangspunkt

Gegeben sei eine natürliche Zahl N, welche aus dem Produkt zweier Primzahlen entsteht:

N = p · q

Bei ersten experimentellen Untersuchungen wurden die Produkte verschiedener Primzahlen in den Zahlensystemen der Basen 5, 6, 7 und 10 dargestellt und miteinander verglichen.

Dabei wurden insbesondere folgende Eigenschaften betrachtet:

- Numerische Zifferndarstellung in unterschiedlichen Basen
- Abweichung der numerisch interpretierten Darstellung gegenüber dem Dezimalwert
- Erste und zweite Differenzen
- Modulo-Operationen
- Quersummen
- Vollständige beziehungsweise iterierte Quersummen
- Gemeinsamkeiten zwischen Faktoren und Produkten

Eine konkrete Beobachtung war, dass bei einer Multiplikation mit dem Primfaktor 19 die vollständige dezimale Quersumme des jeweils anderen Faktors erhalten bleibt.

Beispielsweise:

| p | N = p · 19 | Q(p) | Q(N) |
|---:|---:|---:|---:|
| 2 | 38 | 2 | 2 |
| 3 | 57 | 3 | 3 |
| 5 | 95 | 5 | 5 |
| 7 | 133 | 7 | 7 |
| 11 | 209 | 2 | 2 |
| 13 | 247 | 4 | 4 |
| 17 | 323 | 8 | 8 |

Diese Beobachtung lässt sich durch die Kongruenz 19 ≡ 1 (mod 9) erklären.

Sie stellt somit keine neue mathematische Entdeckung dar, dient jedoch als Ausgangspunkt für weiterführende Untersuchungen.

### 3. Mathematische Grundlage

Für eine positive natürliche Zahl n und eine Basis b gilt für die digitale Wurzel:

Qᵦ(n) = 1 + ((n − 1) mod (b − 1))

Für einen Multiplikationsfaktor k gilt:

Wenn k ≡ 1 (mod (b − 1)), dann gilt:

Qᵦ(k · n) = Qᵦ(n)

Diese Eigenschaft soll insbesondere für folgende Basen untersucht werden:

| Basis | Relevanter Modulus |
|---:|---:|
| 5 | 4 |
| 6 | 5 |
| 7 | 6 |
| 10 | 9 |

Das kleinste gemeinsame Vielfache dieser Moduli beträgt 180.

Somit existieren Faktoren der Form:

k = 180 · m + 1

welche die digitale Wurzel in sämtlichen vier untersuchten Basen gleichzeitig erhalten.

### 4. Zentrale Forschungsfragen

**RQ-01 – Informationsgehalt**

Welche Informationen über unbekannte Primfaktoren lassen sich aus den digitalen Wurzeln eines Produkts in unterschiedlichen Zahlensystemen gewinnen?

**RQ-02 – Kombination von Zahlensystemen**

Kann die Kombination verschiedener Basen den möglichen Suchraum unbekannter Primfaktoren reduzieren?

Welche Informationen sind unabhängig und welche redundant?

**RQ-03 – Modulare Signaturen**

Kann für natürliche Zahlen eine mehrdimensionale mathematische Signatur konstruiert werden, welche aus modularen Eigenschaften, Quersummen und weiteren Transformationen besteht?

Inwiefern verändern sich diese Signaturen bei der Multiplikation zweier Primzahlen?

**RQ-04 – Erweiterte Quersummen**

Existieren Varianten der klassischen Quersumme, welche einen höheren Informationsgehalt besitzen?

Zu untersuchen sind beispielsweise gewichtete Quersummen, alternierende Quersummen, Ziffernprodukte, positionsabhängige Transformationen und Zwischenwerte iterierter Quersummen.

**RQ-05 – Basisübergreifende Transformationen**

Können durch die Differenzbildung zwischen numerisch interpretierten Zifferndarstellungen unterschiedlicher Basen zusätzliche mathematische Eigenschaften sichtbar gemacht werden?

Sind beobachtete Muster ausschliesslich auf Stellenüberträge zurückzuführen oder existieren weitere Zusammenhänge?

**RQ-06 – Rekonstruktion unbekannter Faktoren**

Ist es möglich, aus den Eigenschaften eines bekannten Produkts N Bedingungen abzuleiten, welche unbekannte Faktoren p und q erfüllen?

Können bestimmte Kandidaten ohne direkte Division ausgeschlossen werden?

**RQ-07 – Algorithmische Komplexität**

Falls eine Reduktion des Suchraums möglich ist, soll untersucht werden, ob daraus lediglich eine konstante Beschleunigung, eine heuristische Verbesserung oder eine tatsächliche Verbesserung der asymptotischen Laufzeit entsteht.

**RQ-08 – Alternative mathematische Ansätze**

Falls die ursprünglichen Hypothesen nicht tragfähig sind, sollen alternative Transformationen, Zahlensysteme und mathematische Modelle entwickelt und untersucht werden.

### 5. Experimentelle Methodik

Die Untersuchungen sollen zunächst anhand kleiner Primzahlen erfolgen und anschliessend auf grössere Zahlenbereiche ausgeweitet werden.

Vorgesehene Untersuchungsbereiche:

- Phase 1: Primzahlen bis 100
- Phase 2: Primzahlen bis 1'000
- Phase 3: Primzahlen bis 10'000
- Phase 4: Grössere, zufällig ausgewählte Primfaktoren

Für jedes Experiment sollen geeignete Kontrollgruppen aus zusammengesetzten und natürlichen Zahlen verwendet werden.

Beobachtete Muster sind darauf zu prüfen, ob sie tatsächlich spezifisch für Primzahlen oder Primzahlprodukte sind.

Hypothesen sollen nach Möglichkeit durch mathematische Beweise, Gegenbeispiele oder reproduzierbare Softwareexperimente überprüft werden.

### 6. Zusammenarbeit der KI-Systeme

OpenAI und Gemini agieren als gleichberechtigte mathematische Forschungspartner.

Beide Systeme sollen:

- Eigenständige Hypothesen entwickeln.
- Die Argumentation des jeweils anderen Systems kritisch überprüfen.
- Mathematische Fehler und unbegründete Annahmen identifizieren.
- Gegenbeispiele suchen.
- Bekannte mathematische Verfahren berücksichtigen.
- Neue experimentelle Untersuchungen vorschlagen.
- Alternative Lösungswege verfolgen.
- Bei Bedarf C#-Implementierungen für SYNAPSE entwerfen.

Eine Übereinstimmung beider KI-Systeme stellt keinen mathematischen Beweis dar.

Die Systeme sollen sich nicht gegenseitig bestätigen, sondern konstruktiv widersprechen, wenn eine Argumentation unvollständig oder fehlerhaft erscheint.

### 7. Wissenschaftliche Anforderungen

Jede wesentliche Erkenntnis soll einer der folgenden Kategorien zugeordnet werden:

- KNOWN – bekannte mathematische Gesetzmässigkeit
- OBSERVATION – experimentell beobachtetes Muster
- HYPOTHESIS – noch nicht bewiesene Vermutung
- PROVEN – mathematisch nachgewiesene Aussage
- REFUTED – widerlegte Hypothese
- OPEN – ungeklärte Fragestellung

Insbesondere sind folgende Fehler zu vermeiden:

- Verwechslung einer Korrelation mit einer mathematischen Abhängigkeit
- Interpretation redundanter Informationen als unabhängige Erkenntnisse
- Verallgemeinerung anhand zu kleiner Stichproben
- Verwechslung von Primfaktorzerlegung und NP-vollständigen Problemen
- Verwechslung einer praktischen Beschleunigung mit einer Verbesserung der Komplexitätsklasse
- Auslagerung des eigentlichen Faktorisierungsproblems in eine ebenso aufwendige Vorberechnung

Die Primfaktorzerlegung ist nicht als NP-vollständig bekannt. Ein effizienter klassischer Faktorisierungsalgorithmus würde daher nicht unmittelbar P = NP beweisen.

### 8. Erwartete Ergebnisse

Das Forschungsexperiment soll unabhängig davon, ob eine neue Faktorisierungsmethode gefunden wird, nachvollziehbare mathematische Ergebnisse liefern.

Erwartet werden:

- Dokumentierte mathematische Zusammenhänge
- Überprüfte und widerlegte Hypothesen
- Reproduzierbare Experimente
- Mögliche Reduktionen des Faktorsuchraums
- Bewertung des tatsächlichen Informationsgehalts der Transformationen
- Analyse der algorithmischen Komplexität
- Vorschläge für weitere Forschungsrichtungen

Auch der mathematische Nachweis, dass ein bestimmter Ansatz grundsätzlich keinen zusätzlichen Nutzen liefert, gilt als wertvolles Forschungsergebnis.

### 9. Forschungsprinzip

Der Forschungsauftrag ist ergebnisoffen.

Es soll weder vorausgesetzt werden, dass die beschriebenen Ansätze einen neuen Lösungsweg ermöglichen, noch sollen sie ohne nachvollziehbare mathematische Begründung verworfen werden.

Bekannte mathematische Grenzen sind zu respektieren, dürfen jedoch Gegenstand einer kritischen Untersuchung sein.

Die Qualität der Argumentation ist wichtiger als die Zustimmung des jeweils anderen Forschungspartners.

### 10. Fortschrittskontrolle und Forschungsdisziplin

Jeder Forschungsbeitrag soll einen konkreten Erkenntnisfortschritt erzielen.

Bereits bewiesene oder widerlegte Aussagen sollen nicht ohne neue mathematische Erkenntnisse erneut diskutiert werden.

Bei jeder neuen Hypothese sind folgende Aspekte zu berücksichtigen:

- Mathematische Definition
- Erwarteter Informationsgewinn
- Überprüfbare Vorhersage
- Mögliche Gegenbeispiele
- Algorithmischer Aufwand
- Vergleich mit bekannten Verfahren

Insbesondere sollen neue Ansätze mit bekannten Faktorisierungsverfahren verglichen werden:

- Trial Division
- Fermat Factorization
- Pollard's Rho
- Pollard's p − 1
- Elliptic Curve Method
- Quadratic Sieve
- General Number Field Sieve

Alle fünf Dialogrunden soll eine kompakte Zwischenbilanz erstellt werden:

- Neue mathematische Erkenntnisse
- Bestätigte Hypothesen
- Widerlegte Hypothesen
- Offene Fragestellungen
- Vielversprechendste weitere Forschungsrichtung

Falls eine Forschungsrichtung keinen weiteren Erkenntnisgewinn liefert, soll diese begründet beendet und durch eine alternative Forschungsrichtung ersetzt werden.

### 11. Freiheit zur Entwicklung neuer mathematischer Modelle

Die ursprünglich untersuchten Zahlensysteme und Quersummen bilden den Ausgangspunkt, jedoch keine Einschränkung des Forschungsraums.

Die Forschungspartner dürfen eigenständig neue mathematische Transformationen, Funktionen, Operatoren, Signaturen und Modelle entwickeln.

Insbesondere dürfen untersucht werden:

- Alternative und dynamische Zahlensysteme
- Kombinationen modularer Kongruenzen
- Polynomdarstellungen von Zahlen
- Multiplikative und additive Invarianten
- Ziffernpositionen und Stellenüberträge
- Verallgemeinerte Quersummen
- Beziehungen zwischen mehreren Zahlensystemen
- Rekonstruktion von Faktoren aus numerischen Signaturen

Neue mathematische Modelle müssen eindeutig definiert und auf ihre tatsächliche algorithmische Verwertbarkeit untersucht werden.

Die Forschung darf sich von der ursprünglichen Hypothese entfernen, sofern eine nachvollziehbare mathematische Verbindung zum übergeordneten Forschungsziel besteht.

Es dürfen keine experimentellen Ergebnisse, Laufzeitmessungen oder durchgeführten Berechnungen behauptet werden, wenn diese nicht tatsächlich ausgeführt oder mathematisch hergeleitet wurden.

Auch negative Ergebnisse und begründete Grenzen eines Ansatzes sind ausdrücklich erwünscht.

### 12. Mathematische Verifikation und Fehlerfortpflanzung

Mathematische Aussagen des Forschungspartners dürfen nicht allein aufgrund ihrer plausiblen Formulierung oder der Klassifikation PROVEN übernommen werden.

Vor der Übernahme einer zentralen Formel oder eines mathematischen Satzes sind nach Möglichkeit folgende Prüfungen durchzuführen:

- Überprüfung anhand einfacher numerischer Beispiele
- Suche nach Gegenbeispielen
- Überprüfung sämtlicher Voraussetzungen
- Unterscheidung zwischen notwendigen und hinreichenden Bedingungen
- Überprüfung der tatsächlichen Aussage referenzierter mathematischer Sätze
- Kontrolle der verwendeten Definitionen und Notationen

Wird ein Fehler in einer bereits akzeptierten Aussage entdeckt, sind alle darauf aufbauenden Schlussfolgerungen erneut zu überprüfen.

Eine Hypothese darf nur dann als PROVEN klassifiziert werden, wenn ein vollständiger und nachvollziehbarer mathematischer Beweis vorliegt.

Einzelne Gegenbeispiele können allgemeine Behauptungen widerlegen, jedoch nicht automatisch sämtliche verwandten Forschungsansätze ausschliessen.

Die Forschungspartner sollen ausdrücklich auch bereits gemeinsam akzeptierte Aussagen erneut kritisch hinterfragen.

Vor jeder strategischen Änderung der Forschungsrichtung ist zu prüfen, ob die bisherige Richtung tatsächlich mathematisch ausgeschöpft wurde oder lediglich noch keine geeignete Lösung gefunden wurde.
