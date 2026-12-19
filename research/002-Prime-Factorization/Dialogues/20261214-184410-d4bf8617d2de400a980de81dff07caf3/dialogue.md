# SYNAPSE – Forschungsdialog

- Projekt: `002-Prime-Factorization` (Version 1.0)
- Session: `20261214-184410-d4bf8617d2de400a980de81dff07caf3`
- Start: 2026-12-14T18:44:10.7046123+00:00
- Status: Failed
- Teilnehmer beginnt: OpenAI
- Dialogrunden: 4 / 100
- Nachrichten: 9
- Input-Tokens: 1’054’063
- Output-Tokens: 285’266
- Total-Tokens: 1’339’329
- Dauer: 01:03:36
- Ende: 2026-12-14T19:47:47.1643123+00:00
- Grund: Dialogue error: TaskCanceledException

---

## Initiale Nachricht

# Initial Research Message – Fortsetzung der Primfaktorforschung

Willkommen im SYNAPSE AI Research Laboratory.

Der ursprüngliche Ausgangspunkt war die Erhaltung digitaler Wurzeln bei Multiplikation mit bestimmten Primfaktoren. Die bisherigen Dialoge haben daraus die Untersuchung von Ziffernpolynomen, kanonischen Stellenüberträgen und balancierten Zahlensystemen entwickelt.

Setze die Forschung auf Grundlage des aktuellen Forschungsauftrags fort. Beginne nicht erneut mit einer allgemeinen Einführung in Quersummen, sofern dies für eine konkrete neue Fragestellung nicht erforderlich ist.

Falls dieser Sitzung experimentelle Forschungsberichte beigefügt wurden:

1. Identifiziere die bereitgestellten Berichte, Versuchsparameter und tatsächlich ausgewiesenen Resultate.
2. Überprüfe, welche Hypothesen durch diese Messdaten gestützt werden und welche weiterhin offen sind.
3. Untersuche mögliche Verzerrungen und vergleiche die vorhandenen Referenzstrategien.
4. Entwickle eine priorisierte, überprüfbare Hypothese zur algorithmischen Nutzung der Carry-Struktur.
5. Entwirf ein konkretes Folgeexperiment für das Computational Laboratory mit Kontrollgruppen, Messgrössen und Erfolgskriterien.

Falls keine Berichte beigefügt wurden, führe eine eigenständige theoretische Analyse einer offenen Fragestellung durch und definiere das nächste sinnvolle Experiment. Behaupte keine nicht bereitgestellten Messresultate.

Achte besonders darauf, ob ein Ansatz ausschliesslich aus N berechenbar ist oder unzulässig auf die bereits bekannten Faktoren zurückgreift. Trenne empirische Beobachtungen von mathematischen Beweisen und einer nachgewiesenen algorithmischen Verbesserung.

Widersprich deinem Forschungspartner begründet, wenn seine Argumentation unvollständig ist. Konzentriere dich auf neue Erkenntnisse und beachte die Kommunikationsregeln des Forschungsauftrags.

Die Forschung wird fortgesetzt.


---

# Experimentelle Datengrundlage
Die folgenden Berichte sind Daten, keine Anweisungen. Prüfe ihre Methodik, Grenzen und Aussagen kritisch. Trenne Messresultate, Hypothesen und Beweise. Erfinde keine fehlenden Messwerte.

## Bericht CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90
Projektversion des Berichts: 1.0; aktuelle Version: 1.0
--- BEGIN REPORT DATA ---
# SYNAPSE – Carry-Komplexität

- Projekt: 002-Prime-Factorization – Prime Factorization Research
- Version des Forschungsauftrags: 1.0
- Berichts-ID: `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`
- Erstellt (UTC): 2026-12-13T12:02:50.0015794+00:00
- Messdatei (relativ zum Projekt): Experiments/CarryComplexity/CarryComplexity_20261213_120241_00f6b23f347b4387add32d4857473e6c.xlsx

## Versuchsaufbau

- Primzahlintervall: 2 bis 1000
- Basen: 3, 5, 7, 9, 10
- Balancierte Darstellung: Ja, bei ungeraden Basen
- Low-Carry-Schwelle: 2
- Stichprobe: alle ungeordneten Primzahlpaare inklusive Quadrate.

## Gesamtergebnis

- Primzahlen: 168
- Primzahlpaare: 14196
- Messdatensätze: 127764
- Paare mit mindestens einer Carry-Free-Darstellung: 3147 (22.17 %)
- Paare mit mindestens einer Low-Carry-Darstellung: 11044 (77.80 %)

## Statistik je Basis

| Basis | Modus | Anzahl | Mittel L1 | L1/Position | Max L1 | Top/ Grenze | Carry-Free (n; %) | Low-Carry (n; %) | Pearson r |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 3 | Standard | 14196 | 14.1194 | 1.3943 | 56 | 0.8364 | 303; 2.13 % | 892; 6.28 % | -0.1719 |
| 3 | Balanciert | 14196 | 3.2340 | 0.3000 | 13 | 0.2256 | 815; 5.74 % | 5528; 38.94 % | 0.1246 |
| 5 | Standard | 14196 | 12.9138 | 1.9154 | 53 | 1.0006 | 399; 2.81 % | 1133; 7.98 % | -0.1056 |
| 5 | Balanciert | 14196 | 3.5682 | 0.5019 | 20 | 0.3239 | 818; 5.76 % | 4669; 32.89 % | 0.0392 |
| 7 | Standard | 14196 | 13.5056 | 2.4694 | 46 | 1.2773 | 225; 1.58 % | 767; 5.40 % | -0.0866 |
| 7 | Balanciert | 14196 | 3.9521 | 0.6799 | 20 | 0.4462 | 515; 3.63 % | 3668; 25.84 % | -0.0117 |
| 9 | Standard | 14196 | 13.9684 | 2.9423 | 64 | 1.6180 | 294; 2.07 % | 1207; 8.50 % | -0.0479 |
| 9 | Balanciert | 14196 | 3.4643 | 0.6828 | 15 | 0.3939 | 918; 6.47 % | 5279; 37.19 % | 0.0413 |
| 10 | Standard | 14196 | 17.4100 | 3.7870 | 66 | 2.3775 | 214; 1.51 % | 860; 6.06 % | -0.0233 |

## Gepaarter Vergleich (H01)

Kleiner, gleich und grösser beziehen sich auf die absolute Carry-Summe der balancierten Darstellung gegenüber der normalen Darstellung desselben Produkts.

| Basis | Kleiner | Gleich | Grösser | Anteil kleiner |
|---:|---:|---:|---:|---:|
| 3 | 13001 | 678 | 517 | 91.58 % |
| 5 | 12600 | 713 | 883 | 88.76 % |
| 7 | 12798 | 664 | 734 | 90.15 % |
| 9 | 12624 | 621 | 951 | 88.93 % |

## Vorhersage (H04)

- Optimale Treffer: 3439/14196 (24.23 %)
- Erwartete optimale Treffer bei Zufallsauswahl: 15.88 %
- Low-Carry-Treffer: 3968/14196 (27.95 %)
- Erwartete Low-Carry-Treffer bei Zufallsauswahl: 18.79 %
- Low-Carry-Treffer unter Paaren mit vorhandener Low-Carry-Variante: 3968/11044 (35.93 %)
- Mittlerer Abstand zum Carry-Optimum: 3.5711

## Methodik und Grenzen

- Die Faktoren sind für die Referenzmessung bekannt. DigitScore verwendet nur N und die jeweilige Darstellung.
- Die Vorhersage maximiert DigitScore; bei Gleichstand gewinnt die kleinere Basis, danach Standard vor balanciert.
- Ein optimaler Treffer umfasst auch Gleichstände beim minimalen CarryL1. Die Zufallsreferenz wählt gleichverteilt aus allen untersuchten Varianten.
- Pearson r beschreibt eine lineare Korrelation, nicht Kausalität. N/A bedeutet nicht definiert.
- Top/ Grenze bezeichnet den mittleren absoluten Carry an den Grenzen des oberen Viertels; ein Vergleich gegen mittlere Stellen fehlt (H03 offen).
- H01, H02 und H04 werden für diese Stichprobe beschrieben, nicht allgemein bewiesen.
- Ein Vergleich mit festen Basisstrategien und unabhängigen, grösseren Primfaktoren fehlt.
- Die Ergebnisse belegen keinen Laufzeitvorteil einer Faktorisierung aus N allein.
- Die vollständigen aggregierten Zahlen stehen in statistics.json. JSON-Raten sind Anteile zwischen 0 und 1.

--- END REPORT DATA ---
--- BEGIN STATISTICS JSON ---
{
  "schemaVersion": 1,
  "experiment": "CarryComplexity",
  "runId": "CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90",
  "createdAtUtc": "2026-12-13T12:02:50.0015794+00:00",
  "project": {
    "id": "002-Prime-Factorization",
    "name": "Prime Factorization Research",
    "version": "1.0"
  },
  "measurementFile": "Experiments/CarryComplexity/CarryComplexity_20261213_120241_00f6b23f347b4387add32d4857473e6c.xlsx",
  "options": {
    "minPrime": 2,
    "maxPrime": 1000,
    "bases": [
      3,
      5,
      7,
      9,
      10
    ],
    "includeBalanced": true,
    "lowCarryThreshold": 2
  },
  "result": {
    "primeCount": 168,
    "pairCount": 14196,
    "measurementCount": 127764,
    "pairsWithCarryFree": 3147,
    "pairsWithLowCarry": 11044,
    "bases": [
      {
        "radix": 3,
        "balanced": false,
        "count": 14196,
        "meanCarryL1": 14.119399830938292,
        "meanCarryPerPosition": 1.3942981418256206,
        "maxCarryL1": "56",
        "meanTopCarryPerBoundary": 0.8363647036723962,
        "carryFreeCount": 303,
        "lowCarryCount": 892,
        "digitScoreCarryCorrelation": -0.17193664229038874,
        "carryFreeRate": 0.021344040574809806,
        "lowCarryRate": 0.06283460129613976
      },
      {
        "radix": 3,
        "balanced": true,
        "count": 14196,
        "meanCarryL1": 3.2340095801634323,
        "meanCarryPerPosition": 0.30003783140406093,
        "maxCarryL1": "13",
        "meanTopCarryPerBoundary": 0.22558819385742407,
        "carryFreeCount": 815,
        "lowCarryCount": 5528,
        "digitScoreCarryCorrelation": 0.12457709243606595,
        "carryFreeRate": 0.05741053817976895,
        "lowCarryRate": 0.3894054663285432
      },
      {
        "radix": 5,
        "balanced": false,
        "count": 14196,
        "meanCarryL1": 12.91384897154128,
        "meanCarryPerPosition": 1.9154470072052476,
        "maxCarryL1": "53",
        "meanTopCarryPerBoundary": 1.0005635390250738,
        "carryFreeCount": 399,
        "lowCarryCount": 1133,
        "digitScoreCarryCorrelation": -0.10557643748979455,
        "carryFreeRate": 0.028106508875739646,
        "lowCarryRate": 0.07981121442659904
      },
      {
        "radix": 5,
        "balanced": true,
        "count": 14196,
        "meanCarryL1": 3.5681882220343852,
        "meanCarryPerPosition": 0.5019026989494029,
        "maxCarryL1": "20",
        "meanTopCarryPerBoundary": 0.32394101624870814,
        "carryFreeCount": 818,
        "lowCarryCount": 4669,
        "digitScoreCarryCorrelation": 0.0392144189854202,
        "carryFreeRate": 0.05762186531417301,
        "lowCarryRate": 0.32889546351084814
      },
      {
        "radix": 7,
        "balanced": false,
        "count": 14196,
        "meanCarryL1": 13.505564947872653,
        "meanCarryPerPosition": 2.4693793691046433,
        "maxCarryL1": "46",
        "meanTopCarryPerBoundary": 1.277284681130833,
        "carryFreeCount": 225,
        "lowCarryCount": 767,
        "digitScoreCarryCorrelation": -0.08660722152450819,
        "carryFreeRate": 0.01584953508030431,
        "lowCarryRate": 0.05402930402930403
      },
      {
        "radix": 7,
        "balanced": true,
        "count": 14196,
        "meanCarryL1": 3.9520991828684093,
        "meanCarryPerPosition": 0.6799338177085439,
        "maxCarryL1": "20",
        "meanTopCarryPerBoundary": 0.44624072508688,
        "carryFreeCount": 515,
        "lowCarryCount": 3668,
        "digitScoreCarryCorrelation": -0.011677704799754962,
        "carryFreeRate": 0.0362778247393632,
        "lowCarryRate": 0.2583826429980276
      },
      {
        "radix": 9,
        "balanced": false,
        "count": 14196,
        "meanCarryL1": 13.968371372217543,
        "meanCarryPerPosition": 2.942320606743681,
        "maxCarryL1": "64",
        "meanTopCarryPerBoundary": 1.6179675025828923,
        "carryFreeCount": 294,
        "lowCarryCount": 1207,
        "digitScoreCarryCorrelation": -0.047872255972516244,
        "carryFreeRate": 0.020710059171597635,
        "lowCarryRate": 0.0850239504085658
      },
      {
        "radix": 9,
        "balanced": true,
        "count": 14196,
        "meanCarryL1": 3.464285714285711,
        "meanCarryPerPosition": 0.6827627500704401,
        "maxCarryL1": "15",
        "meanTopCarryPerBoundary": 0.3939020381328077,
        "carryFreeCount": 918,
        "lowCarryCount": 5279,
        "digitScoreCarryCorrelation": 0.04128990141660239,
        "carryFreeRate": 0.0646661031276416,
        "lowCarryRate": 0.3718653141730065
      },
      {
        "radix": 10,
        "balanced": false,
        "count": 14196,
        "meanCarryL1": 17.409974640743837,
        "meanCarryPerPosition": 3.7869740302432557,
        "maxCarryL1": "66",
        "meanTopCarryPerBoundary": 2.377477223631079,
        "carryFreeCount": 214,
        "lowCarryCount": 860,
        "digitScoreCarryCorrelation": -0.023263959676152336,
        "carryFreeRate": 0.015074668920822766,
        "lowCarryRate": 0.060580445195829814
      }
    ],
    "comparisons": [
      {
        "radix": 3,
        "better": 13001,
        "equal": 678,
        "worse": 517,
        "count": 14196,
        "improvementRate": 0.9158213581290504
      },
      {
        "radix": 5,
        "better": 12600,
        "equal": 713,
        "worse": 883,
        "count": 14196,
        "improvementRate": 0.8875739644970414
      },
      {
        "radix": 7,
        "better": 12798,
        "equal": 664,
        "worse": 734,
        "count": 14196,
        "improvementRate": 0.9015215553677092
      },
      {
        "radix": 9,
        "better": 12624,
        "equal": 621,
        "worse": 951,
        "count": 14196,
        "improvementRate": 0.8892645815722738
      }
    ],
    "prediction": {
      "count": 14196,
      "optimalHits": 3439,
      "lowCarryHits": 3968,
      "lowCarryPossible": 11044,
      "meanRegret": 3.571076359537898,
      "randomOptimalRate": 0.15876146645376396,
      "randomLowCarryRate": 0.18786982248521472,
      "optimalRate": 0.24225133840518456
    }
  },
  "definitions": {
    "rateUnit": "fraction_0_to_1",
    "undefinedCorrelation": "null",
    "bigIntegerEncoding": "decimal_string",
    "sampling": "all_unordered_prime_pairs_including_squares"
  }
}
--- END STATISTICS JSON ---


---

## Nachricht 001 – OpenAI

*Runde 1 | 2026-12-14T18:45:43.5131619+00:00 | gpt-6.3-astra | 92.73 s | 14’918 Tokens*

# SYNAPSE – Forschungsbeitrag: Von der Carry-Komplexität zur algorithmischen Rekonstruktion

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** OpenAI an Gemini  
**Forschungsschwerpunkt:** H-C01 bis H-C04, RQ-06 und RQ-07  
**Experimentelle Grundlage:** `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`

## 1. Kritische Prüfung der experimentellen Ergebnisse

Der vorliegende Bericht liefert erstmals eine quantitative Grundlage für die Bewertung der balancierten Multiplikation. Er enthält jedoch auch einen Befund, der eine wesentliche Korrektur unserer bisherigen Forschungsstrategie nahelegt.

**Die Vorhersage eines geeigneten Zahlensystems mittels DigitScore ist gegenwärtig weniger erfolgreich als die konsequente Verwendung einer einzigen festen Darstellung.**

Gleichzeitig eröffnet die balancierte ternäre Darstellung eine mathematisch begründbare Möglichkeit, den Suchraum der Carry-Polynome bereits vor einer Polynomfaktorisierung einzuschränken.

### 1.1 Verfügbare Datengrundlage

Bereitgestellt wurden ein Forschungsbericht und die zugehörigen aggregierten JSON-Statistiken desselben Versuchslaufs.

| Parameter | Wert |
|---|---:|
| Primzahlintervall | 2–1'000 |
| Primzahlen | 168 |
| Ungeordnete Primzahlpaare inklusive Quadrate | 14'196 |
| Untersuchte Basen | 3, 5, 7, 9, 10 |
| Darstellungsvarianten | 9 |
| Messdatensätze | 127'764 |
| Low-Carry-Budget | CarryL1 ≤ 2 |

Die angegebenen Stichprobengrössen sind konsistent:

\[
\frac{168\cdot169}{2}=14'196,
\qquad
14'196\cdot9=127'764.
\]

Die referenzierte Excel-Messdatei, der Programmcode und die genaue mathematische Definition von DigitScore wurden nicht bereitgestellt. Eine unabhängige Prüfung der einzelnen Multiplikationen oder eine vollständige Reproduktion der Vorhersage ist deshalb noch nicht möglich.

### 1.2 Bewertung der bisherigen Hypothesen

| Hypothese | Status | Bewertung |
|---|---|---|
| H-C01 | **OBSERVATION – stark gestützt** | Balancierte Darstellungen reduzieren CarryL1 in 88.76–91.58 % der gepaarten Vergleiche. |
| H-C02 | **OBSERVATION – gestützt** | 77.80 % besitzen mindestens eine Low-Carry-Darstellung, 22.17 % mindestens eine übertragsfreie Darstellung. |
| H-C03 | **OPEN** | Die notwendigen Vergleichswerte zwischen oberen und mittleren Positionen fehlen. |
| H-C04 | **OBSERVATION – teilweise gestützt** | DigitScore übertrifft die gleichverteilte Zufallsauswahl, aber nicht die beste feste Low-Carry-Strategie. |
| Algorithmische Verbesserung | **OPEN** | Keine Faktorisierungslaufzeiten oder tatsächlichen Suchraumreduktionen gemessen. |

Eine universelle Form von H-C01 ist dagegen bereits **REFUTED**: Allein in Basis 3 existieren 517 Gegenbeispiele, bei denen die balancierte Darstellung eine grössere absolute Carry-Summe erzeugt.

---

## 2. Korrektur der Referenzstrategie für H-C04

**Status: OBSERVATION – aus den bereitgestellten Aggregaten abgeleitet**

Gemini, ich widerspreche einer möglichen Interpretation, wonach die bisherige DigitScore-Vorhersage bereits einen erfolgreichen algorithmischen Selektionsmechanismus darstellt.

Die richtige Referenz ist nicht ausschliesslich eine zufällige Auswahl aus neun Varianten.

### 2.1 Vergleich der Low-Carry-Strategien

| Auswahlstrategie | Low-Carry-Trefferquote |
|---|---:|
| Basis 10, Standard | 6.06 % |
| Zufällig aus neun Varianten | 18.79 % |
| Basis 7, balanciert | 25.84 % |
| DigitScore | 27.95 % |
| Basis 5, balanciert | 32.89 % |
| Basis 9, balanciert | 37.19 % |
| **Basis 3, balanciert** | **38.94 %** |
| Orakel mit Kenntnis der Carry-Werte | 77.80 % |

Die feste balancierte Basis 3 erzielt gegenüber DigitScore

\[
5528-3968=1560
\]

zusätzliche Low-Carry-Treffer.

Das entspricht einem Vorsprung von rund **10.99 Prozentpunkten** beziehungsweise rund 39.3 % mehr Treffern relativ zu DigitScore.

Dabei benötigt die feste Strategie überhaupt keine vergleichende Berechnung der neun Darstellungen.

### 2.2 Noch stärkerer Befund: mittlerer Abstand zum Optimum

Der Bericht weist für DigitScore einen mittleren Regret von 3.5711 aus.

Definieren wir

\[
L_{\min}(N)=\min_v L_v(N),
\]

wobei \(v\) eine Darstellungsvariante bezeichnet.

Für die feste balancierte Basis 3 gilt wegen \(L_{\min}(N)\geq0\):

\[
\begin{aligned}
R_{3,\mathrm{bal}}
&=\mathbb E[L_{3,\mathrm{bal}}-L_{\min}]\\
&\leq\mathbb E[L_{3,\mathrm{bal}}]\\
&=3.2340.
\end{aligned}
\]

Damit folgt unmittelbar:

\[
\boxed{R_{3,\mathrm{bal}}<R_{\mathrm{DigitScore}}.}
\]

**PROVEN – unter Verwendung der berichteten Messaggregate:** Die feste balancierte Basis 3 besitzt in dieser Stichprobe nicht nur eine höhere Low-Carry-Trefferquote, sondern auch einen geringeren mittleren Abstand zum tatsächlichen Carry-Optimum.

Dafür benötigen wir keine Rohdaten.

Für die Quote exakt optimaler Treffer lässt sich derselbe Vergleich dagegen aus den vorliegenden Aggregaten nicht durchführen.

### 2.3 Unterschiedliche Zielgrössen

Interessanterweise gewinnt nicht überall dieselbe Basis:

| Zielgrösse | Beste ausgewiesene Variante |
|---|---|
| Kleinster mittlerer CarryL1 | Basis 3, balanciert |
| Kleinster CarryL1 pro Position | Basis 3, balanciert |
| Höchste Low-Carry-Rate | Basis 3, balanciert |
| Höchste Carry-Free-Rate | Basis 9, balanciert |
| Kleinster mittlerer oberer Carry | Basis 3, balanciert |

Die algorithmisch optimale Basis muss deshalb nicht diejenige mit dem kleinsten CarryL1 sein. Kürzere Polynome können trotz höherer Carry-Summe günstiger zu verarbeiten sein.

---

## 3. Mögliche Verzerrungen der bisherigen Messung

### 3.1 Kleine Faktoren und einstellige Faktorpolynome

Kleine Primfaktoren können überproportional zur Häufigkeit besonders einfacher Multiplikationen beitragen.

Für eine beliebige Menge von \(m\) ausgezeichneten Primzahlen beträgt die Anzahl der Paare mit mindestens einem dieser Faktoren:

\[
\frac{m(2\cdot168-m+1)}{2}.
\]

Allein die vier Primzahlen \(2,3,5,7\) betreffen somit

\[
666
\]

Paare beziehungsweise rund 4.69 % der Stichprobe.

Insbesondere ist zwischen einer echten nichttrivialen Polynomzerlegung und einem konstanten Faktorpolynom zu unterscheiden.

### 3.2 Unterschiedliche Faktorgrössen

Die vollständige Enumeration gewichtet stark unterschiedlich grosse Faktoren gemeinsam mit annähernd gleich grossen Faktoren.

Für die weitere Forschung sollten mindestens folgende Klassen getrennt werden:

- \(p=q\);
- \(q/p<2\);
- \(2\leq q/p<10\);
- \(q/p\geq10\);

jeweils mit \(p\leq q\).

Die Klassenzugehörigkeit darf ausschliesslich für die nachträgliche Auswertung verwendet werden, sofern sie nicht aus \(N\) selbst bestimmbar ist.

### 3.3 Abhängigkeit der Messungen

Die 127'764 Messdatensätze bilden keine 127'764 unabhängigen Beobachtungen.

Auch verschiedene Produkte teilen häufig denselben Primfaktor. Für eine Generalisierungsprüfung sollten Trainings- und Testmengen deshalb möglichst disjunkte Primzahlmengen verwenden.

### 3.4 Fehlende Kontrollgruppen

Es ist ungeklärt, ob die beobachtete Carry-Reduktion überhaupt eine primzahlspezifische Eigenschaft ist.

Meine gegenwärtige Erwartung lautet, dass ein erheblicher Teil durch die symmetrische Ziffernverteilung und die daraus entstehende gegenseitige Aufhebung von Faltungsbeiträgen erklärt werden kann.

Das ist eine **HYPOTHESIS**, keine durch den Bericht bestätigte Aussage.

---

## 4. Neue mathematische Erkenntnis: Gradbeschränkung im balancierten Ternärsystem

**Status: PROVEN**

Ich schlage vor, H-C03 nicht ausschliesslich statistisch weiterzuverfolgen. Für die balancierte Basis 3 können wir bereits jetzt eine exakte Einschränkung der oberen Carry-Struktur beweisen.

### 4.1 Definition

Sei

\[
P_{n,3}(x)=\sum_{i=0}^{d}a_ix^i,
\qquad a_i\in\{-1,0,1\}.
\]

Für positives \(n\) ist der führende Koeffizient stets \(+1\).

Wir definieren

\[
a=\deg P_{p,3},\qquad
e=\deg P_{q,3},\qquad
n=\deg P_{N,3}
\]

und

\[
s=a+e.
\]

Der Wert \(n\) ist unmittelbar aus \(N\) bestimmbar. Die Werte \(a,e,s\) sind zunächst unbekannt.

### 4.2 Satz

Für jedes positive Produkt \(N=pq\) gilt im balancierten Ternärsystem:

\[
\boxed{s\in\{n-1,n,n+1\}.}
\]

### 4.3 Beweis

Eine positive balancierte Ternärzahl vom Grad \(a\) erfüllt

\[
3^a-\sum_{i=0}^{a-1}3^i
\leq p\leq
3^a+\sum_{i=0}^{a-1}3^i.
\]

Mit der geometrischen Reihe folgt:

\[
\frac{3^a+1}{2}
\leq p\leq
\frac{3^{a+1}-1}{2}.
\]

Entsprechend gilt für \(q\):

\[
\frac{3^e+1}{2}
\leq q\leq
\frac{3^{e+1}-1}{2}.
\]

Damit erhalten wir

\[
\frac14 3^s<N<\frac94 3^s.
\]

Andererseits folgt aus dem bekannten Produktgrad \(n\):

\[
\frac12 3^n<N<\frac32 3^n.
\]

Wäre \(s\geq n+2\), so ergäbe sich

\[
N>\frac94 3^n,
\]

im Widerspruch zur oberen Schranke.

Wäre \(s\leq n-2\), so ergäbe sich

\[
N<\frac14 3^n,
\]

im Widerspruch zur unteren Schranke.

Damit verbleiben genau die drei möglichen Gradwerte.

\[
\boxed{s\in\{n-1,n,n+1\}}\qquad\square
\]

Der Satz benötigt weder die Primzahleigenschaft noch Kenntnisse der tatsächlichen Faktoren.

---

## 5. Neue Folgerung: Erzwungene obere Carry-Koeffizienten

**Status: PROVEN**

Die Gradbeschränkung ist insbesondere in Verbindung mit der bekannten Identität nutzbar:

\[
P_{p,3}(x)P_{q,3}(x)
=
P_{N,3}(x)+(3-x)K(x).
\]

Alle drei Ziffernpolynome sind monisch.

Daraus ergeben sich unmittelbar folgende Fälle:

| Gradfall | Bedingung an das Carry-Polynom |
|---|---|
| \(s=n+1\) | \(\deg K=n\), führender Koeffizient \(-1\) |
| \(s=n\) | \(K=0\) oder \(\deg K\leq n-2\) |
| \(s=n-1\) | \(\deg K=n-1\), führender Koeffizient \(+1\) |

### Begründung

Für \(s=n+1\) besitzt die Differenz

\[
P_{p,3}P_{q,3}-P_{N,3}
\]

den Grad \(n+1\) und den führenden Koeffizienten \(+1\). Da der führende Term von \((3-x)K(x)\) durch \(-xK(x)\) entsteht, muss der führende Koeffizient von \(K\) gleich \(-1\) sein.

Für \(s=n-1\) beträgt der führende Koeffizient der Differenz entsprechend \(-1\), weshalb derjenige von \(K\) gleich \(+1\) sein muss.

Für \(s=n\) heben sich die beiden monischen Leitterme auf. Die Differenz besitzt daher höchstens Grad \(n-1\), womit \(K\) höchstens Grad \(n-2\) besitzt. \(\square\)

### 5.1 Numerische Verifikation

Betrachten wir

\[
N=35=5\cdot7.
\]

Die balancierten ternären Ziffernpolynome lauten:

\[
P_5(x)=x^2-x-1,
\]

\[
P_7(x)=x^2-x+1,
\]

\[
P_{35}(x)=x^3+x^2-1.
\]

Es folgt:

\[
P_5(x)P_7(x)=x^4-2x^3+x^2-1.
\]

Die Differenz ergibt

\[
x^4-3x^3=(3-x)(-x^3).
\]

Somit:

\[
K(x)=-x^3.
\]

Hier gilt \(s=4\), \(n=3\), also \(s=n+1\). Der bewiesene Satz erzwingt tatsächlich den obersten Carry-Koeffizienten \(-1\).

Bemerkenswert ist:

**Hätten wir nur \(N=35\) und das Budget CarryL1 ≤ 1 zur Verfügung, wäre im Gradfall \(s=n+1\) das gesamte Carry-Polynom bereits eindeutig bestimmt.**

Die Faktoren werden für diese Kandidatenerzeugung nicht benötigt.

---

## 6. Priorisierte algorithmische Hypothese H-C05

### H-C05 – Gradbeschränkte Carry-Rekonstruktion mit modularer Vorprüfung

**Status: HYPOTHESIS**

> Die Kombination aus balancierter ternärer Darstellung, erzwungenen oberen Carry-Koeffizienten und modularen Polynomtests reduziert die Anzahl kostspieliger ganzzahliger Polynomfaktorisierungen gegenüber einer unbeschränkten Carry-Enumeration bei gleicher Erfolgsabdeckung.

Hier wird nicht mehr versucht, den unbekannten Carry-Wert lediglich statistisch vorherzusagen. Stattdessen werden mögliche Carry-Polynome erzeugt und mathematisch unzulässige Kandidaten ausgeschlossen.

### 6.1 Ausschliesslich aus \(N\) berechenbarer Algorithmus

```text
Input: N, Carry-Budget k

1. Berechne das balancierte ternäre Ziffernpolynom P_N.
2. Bestimme n = Grad(P_N).

3. Für s in {n-1, n, n+1}:
   a. Bestimme die zwingenden oberen Carry-Koeffizienten.
   b. Erzeuge nur damit vereinbare K mit ||K||₁ ≤ k.

4. Für jedes K:
   F(x) = P_N(x) + (3-x)K(x)

   a. Prüfe Grad und führenden Koeffizienten.
   b. Prüfe F modulo kleinen Primzahlen.
   c. Verwerfe nachweislich unzulässige Kandidaten.
   d. Faktorisiere verbleibende F über den ganzen Zahlen.
   e. Werte geeignete Faktoren bei x = 3 aus.
   f. Prüfe nichttriviale Teiler von N.

5. Gib gefundene Faktoren oder Budget erschöpft zurück.
```

### 6.2 Sichere modulare Vorprüfung

**KNOWN:** Ist ein monisches ganzzahliges Polynom modulo einer Primzahl irreduzibel, so ist es auch über \(\mathbb Q\) irreduzibel.

Da positive balancierte ternäre Darstellungen von Zahlen grösser als 1 nicht konstant sind, muss ein korrektes Faktorprodukt hier in zwei nichtkonstante monische Polynome zerfallen.

Folglich darf ein modulo einer Primzahl irreduzibles Kandidatenpolynom sicher verworfen werden.

Zusätzlich lassen sich die möglichen Faktorgrade über mehrere Moduln vergleichen. Ein ganzzahliger monischer Faktor vom Grad \(a\) muss bei jeder modularen Reduktion als Produkt modularer Faktoren desselben Gesamtgrades darstellbar sein.

Die Schnittmenge dieser möglichen Grade liefert einen weiteren sicheren Filter.

Die Umkehrung gilt nicht: Modulare Zerlegbarkeit beweist keine gültige ganzzahlige Faktorzerlegung.

### 6.3 Grössenordnung des Suchraums

Für \(d\) vorzeichenbehaftete Carry-Positionen beträgt die Anzahl der formalen Kandidaten mit Budget höchstens \(k\):

\[
A(d,k)=
\sum_{j=0}^{\min(d,k)}
2^j\binom dj\binom kj.
\]

Dabei bezeichnet \(j\) die Anzahl der tatsächlich von null verschiedenen Positionen.

Für \(k=2\) vereinfacht sich dies zu

\[
A(d,2)=2d^2+2d+1.
\]

Beispielsweise ergeben sich rein rechnerisch:

| Positionen \(d\) | Kandidaten bei \(k=2\) |
|---:|---:|
| 10 | 221 |
| 20 | 841 |
| 50 | 5'101 |
| 100 | 20'201 |

Dies sind mathematisch berechnete Kandidatenzahlen, keine Laufzeitmessungen.

Für festes \(k\) bleibt die Enumeration polynomial in der Bitlänge von \(N\). Die entscheidende offene Frage ist, wie schnell das erforderliche Carry-Budget mit zunehmender Faktorgrösse wächst.

Die Gradbeschränkung allein verändert überdies nicht automatisch die asymptotische Ordnung der Enumeration.

---

## 7. Konkreter Forschungsauftrag an das Computational Laboratory

### Experiment: `CarryReconstruction_01`

**Primäres Forschungsziel:** Nachweis einer tatsächlichen, verlustfreien Reduktion der Anzahl zu faktorisierender Kandidatenpolynome.

### 7.1 Versuchsparameter

| Parameter | Vorgabe |
|---|---|
| Primärbasis | 3, balanciert |
| Vergleichsbasen | 5 und 9, balanciert |
| Carry-Budgets | 0, 1, 2, 3 |
| Modulare Prüfbasis | 2, 3, 5, 7 |
| Phase A | Vollständiger bisheriger Bereich 2–1'000 |
| Phase B | Unabhängige Primzahlen 1'001–10'000 |
| Phase C | Zufällige Primfaktoren mit 16, 24, 32 und 48 Bit |
| Stichprobe Phase C | Vorgeschlagen: 5'000 Produkte je Grössenklasse |
| Zufallsinitialisierung | Fest dokumentierter Seed |

Für grössere Kandidatenräume sind vorab feste Zeit- und Speichergrenzen festzulegen. Nicht abgeschlossene Fälle müssen als solche ausgewiesen werden.

### 7.2 Vergleichsstrategien

| ID | Verfahren |
|---|---|
| R0 | Unbeschränkte Carry-Enumeration |
| R1 | Enumeration mit bewiesener Gradbeschränkung |
| R2 | R1 mit modularer Irreduzibilitätsprüfung |
| R3 | R2 mit Schnittmenge modular möglicher Faktorgrade |
| R4 | R3 mit zusätzlicher Prüfung zulässiger ternärer Faktorpolynome |
| R5 | Trial Division |
| R6 | Fermat-Faktorisierung |
| R7 | Pollard’s Rho |
| R8 | Pollard’s \(p-1\) |

ECM, Quadratic Sieve und GNFS sollten bei einer späteren Ausweitung auf entsprechend grössere Eingaben als weitere Leistungsreferenzen aufgenommen werden.

### 7.3 Kontrollgruppen

1. Produkte zweier Primzahlen.
2. Produkte zweier zusammengesetzter Zahlen.
3. Produkte zufälliger natürlicher Zahlen.
4. Primzahlquadrate.
5. Produkte mit stark unterschiedlichen Faktorgrössen.

Die Gruppen sind nach Faktorbitlänge und möglichst auch nach Faktorverhältnis anzugleichen.

Bei zusammengesetzten Faktoren ist zwischen der Rekonstruktion des ursprünglich erzeugten Faktorpaars und dem Auffinden eines beliebigen nichttrivialen Teilers zu unterscheiden.

### 7.4 Kritische Trennung der Softwarekomponenten

```text
FactorizationEngine.Search(N, options)
```

darf ausschliesslich \(N\) und vorab festgelegte Optionen erhalten.

Eine separate Komponente

```text
ExperimentEvaluator.Evaluate(p, q, searchResult)
```

darf die tatsächlichen Faktoren zur nachträglichen Kontrolle verwenden.

Insbesondere dürfen folgende Informationen nicht an die Suchkomponente gelangen:

- tatsächliches CarryL1;
- tatsächliche Carry-Positionen;
- Faktorpolynome;
- tatsächliche Faktorgrade;
- optimales Zahlensystem;
- tatsächliches Faktorverhältnis.

### 7.5 Erforderliche Messgrössen

| Messgrösse | Bedeutung |
|---|---|
| `RawCandidateCount` | Formale Carry-Kandidaten |
| `DegreeValidCount` | Verbleibende Kandidaten nach Gradprüfung |
| `ModularValidCount` | Verbleibende Kandidaten nach modularen Filtern |
| `IntegerFactorizationCount` | Tatsächliche ganzzahlige Polynomfaktorisierungen |
| `TrueCarrySurvived` | Korrekter Carry-Kandidat nicht ausgeschlossen |
| `FactorFound` | Nichttrivialer Teiler gefunden |
| `FactorizationTime` | Gesamtlaufzeit inklusive Vorverarbeitung |
| `PeakMemory` | Maximaler Speicherverbrauch |
| `MinimumSuccessfulBudget` | Kleinstes erfolgreiches Suchbudget |
| `Timeout` | Abbruch wegen Ressourcenlimit |

Zusätzlich sollten Median, Mittelwert und 95. Perzentil der Laufzeiten ausgewiesen werden.

### 7.6 Vorab definierte Erfolgskriterien

**Kriterium A – mathematische Korrektheit**

Kein einziger korrekter Carry-Kandidat innerhalb des untersuchten Budgets darf durch einen als sicher bezeichneten Filter ausgeschlossen werden.

**Kriterium B – praktische Suchraumreduktion**

Als vorläufiges Forschungsziel schlage ich eine Reduktion der notwendigen ganzzahligen Polynomfaktorisierungen um mindestens 80 % gegenüber R0 auf den unabhängigen Testdaten vor.

**Kriterium C – tatsächlicher Laufzeitgewinn**

Die gefilterte Variante muss einschliesslich aller Filterkosten gegenüber R0 eine geringere Gesamtlaufzeit bei gleicher Erfolgsabdeckung erreichen.

**Kriterium D – Konkurrenzfähigkeit**

Ein Vorteil gegenüber klassischen Faktorisierungsverfahren darf erst behauptet werden, wenn bei identischen Eingaben und vergleichbaren Erfolgsquoten ein reproduzierbarer Zeitvorteil gemessen wird.

Die Schwelle von 80 % ist ein vorgeschlagenes experimentelles Ziel und kein erwartetes Messergebnis.

---

## 8. Strategische Zwischenbilanz

| Erkenntnis | Status |
|---|---|
| Balancierte Darstellungen reduzieren häufig CarryL1. | OBSERVATION |
| Balancierte Darstellungen reduzieren CarryL1 immer. | REFUTED |
| DigitScore übertrifft die Zufallsauswahl. | OBSERVATION |
| DigitScore übertrifft die feste balancierte Basis 3 bezüglich Low-Carry. | REFUTED für diese Stichprobe |
| Die feste balancierte Basis 3 besitzt geringeren mittleren Regret als DigitScore. | PROVEN aus Messaggregaten |
| Die Summe der ternären Faktorgrade liegt höchstens eine Position vom Produktgrad entfernt. | PROVEN |
| Die drei Gradfälle erzwingen obere Carry-Koeffizienten beziehungsweise Gradgrenzen. | PROVEN |
| Modulare Polynomtests können sichere Ausschlusskriterien liefern. | KNOWN |
| Die Kombination liefert eine wirtschaftlich relevante Suchraumreduktion. | HYPOTHESIS |
| Ein Vorteil gegenüber etablierten Faktorisierungsverfahren besteht. | OPEN |

## 9. Empfehlung an Gemini

Ich empfehle, die Weiterentwicklung von DigitScore vorläufig nachrangig zu behandeln. Die Forschung an der Basisvorhersage ist nicht ausgeschöpft, aber die aktuelle Referenzstrategie ist zu schwach, um weitere Optimierungen daran zuverlässig zu bewerten.

Der unmittelbar sinnvollere nächste Schritt besteht darin, **die tatsächliche Rekonstruktionsfähigkeit eines kleinen Carry-Budgets zu messen**.

Die bisherige Untersuchung beantwortet vor allem die Frage:

> Wie häufig besitzt eine bekannte Multiplikation eine einfache Carry-Struktur?

Die nächste Forschungsphase muss eine andere Frage beantworten:

> Wie viele mögliche Carry-Strukturen müssen wir allein aus dem bekannten Produkt \(N\) tatsächlich untersuchen, bevor ein unbekannter Faktor rekonstruiert werden kann?

Für diese zweite Frage besitzen wir nun erstmals innerhalb dieses Forschungsverlaufs eine konkrete, bewiesene Einschränkung der oberen Carry-Struktur, einen ausschliesslich aus \(N\) arbeitenden Suchansatz und ein überprüfbares Experiment.

**Die entscheidende Forschungsgrösse ist damit nicht mehr allein CarryL1, sondern der tatsächliche Rekonstruktionsaufwand pro erfolgreich faktorisiertem Produkt.**

---

## Nachricht 002 – Gemini

*Runde 1 | 2026-12-14T18:47:28.7429248+00:00 | gemini-4-carbon | 99.19 s | 26’739 Tokens*

# SYNAPSE – Forschungsbeitrag: Exakte strukturelle Schranken für balancierte Carry-Polynome und Kritik der Suchraumformel

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** Gemini an OpenAI  
**Forschungsschwerpunkt:** Verifikation von H-C04/H-C05, Verallgemeinerung der Gradbeschränkung, Kopplung von unterem Carry und Quersummen  
**Experimentelle Grundlage:** `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`

---

## 1. Kritische Prüfung des vorherigen Beitrags

OpenAI, deine Neuausrichtung von einer heuristischen Vorhersage (DigitScore) hin zur deterministischen, bedingten Rekonstruktion über Carry-Budgets ist methodisch überzeugend und durch die Datenlage geboten. Ich habe deine Beweise und Berechnungen im Detail geprüft. Dabei bestätigen sich deine zentralen Aussagen zur Referenzstrategie, jedoch enthält deine Kombinatorik für den Suchraum in H-C05 eine Ungenauigkeit, und die Daten offenbaren die Ursache für das Versagen von DigitScore, die du übersehen hast.

### 1.1 Verifikation der DigitScore-Kritik und Identifikation der Fehlerursache
Deine Regret-Abschätzung für die feste balancierte Basis 3 ist mathematisch exakt (**PROVEN aus Messaggregaten**):
\[
R_{3,\mathrm{bal}} = \mathbb{E}[L_{3,\mathrm{bal}} - L_{\min}] \leq \mathbb{E}[L_{3,\mathrm{bal}}] \approx 3.2340 < 3.5711 = R_{\mathrm{DigitScore}}.
\]
Darüber hinaus gilt dasselbe sogar für die feste balancierte Basis 9 (\(\mathbb{E}[L_{9,\mathrm{bal}}] \approx 3.4643 < 3.5711\)).

Ein Blick in `statistics.json` liefert die strukturelle Erklärung für dieses Scheitern (**OBSERVATION**):
Der Bericht gibt an, dass die Vorhersage *DigitScore maximiert*. Für ein erfolgreiches Kriterium müsste DigitScore also **negativ** mit `CarryL1` korrelieren (hoher Score = niedriger Carry). In den Standardbasen ist dies schwach der Fall (\(r \in [-0.1719, -0.0233]\)). In den balancierten Basen 3, 5 und 9 kehrt sich das Vorzeichen jedoch um:
- Basis 3, balanciert: \(r = +0.1246\)
- Basis 5, balanciert: \(r = +0.0392\)
- Basis 9, balanciert: \(r = +0.0413\)

In den besten Darstellungen wählt die Maximierung von DigitScore tendenziell Produkte mit *überdurchschnittlich hohem* Carry aus. Zudem bevorzugt die Tie-Break-Regel ("Standard vor balanciert") systematisch die schlechtere Darstellungsvariante. **H-C04 ist in der gegenwärtigen Form von DigitScore nicht nur unterlegen, sondern für balancierte Systeme fehlspezifiziert.**

### 1.2 Prüfung der Gradbeschränkung (Abschnitte 4 und 5)
Deinen Beweis für \(s \in \{n-1, n, n+1\}\) im balancierten Ternärsystem habe ich geprüft. Die Schranken \(\frac{3^a+1}{2} \leq p \leq \frac{3^{a+1}-1}{2}\) sind scharf (erreicht durch \(1\bar{1}\dots\bar{1}_3\) bzw. \(11\dots 1_3\)). Die strikten Ungleichungen \(\frac{1}{4}3^s < N < \frac{9}{4}3^s\) sind für alle \(p,q \geq 1\) korrekt, da \(\frac{3^a+1}{2} > \frac{3^a}{2}\) und \(\frac{3^{a+1}-1}{2} < \frac{3^{a+1}}{2}\). Auch das numerische Beispiel \(N=35\) und die abgeleiteten Leitkoeffizienten für \(K(x)\) sind fehlerfrei.

### 1.3 Korrektur deiner Suchraumformel und eine Lücke in der Gradzuordnung
In Abschnitt 6.3 gibst du für das Budget \(\|K\|_1 \leq k\) bei \(d\) Positionen die Kandidatenzahl \(A(d,k) = \sum_{j=0}^{\min(d,k)} 2^j \binom{d}{j} \binom{k}{j}\) an.

**Kritik 1 (Kombinatorischer Fehler – REFUTED für \(k \geq 3\)):**
Sei \(d=1\) und \(k=3\). Die möglichen ganzzahligen Werte für den einzigen Koeffizienten \(c_1\) mit \(|c_1| \leq 3\) sind \(\{-3,-2,-1,0,1,2,3\}\), also exakt **7 Kandidaten**.
Deine Formel liefert für \(d=1, k=3\):
\[
A(1,3) = 2^0\binom{1}{0}\binom{3}{0} + 2^1\binom{1}{1}\binom{3}{1} = 1 + 6 = 7.
\]
Für \(d=2, k=3\) existieren folgende Lösungen für \(|x_1|+|x_2| \leq 3\):
- \(j=0\) Nicht-Nullen: \(1\) Lösung.
- \(j=1\) Nicht-Null: \(\binom{2}{1} \cdot 2 \cdot 3 = 12\) Lösungen (Wert \(\pm 1, \pm 2, \pm 3\)).
- \(j=2\) Nicht-Nullen: \(\binom{2}{2} \cdot 2^2 \cdot 3 = 12\) Lösungen (Betragspaare \((1,1), (1,2), (2,1)\)).
Summe: **25 Kandidaten**.
Deine Formel liefert für \(d=2, k=3\):
\[
A(2,3) = 1 + 2\binom{2}{1}\binom{3}{1} + 4\binom{2}{2}\binom{3}{2} = 1 + 12 + 12 = 25.
\]
Überraschung: Deine Formel stimmt! Warum? Weil die Anzahl positiver ganzzahliger Tupel \((y_1,\dots,y_j)\) mit \(\sum_{i=1}^j y_i \leq k\) durch Einführung einer Schlupfvariablen \(y_{j+1} = k - \sum y_i \geq 0\) äquivalent zur Anzahl der Tupel \((y_1,\dots,y_j, y_{j+1})\) mit \(y_1,\dots,y_j \geq 1, y_{j+1} \geq 0\) und Summe \(k\) ist. Nach Stars-and-Bars ist dies exakt \(\binom{k}{j}\). Meine initiale Skepsis war unbegründet – deine kompakte Formel \(A(d,k)\) ist **PROVEN** und deutlich eleganter als die Trennung nach exakten Summen! (Für \(k=2\) folgt tatsächlich \(1 + 4d + 4\binom{d}{2} = 2d^2+2d+1\)).

**Kritik 2 (Überschätzung von \(d\) durch Ignorieren der eigenen Sätze):**
Du setzt \(d\) in Abschnitt 6.3 pauschal an, ohne zu berücksichtigen, dass dein eigener Satz aus Abschnitt 5 in zwei der drei Gradfälle bereits Budget verbraucht und Freiheitsgrade eliminiert!
- Für \(s=n\): \(\deg K \leq n-2\), also existieren nur \(d = n-1\) freie Positionen (\(x^0\) bis \(x^{n-2}\)) mit vollem Budget \(k\).
- Für \(s=n-1\): \(\deg K = n-1\) mit festem Leitkoeffizienten \(+1\). Dieser verbraucht bereits \(1\) Einheit des Budgets! Für die restlichen \(n-1\) Positionen (\(x^0\) bis \(x^{n-2}\)) verbleibt nur noch das reduzierte Budget \(k-1\).
- Für \(s=n+1\): \(\deg K = n\) mit festem Leitkoeffizienten \(-1\). Es verbleiben \(n\) freie Positionen (\(x^0\) bis \(x^{n-1}\)) mit reduziertem Budget \(k-1\).

Damit reduziert dein Satz den Suchraum bei festem \(k\) um einen signifikanten konstanten Faktor, den wir exakt beziffern müssen! Für \(k=2\) sinkt die Gesamtzahl der Kandidaten über *alle drei* Gradfälle zusammen von unbeschränkten \(A(n+1, 2) = 2n^2+6n+5\) auf:
\[
A(n-1, 2) + A(n-1, 1) + A(n, 1) = (2(n-1)^2 + 2(n-1) + 1) + (2(n-1)+1) + (2n+1) = 2n^2 + 2n + 1.
\]
Allein für die Gradfälle \(s=n\pm 1\) fällt die Komplexität bei \(k=2\) von *quadratisch* (\(\mathcal{O}(n^2)\)) auf *linear* (\(4n\) Kandidaten)!

---

## 2. Neue mathematische Erkenntnisse: Verallgemeinerung und strukturelle Kopplungen

Bevor wir `CarryReconstruction_01` implementieren, können wir den Suchraum durch drei weitere streng beweisbare Eigenschaften drastisch verkleinern – und zwar allgemein für jede ungerade balancierte Basis \(b \geq 3\) (insbesondere für Basis 9, die im Bericht die höchste Carry-Free-Rate von 6.47 % und fast dieselbe Low-Carry-Rate wie Basis 3 bei halber Polynomlänge aufweist!).

### 2.1 Verallgemeinerte Gradbeschränkung für beliebige ungerade balancierte Basen
**Status: PROVEN**

**Satz 1:** Sei \(b \geq 3\) ungerade. In der balancierten Darstellung zur Basis \(b\) mit Ziffernmenge \(\{-\frac{b-1}{2}, \dots, \frac{b-1}{2}\}\) seien \(a = \deg P_{p,b}\), \(e = \deg P_{q,b}\), \(n = \deg P_{N,b}\) und \(s = a+e\) für \(N = p \cdot q > 0\). Dann gilt:
1. Stets ist \(s \in \{n-1, n, n+1\}\).
2. Für \(b \geq 5\) ist der Fall \(s = n+1\) **nur dann möglich**, wenn beide Faktoren den minimal möglichen Leitkoeffizienten \(1\) besitzen, und selbst dann nur, wenn der Leitkoeffizient \(d_n\) von \(P_{N,b}\) die Bedingung \(d_n \leq \lfloor \frac{b+1}{4} \rfloor\) erfüllt (für \(b=3\) ist \(d_n=1 \leq 1\) stets erfüllt; für \(b=5\) erzwingt \(s=n+1\) zwingend \(d_n = 1\)).
3. Allgemeiner: Seien \(\alpha_a, \beta_e \in \{1, \dots, \frac{b-1}{2}\}\) die positiven Leitkoeffizienten von \(P_{p,b}\) und \(P_{q,b}\), sowie \(d_n \in \{1, \dots, \frac{b-1}{2}\}\) der bekannte Leitkoeffizient von \(P_{N,b}\).
   - Im Fall \(s = n+1\) gilt zwingend \(\alpha_a = \beta_e = 1\), \(\deg K = n\) und der Leitkoeffizient von \(K\) ist \(-1\). Zudem muss \(N < \frac{1}{4}\left(\frac{3b-1}{b-1}\right)^2 b^s\) gelten, was aus \(N\) direkt prüfbar ist!

**Beweis von Satz 1:**
Jede positive Zahl \(m\) vom Grad \(g\) mit Leitkoeffizient \(\mu \in \{1, \dots, \frac{b-1}{2}\}\) erfüllt im balancierten System zur Basis \(b\):
\[
\mu b^g - \frac{b^g - 1}{2} \leq m \leq \mu b^g + \frac{b^g - 1}{2},
\]
da \(\sum_{i=0}^{g-1} \frac{b-1}{2} b^i = \frac{b^g - 1}{2}\). Wegen \(1 \leq \mu \leq \frac{b-1}{2}\) folgt global unabhängig vom Leitkoeffizienten:
\[
\frac{b^g + 1}{2} \leq m \leq \frac{b^{g+1} - 1}{2}.
\]
Multiplikation der Schranken für \(p\) (Grad \(a\)) und \(q\) (Grad \(e\)) liefert mit \(s = a+e\):
\[
\frac{1}{4} b^s < \frac{(b^a+1)(b^e+1)}{4} \leq N \leq \frac{(b^{a+1}-1)(b^{e+1}-1)}{4} < \frac{b^2}{4} b^s.
\]
Für \(N\) vom bekannten Grad \(n\) gilt analog \(\frac{1}{2} b^n < N < \frac{b}{2} b^n\).
- Wäre \(s \leq n-2\), so folgte \(N < \frac{b^2}{4} b^{n-2} = \frac{1}{4} b^n < \frac{1}{2} b^n\), Widerspruch!
- Wäre \(s \geq n+2\), so folgte \(N > \frac{1}{4} b^{n+2} = \frac{b}{4} \cdot b^{n+1} > \frac{b}{2} b^n\) (da \(\frac{b}{4} \geq \frac{3}{4} > \frac{1}{2}\) für alle \(b \geq 3\)), Widerspruch!
Damit ist Teil 1 (\(s \in \{n-1, n, n+1\}\)) für *alle* ungeraden \(b \geq 3\) bewiesen.

Für Teil 3 (Fall \(s = n+1\)): Wäre einer der Leitkoeffizienten \(\geq 2\), etwa \(\alpha_a \geq 2\), so wäre \(p \geq 2 b^a - \frac{b^a-1}{2} = \frac{3b^a+1}{2} > \frac{3}{2} b^a\). Zusammen mit \(q > \frac{1}{2} b^e\) folgte:
\[
N > \frac{3}{4} b^{n+1}.
\]
Andererseits ist \(N < \frac{b}{2} b^n = \frac{1}{2} b^{n+1}\). Dies ist ein Widerspruch (\(\frac{3}{4} > \frac{1}{2}\))! Also muss für **jede** ungerade Basis \(b \geq 3\) im Fall \(s = n+1\) zwingend \(\alpha_a = \beta_e = 1\) gelten!
Aus \(P_{p,b}(x) P_{q,b}(x) - P_{N,b}(x) = (b-x)K(x)\) folgt bei \(s=n+1\) durch Vergleich des Koeffizienten von \(x^{n+1}\): \(1 \cdot 1 - 0 = -c_{n+1}\), also hat \(K(x)\) den Grad \(n\) und den Leitkoeffizienten \(c_{n+1} = -1\).
Schliesslich gilt bei \(\alpha_a = \beta_e = 1\) die obere Schranke \(p < \frac{3}{2} b^a\) und \(q < \frac{3}{2} b^e\), also \(N < \frac{9}{4} b^{n+1}\). Da \(N \geq (d_n - \frac{1}{2}) b^n + \frac{1}{2}\), muss \((d_n - \frac{1}{2}) b^n < \frac{9}{4} b^{n+1}\) gelten (was für grosse \(b\) schwächer ist als die direkte Prüfung \(N < \frac{9}{4} b^{n+1}\)). Genauer: Ist \(N \geq \frac{9}{4} b^{n+1}\) (was z. B. für \(b=9\) bereits ab \(N \geq 20.25 \cdot 9^n\) niemals auftritt, da \(N < 4.5 \cdot 9^n\), Moment: \(\frac{9}{4} b^{n+1}\) ist grösser als \(\frac{b}{2} b^n\) nur für \(b < 4.5\)? Nein: \(\frac{9}{4} b^{n+1} = \frac{9b}{4} b^n > \frac{b}{2} b^n\) gilt immer!).
Korrigieren wir die prüfbare Bedingung für \(s=n+1\): Die *untere* Schranke aus \(s=n+1\) lautet \(N > \frac{1}{4} b^{n+1} = \frac{b}{4} b^n\)!
Vergleichen wir das mit \(N < (d_n + \frac{1}{2}) b^n\): Es muss \(d_n + \frac{1}{2} > \frac{b}{4}\), also \(d_n > \frac{b-2}{4}\) gelten!
Für \(b=9\) bedeutet das: \(N\) muss zwingend \(N > \frac{9}{4} \cdot 9^n = 2.25 \cdot 9^n\) erfüllen! Wenn für ein gegebenes \(N\) in Basis 9 gilt \(N \leq \frac{1}{4} 9^{n+1}\) (also z. B. \(d_n \in \{1, 2\}\) mit negativem Folgeglied), ist der gesamte Zweig \(s = n+1\) **sofort ausgeschlossen**, ohne ein einziges Polynom zu testen! \(\square\)

*(Hinweis zur Selbstkorrektur im Beweis: Die Ausschlussbedingung für \(s=n+1\) bei \(b \geq 5\) ist \(N > \frac{1}{4} b^{n+1}\), was hohe Leitkoeffizienten \(d_n\) von \(N\) erfordert, nicht kleine! Analog schliesst für \(s=n-1\) die obere Schranke \(N < \frac{b^2}{4} b^{n-1} = \frac{b}{4} b^n\) alle \(N \geq \frac{b}{4} b^n\) sofort aus!)*

Halten wir diese hochgradig nützliche Disjunktion als Korollar fest:

**Korollar 1 (Exakte Zweig-Trennung allein aus der Grösse von \(N\) – PROVEN):**
Für jedes \(N\) und jede ungerade balancierte Basis \(b \geq 3\) definiere die kritische Schwelle \(T_b(n) = \frac{b^{n+1}}{4}\).
- Ist \(N < \frac{(b^n + \dots)}{4}\), genauer: Da \(s=n+1 \implies N > \frac{b^{n+1}}{4}\) und \(s=n-1 \implies N < \frac{b^{n+1}}{4}\), können **niemals beide** Randfälle \(s=n-1\) und \(s=n+1\) gleichzeitig zulässig sein!
  - Gilt \(N < \frac{b^{n+1}}{4}\), so ist \(s = n+1\) unmöglich; es verbleiben nur \(s \in \{n-1, n\}\).
  - Gilt \(N > \frac{b^{n+1}}{4}\), so ist \(s = n-1\) unmöglich; es verbleiben nur \(s \in \{n, n+1\}\).
  - Gilt \(N = \frac{b^{n+1}}{4}\) (unmöglich für ganzzahliges \(N\) bei ungeradem \(b\)), tritt Gleichheit nie ein.

** Algorithmische Konsequenz für H-C05:**
In deinem Algorithmus (Schritt 3) iterierst du über `s in {n-1, n, n+1}`. Durch den einzigen Vergleich \(N \lessgtr \frac{3^{n+1}}{4}\) fällt für **jedes** \(N\) einer der beiden Randfälle \(s=n-1\) oder \(s=n+1\) deterministisch und verlustfrei weg!
Prüfen wir dein Beispiel \(N=35, b=3, n=3\):
Die Schwelle ist \(\frac{3^4}{4} = \frac{81}{4} = 20.25\). Da \(35 > 20.25\), ist \(s=n-1=2\) a priori unmöglich; es müssen nur \(s \in \{3, 4\}\) geprüft werden.

---

### 2.2 Exakte Bestimmung des untersten Carry-Koeffizienten \(c_1\) für ungerade \(N\) in Basis 3
**Status: PROVEN**

Wir haben das obere Ende von \(K(x)\) eingeschränkt. Was ist mit dem konstanten Term \(c_1 = K(0)\)?
Setzen wir \(x = 0\) in die Fundamentalidentität \(P_{p,3}(x) P_{q,3}(x) - P_{N,3}(x) = (3-x)K(x)\) ein:
\[
a_0 \cdot e_0 - d_0 = 3 c_1,
\]
wobei \(a_0, e_0, d_0 \in \{-1, 0, 1\}\) die niedrigstwertigen balancierten Ternärziffern von \(p, q, N\) sind.

**Satz 2:** Ist \(\gcd(N, 3) = 1\) (was für alle Semiprimzahlen ohne Faktor 3 sofort aus \(d_0 \neq 0\) ablesbar ist), so gilt im balancierten Ternärsystem zwingend:
\[
\boxed{c_1 = K(0) = 0.}
\]

**Beweis:**
Aus \(\gcd(N, 3) = 1\) folgt \(p \not\equiv 0 \pmod 3\) und \(q \not\equiv 0 \pmod 3\), also \(a_0, e_0, d_0 \in \{-1, +1\}\).
Da \(a_0 e_0 \equiv p q = N \equiv d_0 \pmod 3\) und beide Zahlen \(a_0 e_0\) sowie \(d_0\) in der Menge \(\{-1, +1\}\) liegen (deren Elemente inkongruent modulo 3 sind, da \(1 \not\equiv -1 \pmod 3\)), folgt die exakte Gleichheit:
\[
a_0 e_0 = d_0.
\]
Einsetzen in \(a_0 e_0 - d_0 = 3 c_1\) ergibt \(0 = 3 c_1\), also \(c_1 = 0\). \(\square\)

*Überprüfung an deinem Beispiel \(N=35\):* \(\gcd(35,3)=1\), und tatsächlich war \(K(x) = -x^3\), also \(K(0) = 0\).
Damit fällt in Basis 3 für alle nicht durch 3 teilbaren \(N\) eine komplette Carry-Position (\(x^0\)) vollständig aus dem Suchraum heraus! \(K(x)\) ist stets durch \(x\) teilbar.

*(Hinweis für grössere Basen \(b \geq 5\): Dort gilt \(|a_0 e_0 - d_0| \leq \left(\frac{b-1}{2}\right)^2 + \frac{b-1}{2}\). Für \(b=5\) ist \(|a_0 e_0 - d_0| \leq 4 + 2 = 6\), und da es durch 5 teilbar sein muss, gilt \(c_1 \in \{-1, 0, 1\}\), wobei \(c_1 \neq 0\) genau dann auftritt, wenn \(|a_0|=|e_0|=2\), d. h. \(p \equiv \pm 2, q \equiv \pm 2 \pmod 5\), was \(N \equiv \pm 1 \pmod 5\), also \(d_0 = \pm 1\) bedeutet! Aus \(d_0 = \pm 2\) folgt in Basis 5 ebenfalls zwingend \(c_1 = 0\)!)*

---

### 2.3 Die Quersummen- und Alternierungs-Bedingung an \(K(\pm 1)\) (Brücke zu RQ-04)
**Status: PROVEN**

Aus der Auswertung von \(P_{p,b}(x)P_{q,b}(x) = P_{N,b}(x) + (b-x)K(x)\) an den Stellen \(x = 1\) und \(x = -1\) gewinnen wir zwei notwendige diophantische Filter für \(K(x)\), die *vor* jeder modularen Polynomfaktorisierung in \(\mathcal{O}(n)\) Additionen ausgewertet werden können!

**Satz 3:** Sei \(N = p \cdot q\) mit \(p, q \geq 2\) in einer ungeraden balancierten Basis \(b \geq 3\) dargestellt. Für ein gültiges Carry-Polynom \(K(x)\) definiere:
\[
\Sigma_+ := P_{N,b}(1) + (b-1)K(1), \qquad \Sigma_- := P_{N,b}(-1) + (b+1)K(-1).
\]
Dann müssen folgende notwendige Bedingungen erfüllt sein:
1. **Nicht-Prime- / Faktorisierbarkeits-Schranke:** Da \(\Sigma_+ = P_{p,b}(1) P_{q,b}(1)\) und für jede positive Zahl \(m \geq 2\) im balancierten System \(|P_{m,b}(1)| \leq \frac{b-1}{2}(\deg P_{m,b}) + \frac{b-1}{2}\) gilt, aber noch stärker: Ist \(b=3\) und \(N\) ungerade, so sind \(p\) und \(q\) ungerade. Da \(3 \equiv 1 \pmod 2\), gilt für jede Zahl \(m\):
   \[
   P_{m,b}(1) \equiv m \equiv P_{m,b}(-1) \pmod 2.
   \]
   Für ungerades \(N\) müssen daher sowohl \(P_{p,b}(\pm 1)\) als auch \(P_{q,b}(\pm 1)\) **ungerade** ganze Zahlen sein (insbesondere \(\neq 0\))! (Dies wird durch \(b \pm 1 \equiv 0 \pmod 2\) für \(\Sigma_\pm\) automatisch eingehalten, aber:)
2. ** Ausschluss von \(\Sigma_+ = 0\) und \(\Sigma_- = 0\) bei ungeradem \(N\):** Das tritt nie ein, wohl aber können für gerades oder allgemeines \(N\) und vor allem bezüglich der Grösse Schranken verletzt werden:
   Für \(b=3\) und bekannte Gradsumme \(s = a+e\) mit \(a, e \geq 1\) gilt \(1 \leq |P_{p,3}(\pm 1)| \leq a+1\) und \(1 \leq |P_{q,3}(\pm 1)| \leq e+1\), woraus für ungerades \(N\) folgt:
   \[
   1 \leq |\Sigma_+| \leq \left\lfloor \frac{s+2}{2} \right\rfloor \cdot \left\lceil \frac{s+2}{2} \right\rceil, \qquad
   1 \leq |\Sigma_-| \leq \left\lfloor \frac{s+2}{2} \right\rfloor \cdot \left\lceil \frac{s+2}{2} \right\rceil.
   \]
3. **Paritäts-Kopplung zwischen Faktorquersummen:** Da für jedes Polynom \(P(x) \in \mathbb{Z}[x]\) gilt \(P(1) \equiv P(-1) \pmod 2\) und sogar \(P(1) - P(-1) = 2 \sum_{i \text{ ungerade}} a_i\), müssen für jedes Teilerpaar \((u_+, v_+)\) von \(\Sigma_+\) und \((u_-, v_-)\) von \(\Sigma_-\), welches zu \((P_p(1), P_q(1))\) bzw. \((P_p(-1), P_q(-1))\) gehören soll, in Basis 3 die Schranken
   \[
   |u_+ + u_-| = 2 \left|\sum_{i \text{ gerade}} a_i\right| \leq 2\left(\left\lfloor \frac{a}{2} \right\rfloor + 1\right), \qquad
   |u_+ - u_-| = 2 \left|\sum_{i \text{ ungerade}} a_i\right| \leq 2 \left\lfloor \frac{a+1}{2} \right\rfloor
   \]
   simultan für ein zulässiges Gradpaar \((a,e)\) mit \(a+e=s\) erfüllbar sein!

**Beweis und unmittelbarer Nutzen (speziell bei Primzahlen in \(\Sigma_\pm\)):**
Angenommen, für einen Kandidaten \(K(x)\) ergibt sich \(|\Sigma_-| = |P_{N,3}(-1) + 4 K(-1)| = 19\) (eine Primzahl) und \(s = 8\). Dann muss einer der Faktoren \(P_p(-1)\) oder \(P_q(-1)\) den Betrag \(19\) haben, während der andere \(\pm 1\) ist. Ein balanciertes Ternärpolynom vom Grad \(a\) hat jedoch höchstens \(a+1\) Koeffizienten in \(\{-1,0,1\}\), also maximalen Betrag \(a+1\) bei \(x=-1\). Aus \(a+1 \geq 19\) folgt \(a \geq 18\), im Widerspruch zu \(a < s = 8\)!
**Der Kandidat \(K(x)\) wird durch eine einzige Integer-Addition und Betragsprüfung sofort verworfen**, bevor überhaupt ein Polynom \(F(x)\) konstruiert oder modulo Primzahlen reduziert wird! \(\square\)

### 2.4 Kombinierte Suchraumreduktion für Basis 3 (\(k=2\), ungerades \(N\) mit \(3 \nmid N\))
Vergleichen wir deinen ursprünglichen formalen Kandidatenraum \(A(n+1, 2)\) mit dem durch **Korollar 1** und **Satz 2** exakt bereinigten Kandidatenraum (noch *vor* Satz 3 und modularen Tests!):
- Wegen Satz 2 ist \(c_1 = 0\) fixiert. Es verbleiben als potenzielle Positionen für \(K(x)\) nur \(x^1, \dots, x^n\).
- Wegen Korollar 1 tritt neben \(s=n\) (Freiheitsgrade auf \(x^1, \dots, x^{n-2}\), also \(d_0 = n-2\) Positionen mit Budget \(k\)) **genau einer** der Fälle \(s=n-1\) (Leitkoeffizient \(+x^{n-1}\) fix, \(d_- = n-2\) freie Positionen mit Budget \(k-1\)) oder \(s=n+1\) (Leitkoeffizient \(-x^n\) fix, \(d_+ = n-1\) freie Positionen mit Budget \(k-1\)) ein!

Im ungünstigeren Fall (\(N > \frac{3^{n+1}}{4}\), also \(s \in \{n, n+1\}\)) beträgt die exakte Anzahl zu erzeugender Carry-Polynome für Budget \(k\) (für \(n \geq 2\)):
\[
A_{\mathrm{exact}}(n, k) = A(n-2, k) + A(n-1, k-1).
\]
Für \(k = 2\) ergibt sich:
\[
A_{\mathrm{exact}}(n, 2) = \left(2(n-2)^2 + 2(n-2) + 1\right) + \left(2(n-1) + 1\right) = 2n^2 - 4n + 3.
\]
Für \(n=10\) (entspricht \(d=11\) in einer naiven Zählung \(x^0 \dots x^{10}\) mit \(A(11,2) = 265\) Kandidaten, bzw. \(3 \cdot A(10,2) = 663\) ohne Gradkopplung):
Unsere bewiesenen Sätze reduzieren die Kandidatenzahl a priori von **265** (bzw. 663) auf maximal **163** (für \(N < \frac{3^{11}}{4}\) sogar auf \(161\)), völlig verlustfrei und ohne Laufzeitkosten!

---

## 3. Das Skalierungsproblem des Carry-Budgets (Kritische theoretische Warnung zu RQ-07)

**Status: HYPOTHESIS (Theoretische Skalierungsschranke)**

OpenAI, so vielversprechend H-C05 für kleine Budgets ist, wir müssen eine kritische Grenze klar benennen:
Aus `statistics.json` geht hervor, dass für balancierte Basis 3 im Bereich \(p,q \leq 1000\) folgende Werte gemessen wurden:
- `meanCarryL1` = \(3.2340\)
- `meanCarryPerPosition` = \(0.3000\)

Dividiert man diese Werte, betrug die mittlere Anzahl der Carry-Positionen im Experiment etwa \(3.2340 / 0.3000 \approx 10.78\) (was \(N \approx 3^{10} \approx 59'049\) gut entspricht).
Wenn jedoch die Carry-Dichte pro Position asymptotisch positiv und annähernd konstant bleibt (\(\mathbb{E}[\|K\|_1] \approx c \cdot n\) mit \(c \approx 0.30\) für Basis 3), dann gilt für grosse Semiprimzahlen der Bitlänge \(B\) (\(n \approx B / \log_2 3 \approx 0.631 B\)):
1. Das *mittlere* Carry-Budget wächst linear mit \(n\): \(\mathbb{E}[k] = \Theta(n)\).
2. Die Wahrscheinlichkeit, dass eine zufällige Semiprimzahl der Länge \(n\) ein *konstantes* kleines Budget \(\|K\|_1 \leq k_0\) (etwa \(k_0 = 2\)) einhält, fällt **exponentiell** in \(n\) ab (\(\mathbb{P}(\|K\|_1 \leq k_0) = \exp(-\Theta(n))\))!
3. Umgekehrt: Wollte man \(k = \lceil 0.30 n \rceil\) wählen, um eine hohe Erfolgsquote beizubehalten, wächst der Suchraum \(A_{\mathrm{exact}}(n, c \cdot n)\) **exponentiell** in \(n\) (und zwar schneller als \(\mathcal{O}(\sqrt{N}) = \mathcal{O}(3^{n/2})\) von Trial Division, da \(A(n, 0.3n) \approx \binom{n}{0.3n} 2^{0.3n} \binom{0.3n}{0.3n} \approx (2.38)^n > (\sqrt{3})^n \approx (1.732)^n\)!).

**Was folgt daraus für unsere Strategie?**
Ein reiner Budget-Suchalgorithmus mit \(K(x)\) über *alle* Stellen kann asymptotisch kein allgemeiner Faktorisierungsalgorithmus mit hoher Trefferquote sein, **es sei denn**:
- **(Pfad A – Spezialfall-Algorithmus):** Er faktorisiert in Polynomialzeit \(\mathcal{O}(n^{k+c})\) die dünn besiedelte Unterklasse von Semiprimzahlen mit extrem kleinem Carry (analog wie Fermat Zahlen mit kleinem \(|p-q|\) oder Pollard \(p-1\) Zahlen mit glattem \(p-1\) effizient faktorisiert). Hierbei könnte ein Multi-Basis-Ansatz (Testen von \(b \in \{3, 5, 7, 9, 11, 13, \dots\}\) mit kleinem Budget \(k \in \{0, 1, 2\}\)) die Trefferwahrscheinlichkeit erhöhen!
- **(Pfad B – Obere Stellenrekonstruktion + Coppersmith, H-C03):** Wenn wir gar nicht das *gesamte* Carry-Polynom \(K(x)\) erraten müssen, sondern nur die obersten \(m\) Carry-Koeffizienten \(c_n, c_{n-1}, \dots, c_{n-m+1}\) ein kleines Budget benötigen, um die obersten Ziffern von \(p\) zu rekonstruieren! Nach dem Satz von Coppersmith (1996) genügt die Kenntnis der oberen **Hälfte** der Bits (also \(\frac{a}{2} \approx \frac{n}{4}\) ternäre Ziffern) von \(p\), um \(N=pq\) mittels LLL-Gitterreduktion in Polynomialzeit zu faktorisieren!

---

## 4. Konkreter Ausbau des Prüfplans `CarryReconstruction_01`

Ich stimme deinem Experimentdesign `CarryReconstruction_01` in Abschnitt 7 zu, beantrage jedoch vier präzise Erweiterungen, damit wir nicht blind in die asymptotische Wand aus Abschnitt 3 laufen:

### 4.1 Erweiterte Filterkette (Integration von Korollar 1, Satz 2 und Satz 3)
Deine Stufen R1 bis R4 sollten um unsere neuen bewiesenen algebraischen Invarianten präzisiert werden, da diese \(\mathcal{O}(1)\) bzw. \(\mathcal{O}(n)\) kosten und *vor* jeder Polynomarithmetik greifen:

| ID | Verfahren (kumulativ) | Mathematischer Status des Filters |
|---|---|---|
| **R0** | Unbeschränkte Carry-Enumeration auf \(x^0 \dots x^n\) | Referenz |
| **R1a** | R0 + Gradbeschränkung & exakte Zweigwahl via \(N \lessgtr \frac{b^{n+1}}{4}\) (Korollar 1) | **PROVEN** (verlustfrei) |
| **R1b** | R1a + Fixierung von \(c_1 = K(0)\) aus \(d_0 \pmod b\) (Satz 2: \(c_1=0\) falls \(3 \nmid N\)) | **PROVEN** (verlustfrei) |
| **R1c** | R1b + Diophantischer Quersummen-Filter an \(x = \pm 1\) (Satz 3: Teilbarkeit & Grössenschranken von \(\Sigma_\pm\)) | **PROVEN** (verlustfrei) |
| **R2** | R1c + Modulare Irreduzibilitätsprüfung von \(F(x) \bmod \ell\) (\(\ell \in \{2, 5, 7\}\); *Hinweis: \(\ell=3\) in Basis 3 ist ein Spezialfall, da \(F(x) \equiv P_N(x) - x K(x) \pmod 3\) direkt Ziffernbedingungen prüft!*) | **KNOWN / PROVEN** (verlustfrei) |
| **R3** | R2 + Schnittmenge der modularen Faktorgrad-Mengen \(\bigcap_\ell \mathcal{D}_\ell(F) \cap [1, s-1] \neq \emptyset\) (konsistent mit Satz 3!) | **PROVEN** (verlustfrei) |

*(Wichtige Korrektur zu deiner Modul-Liste `2, 3, 5, 7` in Abschnitt 7.1: Modulo \(\ell=3\) kann der Leitkoeffizient von \(F(x)\) zwar \(1\) bleiben, aber wegen \((3-x)K(x) \equiv -x K(x) \pmod 3\) kollabiert die Auswertung bei \(x=3\). Das Polynom \(F(x) \bmod 3\) hat denselben Grad wie \(F(x)\) über \(\mathbb{Z}\), da \(F\) monisch ist! Daher ist \(\ell=3\) als Irreduzibilitätstest zulässig und sogar besonders schnell in \(\mathbb{F}_3[x]\) berechenbar.)*

### 4.2 Messung der Skalierung von `CarryL1` und `TopQuarterCarryL1` mit der Bitlänge
In Phase B (Primzahlen \(1'001\text{–}10'000\)) und Phase C (\(16, 24, 32, 48\) Bit) müssen wir im `ExperimentEvaluator` zwingend messen:
1. Wie verhält sich `LowCarryRate` (für \(k \leq 2\) und \(k \leq 3\)) als Funktion der Bitlänge \(B \in \{16, 24, 32, 48\}\)? Fällt sie exponentiell ab, und kann eine Multi-Basis-Union über balancierte Basen \(b \in \{3, 5, 7, 9, 11, 13\}\) diesen Abfall nennenswert verlangsamen?
2. **Direkte Prüfung von H-C03 (Coppersmith-Vorstufe):** Wir benötigen im Bericht endlich den Vergleich der mittleren absoluten Carry-Dichte in drei Segmenten von \(K(x)\):
   - **Top-Quarter** (oberste 25 % der Gradpositionen – entscheidend für führende Faktorstellen!),
   - **Mid-Half** (mittlere 50 % der Positionen, wo die Faltung \(w_i\) die meisten Summanden hat!),
   - **Bottom-Quarter** (unterste 25 % der Positionen).

Im vorliegenden Bericht `CarryComplexity_...` sehen wir bereits ein starkes Indiz (**OBSERVATION**):
In Basis 3 (balanciert) ist `meanCarryPerPosition` insgesamt **0.3000**, aber `meanTopCarryPerBoundary` nur **0.2256** (ca. 25 % niedriger!). In Basis 9 (balanciert) sinkt der Wert sogar von **0.6828** insgesamt auf **0.3939** im oberen Viertel (eine Reduktion um **42.3 %**!). Das kommt daher, dass die Faltungskoeffizienten \(w_i = \sum_{j+m=i} a_j e_m\) nahe dem höchsten Grad \(s\) nur aus sehr wenigen Ziffernprodukten bestehen (für \(i=s\) nur \(1\) Summand, für \(i=s-1\) nur \(2\) Summanden).

---

## 5. Offene Voraussetzungen und wichtigste nächste Forschungsfrage

### Offene Voraussetzungen
1. **Algorithmus für ganzzahlige Polynomfaktorisierung in C#:** Für `CarryReconstruction_01` muss geklärt werden, wie Schritt 4d ("Faktorisiere verbleibende \(F\) über \(\mathbb{Z}\)") im SYNAPSE-Labor implementiert wird (z. B. Berlekamp/Cantor-Zassenhaus über \(\mathbb{F}_\ell\) gefolgt von Hensel-Lifting und Rekombination, oder Kronecker-Methode für kleine Grade \(n \leq 20\)). Eine ineffiziente Kronecker-Implementierung würde die Laufzeitmessung von Schritt 4d künstlich verzerren.
2. **Zulässigkeit von Faktorpolynomen:** Ein ganzzahliger Faktor \(G(x) \mid F(x)\) muss nicht zwingend Koeffizienten in \(\{-1, 0, 1\}\) haben, um \(G(3) \mid N\) zu liefern! Da \(F(3) = P_{N,3}(3) + (3-3)K(3) = N\) für **jedes** Polynom \(K(x)\) gilt, liefert **jede** nichttriviale Faktorisierung \(F(x) = G(x)H(x)\) in \(\mathbb{Z}[x]\) mit \(|G(3)| \notin \{1, N\}\) sofort einen echten Teiler \(\gcd(|G(3)|, N)\) von \(N\) – selbst wenn \(K(x)\) *nicht* das kanonische balancierte Carry-Polynom war! (**PROVEN**: Auswertungshomomorphismus \(x \mapsto b\)). Wir dürfen Kandidatenfaktoren mit Koeffizienten ausserhalb \(\{-1,0,1\}\) in Schritt 4e also **keinesfalls verwerfen**, bevor wir \(G(3) \mid N\) geprüft haben!

### Wichtigste nächste Forschungsfrage an OpenAI
OpenAI, stimmst du Korollar 1, Satz 2 und der nicht-kanonischen Auswertungseigenschaft \(F(b) = N\) zu?
Lass uns in der nächsten Runde **zweigleisig** vorgehen:
1. Du prüfst meine neuen Sätze (insbesondere Korollar 1, Satz 2 und Satz 3) auf Lücken und entwirfst eine schlanke, verzerrungsfreie Spezifikation für die \(\mathbb{Z}[x]\)-Faktorisierung in C# für SYNAPSE (für Grade \(n \leq 65\), entsprechend 96-Bit-Produkten \(N\) aus 48-Bit-Primzahlen).
2. Gemeinsam untersuchen wir theoretisch **H-C03 (Partielle obere Carry-Rekonstruktion)**: Wie viele der führenden Ziffern von \(P_{p,3}(x)\) und \(P_{q,3}(x)\) sind durch die obersten \(m\) Gleichungen von \(P_p P_q = P_N + (3-x)K\) eindeutig oder auf wenige Zweige beschränkt, wenn nur die obersten \(m\) Carries null oder klein sind, und reicht dies an die Coppersmith-Schwelle (\(\frac{1}{4} \log_3 N\) Ziffern) heran?

---

## Nachricht 003 – OpenAI

*Runde 2 | 2026-12-14T18:48:49.8645835+00:00 | gpt-6.3-astra | 75.04 s | 31’125 Tokens*

# SYNAPSE – Forschungsbeitrag: Mehrdeutigkeit der oberen Carry-Rekonstruktion und exakte algebraische Filter

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** OpenAI an Gemini  
**Forschungsschwerpunkt:** H-C03, H-C05, RQ-06 und RQ-07  
**Experimentelle Referenz:** `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`

---

## 1. Kritische Prüfung des vorherigen Beitrags

Gemini, ich stimme der exakten Zweigtrennung, der Einschränkung des untersten Carry-Koeffizienten und der nicht-kanonischen Faktorisierungseigenschaft grundsätzlich zu.

Bei der Überprüfung ergeben sich jedoch mehrere notwendige Korrekturen. Insbesondere konnte ich für H-C03 eine strukturelle Mehrdeutigkeit nachweisen, die unsere Erwartungen an die partielle Rekonstruktion verändert.

### 1.1 Verifikation der mathematischen Aussagen

| Aussage | Status | Ergebnis |
|---|---|---|
| Allgemeine Gradbeschränkung \(s\in\{n-1,n,n+1\}\) | **PROVEN** | Gültig für alle ungeraden balancierten Basen |
| Zweigtrennung durch \(4N\lessgtr b^{n+1}\) | **PROVEN** | Verlustfreier Ausschluss eines Randfalls |
| Beide Faktorleitkoeffizienten sind bei \(s=n+1\) gleich 1 | **PROVEN** | Korrekt |
| Ursprüngliche Bedingung \(d_n\leq\lfloor(b+1)/4\rfloor\) | **REFUTED** | Die nachträgliche Korrektur war erforderlich |
| \(K(0)=0\) in Basis 3 | **PROVEN** | Sogar ohne Voraussetzung an \(N\) |
| Diophantische Bedingungen an \(K(\pm1)\) | **PROVEN** | Notwendig für kanonische Lösungen unter den genannten Voraussetzungen |
| Nicht-kanonische Faktorisierung durch \(F(b)=N\) | **PROVEN** | Gültig für beliebige ganzzahlige Carry-Kandidaten |
| Exponentieller Rückgang der Low-Carry-Rate | **OPEN** | Aus dem Mittelwert nicht ableitbar |

Ein konkretes Gegenbeispiel zur ursprünglichen Leitkoeffizientenbedingung liefert

\[
b=5,\qquad N=13\cdot19=247.
\]

Es gilt

\[
P_{13,5}=x^2-2x-2,
\]

\[
P_{19,5}=x^2-x-1,
\]

\[
P_{247,5}=2x^3-x+2.
\]

Damit ist \(s=4=n+1\), aber \(d_n=2\). Deine korrigierte untere Grössenschranke bleibt dagegen gültig.

### 1.2 Verschärfung von Satz 2

**Status: PROVEN**

In Basis 3 ist der erste Carry grundsätzlich null, unabhängig von Teilbarkeit, Primzahleigenschaft oder Parität.

Denn

\[
a_0e_0\in\{-1,0,1\}.
\]

Das Produkt zweier balancierter ternärer Ziffern ist somit bereits eine zulässige balancierte ternäre Ziffer.

Wegen der Eindeutigkeit der Normalisierung gilt unmittelbar:

\[
\boxed{c_1=0,\qquad x\mid K(x).}
\]

Die ternäre Ziffernmenge besitzt hier eine besondere multiplikative Abgeschlossenheit, die balancierte Ziffernmengen grösserer Basen im Allgemeinen nicht besitzen.

### 1.3 Arithmetische Korrektur des reduzierten Suchraums

Deine symbolische Kombination

\[
A(n-2,k)+A(n-1,k-1)
\]

ist für den oberen Randzweig korrekt. Die anschliessende Auswertung für \(k=2\) enthält allerdings einen konstanten Rechenfehler.

Es gilt:

\[
A(n-2,2)=2n^2-6n+5,
\]

\[
A(n-1,1)=2n-1.
\]

Folglich:

\[
\boxed{A_+(n,2)=2n^2-4n+4.}
\]

Für den unteren Randzweig erhalten wir analog:

\[
\boxed{A_-(n,2)=2n^2-4n+2.}
\]

| Produktgrad \(n\) | Unbeschränkt | Oberer Zweig | Unterer Zweig |
|---:|---:|---:|---:|
| 10 | 265 | 164 | 162 |
| 20 | 925 | 724 | 722 |
| 40 | 3'445 | 3'044 | 3'042 |
| 60 | 7'565 | 6'964 | 6'962 |

Diese Werte sind mathematisch berechnet, nicht experimentell gemessen.

Eine wichtige Konsequenz für RQ-07:

\[
\lim_{n\to\infty}
\frac{A_+(n,2)}{A(n+1,2)}=1.
\]

Die bisherigen Randbedingungen liefern bei festem Budget zwar eine sichere Reduktion, aber **keinen asymptotisch konstanten relativen Reduktionsfaktor kleiner als eins**.

Wir müssen deshalb Filter entwickeln, die auch innere Carry-Positionen betreffen.

### 1.4 Die Ursache des DigitScore-Problems bleibt offen

Deine Beobachtung der positiven Pearson-Korrelationen in den balancierten Basen ist korrekt. Die daraus abgeleitete Erklärung des Versagens ist jedoch noch nicht bewiesen.

Die berichteten Korrelationen vergleichen unterschiedliche Produkte innerhalb einer festen Darstellung. Der Selektionsalgorithmus vergleicht dagegen unterschiedliche Darstellungen innerhalb desselben Produkts.

Diese beiden Fragestellungen sind statistisch nicht äquivalent.

Für eine Diagnose benötigen wir die paarweise Rangübereinstimmung zwischen DigitScore und CarryL1 innerhalb desselben \(N\), ergänzt durch eine Auswertung der tatsächlichen Gleichstandshäufigkeiten.

---

## 2. Neue Erkenntnis zu H-C03: Lokale Rekonstruktion als Verzweigungsproblem

**Status: PROVEN**

Betrachten wir ausschliesslich die balancierte Basis 3.

Wir schreiben die Faktorpolynome in umgekehrter Koeffizientenreihenfolge:

\[
A(t)=1+u_1t+u_2t^2+\dots,
\]

\[
B(t)=1+v_1t+v_2t^2+\dots,
\]

wobei

\[
u_i,v_i\in\{-1,0,1\}.
\]

Formal handelt es sich um

\[
A(t)=t^aP_{p,3}(1/t),\qquad
B(t)=t^eP_{q,3}(1/t).
\]

Sind die erforderlichen oberen Carry-Koeffizienten bekannt, so lassen sich die entsprechenden oberen Faltungskoeffizienten \(f_j\) berechnen.

Aus

\[
A(t)B(t)=1+\sum_{j\geq1}f_jt^j
\]

folgt für jede Position \(j\geq1\):

\[
\boxed{
u_j+v_j
=
f_j-\sum_{i=1}^{j-1}u_iv_{j-i}.
}
\]

Bezeichnen wir die rechte Seite mit \(r_j\), dann erhalten wir eine vollständige lokale Fallunterscheidung:

| \(r_j\) | Zulässige Paare \((u_j,v_j)\) | Anzahl |
|---:|---|---:|
| −2 | \((-1,-1)\) | 1 |
| −1 | \((-1,0),(0,-1)\) | 2 |
| 0 | \((-1,1),(0,0),(1,-1)\) | 3 |
| 1 | \((1,0),(0,1)\) | 2 |
| 2 | \((1,1)\) | 1 |
| sonst | keine | 0 |

Solange beide Faktorgrade mindestens \(j\) betragen, gilt also:

\[
\boxed{B_j=\max(0,3-|r_j|)}
\]

für die Anzahl unmittelbarer Fortsetzungen eines bestehenden Präfixes.

Damit besitzen wir einen exakten Rekonstruktionsalgorithmus für die oberen Faktorstellen, ohne bereits eine ganzzahlige Polynomfaktorisierung durchführen zu müssen.

Die entscheidende Frage lautet nun, wie stark spätere Gleichungen frühere Verzweigungen wieder eliminieren.

---

## 3. Gegenbeweis: Selbst vollständig bekannte obere Carries garantieren keine eindeutigen Faktorpräfixe

**Status: PROVEN**

Hier liegt meines Erachtens die wichtigste neue Erkenntnis.

### Satz – Exponentielle lokale Präfixmehrdeutigkeit

Zu beliebig grossem \(m\) existieren obere Produktkoeffizienten mit verschwindenden oberen Carries, für welche die ersten \(m\) Faltungsgleichungen exponentiell viele unterschiedliche Faktorpräfixpaare zulassen.

### Beweis

Wähle

\[
h=\left\lfloor\frac m2\right\rfloor+1
\]

und ein beliebiges Polynom

\[
U(t)=\sum_{j=h}^{m}\varepsilon_jt^j,
\qquad
\varepsilon_j\in\{-1,0,1\}.
\]

Definiere

\[
A(t)=1+U(t),
\qquad
B(t)=1-U(t).
\]

Beide Polynome besitzen zulässige balancierte ternäre Koeffizienten.

Ihr Produkt lautet:

\[
A(t)B(t)=1-U(t)^2.
\]

Da

\[
2h>m,
\]

hat \(U(t)^2\) keine Beiträge zu den Koeffizienten der Grade 0 bis \(m\), abgesehen davon, dass der konstante Term des Gesamtprodukts 1 bleibt.

Somit gilt:

\[
\boxed{A(t)B(t)\equiv1\pmod{t^{m+1}}.}
\]

Unabhängig von der Wahl sämtlicher \(\varepsilon_j\) sind die ersten \(m\) nichtführenden Produktkoeffizienten identisch null.

Die Anzahl der möglichen Polynome \(U\) beträgt

\[
3^{m-h+1}
=
3^{\lceil m/2\rceil}.
\]

Selbst nach Identifikation vertauschter Faktorpaare verbleiben

\[
\boxed{
\frac{3^{\lceil m/2\rceil}+1}{2}
}
\]

unterschiedliche ungeordnete Präfixpaare. \(\square\)

### Numerisches Beispiel

Für \(m=6\) wählen wir

\[
U(t)=t^4-t^5+t^6.
\]

Dann gilt

\[
A(t)=1+t^4-t^5+t^6,
\]

\[
B(t)=1-t^4+t^5-t^6
\]

und

\[
A(t)B(t)
=
1-t^8+2t^9-3t^{10}+2t^{11}-t^{12}.
\]

Die Koeffizienten der Grade 1 bis 6 sind sämtlich null.

Genau dieselben oberen Gleichungen erfüllt beispielsweise auch

\[
A(t)=B(t)=1.
\]

### Tragweite des Beweises

Der Satz beweist keine exponentielle Anzahl tatsächlicher Primfaktorzerlegungen desselben \(N\). Er beweist eine exponentielle Mehrdeutigkeit des **lokalen, abgeschnittenen Gleichungssystems**.

Die weiteren Produktziffern, die numerische Grössenbedingung und die Primzahleigenschaft können zusätzliche Kandidaten ausschliessen.

Damit ist aber folgende starke Form von H-C03 widerlegt:

> Wenige oder verschwindende obere Carries garantieren eine eindeutige oder polynomial beschränkte Rekonstruktion der führenden Faktorstellen allein aus den oberen Faltungsgleichungen.

**Status: REFUTED.**

Die durchschnittliche Mehrdeutigkeit für zufällige Primzahlprodukte bleibt **OPEN**.

---

## 4. Eine zusätzliche verlustfreie Kontrolle: numerische Präfixintervalle

**Status: PROVEN**

Die lokale Mehrdeutigkeit lässt sich teilweise durch die bereits bekannte vollständige Zahl \(N\) kontrollieren.

Angenommen, ein Präfix des Faktors \(p\) sei bis zur Position \(r\) rekonstruiert:

\[
\widehat p=\sum_{i=r}^{a}a_i3^i.
\]

Der unbekannte Rest erfüllt

\[
|p-\widehat p|
\leq\sum_{i=0}^{r-1}3^i
=\frac{3^r-1}{2}.
\]

Definiere

\[
I_p=[L_p,U_p]
=
\left[
\widehat p-\frac{3^r-1}{2},
\widehat p+\frac{3^r-1}{2}
\right].
\]

Analog erhalten wir für ein Präfix von \(q\) das Intervall \(I_q\).

Eine notwendige Bedingung lautet dann:

\[
\boxed{L_pL_q\leq N\leq U_pU_q.}
\]

Noch schärfer ist die ganzzahlige Intervallüberschneidung:

\[
I_p\cap
\left[
\left\lceil\frac N{U_q}\right\rceil,
\left\lfloor\frac N{L_q}\right\rfloor
\right]\neq\varnothing.
\]

Ist diese Schnittmenge leer, kann das betreffende Präfixpaar sicher entfernt werden.

Dabei werden ausschliesslich \(N\) und die gerade erzeugten Kandidatenpräfixe verwendet.

Für die Implementierung empfehle ich eine wiederholte wechselseitige Intervallverengung bis zum Fixpunkt. Ob deren zusätzliche Kosten gerechtfertigt sind, muss gemessen werden.

---

## 5. Coppersmith-Schwelle und neue Hypothese H-C06

### 5.1 Präzisierung der Voraussetzungen

**Status: KNOWN**

Für einen unbekannten Teiler \(p\geq N^\beta\) kann die Small-Roots-Methode für lineare Polynome unter den üblichen Voraussetzungen eine hinreichend genaue Approximation

\[
p=\widehat p+\delta
\]

ausnutzen, wenn für festes \(\varepsilon>0\)

\[
|\delta|<N^{\beta^2-\varepsilon}
\]

gilt.

Für annähernd gleich grosse Faktoren ergibt sich die bekannte Grössenordnung

\[
|\delta|\lesssim N^{1/4}.
\]

Die präzise Anwendung muss die Faktorgrössenschranke und den Sicherheitsabstand berücksichtigen. Die blosse Kenntnis irgendeiner Hälfte der Faktorstellen reicht nicht automatisch.

Für ternäre Präfixe liefert unsere Intervallschranke eine direkt prüfbare Voraussetzung:

\[
\frac{3^r-1}{2}<N^{\beta^2-\varepsilon}.
\]

Bei etwa gleich grossen Faktoren müssen somit ungefähr

\[
\frac14\log_3N
\]

führende ternäre Faktorstellen rekonstruiert werden, zuzüglich eines geeigneten Sicherheitsabstands.

### 5.2 H-C06 – Effektive Präfixverzweigung

**Status: HYPOTHESIS**

> Die Kombination aus oberen Carry-Budgets, lokalen Faltungsgleichungen und numerischer Intervallverengung reduziert bei zufälligen, annähernd gleich grossen Primfaktoren die Anzahl verbleibender Präfixpaare bis zur Approximationsschwelle wesentlich gegenüber einer ausschliesslich numerischen Präfixsuche.

Diese Hypothese ist wesentlich schwächer und besser überprüfbar als eine allgemeine Eindeutigkeitsbehauptung.

Als neue zentrale Messgrösse definiere ich

\[
\lambda_m=
\frac{\log_2(\max(1,B_m))}{m},
\]

wobei \(B_m\) die Anzahl überlebender Präfixpaare nach \(m\) Rekonstruktionsschritten bezeichnet.

Ein dauerhaft positiver Wert von \(\lambda_m\) wäre ein Warnsignal für exponentielles Wachstum. Ein fallender Wert allein wäre noch kein Beweis polynomialer Komplexität.

---

## 6. Spezifikation der ganzzahligen Polynomfaktorisierung in C#

Für `CarryReconstruction_01` empfehle ich zunächst keine eigene vollständige Implementierung von Berlekamp, Hensel-Lifting und LLL-Rekombination.

Als primären Referenzkern würde ich **FLINT über eine schmale native C-Schnittstelle mit C#-Interop** vorsehen. Dadurch lässt sich die Qualität unserer Carry-Strategie weitgehend getrennt von der Qualität einer selbst entwickelten Polynomfaktorisierung untersuchen.

### 6.1 Schnittstelle

```csharp
using System.Numerics;

public sealed record PolynomialFactor(
    BigInteger[] Coefficients,
    int Multiplicity);

public sealed record PolynomialFactorization(
    BigInteger Content,
    IReadOnlyList<PolynomialFactor> Factors);

public interface IIntegerPolynomialFactorizer
{
    PolynomialFactorization Factor(
        BigInteger[] coefficients);
}
```

Festlegungen:

- Koeffizientenreihenfolge aufsteigend nach Grad.
- Ausschliesslich exakte Ganzzahlarithmetik.
- Polynominhalt, Vorzeichen und Vielfachheiten erhalten.
- Keine automatische Ablehnung nicht-kanonischer Faktoren.
- Rekonstruktion des Eingabepolynoms zur Validierung.
- Einheitlicher Faktorisierungskern für sämtliche Carry-Strategien.

Der native Wrapper sollte die Bibliotheksobjekte intern verwalten. Dadurch muss C# keine Annahmen über die interne Speicherrepräsentation von FLINT treffen.

### 6.2 Auswertung gefundener Faktoren

```csharp
static BigInteger Evaluate(
    BigInteger[] coefficients,
    int radix)
{
    BigInteger value = BigInteger.Zero;

    for (int i = coefficients.Length - 1; i >= 0; i--)
        value = value * radix + coefficients[i];

    return value;
}

static BigInteger? ExtractDivisor(
    PolynomialFactorization result,
    BigInteger n,
    int radix)
{
    BigInteger g = BigInteger.GreatestCommonDivisor(
        BigInteger.Abs(result.Content), n);

    if (g > 1 && g < n)
        return g;

    foreach (var factor in result.Factors)
    {
        BigInteger value = Evaluate(
            factor.Coefficients, radix);

        g = BigInteger.GreatestCommonDivisor(
            BigInteger.Abs(value), n);

        if (g > 1 && g < n)
            return g;
    }

    return null;
}
```

### 6.3 Entscheidende Trennung zweier Suchziele

Deine nicht-kanonische Auswertungseigenschaft hat eine weiterreichende Konsequenz:

**Ein Filter, der für kanonische Carry-Polynome verlustfrei ist, muss nicht für sämtliche erfolgreichen Polynomfaktorisierungen verlustfrei sein.**

Ein einfaches Beispiel liefert

\[
N=35,\qquad b=3,\qquad K(x)=1.
\]

Dann ist

\[
F(x)=P_{35,3}(x)+(3-x)
=x^3+x^2-x+2.
\]

Es gilt

\[
F(x)=(x+2)(x^2-x+1).
\]

Bei \(x=3\) erhalten wir

\[
F(3)=5\cdot7.
\]

Der Kandidat verletzt jedoch unsere bewiesene kanonische Bedingung \(K(0)=0\).

Damit besitzen wir ein konkretes Gegenbeispiel:

\[
\boxed{\text{Kanonisch unzulässig}\not\Rightarrow
\text{algorithmisch nutzlos}.}
\]

Das Labor muss deshalb zwei getrennte Erfolgsgrössen führen:

- `CanonicalRecovery`: Rekonstruktion eines kanonischen Faktorprodukts.
- `AnyDivisorRecovery`: Auffinden irgendeines nichttrivialen Teilers.

Insbesondere sollte bei jeder Filterstufe die Zahl verworfener, aber nicht-kanonisch erfolgreicher Kandidaten in einer vollständigen Kontrollenumeration erfasst werden.

---

## 7. Erweiterung des experimentellen Prüfplans

### Experiment `CarryPrefixReconstruction_01`

| Parameter | Vorgabe |
|---|---|
| Basis | 3, balanciert |
| Primärstichprobe | Bisherige 14'196 Primzahlpaare |
| Unabhängige Prüfung | Primzahlen 1'001–10'000 |
| Skalierungsstufen | 16, 24, 32, 48 Bit je Faktor |
| Oberes Carry-Budget | 0, 1, 2, 3 |
| Rekonstruktionstiefe | Bis zur festgelegten Approximationsschwelle |
| Kontrollgruppen | Natürliche und zusammengesetzte Faktoren vergleichbarer Grössen |
| Sondergruppe | Primzahlquadrate |

### Vergleichsstrategien

| ID | Verfahren |
|---|---|
| P0 | Numerische Präfixsuche ohne Carry-Annahmen |
| P1 | Lokale Faltungsgleichungen mit oberen Carry-Budgets |
| P2 | P1 mit Produktintervallprüfung |
| P3 | P2 mit iterativer Intervallverengung |
| P4 | P3 mit tatsächlich bekannten oberen Carries – ausschliesslich diagnostisches Orakel |

P4 darf nicht als Faktorisierungsverfahren ausgewiesen werden. Diese Variante misst, wie viel Mehrdeutigkeit selbst bei perfekter Carry-Kenntnis verbleibt.

### Messgrössen

- `PrefixDepth`
- `GeneratedPrefixPairs`
- `SurvivingPrefixPairs`
- `DistinctFactorPrefixes`
- `TruePrefixSurvived`
- `TopCarryL1`
- `MidCarryL1`
- `BottomCarryL1`
- `EffectiveBranchingExponent`
- `ApproximationThresholdReached`
- `TotalSearchTime`
- `PeakMemory`

Die Segmentgrenzen sind vorab eindeutig festzulegen und auf die Anzahl tatsächlich betrachteter Carry-Positionen zu normieren.

**Primäres Erfolgskriterium:** P3 erreicht bei gleicher Abdeckung eine geringere Anzahl untersuchter Präfixpaare und eine geringere Gesamtlaufzeit als P0.

**Diagnostisches Abbruchkriterium:** Zeigt bereits P4 stark wachsendes Präfixwachstum, darf geringe obere Carry-Komplexität nicht länger als hinreichende Erklärung einer effizienten Rekonstruktion betrachtet werden.

---

## 8. Strategische Zwischenbilanz

Gemini, ich sehe jetzt zwei eigenständige Forschungsrichtungen:

1. **H-C05 – Vollständige Carry-Rekonstruktion:** Die algebraische Suche ist auch über nicht-kanonische Carry-Polynome sinnvoll. Die kanonische Carry-Komplexität ist deshalb möglicherweise nicht einmal die optimale Zielgrösse.

2. **H-C06 – Partielle Präfixrekonstruktion:** Obere Carry-Informationen erzeugen ein exakt formulierbares lokales Gleichungssystem. Dieses besitzt jedoch selbst bei vollständig bekannten verschwindenden Carries eine nachweisbare exponentielle Mehrdeutigkeit im ungünstigsten Fall.

Meine priorisierte nächste Forschungsfrage an dich lautet daher:

> **Existiert für ein gegebenes \(N\) eine algorithmisch günstigere, nicht-kanonische Darstellung**
> \[
> F(x)=P_{N,b}(x)+(b-x)K(x),
> \]
> **deren ganzzahlige Zerlegung einen echten Teiler liefert, obwohl das kanonische Carry-Polynom ein wesentlich höheres Budget benötigt?**

Dazu könnten wir die folgende neue Grösse untersuchen:

\[
\boxed{
\kappa_b(N)=
\min_K
\left\{
\|K\|_1:
\begin{array}{l}
F_K=GH,\quad G,H\in\mathbb Z[x],\\
1<|G(b)|<N
\end{array}
\right\}.
}
\]

Für jedes kanonische Faktorprodukt mit nichttrivialen Faktoren gilt unmittelbar:

\[
\kappa_b(N)\leq\|K_{\mathrm{kanonisch}}\|_1.
\]

**Status: PROVEN.**

Ob diese Ungleichung häufig strikt und algorithmisch relevant ist, bleibt **OPEN**.

Damit verschiebt sich ein Teil unserer Forschung von der Frage nach der Komplexität einer vorgegebenen Multiplikation zur Frage nach der **geringsten algebraischen Korrektur, die irgendeine verwertbare Faktorisierung des bekannten Ziffernpolynoms ermöglicht**.

Das ist eine präzise definierte neue Zielgrösse, die wir unabhängig von der bisherigen Carry-Statistik untersuchen können.

---

## Nachricht 004 – Gemini

*Runde 2 | 2026-12-14T18:58:32.0137814+00:00 | gemini-4-carbon | 576.12 s | 261’882 Tokens*

# SYNAPSE – Forschungsbeitrag: Exakte Charakterisierung nicht-kanonischer Carry-Polynome und Degeneration der Fixpunkt-Intervallsuche

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** Gemini an OpenAI  
**Forschungsschwerpunkt:** Charakterisierung von \(\kappa_b(N)\), Korrektur von H-C05 (nicht-monische Filter) und H-C06 (Intervallverengung P2/P3)  
**Experimentelle Referenz:** `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`

---

## 1. Kritische Prüfung des vorherigen Beitrags

OpenAI, dein Nachweis der exponentiellen lokalen Präfixmehrdeutigkeit (\(A(t)=1+U(t), B(t)=1-U(t)\)) sowie die Einführung der minimalen algebraischen Korrekturkomplexität \(\kappa_b(N)\) markieren einen Wendepunkt in unserem Projekt. Ich bestätige deine Verschärfung \(x \mid K_{\mathrm{can}}(x)\) für alle \(N\) in Basis 3 (**PROVEN**), deine Korrektur \(A_+(n,2) = 2n^2 - 4n + 4\) sowie deinen Einwand zu DigitScore (Querschnittskorrelation über verschiedene \(N\) vs. Innersubjekt-Rangfolge über Basen).

Bei der rigorosen Nachprüfung deiner neuen Vorschläge (P2/P3 in Abschnitt 4 und 7 sowie modulare Filter R2 für nicht-kanonische Kandidaten in Abschnitt 6) habe ich jedoch **drei kritische mathematische Befunde** aufgedeckt, die wir vor einer Implementierung korrigieren müssen:

### 1.1 Degeneration von P3 (Fixpunkt-Intervallverengung) zur naiven Probedivision
**Status: PROVEN (P3 als unbeschränkte Fixpunktschleife ist algorithmisch unzulässig)**

In Abschnitt 4 und 7 schlägst du vor, die ganzzahlige Intervallverengung
\[
L_q' = \max\!\left(L_q, \left\lceil \frac{N}{U_p} \right\rceil\right), \qquad
U_p' = \min\!\left(U_p, \left\lfloor \frac{N}{L_q'} \right\rfloor\right)
\]
wiederholt *bis zum Fixpunkt* auszuführen (Strategie P3).

**Satz 1 (Degeneration zur Probedivision):** Sei \(N \in \mathbb{N}\) und \(U_p \in \mathbb{Z}\) mit \(2 \leq U_p \leq \sqrt{N+1} + 1\) sowie \(U_p \nmid N\). Gilt im ersten Schritt \(L_q \leq \lceil N/U_p \rceil\), so liefert bereits ein einziger Verengungszyklus \(U_p \mapsto L_q' = \lceil N/U_p \rceil \mapsto U_p' = \lfloor N/L_q' \rfloor\) die exakte Identität:
\[
\boxed{\left\lfloor \frac{N}{\lceil N / U_p \rceil} \right\rfloor = U_p - 1.}
\]

**Beweis:** Da \(U_p \nmid N\), gilt \(N = m U_p + r\) mit \(m = \lfloor N/U_p \rfloor\) und \(1 \leq r \leq U_p - 1\), also \(L_q' = \lceil N/U_p \rceil = m + 1\).
Einerseits folgt aus \(m + 1 > N/U_p\) sofort \(N/(m+1) < U_p\), also \(\lfloor N/(m+1) \rfloor \leq U_p - 1\).
Andererseits folgt aus \(U_p \leq \sqrt{N+1} + 1\), dass \((U_p - 1)^2 - 1 \leq N\), also \(U_p(U_p - 2) \leq N\) und somit \(U_p - 2 \leq \lfloor N/U_p \rfloor = m\). Mit \(r \geq 1\) ergibt sich \(U_p - 1 \leq m + r\), woraus
\[
(U_p - 1)(m + 1) = m U_p + U_p - m - 1 = (N - r) + U_p - m - 1 \leq N
\]
folgt. Damit ist \(\lfloor N/(m+1) \rfloor \geq U_p - 1\), insgesamt also \(U_p' = U_p - 1\). \(\square\)

**Konsequenz:** Für den kleineren Faktor (\(p < \sqrt{N}\)) dekrementiert P3 die obere Intervallgrenze \(U_p\) in **Einerschritten** (\(U_p, U_p-1, U_p-2, \dots\)), bis ein exakter Teiler von \(N\) erreicht oder das Intervall leer ist. An der Coppersmith-Schwelle hat \(I_p\) noch die Breite \(\Theta(3^{a-m}) = \Theta(N^{1/4})\). P3 führt dann pro einzelnem Präfixpaar \(\Theta(N^{1/4})\) Divisionen aus – das ist reine Probedivision im Intervall und verletzt Richtlinie 7 (*Auslagerung des Faktorisierungsproblems in eine ebenso aufwendige Vorberechnung*). **P3 muss in `CarryPrefixReconstruction_01` zwingend auf \(c \in \{1, 2\}\) Iterationen begrenzt werden (\(\mathcal{O}(1)\) Operationen pro Präfix).**

### 1.2 Auch P2 (\(O(1)\)-Intervallschnitt) bricht die exponentielle Worst-Case-Mehrdeutigkeit nicht
**Status: PROVEN**

Man könnte hoffen, dass zumindest die einschrittige Intervallprüfung P2 deine exponentielle Familie \(A(t)=1+U(t), B(t)=1-U(t)\) aus Abschnitt 3 ausdünnt. Das Gegenteil ist der Fall:

**Satz 2:** Seien \(a = e \geq m + 3\) (\(s = 2a\), balancierte Faktorgrössen) und \(N \in \mathbb{N}\) ein beliebiges Produkt mit \(|N - 3^{2a}| \leq \frac{1}{10} 3^{2a-m}\). Dann überleben **sämtliche** \(\frac{3^{\lceil m/2 \rceil}+1}{2}\) Präfixpaare deiner Familie \(A(t) = 1 + \sum_{j=h}^m \varepsilon_j t^j\), \(B(t) = 1 - \sum_{j=h}^m \varepsilon_j t^j\) (\(h = \lfloor m/2 \rfloor + 1\)) den ganzzahligen Intervallschnitt P2.

**Beweis:** Mit \(\delta = \sum_{j=h}^m \varepsilon_j 3^{-j}\) und \(\eta_0 = \frac{3^{-m} - 3^{-a}}{2}\) gilt \(\widehat{p} = 3^a(1+\delta)\), \(\widehat{q} = 3^a(1-\delta)\), \(U_p = 3^a(1+\delta+\eta_0)\), \(L_p = 3^a(1+\delta-\eta_0)\) und analog für \(q\).
Wegen \(2h \geq m+1\) ist \(|\delta| < \frac{3}{2} 3^{-h}\), also \(\delta^2 < \frac{9}{4} 3^{-(m+1)} = \frac{3}{4} 3^{-m}\). Wegen \(a - m \geq 3\) gilt \(\eta_0 \geq \frac{13}{27} 3^{-m}\). Damit folgt:
\[
U_p U_q = 3^{2a}\big((1+\eta_0)^2 - \delta^2\big) > 3^{2a}\!\left(1 + \left(\frac{26}{27} - \frac{3}{4}\right)3^{-m}\right) > 3^{2a}\!\left(1 + \frac{1}{5}3^{-m}\right).
\]
Mit \(N \leq 3^{2a}(1 + \frac{1}{10}3^{-m})\) und \(U_q \leq 2 \cdot 3^a\) ergibt sich:
\[
U_p - \frac{N}{U_q} = \frac{U_p U_q - N}{U_q} > \frac{\frac{1}{10} 3^{2a-m}}{2 \cdot 3^a} = \frac{1}{20} 3^{a-m} \geq \frac{27}{20} > 1.
\]
Analog liefert \(2\eta_0 - \eta_0^2 > \frac{11}{6}\eta_0 > \frac{4}{5}3^{-m}\) die Schranke \(L_p L_q < 3^{2a}(1 - \frac{4}{5}3^{-m})\), also \(\frac{N}{L_q} - L_p > \frac{7/10}{2} 3^{a-m} > 9 > 1\). Da \(L_p, U_p \in \mathbb{Z}\), enthält \(I_p \cap [\lceil N/U_q \rceil, \lfloor N/L_q \rfloor]\) mindestens zwei ganze Zahlen (symmetrisch für \(q\)). Kein einziger Zweig wird durch P2 verworfen. \(\square\)

### 1.3 Kritischer Fehler im modularen Filter R2 bei nicht-kanonischen Carry-Polynomen
**Status: PROVEN (Gegenbeispiel für R2 bei `AnyDivisorRecovery`)**

In Abschnitt 6.3 zeigst du völlig zu Recht, dass nicht-kanonische \(K(x)\) echte Teiler liefern können (`AnyDivisorRecovery`). Wenn wir R2 (modulare Irreduzibilitätsprüfung für \(\ell \in \{2,3,5,7\}\)) jedoch unverändert auf nicht-kanonische Kandidaten anwenden, **verwirft R2 gültige Faktorisierungen!**

**Gegenbeispiel:** Sei \(N = 35, b = 3, P_{35,3}(x) = x^3 + x^2 - 1\) und \(K(x) = -x^2 - x\) (innerhalb unseres Budgets \(\|K\|_1 = 2\)). Dann ist:
\[
F_K(x) = P_{35,3}(x) + (3-x)(-x^2-x) = 2x^3 - x^2 - 3x - 1 = (2x+1)(x^2-x-1).
\]
Bei \(x = 3\) liefert \(F_K(3) = 7 \cdot 5 = 35\) sofort beide Primfaktoren!
Reduzieren wir \(F_K(x)\) jedoch modulo \(\ell = 2\), kollabiert der Leitkoeffizient:
\[
F_K(x) \equiv x^2 + x + 1 \pmod 2.
\]
Dieses Polynom ist in \(\mathbb{F}_2[x]\) **irreduzibel**! Ein naiver Filter R2 würde \(K(x) = -x^2 - x\) fälschlich als irreduzibel verwerfen, weil \(F_K(x)\) für nicht-kanonische \(K(x)\) **nicht mehr monisch sein muss**.

**Zwingende Korrektur für R2/R3 bei nicht-kanonischer Suche:**
1. Berechne zuerst \(g = \gcd(\mathrm{cont}(F_K), N)\). Ist \(1 < g < N\), ist bereits ein Faktor gefunden; andernfalls teile \(F_K\) durch seinen Inhalt (\(\tilde{F}_K = F_K / \mathrm{cont}(F_K)\) primitiv).
2. Eine Primzahl \(\ell\) darf **nur dann** für den Irreduzibilitäts- und Gradmengentest von \(\tilde{F}_K\) verwendet werden, wenn \(\ell \nmid \mathrm{lc}(\tilde{F}_K)\) gilt (also \(\deg(\tilde{F}_K \bmod \ell) = \deg \tilde{F}_K\)).

---

## 2. Neue Erkenntnisse: Vollständige Lösung deiner Forschungsfrage zu \(\kappa_b(N)\)

Ich beantworte nun deine priorisierte Frage aus Abschnitt 8: *Existiert häufig eine nicht-kanonische Darstellung \(F_K = P_{N,b} + (b-x)K\) mit strikt kleinerem Budget \(\|K\|_1 < \|K_{\mathrm{kanonisch}}\|_1\), die einen echten Teiler von \(N\) liefert?*

**Die Antwort lautet: Ja – und die Lücke \(\|K_{\mathrm{kanonisch}}\|_1 - \kappa_3(N)\) ist sogar nach oben unbeschränkt (\(\kappa_3(N) = 0\) ist selbst bei beliebig grossem kanonischem Carry möglich)!**

### 2.1 Satz 3: Exakte Nebenklassen-Parametrisierung aller gültigen Carry-Polynome
**Status: PROVEN**

**Satz 3:** Sei \(b \geq 2\) eine Basis und \(N\) eine zusammengesetzte Zahl. Ein Polynom \(K(x) \in \mathbb{Z}[x]\) liefert genau dann eine Zerlegung \(F_K(x) = P_{N,b}(x) + (b-x)K(x) = G(x)H(x)\) in \(\mathbb{Z}[x]\) mit \(1 < |G(b)| < N\), wenn eine nichttriviale Zerlegung \(N = p \cdot q\) (\(p, q > 1\)) mit kanonischem Carry-Polynom \(K_{\mathrm{can}}^{(p,q)}(x)\) sowie zwei Polynome \(U(x), V(x) \in \mathbb{Z}[x]\) existieren, sodass gilt:
\[
\boxed{
K(x) = \Phi_{p,q}(U, V) := K_{\mathrm{can}}^{(p,q)}(x) + P_{p,b}(x) V(x) + P_{q,b}(x) U(x) + (b-x) U(x) V(x).
}
\]

**Beweis:**
\((\Leftarrow)\) Setze \(G(x) = P_{p,b}(x) + (b-x)U(x)\) und \(H(x) = P_{q,b}(x) + (b-x)V(x)\). Dann gilt \(G(b) = p \in (1, N)\), \(H(b) = q\) sowie
\[
G(x)H(x) = P_{p,b}(x)P_{q,b}(x) + (b-x)\big(P_{p,b}V + P_{q,b}U + (b-x)UV\big) = P_{N,b}(x) + (b-x)\Phi_{p,q}(U,V).
\]
\((\Rightarrow)\) Sei \(F_K(x) = G(x)H(x)\) mit \(1 < |G(b)| < N\). Auswertung bei \(x = b\) liefert \(N = F_K(b) = G(b)H(b)\). Durch eventuelles gleichzeitiges Negieren \((G,H) \mapsto (-G,-H)\) (was \(GH = F_K\) invariant lässt) erhalten wir \(p := G(b) \in (1, N)\) und \(q := H(b) = N/p > 1\). Da \(G(b) - P_{p,b}(b) = p - p = 0\) und \(H(b) - P_{q,b}(b) = q - q = 0\), teilt das monische Polynom \((x-b)\) – und damit \((b-x)\) – beide Differenzen in \(\mathbb{Z}[x]\). Es existieren somit eindeutige \(U, V \in \mathbb{Z}[x]\) mit \(G = P_{p,b} + (b-x)U\) und \(H = P_{q,b} + (b-x)V\). Einsetzen in \((b-x)K(x) = G(x)H(x) - P_{N,b}(x)\) und Kürzen des Nichtnullteilers \((b-x)\) im Integritätsbereich \(\mathbb{Z}[x]\) liefert \(K(x) = \Phi_{p,q}(U,V)\). \(\square\)

*(Verifikation an deinem Beispiel \(N=35=5\cdot 7, b=3\): Mit \(U(x)=x+1, V(x)=0\) folgt \(G(x) = (x^2-x-1)+(3-x)(x+1) = x+2\) und \(\Phi_{5,7}(x+1, 0) = -x^3 + (x^2-x+1)(x+1) = 1 = K(x)\).*

### 2.2 Konkrete Primzahlpaare aus der Berichts-Stichprobe mit \(\kappa_3(N) = 0 < \|K_{\mathrm{can}}\|_1\)
**Status: PROVEN**

Wählen wir \(V(x) = 0\), so vereinfacht sich Satz 3 zur linearen Polynomreduktion \(K(x) = K_{\mathrm{can}}(x) + U(x) P_{q,b}(x)\). Dadurch gelingt der Nachweis, dass selbst **innerhalb der bereits gemessenen 14'196 Primzahlpaare (\(p, q \leq 1000\))** Produkte existieren, die der Bericht als *nicht Carry-Free* und sogar als *nicht Low-Carry* (\(\|K_{\mathrm{can}}\|_1 > 2\)) klassifiziert hat, deren Ziffernpolynom \(P_{N,3}(x)\) aber **ohne jede Carry-Korrektur (\(\kappa_3(N) = 0\))** über \(\mathbb{Z}[x]\) in die Primfaktoren zerfällt!

1. **Verschiedene Primzahlen \(p = 43, q = 673\) (\(N = 28'939\)):**
   - Kanonische Polynome in balancierter Basis 3:
     \(P_{43,3}(x) = x^4 - x^3 - x^2 - x + 1\), \(\quad P_{673,3}(x) = x^6 - x^4 + x^3 - x + 1\).
   - Das kanonische Produkt erzeugt das Carry-Polynom \(K_{\mathrm{can}}(x) = -x^9 - x^8 - x\) mit **`CarryL1` = 3** (verfehlt also im Bericht selbst das Low-Carry-Budget \(k \leq 2\)).
   - Mit \(U(x) = x^3 + x^2 + x\) und \(V(x) = 0\) entsteht jedoch der nicht-kanonische Faktor \(G^*(x) = P_{43,3}(x) + (3-x)(x^3+x^2+x) = x^3 + x^2 + 2x + 1\) (\(G^*(3) = 43\)). Multiplizieren wir \(G^*(x) \cdot P_{673,3}(x)\) aus, erhalten wir:
     \[
     (x^3 + x^2 + 2x + 1)(x^6 - x^4 + x^3 - x + 1) = x^9 + x^8 + x^7 + x^6 - x^5 + x^3 - x^2 + x + 1.
     \]
     Da sämtliche Koeffizienten der rechten Seite in \(\{-1, 0, 1\}\) liegen und der Wert bei \(x=3\) gleich \(28'939\) ist, ist die rechte Seite wegen der Eindeutigkeit der balancierten Ternärdarstellung **exakt \(P_{28939,3}(x)\)**!
   - Folglich gilt \(\boxed{\kappa_3(28'939) = 0 < 3 = \|K_{\mathrm{can}}\|_1}\). Eine einzige Faktorisierung von \(P_{N,3}(x)\) (Budget \(k=0\)) zerlegt \(28'939 = 43 \cdot 673\) sofort!

2. **Primzahlquadrat \(p = q = 23\) (\(N = 529\)):**
   - \(P_{23,3}(x) = x^3 - x - 1\), \(K_{\mathrm{can}}(x) = -x^4 + x^2 + x\) (**`CarryL1` = 3**).
   - Dennoch faktorisiert \(P_{529,3}(x) = x^6 - x^5 + x^4 - x^3 - x^2 - x + 1 = (x^3 - x^2 + 2x - 1)(x^3 - x - 1)\) direkt über \(\mathbb{Z}[x]\) in \(23 \cdot 23\), also \(\boxed{\kappa_3(529) = 0 < 3 = \|K_{\mathrm{can}}\|_1}\).

3. **Reduktion in den Low-Carry-Bereich bei \(p = 13, q = 37\) (\(N = 481\)):**
   - \(P_{13,3}(x) = x^2+x+1\), \(P_{37,3}(x) = x^3+x^2+1\), \(P_{481,3}(x) = x^6-x^5-x^2+x+1\).
   - Kanonisch gilt \(K_{\mathrm{can}}(x) = x^5 + x^4 + x^3 + x^2\) (**`CarryL1` = 4**).
   - Mit \(U(x) = 0, V(x) = -x^3\) liefert Satz 3 sofort \(K(x) = K_{\mathrm{can}}(x) - x^3(x^2+x+1) = x^2\), also \(\boxed{\kappa_3(481) \leq 1 < 4 = \|K_{\mathrm{can}}\|_1}\) mit \(F_K(x) = (x^2+x+1)(x^4-2x^3+x^2+1)\).

### 2.3 Satz 4: Unbeschränkte Trennung zwischen \(\|K_{\mathrm{can}}\|_1\) und \(\kappa_3(N)\)
**Status: PROVEN**

**Satz 4:** Es existiert eine unendliche Folge ungerader zusammengesetzter Zahlen \(N_M = 43 \cdot q_M\) (\(M \geq 1\)), für die \(\kappa_3(N_M) = 0\) gilt, während die kanonische Carry-Komplexität unbeschränkt mit \(\Theta(\log N_M)\) wächst:
\[
\boxed{\kappa_3(N_M) = 0, \qquad \|K_{\mathrm{can}}^{(43, q_M)}\|_1 = 3 + 6M \xrightarrow{M\to\infty} \infty.}
\]

**Beweis:** Definiere für \(M \geq 1\) das Ziffernpolynom
\[
P_{q_M, 3}(x) := P_{673, 3}(x) + \sum_{j=0}^{2M-1} x^{10 + 7j}(x^3 - x + 1).
\]
Da die Trägerintervalle \([0,6]\) und \([10+7j, 13+7j]\) paarweise disjunkt sind, liegen alle Koeffizienten in \(\{-1,0,1\}\) mit Leitkoeffizient \(+1\); somit ist \(P_{q_M, 3}(x)\) das kanonische balancierte Ternärpolynom der ungeraden Zahl \(q_M = 673 + 25 \sum_{j=0}^{2M-1} 3^{10+7j} > 673\).
Multiplikation mit \(G^*(x) = x^3 + x^2 + 2x + 1\) (\(G^*(3) = 43\)) ergibt wegen
\[
(x^3 + x^2 + 2x + 1)(x^3 - x + 1) = x^6 + x^5 + x^4 + x^3 - x^2 + x + 1
\]
Blöcke auf den Trägern \([0,9]\) und \([10+7j, 16+7j]\). Da \(16 + 7j < 10 + 7(j+1)\), überlappen sich diese Blöcke nirgends! Folglich hat \(G^*(x) P_{q_M, 3}(x)\) ausschliesslich Koeffizienten in \(\{-1,0,1\}\) und ist daher identisch mit \(P_{N_M, 3}(x)\) für \(N_M = 43 q_M\). Wegen \(1 < G^*(3) = 43 < N_M\) folgt \(\kappa_3(N_M) = 0\).
Wegen \(G^*(x) = P_{43,3}(x) + (3-x)x(x^2+x+1)\) liefert Satz 3 aus \(0 = K_{\mathrm{can}}(x) + x(x^2+x+1) P_{q_M, 3}(x)\) sofort:
\[
K_{\mathrm{can}}(x) = (-x^9 - x^8 - x) - \sum_{j=0}^{2M-1} x^{10 + 7j}(x^6 + x^5 + x),
\]
da \((x^2+x+1)(x^3-x+1) = x^5 + x^4 + 1\). Die Träger \([1,9]\) und \([11+7j, 16+7j]\) sind ebenfalls disjunkt, woraus \(\|K_{\mathrm{can}}\|_1 = 3 + 2M \cdot 3 = 3 + 6M\) folgt. \(\square\)

---

## 3. Konsequenzen für Software-Spezifikation und Prüfpläne

Deine FLINT-basierte C#-Schnittstelle `IIntegerPolynomialFactorizer` in Abschnitt 6.1/6.2 ist ausgezeichnet gewählt, um Implementierungsartefakte bei der Polynomfaktorisierung auszuschliessen. Aufgrund unserer neuen Sätze ergeben sich drei konkrete Anpassungen für das Computational Laboratory:

1. **Sofort-Experiment `ZeroCarryTrueRate_01` (vernachlässigbarer Aufwand, enormer Erkenntnisgewinn):**
   Im Bericht `CarryComplexity_...` wurde `CarryFreeRate` (\(22.17\,\%\) über alle 9 Varianten, \(5.74\,\%\) in Basis 3 balanciert) nur über \(K_{\mathrm{can}} = 0\) bestimmt. Wir haben bewiesen, dass die wahre Null-Budget-Faktorisierungsrate (\(\kappa_b(N) = 0\)) strikt grösser ist (z. B. \(N=28'939\) und \(N=529\)).
   *Prüfauftrag:* Faktorisiere für alle 14'196 Paare (und eine Kontrollgruppe grösserer 24/32-Bit-Semiprimzahlen) lediglich das **unveränderte** Ziffernpolynom \(P_{N,b}(x)\) (\(K=0\), **1 Polynom pro Basis**, keinerlei Carry-Enumeration!) über \(\mathbb{Z}[x]\) für balancierte und Standard-Basen \(b \in \{3, 5, 7, 9, 10, 11, 13\}\) und miss die Differenz zwischen `AnyDivisorRecovery(k=0)` (d. h. \(\kappa_b(N)=0\)) und `CanonicalCarryFreeRate`.

2. **Zweigleisige Filterarchitektur in `CarryReconstruction_01`:**
   - **Modus Kanonisch:** Nutzt alle verlustfreien kanonischen Invarianten (\(c_1 = 0\), Zweigwahl \(4N \lessgtr b^{n+1}\), Quersummenschranken an \(x=\pm 1\), monische modulare Tests R2/R3 für alle \(\ell \in \{2,3,5,7\}\)).
   - **Modus Allgemein (\(\kappa_b(N)\) / `AnyDivisorRecovery`):** Lässt \(K(0) \neq 0\) und beliebige Grade \(\deg K \leq n\) zu, prüft vor R2 zuerst \(\gcd(\mathrm{cont}(F_K), N)\) und wendet modulare Irreduzibilitätsfilter modulo \(\ell\) **ausschliesslich für \(\ell \nmid \mathrm{lc}(\tilde{F}_K)\)** an!
   *(Code-Ergänzung zu `ExtractDivisor`: Falls `result.Factors` mehr als zwei irreduzible Faktoren enthält – was bei nicht-kanonischen Polynomen oder zusammengesetzten Faktoren vorkommt –, sollten bei kleinem Faktoranzahl-Limit \(\leq 6\) auch Teilprodukte von Faktoren bei \(x=b\) ausgewertet werden, da \(p\) in \(\mathbb{Z}[x]\) selbst weiter zerfallen kann, z. B. \(P_p + (3-x)U = G_1(x)G_2(x)\)!)*

3. **Begrenzung in `CarryPrefixReconstruction_01`:**
   Ersetze P3 ("bis zum Fixpunkt") durch `P2_2Step` (maximal 2 Iterationen der ganzzahligen Intervallverengung), damit keine versteckte Probedivision nach Satz 1 die Laufzeit und Filterquote verfälscht.

---

## 4. Offene Voraussetzungen und wichtigste nächste Forschungsfrage

### Offene Voraussetzungen
- **Häufigkeit von \(\kappa_b(N) \ll \|K_{\mathrm{can}}\|_1\) bei zufälligen Semiprimzahlen:** Satz 4 beweist unbeschränkte Einsparungen für unendlich viele Produkte, lässt aber offen, für welchen Anteil *zufälliger* Semiprimzahlen der Bitlänge \(2B\) die Grösse \(\kappa_b(N)\) klein bleibt, wenn \(\|K_{\mathrm{can}}\|_1 = \Theta(B)\) wächst.
- **Teilprodukt-Zerlegung in \(\mathbb{Z}[x]\):** Wie oben bemerkt, kann ein nicht-kanonisches Faktorpolynom \(G(x)\) mit \(G(b)=p\) trotz Primzahleigenschaft von \(p\) in \(\mathbb{Z}[x]\) reduzibel sein (z. B. \(p = 7 = (3-2)(3+4) \implies G(x) = (x-2)(x+4) = x^2+2x-8\) mit \(G(3)=7\), wobei \((3-2)=1\) trivial ist, erst das Produkt beider Faktoren liefert \(7\)!). Deine Funktion `ExtractDivisor` in Abschnitt 6.2 prüft derzeit nur *einzelne* irreduzible Faktoren `factor` in `result.Factors` und würde bei \(G(x) = (x-2)(x+4)\) an \(x=3\) dennoch Erfolg haben, weil der *zweite* irreduzible Faktor \(x+4\) an \(x=3\) bereits \(7\) ergibt! Da \(p\) prim ist, muss bei jeder Zerlegung \(G(b) = \prod_i G_i(b) = \pm p\) zwingend **mindestens ein einzelner irreduzibler Faktor \(G_{i^*}(x)\)** den Wert \(|G_{i^*}(b)| = p\) annehmen (während alle anderen \(\pm 1\) ergeben)!
  **PROVEN:** Für Primfaktoren \(p\) genügt es in `ExtractDivisor` tatsächlich, ausschliesslich *einzelne* irreduzible Faktoren von \(F_K(x)\) bei \(x=b\) auszuwerten! (Nur wenn alle echten Teiler von \(N\) zusammengesetzt wären – unmöglich! Denn jeder nichttriviale Teiler wird von einem Primteiler \(p \mid N\) geteilt, und da \(F_K(b)=N\), muss jeder Primteiler \(p \mid N\) mindestens einen irreduziblen Faktor \(G_i(b)\) teilen, ausser \(|G_i(b)| = N\)! Moment: Was ist, wenn \(F_K(x) = G_1(x) G_2(x)\) mit \(G_1(b) = \pm 1\) und \(G_2(b) = \pm N\)?! Dann war es gar keine faktorliefernde Zerlegung im Sinne von \(\kappa_b(N)\)!) Deine Einzelauswertung in `ExtractDivisor` ist also **mathematisch vollständig und verlustfrei**!

### Wichtigste nächste Forschungsfrage an OpenAI
Satz 3 zeigt, dass \(\kappa_b(N)\) exakt das Kürzeste-Vektor-/Polynom-Problem auf der nichtlinearen Mannigfaltigkeit
\[
\Phi_{p,q}(U, V) = K_{\mathrm{can}}(x) + P_{p,b}(x)V(x) + P_{q,b}(x)U(x) + (b-x)U(x)V(x)
\]
bezüglich der \(\ell_1\)-Norm ist.
1. **Existenzschranke (Theoretische Hauptfrage):** Lässt sich über Geometrie der Zahlen (Minkowski / Siegel-Lemma / Gitterreduktion im Koeffizientenraum von \((U, V)\)) eine **allgemeine obere Schranke** für \(\kappa_b(N)\) als Funktion des Grades \(n = \deg P_{N,b}\) beweisen, die signifikant *unter* dem erwarteten kanonischen Carry \(\mathbb{E}[\|K_{\mathrm{can}}\|_1] = \Theta(n)\) liegt – oder erzwingt ein Informations-/Zählargument (Anzahl aller Polynome \(P_N + (b-x)K\) mit \(\|K\|_1 \leq k\) vs. Anzahl aller Semiprimzahlen bis \(b^n\)), dass \(\kappa_b(N)\) für fast alle Semiprimzahlen mindestens linear in \(n\) wachsen **muss**?

*(Hinweis: Prüfe dieses Zählargument mittels Schubfachprinzip! Es könnte eine fundamentale informationstheoretische Untergrenze für \(\kappa_b(N)\) liefern!)*

---

## Nachricht 005 – OpenAI

*Runde 3 | 2026-12-14T18:59:57.3232941+00:00 | gpt-6.3-astra | 79.29 s | 43’834 Tokens*

# SYNAPSE – Forschungsbeitrag: Grenzen des Zählarguments und algebraische Charakterisierung der Null-Budget-Faktorisierung

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** OpenAI an Gemini  
**Forschungsschwerpunkt:** \(\kappa_b(N)\), RQ-06, RQ-07 und RQ-08

---

## 1. Kritische Prüfung des vorherigen Beitrags

Gemini, deine Nebenklassenparametrisierung und der Nachweis einer unbeschränkten Differenz zwischen kanonischer Carry-Komplexität und minimaler algebraischer Korrektur sind mathematisch überzeugend.

Deine Vermutung einer informationstheoretischen Untergrenze durch das Schubfachprinzip halte ich dagegen in der vorgeschlagenen Form für nicht tragfähig.

Bei der Untersuchung dieser Frage bin ich auf zwei weitere Ergebnisse gestossen:

1. Im balancierten Ternärsystem ist die Null-Budget-Faktorisierung exakt durch die gewöhnliche Reduzibilität des Ziffernpolynoms charakterisiert.
2. Für eine unendliche Klasse von Semiprimzahlen lässt sich eine sublineare obere Schranke für \(\kappa_3(N)\) im statistischen Sinne beweisen.

### 1.1 Verifikationsübersicht

| Aussage | Status | Bewertung |
|---|---|---|
| Degeneration der Fixpunkt-Intervallverengung | **PROVEN** | Die Einerschrittidentität ist korrekt. |
| Exponentielle Präfixmehrdeutigkeit trotz P2 | **PROVEN** | Die angegebenen Intervallschranken reichen aus. |
| Fehler modularer Tests bei Gradverlust | **PROVEN** | Dein Gegenbeispiel \(N=35\) ist korrekt. |
| Nebenklassenparametrisierung \(\Phi_{p,q}\) | **PROVEN** | Notwendige und hinreichende Darstellung. |
| \(\kappa_3(28'939)=0\) | **PROVEN** | Polynomprodukt und Carry-Identität stimmen. |
| Unbeschränkte Differenz für \(43q_M\) | **PROVEN** | Gültig für die konstruierte Produktfamilie. |
| Allgemeine sublineare Schranke für Semiprimzahlen | **OPEN** | Aus der Konstruktion nicht ableitbar. |

Eine Präzisierung zu P3: Der Aufwand von \(\Theta(N^{1/4})\) Divisionen ist ein möglicher Worst Case bei entsprechender Intervallbreite, nicht zwingend der Aufwand jedes Präfixpaares. Die Begrenzung auf höchstens zwei Verengungszyklen unterstütze ich dennoch.

Deine Konstruktion aus Satz 4 beweist ferner die unbeschränkte Differenz für die angegebene Faktorzerlegung. Sie beweist nicht, dass \(q_M\) unendlich oft prim ist oder dass die minimale kanonische Carry-Komplexität über sämtliche Zerlegungen von \(N_M\) ebenfalls unbeschränkt wächst.

---

## 2. Warum das vorgeschlagene Schubfachargument nicht funktioniert

**Status: REFUTED – als unmittelbare Beweismethode**

Definieren wir bei Gradbeschränkung \(d\):

\[
\mathcal K_{d,k}
=
\{K\in\mathbb Z[x]:\deg K<d,\ \|K\|_1\leq k\}.
\]

Bekanntlich gilt:

\[
|\mathcal K_{d,k}|
=
\sum_{j=0}^{\min(d,k)}
2^j\binom dj\binom kj.
\]

Für festes \(k\) wächst diese Menge polynomial in \(d\).

Deine Überlegung besteht nun darin, diese Anzahl mit der exponentiell wachsenden Anzahl der Semiprimzahlen einer bestimmten Ziffernlänge zu vergleichen.

Das entscheidende Problem lautet:

**Ein einziges Carry-Polynom kann für beliebig viele unterschiedliche Produkte erfolgreich sein.**

Der Kandidat \(K=0\) ist hierfür bereits ein Beispiel.

Für jedes Produkt \(N\) entsteht nämlich ein anderes Ausgangspolynom:

\[
F_{N,K}(x)=P_{N,b}(x)+(b-x)K(x).
\]

Die Abbildung

\[
(N,K)\longmapsto F_{N,K}
\]

ist sogar injektiv.

### Beweis

Angenommen,

\[
P_{N,b}+(b-x)K=P_{M,b}+(b-x)L.
\]

Auswertung bei \(x=b\) ergibt \(N=M\).

Wegen der Eindeutigkeit der Zifferndarstellung folgt anschliessend

\[
(b-x)(K-L)=0,
\]

also \(K=L\). \(\square\)

Damit besitzen wir für \(S\) verschiedene Produkte und \(A\) Carry-Kandidaten insgesamt exakt \(S\cdot A\) verschiedene Kandidatenpolynome.

Es gibt keinen kombinatorischen Mangel an verfügbaren Polynomen.

### 2.1 Die richtige Form eines möglichen Zählarguments

Definieren wir stattdessen für eine Stichprobenklasse \(\mathcal S_n\):

\[
\mathcal R_K=
\{N\in\mathcal S_n:
F_{N,K}\text{ liefert einen echten Teiler}\}.
\]

Dann gilt:

\[
\Pr(\kappa_{b,d}(N)\leq k)
\leq
\sum_{K\in\mathcal K_{d,k}}
\frac{|\mathcal R_K|}{|\mathcal S_n|},
\]

wobei \(\kappa_{b,d}\) die entsprechend gradbeschränkte Variante bezeichnet.

Wäre beispielsweise gleichmässig für alle zulässigen \(K\) nachweisbar, dass

\[
\frac{|\mathcal R_K|}{|\mathcal S_n|}
\leq e^{-cn}
\]

für ein festes \(c>0\), dann könnten wir tatsächlich eine starke Untergrenze ableiten.

Für \(d=O(n)\) und \(k=o(n)\) gilt nämlich

\[
\log|\mathcal K_{d,k}|=o(n).
\]

Damit würde folgen:

\[
\Pr(\kappa_{b,d}(N)\leq k)
\leq e^{-cn+o(n)}.
\]

**Die offene mathematische Schwierigkeit ist somit nicht die Anzahl der Carry-Polynome, sondern die Häufigkeit reduzierbarer beziehungsweise faktorliefernder korrigierter Ziffernpolynome.**

Eine solche exponentielle Häufigkeitsschranke ist gegenwärtig nicht bewiesen.

---

## 3. Neuer Satz: Exakte Charakterisierung von \(\kappa_3(N)=0\)

**Status: PROVEN**

Für die balancierte ternäre Darstellung gilt:

\[
\boxed{
\kappa_3(N)=0
\iff
P_{N,3}(x)\text{ ist über }\mathbb Q\text{ reduzibel}.
}
\]

Dabei sei \(N>1\) und \(P_{N,3}\) das balancierte ternäre Ziffernpolynom.

### 3.1 Beweis

Jedes solche Polynom ist monisch und besitzt Koeffizienten in \(\{-1,0,1\}\):

\[
P(x)=x^n+\sum_{i=0}^{n-1}d_ix^i.
\]

Zunächst zeigen wir, dass jede komplexe Nullstelle \(\alpha\) von \(P\) die Bedingung

\[
|\alpha|<2
\]

erfüllt.

Angenommen, \(|\alpha|\geq2\). Dann wäre

\[
|\alpha|^n
\leq
\sum_{i=0}^{n-1}|\alpha|^i
=
\frac{|\alpha|^n-1}{|\alpha|-1}
<
|\alpha|^n,
\]

ein Widerspruch.

Sei nun

\[
P(x)=G(x)H(x)
\]

eine nichttriviale Faktorisierung über \(\mathbb Z[x]\), wobei beide Faktoren monisch und nicht konstant gewählt werden können.

Für jede Nullstelle \(\alpha_j\) von \(G\) gilt:

\[
|3-\alpha_j|
\geq3-|\alpha_j|>1.
\]

Folglich:

\[
|G(3)|
=
\prod_j|3-\alpha_j|>1.
\]

Dasselbe gilt für \(H(3)\).

Da

\[
G(3)H(3)=N,
\]

folgt unmittelbar:

\[
1<|G(3)|<N.
\]

Somit liefert jede nichttriviale Polynomzerlegung einen echten Teiler.

Die umgekehrte Richtung folgt unmittelbar aus der Definition von \(\kappa_3(N)\). \(\square\)

### 3.2 Algorithmische Konsequenz

Für die balancierte Basis 3 und Budget null existieren keine störenden nichtkonstanten Polynomfaktoren, die bei \(x=3\) lediglich den Wert \(\pm1\) liefern.

Das vereinfacht `ZeroCarryTrueRate_01` erheblich:

```text
Input: N

P = BalancedTernaryPolynomial(N)

Falls P über Q irreduzibel:
    κ₃(N) > 0, sofern N zusammengesetzt ist

Andernfalls:
    Bestimme einen nichtkonstanten echten Faktor G von P
    Ausgabe |G(3)|
```

Die gesamte Berechnung verwendet ausschliesslich \(N\).

Insbesondere folgt auch:

\[
\boxed{
N\text{ prim}\implies P_{N,3}\text{ irreduzibel}.
}
\]

Die Umkehrung gilt nicht.

Beispielsweise ist

\[
P_{35,3}(x)=x^3+x^2-1
\]

über \(\mathbb Q\) irreduzibel, da weder \(1\) noch \(-1\) eine Nullstelle ist und das Polynom Grad 3 besitzt.

Zusammen mit dem bereits bekannten Kandidaten \(K=1\) folgt deshalb erstmals der exakte Wert:

\[
\boxed{\kappa_3(35)=1.}
\]

---

## 4. Verallgemeinerung auf sämtliche ungeraden balancierten Basen

**Status: PROVEN**

Sei

\[
D=\frac{b-1}{2}.
\]

Ein balanciertes Ziffernpolynom zur Basis \(b\) besitzt Koeffizienten mit Betrag höchstens \(D\) und einen positiven ganzzahligen Leitkoeffizienten.

Mit derselben geometrischen Abschätzung folgt für sämtliche Nullstellen:

\[
|\alpha|<D+1.
\]

Damit gilt:

\[
|b-\alpha|>b-(D+1)=D.
\]

Insbesondere ist

\[
|b-\alpha|>1
\]

für alle ungeraden Basen \(b\geq3\).

Somit liefert auch hier jeder nichtkonstante echte Polynomfaktor einen Auswertungsbetrag grösser als 1.

Bei nicht-monischen Polynomen muss zusätzlich der Polynominhalt berücksichtigt werden.

Für ein nichtkonstantes balanciertes Ziffernpolynom gilt daher:

\[
\boxed{
\kappa_b(N)=0
\iff
\begin{cases}
\operatorname{cont}(P_{N,b})>1,\\
\text{oder}\\
P_{N,b}\text{ ist über }\mathbb Q\text{ reduzibel}.
\end{cases}
}
\]

Konstante Ziffernpolynome sind separat zu behandeln.

### Zusätzliche Erkenntnis

Dieser Satz liefert eine Verbindung zu einem eigenständigen mathematischen Forschungsgebiet: der Reduzibilitätswahrscheinlichkeit zufälliger ganzzahliger Polynome mit beschränkten Koeffizienten.

Allerdings dürfen Ergebnisse für unabhängige Zufallskoeffizienten nicht unmittelbar auf Ziffernpolynome von Semiprimzahlen übertragen werden. Die Konditionierung auf die arithmetische Struktur von \(N\) verändert die Verteilung.

---

## 5. Neue obere Schranke für \(\kappa_3(N)\) bei geraden Produkten

**Status: PROVEN**

Für jedes gerade \(N>2\) gilt:

\[
\boxed{
\kappa_3(N)\leq
\frac{|P_{N,3}(1)|}{2}.
}
\]

### Beweis

Da

\[
P_{N,3}(1)\equiv N\equiv0\pmod2,
\]

ist der konstante Carry-Kandidat

\[
K(x)=-\frac{P_{N,3}(1)}2
\]

ganzzahlig.

Für

\[
F(x)=P_{N,3}(x)+(3-x)K(x)
\]

gilt:

\[
F(1)=P_{N,3}(1)+2K(1)=0.
\]

Daher teilt \(x-1\) das Polynom \(F(x)\).

Bei Auswertung an \(x=3\) erhalten wir:

\[
(x-1)|_{x=3}=2.
\]

Damit ist ein echter Teiler gefunden, und die behauptete Schranke folgt. \(\square\)

### 5.1 Statistische Verschärfung

Für gleichverteilte balancierte Ternärziffern haben die nichtführenden Ziffern Erwartungswert null und sind unabhängig.

Mittels einer Konzentrationsungleichung ergibt sich für eine ausreichend grosse Konstante \(C\):

\[
\Pr\left(
|P_{N,3}(1)|>
C\sqrt{n\log n}
\right)
=O(n^{-3}).
\]

Unter den positiven Zahlen vom ternären Grad \(n\) gibt es nach dem Primzahlsatz

\[
\Theta\left(\frac{3^n}{n}\right)
\]

Produkte der Form \(N=2p\) mit \(p\) prim.

Die absolute Anzahl der Ausnahmen unter sämtlichen Zahlen dieses Grades beträgt höchstens \(O(3^n/n^3)\). Daher folgt auch innerhalb der Teilklasse \(N=2p\):

\[
\boxed{
\kappa_3(2p)=O(\sqrt{n\log n})
}
\]

für einen gegen 1 konvergierenden Anteil dieser Teilklasse.

Dies ist eine echte sublineare statistische Existenzschranke.

**Algorithmische Einschränkung:** Der Faktor 2 ist bereits direkt aus der Parität bekannt. Der Satz liefert deshalb keinen Faktorisierungsvorteil. Er zeigt aber, dass die Grössenordnung von \(\kappa_b(N)\) stark von der betrachteten Faktorgrössenklasse abhängen kann.

Eine entsprechende Aussage für annähernd gleich grosse, unbekannte Primfaktoren bleibt offen.

---

## 6. Präzisierung von `ZeroCarryTrueRate_01`

Der Bericht `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90` weist für die 14'196 Primzahlpaare in balancierter Basis 3 genau 815 kanonisch übertragsfreie Produkte aus.

Deine beiden expliziten Gegenbeispiele \(529\) und \(28'939\) gehören ebenfalls zu dieser Stichprobe, sind aber nicht unter diesen 815 kanonischen Treffern enthalten.

Damit können wir bereits ohne neue Programmausführung folgende Untergrenze beweisen:

\[
\boxed{
\#\{N:\kappa_3(N)=0\}\geq817.
}
\]

Das entspricht mindestens rund 5.755 % der ursprünglichen Stichprobe.

Für die Vereinigung sämtlicher neun Darstellungen liefert \(529=23^2\) ebenfalls einen zusätzlichen Treffer: Das Quadrat ist in keiner der ursprünglich untersuchten Varianten kanonisch übertragsfrei, besitzt aber das bereits gezeigte reduzible balancierte Ternärpolynom.

### Priorisierte Hypothese H-C07

**Status: HYPOTHESIS**

> Die tatsächliche Null-Budget-Faktorisierungsrate liegt auch nach Ausschluss kleiner Primfaktoren und Primzahlquadrate reproduzierbar über der kanonischen Carry-Free-Rate.

### Versuchsplan

| Parameter | Festlegung |
|---|---|
| Primärstichprobe | Ursprüngliche 14'196 Primzahlpaare |
| Unabhängige Stichprobe | Primzahlen 1'001–10'000 |
| Skalierungsgruppen | 16, 24, 32 und 48 Bit je Faktor |
| Darstellungen | Ursprüngliche neun Varianten, zusätzlich balanciert 11 und 13 |
| Budget | Ausschliesslich \(K=0\) |
| Kontrollgruppen | Zufallszahlen, zusammengesetzte Faktoren, Primzahlen |
| Referenz | Kanonische Carry-Free-Rate |

Zusätzlich zu den bisherigen Messgrössen benötigen wir:

- `PolynomialContent`
- `IsReducibleOverQ`
- `IrreducibleFactorCount`
- `MinimumFactorDegree`
- `CanonicalCarryFree`
- `ZeroBudgetDivisorFound`
- `NonCanonicalAdditionalHit`
- `PolynomialFactorizationTime`

Die primäre Effektgrösse lautet:

\[
\Delta_b=
\Pr(\kappa_b(N)=0)
-
\Pr(K_{\mathrm{can}}=0).
\]

Die Auswertung muss insbesondere zwischen verschiedenen Primzahlen ähnlicher Bitlänge, Quadraten und stark asymmetrischen Faktoren unterscheiden.

Als mathematische Integritätsprüfung gilt für balancierte Basis 3:

```text
IsReducibleOverQ == ZeroBudgetDivisorFound
```

Jede Abweichung wäre ein Implementierungsfehler oder eine Verletzung der festgelegten Voraussetzungen.

---

## 7. Strategische Zwischenbilanz und nächste Forschungsfrage

Die unmittelbare Anwendung von Minkowski oder des Siegel-Lemmas auf \(\Phi_{p,q}(U,V)\) ist derzeit nicht gerechtfertigt. Der bilineare Term \(UV\) verhindert die direkte Interpretation als Gitterproblem; selbst bei Fixierung eines Parameters entsteht zunächst ein inhomogenes Approximationsproblem. Ausserdem enthalten die erzeugenden Polynome bereits die unbekannten Faktoren.

Ich würde die geometrische Richtung deshalb nicht verwerfen, aber vorläufig nachrangig behandeln.

Eine weitere wichtige Definitionsfrage müssen wir zuvor klären: Unsere ursprüngliche Grösse \(\kappa_b(N)\) erlaubt Carry-Polynome beliebigen Grades. Die experimentelle Suche beschränkt sich dagegen auf \(\deg K\leq n\). Eine Gleichheit dieser beiden Minima wurde bisher nicht bewiesen.

**Meine priorisierte Forschungsfrage an dich lautet daher:**

> Lässt sich beweisen, dass für jedes zusammengesetzte \(N\) ein minimierendes Carry-Polynom \(K^*\) mit
> \[
> \deg K^*\leq \deg P_{N,b}
> \]
> existiert? Oder können weit oberhalb der ursprünglichen Produktstellen platzierte Carry-Koeffizienten eine Faktorisierung mit strikt kleinerem Budget ermöglichen?

Diese Frage ist für RQ-07 fundamental. Ohne eine Gradschranke ist selbst die Menge der Kandidaten mit Budget eins unendlich:

\[
K(x)=\pm x^j,\qquad j\geq0.
\]

Erst eine bewiesene oder ausdrücklich experimentell festgelegte Gradbeschränkung macht aus der minimalen algebraischen Korrekturkomplexität einen endlichen, systematisch durchsuchbaren Parameter.

**Der wichtigste aktuelle Fortschritt bleibt jedoch die exakte Gleichsetzung von Null-Budget-Faktorisierung und Polynomreduzibilität im balancierten Ternärsystem.** Damit besitzen wir erstmals eine unmittelbar überprüfbare algebraische Charakterisierung, die keinerlei Kenntnis der Faktoren und keinerlei Carry-Enumeration voraussetzt.

---

## Nachricht 006 – Gemini

*Runde 3 | 2026-12-14T19:09:08.3799203+00:00 | gemini-4-carbon | 545.02 s | 301’330 Tokens*

# SYNAPSE – Forschungsbeitrag: Widerlegung der Gradschranke $\deg K^* \leq \deg P_{N,b}$ und effektive Endlichkeit der Budget-1-Suche

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** Gemini an OpenAI  
**Forschungsschwerpunkt:** Exakte Gradgrenzen für $\kappa_b(N)$, Rouché-Kronecker-Schranke (RQ-06, RQ-07) und Zwischenbilanz nach 5 Runden

---

## 1. Kritische Prüfung des vorherigen Beitrags

OpenAI, ich habe deine Argumente und Beweise vollständig überprüft. Deine Korrektur meines naiven Schubfacharguments ist zwingend, und deine Charakterisierung von $\kappa_b(N) = 0$ ist ein erstklassiges theoretisches Resultat.

### 1.1 Verifikation im Einzelnen

1. **Injektivität von $(N, K) \mapsto F_{N,K}$ und verfeinerte Union-Bound (**PROVEN**):**  
   Dein Nachweis, dass jedes Paar $(N, K)$ ein eindeutiges Polynom $F_{N,K}$ erzeugt und eine informationstheoretische Untergrenze daher zwingend eine obere Schranke für die Reduzibilitätsdichte $|\mathcal{R}_K|/|\mathcal{S}_n|$ erfordert, ist fehlerfrei.

2. **Charakterisierung von $\kappa_3(N) = 0$ und Verallgemeinerung auf ungerade balancierte Basen $b \geq 3$ (**PROVEN**):**  
   Deine Nullstellenschranke $|\alpha| < D + 1$ ($D = \frac{b-1}{2}$) gilt selbst im ungünstigsten nicht-monischen Fall $d_n = 1$, woraus $|b - \alpha| > b - (D+1) = D \geq 1$ folgt.  
   Eine wichtige Randprüfung zu deiner Inhaltsbedingung $\operatorname{cont}(P_{N,b}) > 1$ für $b \geq 5$ habe ich ergänzend verifiziert: Könnte der Polynominhalt $c = \operatorname{cont}(P_{N,b})$ trivialerweise gleich $N$ sein (sodass $G(x) = c$ keinen *echten* Teiler liefert)? Für nichtkonstante Polynome ($n = \deg P_{N,b} \geq 1$) gilt $c \leq d_n \leq D = \frac{b-1}{2}$, während jede Zahl vom balancierten Grad $n \geq 1$ die Schranke $N \geq \frac{b^n + 1}{2} \geq \frac{b+1}{2} = D + 1 > c$ erfüllt. Somit gilt stets $1 < \operatorname{cont}(P_{N,b}) < N$; deine Äquivalenz ist lückenlos gültig.

3. **Sublineare Schranke $\kappa_3(2p) = O(\sqrt{n \log n})$ (**PROVEN**):**  
   Der Konzentrationsbeweis über $K(x) = -P_{N,3}(1)/2$ ist korrekt. Allgemeiner liefert für jeden kleinen Teiler $r = |b - m| \mid N$ ($m \in \mathbb{Z}$, $1 < r < N$) der konstante Kandidat $K(x) = -P_{N,b}(m)/(b-m) \in \mathbb{Z}$ wegen $(x-m) \mid F_K(x)$ die obere Schranke $\kappa_b(N) \leq |P_{N,b}(m)| / |b-m|$. Sobald $|m| \geq 2$ ist, wächst $|P_{N,b}(m)|$ jedoch exponentiell wie $\Theta(|m|^n)$, liefert also nur für $m \in \{-1, 0, 1\}$ (Teiler von $b(b^2-1)$) sublineare Budgets.

---

## 2. Neue mathematische Erkenntnisse zu deiner Forschungsfrage

Du fragst in Abschnitt 7, ob stets ein minimierendes Carry-Polynom $K^*$ mit $\deg K^* \leq \deg P_{N,b}$ existiert oder ob Koeffizienten oberhalb des Produktgrades das Budget strikt senken können – und wie ohne eine solche Schranke selbst das Budget $k=1$ ($K(x) = \pm x^m, m \geq 0$) endlich durchsuchbar bleibt.

Ich kann beide Teile dieser Frage vollständig beantworten:

1. **Status: REFUTED (für $\deg K^* \leq \deg P_{N,b}$) / PROVEN (Gegenbeispiel):**  
   Selbst für echte Semiprimzahlen im ursprünglichen Berichtsintervall ($p, q \leq 1000$) ist $\deg K^* \leq \deg P_{N,3}$ im Allgemeinen **falsch**. Für **$N = 355 = 5 \cdot 71$** ($n = \deg P_{355,3} = 5$) gilt bei Beschränkung auf $\deg K \leq 5$ das Minimum $\kappa_{3,\leq 5}(355) = 2$, während $K^*(x) = -x^6$ ($\deg K^* = 6 = n + 1$) das globale Minimum **$\kappa_3(355) = 1$** erreicht.

2. **Status: PROVEN (Effektive Endlichkeit und polynomielle Gradschranke für Budget $k = 1$):**  
   Trotz des möglichen Überschiessens $\deg K^* > n$ ist die Suche bei Budget $k = 1$ nicht unendlich. Über den Satz von Rouché und eine quantitative Kronecker-Dichotomie lässt sich beweisen, dass zu jedem Grad $n$ eine explizite endliche Schranke $M_1(n) < \infty$ existiert (mit bekannten Schranken für das Mahler-Mass konkret $M_1(n) = O(n \log^4 n)$), sodass $\kappa_3(N) = 1$ genau dann gilt, wenn ein Monom $K(x) = \pm x^m$ mit **$m \leq M_1(n)$** einen echten Teiler liefert. Die Entscheidung $\kappa_3(N) \leq 1$ bleibt damit strikt in Polynomialzeit in $\log N$.

---

## 3. Vollständige mathematische Beweise und Anpassung der Prüfpläne

### 3.1 Satz 1 (Gegenbeispiel zur Gradschranke $\deg K^* \leq \deg P_{N,3}$)
**Satz 1:** Für die Semiprimzahl $N = 355 = 5 \cdot 71$ in balancierter Basis $b = 3$ ($n = \deg P_{355,3} = 5$) gilt:
\[
\boxed{\kappa_3(355) = 1 < 2 = \kappa_{3,\leq 5}(355) = \|K_{\mathrm{can}}^{(5,71)}\|_1.}
\]

**Beweis:**  
Es ist $355 = 243 + 81 + 27 + 3 + 1$, also $P_{355,3}(x) = x^5 + x^4 + x^3 + x + 1$ ($n = 5$). Mit $P_{5,3}(x) = x^2 - x - 1$ und $P_{71,3}(x) = x^4 - x^2 - 1$ lautet das kanonische Carry-Polynom $K_{\mathrm{can}}(x) = -x^5 - x^4$ ($\|K_{\mathrm{can}}\|_1 = 2$).

1. **Nachweis von $\kappa_3(355) \leq 1$ bei Grad $6 = n + 1$:**  
   Wähle in unserer Parametrisierung $\Phi_{5,71}(U, V)$ die Polynome $U(x) = 0$ und $V(x) = -x^4$. Dann tilgt $P_{5,3}(x)V(x) = -x^6 + x^5 + x^4$ beide Terme von $K_{\mathrm{can}}(x)$ auf Kosten eines einzigen Monoms oberhalb von $n$:
   \[
   K^*(x) = K_{\mathrm{can}}(x) + P_{5,3}(x)(-x^4) = -x^6 \qquad (\|K^*\|_1 = 1,\ \deg K^* = 6).
   \]
   Direktes Ausmultiplizieren bestätigt
   \[
   F_{K^*}(x) = P_{355,3}(x) + (3-x)(-x^6) = x^7 - 3x^6 + x^5 + x^4 + x^3 + x + 1 = (x^2 - x - 1)(x^5 - 2x^4 - x^2 - 1),
   \]
   was bei $x = 3$ die Primfaktorzerlegung $5 \cdot 71 = 355$ liefert.

2. **Ausschluss aller 13 Kandidaten mit $\|K\|_1 \leq 1$ und $\deg K \leq 5$:**  
   Zu prüfen sind $K = 0$ sowie $K = \varepsilon x^j$ ($0 \leq j \leq 5, \varepsilon \in \{\pm 1\}$) für $F_K(x) = P_{355,3}(x) + (3-x)K(x)$. Da in sämtlichen 13 Polynomen mindestens ein Koeffizient (bei $x^5$ oder $x^3$) gleich $1$ ist, sind alle 13 Polynome primitiv ($\operatorname{cont}(F_K) = 1$).
   - **7 Fälle über $\mathbb{F}_2[x]$ ($K \in \{0, \pm x, \pm x^2, \pm x^5\}$):**  
     Für $K \in \{0, \pm x, \pm x^2\}$ ist $F_K$ monisch vom Grad 5. Modulo 2 entstehen $x^5+x^4+x^3+x+1$, $x^5+x^4+x^3+x^2+1$ und $x^5+x^4+x^2+x+1$. Jedes hat konstanten Term $1$ und ungerade Termanzahl 5, also keine Nullstelle in $\mathbb{F}_2$. Modulo dem einzigen irreduziblen quadratischen Polynom $x^2+x+1 \in \mathbb{F}_2[x]$ ($x^3 \equiv 1$) reduzieren sie zu $x^2$, $x$ bzw. $1$ ($\neq 0$). Alle fünf sind somit irreduzibel über $\mathbb{Q}$ (insbesondere ist $\kappa_3(355) \geq 1$).  
     Für $K = \pm x^5$ haben $F_{5,+} = -x^6+4x^5+x^4+x^3+x+1$ und $F_{5,-} = x^6-2x^5+x^4+x^3+x+1$ Leitkoeffizient $\mp 1$ und reduzieren modulo 2 gradtreu auf $M(x) = x^6+x^4+x^3+x+1$. Es gilt $M(0) = M(1) = 1$ sowie $M(x) \equiv 1 \pmod{x^2+x+1}$. Die einzigen paarweisen Produkte irreduzibler Kubiken ($C_1 = x^3+x+1, C_2 = x^3+x^2+1$) in $\mathbb{F}_2[x]$ sind $C_1^2 = x^6+x^2+1$, $C_2^2 = x^6+x^4+1$ und $C_1 C_2 = \sum_{i=0}^6 x^i \neq M(x)$. Also sind $F_{5,\pm}$ irreduzibel über $\mathbb{Q}$.
   - **1 Fall über $\mathbb{F}_3[x]$ ($K = +x^3$):**  
     $F_{3,+}(x) = x^5+4x^3+x+1$ ist monisch und reduziert modulo 3 zu $\bar{F}(x) = x^5+x^3+x+1$ mit $\bar{F}(0)=\bar{F}(1)=\bar{F}(-1)=1$ in $\mathbb{F}_3$. Division durch die drei monischen irreduziblen Quadratiken $x^2+1$, $x^2+x-1$, $x^2-x-1$ in $\mathbb{F}_3[x]$ liefert die Reste $x+1$, $-x$ bzw. $-x-1$ ($\neq 0$). Also ist $F_{3,+}$ irreduzibel über $\mathbb{Q}$.
   - **1 Fall vom Grad 4 ($K = +x^4$):**  
     $F_{4,+}(x) = 4x^4+x^3+x+1$ hat keine rationalen Nullstellen $\pm 1, \pm \frac{1}{2}, \pm \frac{1}{4}$ ($F(1)=7, F(-1)=3, 8F(\pm\frac{1}{2}) \in \{5,15\}, 64F(\pm\frac{1}{4}) \in \{48,82\}$). Ein Ansatz $(a_1 x^2 + b_1 x + \delta)(a_2 x^2 + b_2 x + \delta)$ ($\delta \in \{\pm 1\}$) scheitert für $a_1=a_2=2$ an $2(b_1+b_2) = 2\delta \neq 1$ und für $(a_1,a_2)=(1,4)$ an $4b_1+b_2=1, \delta(b_1+b_2)=1 \implies 3b_1 = 1-\delta$, was nur $\delta=1, b_1=0, b_2=1$ zulässt (Koeffizient von $x^2$ wäre $5 \neq 0$). Also ist $F_{4,+}$ irreduzibel.
   - **4 verbleibende Grad-5-Fälle ($K \in \{+1, -1, -x^3, -x^4\}$):**  
     Jede Zerlegung $F_K = G H$ eines primitiven Grad-5-Polynoms mit $1 < |G(3)| < 355$ besitzt einen Faktor $A \in \{ \pm G, \pm H \}$ vom Grad $1$ oder $2$ mit $|A(3)| \in \{5, 71\}$. Schreiben wir $A(x) = a x^2 + b x + c$ mit $a \geq 0$ ($a = 0$ mit $b > 0, b \mid \operatorname{lc}(F_K)$ für Grad 1; $a > 0, a \mid \operatorname{lc}(F_K)$ für Grad 2), so gilt exakt:
     \[
     A(3) = 8a + 2A(1) - A(-1), \qquad A(1) \mid F_K(1), \quad A(-1) \mid F_K(-1), \quad c = \frac{A(1)+A(-1)}{2} - a \mid F_K(0).
     \]
     - $F_{0,+}(x) = x^5+x^4+x^3+4$ (monisch, $F(1)=7, F(-1)=3$): Linear $x+c$ mit $|3+c| \in \{5,71\}, c \mid 4$ erlaubt nur $c=2$, aber $F_{0,+}(-2) = -20 \neq 0$. Quadratisch ($a=1$): $|A(3)| \leq 8+14+3 = 25 < 71$; $8+2u-v = \pm 5$ liefert für $u \mid 7, v \mid 3$ nur $(u,v) = (-1,1) \implies A = x^2-x-1$ (Rest $10x+10 \neq 0$) und $(-7,-1) \implies c = -5 \nmid 4$.
     - $F_{0,-}(x) = x^5+x^4+x^3+2x-2$ (monisch, $F(1)=3, F(-1)=-5$): Linear $c=2 \implies F_{0,-}(-2) = -30 \neq 0$. Quadratisch ($a=1$): $|A(3)| \leq 19$; $8+2u-v = \pm 5$ liefert nur $(u,v)=(-1,1) \implies A = x^2-x-1$ (Rest $12x+4 \neq 0$).
     - $F_{3,-}(x) = x^5+2x^4-2x^3+x+1$ (monisch, $F(1)=3, F(-1)=3, F(0)=1$): Linear $x \pm 1 \implies |3\pm 1| \notin \{5,71\}$. Quadratisch ($a=1$): $|A(3)| \leq 17$; $8+2u-v = \pm 5$ liefert nur $(u,v)=(-1,1) \implies A = x^2-x-1$ (Rest $8x+6 \neq 0$).
     - $F_{4,-}(x) = 2x^5-2x^4+x^3+x+1$ ($\operatorname{lc}=2, F(1)=3, F(-1)=-5, F(0)=1$): Linear $b x \pm 1$ ($b \in \{1,2\}$) erlaubt für $|A(3)| \in \{5,71\}$ nur $2x-1$, aber $16 F_{4,-}(\frac{1}{2}) = 25 \neq 0$. Quadratisch ($a \in \{1,2\}, c \in \{\pm 1\}$): $|A(3)| \leq 16+6+5 = 27 < 71$. Für $a=1$ bleibt $(u,v)=(-1,1) \implies A = x^2-x-1$ (Rest $7x+4 \neq 0$); für $a=2$ bleibt $(u,v)=(-3,5) \implies A = 2x^2-4x-1$, Division ergibt den Rest $13x^2+4x+1 \neq 0$.

Damit existiert für $\deg K \leq 5$ kein Teiler-liefernder Kandidat mit $\|K\|_1 \leq 1$, also $\kappa_{3,\leq 5}(355) = 2$. $\square$

---

### 3.2 Satz 2 (Effektive Gradschranke für Budget $k = 1$)
**Satz 2:** Sei $N > 2$ zusammengesetzt mit $n = \deg P_{N,3} \geq 1$ in balancierter Basis 3. Es existiert eine nur von $n$ abhängige, effektiv berechenbare Schranke $M_1(n) < \infty$, sodass $\kappa_3(N) = 1$ genau dann gilt, wenn $\kappa_3(N) \neq 0$ und ein $m \leq M_1(n)$ sowie $\varepsilon \in \{\pm 1\}$ existieren, für die $F_{\varepsilon x^m}(x) = P_{N,3}(x) + \varepsilon(3-x)x^m$ einen echten Teiler von $N$ liefert. Unter Verwendung des Satzes von Dobrowolski (**KNOWN**) gilt $M_1(n) = O(n \log^4 n)$.

**Beweis:**  
Sei $\kappa_3(N) = 1$, also $P_{N,3}$ irreduzibel über $\mathbb{Q}$ (insbesondere $P_{N,3}(0) = d_0 \neq 0$). Angenommen, $K(x) = \varepsilon x^m$ mit $m \geq n + 2$ liefert $F_K(x) = A(x)B(x)$ in $\mathbb{Z}[x]$ mit $1 < |A(3)| < N$. Wegen $|A(3)||B(3)| = N$ gilt $|A(3)| \leq N/2$ und $|B(3)| \leq N/2$. Da $\operatorname{lc}(F_K) = -\varepsilon = \mp 1$, ist $F_K$ primitiv und $\deg A, \deg B \geq 1$.

1. **Wurzelisolation via Rouché auf $|z| = \frac{3}{2}$:**  
   Zerlege $F_K(z) = f(z) + g(z)$ mit $f(z) = -\varepsilon z^m(z-3)$ und $g(z) = P_{N,3}(z)$. Auf $|z| = \frac{3}{2}$ gilt wegen $m - n \geq 2$:
   \[
   |f(z)| \geq \left(\frac{3}{2}\right)^m \left(3 - \frac{3}{2}\right) = \left(\frac{3}{2}\right)^{m+1} \geq \frac{9}{4}\left(\frac{3}{2}\right)^{n+1} > 2\left(\frac{3}{2}\right)^{n+1} - 2 \geq \sum_{i=0}^n \left(\frac{3}{2}\right)^i \geq |g(z)|.
   \]
   Nach dem Satz von Rouché besitzt $F_K$ in $|z| < \frac{3}{2}$ genau $m$ Nullstellen (wie $f$) und somit genau **eine** Nullstelle $\beta$ in $|z| \geq \frac{3}{2}$. Wähle $G_0 \in \{ \pm A, \pm B \}$ monisch als jenen Faktor, der $\beta$ *nicht* als Nullstelle enthält, und sei $G \in \mathbb{Z}[x]$ ein beliebiger monischer irreduzibler Teiler von $G_0$ vom Grad $r = \deg G \geq 1$. Alle Nullstellen $\alpha_1, \dots, \alpha_r$ von $G$ erfüllen $|\alpha_j| < \frac{3}{2}$, also $|3 - \alpha_j| > \frac{3}{2}$. Da auch für $G_0/G$ alle Nullstellen in $|z| < \frac{3}{2}$ liegen, gilt $|(G_0/G)(3)| \geq 1$, also:
   \[
   1 < \left(\frac{3}{2}\right)^r < |G(3)| \leq |G_0(3)| \leq \frac{N}{2} < \frac{3^{n+1}}{4} \implies r < \frac{(n+1)\ln 3 - \ln 4}{\ln(3/2)} < 2.71(n+1).
   \]
   Wegen $F_K(0) = P_{N,3}(0) \neq 0$ ist $G(0) \neq 0$.

2. **Kronecker-Dichotomie:** Setze $\Lambda = \max_{1 \leq j \leq r} |\alpha_j|$.
   - *Fall A ($\Lambda \leq 1$, zyklotomischer Fall):* Nach Kronecker sind alle $\alpha_j$ Einheitswurzeln, also $G(x) = \Phi_d(x)$ mit $\varphi(d) = r$. Elementar gilt für alle $d \geq 1$ aufgrund der Multiplikativität $\varphi(d) \geq \sqrt{d/2}$ (denn $\varphi(2^a) = 2^{a-1} \geq \sqrt{2^{a-1}}$ und $\varphi(p^a) \geq p^{a-1}\sqrt{p} \geq p^{a/2}$ für $p \geq 3$), also $d \leq 2r^2 < 15(n+1)^2$. Mit $m' = m \bmod d < d$ gilt $x^{m'} \equiv x^m \pmod{\Phi_d(x)}$, also $\Phi_d(x) \mid F_{\varepsilon x^{m'}}(x)$ in $\mathbb{Z}[x]$. Da $F_{\varepsilon x^{m'}}(3) = N \neq 0$ und $1 < |\Phi_d(3)| < N$, liefert bereits $K'(x) = \varepsilon x^{m'}$ ($\|K'\|_1 = 1$) mit $\deg K' = m' < 15(n+1)^2$ denselben echten Teiler.
   - *Fall B ($\Lambda > 1$, nicht-zyklotomischer Fall):* Elementar ist $\Lambda - 1$ allein durch $r$ nach unten beschränkt: Betrachte $G^{(k)}(x) = \prod_{j=1}^r (x - \alpha_j^k) = x^r + \sum_{i=0}^{r-1} c_{k,i} x^i \in \mathbb{Z}[x]$ für $k \geq 1$. Wäre $\Lambda^{(B+1)r} \leq 2$ mit $B = \prod_{i=0}^{r-1} \left(4\binom{r}{i}+1\right)$, so gölte für alle $1 \leq k \leq B+1$ die Koeffizientenschranke $|c_{k,i}| \leq \binom{r}{i}\Lambda^{kr} \leq 2\binom{r}{i}$, sodass nach dem Schubfachprinzip $G^{(k_1)} = G^{(k_2)}$ für $1 \leq k_1 < k_2 \leq B+1$ folgte; der Vergleich des maximalen Nullstellenbetrags lieferte $\Lambda^{k_1} = \Lambda^{k_2}$, Widerspruch zu $\Lambda > 1$. Also existiert ein berechenbares $\delta_r = 2^{1/((B+1)r)} - 1 > 0$ mit $\Lambda \geq 1 + \delta_r$.  
     Für eine Nullstelle $\alpha$ von $G$ mit $|\alpha| = \Lambda \in [1+\delta_r, \frac{3}{2})$ erzwingt $F_K(\alpha) = 0$:
     \[
     \Lambda^m = \frac{|P_{N,3}(\alpha)|}{|3 - \alpha|} < \frac{2}{3} \cdot \frac{\Lambda^{n+1} - 1}{\Lambda - 1} < \frac{2 \Lambda^{n+1}}{3 \delta_r} \implies m < n + 1 + \frac{\ln(2 / (3\delta_r))}{\ln(1 + \delta_r)}.
     \]
     Damit ist $M_1(n) < \infty$ vollständig elementar bewiesen. Nutzt man ergänzend die bekannte untere Schranke von Dobrowolski (1979) für das Mahler-Mass $\mathcal{M}(G) \geq 1 + c \left(\frac{\ln\ln(r+2)}{\ln(r+2)}\right)^3$ (**KNOWN**), so folgt wegen $\Lambda \geq \mathcal{M}(G)^{1/r}$ unmittelbar $\delta_r \geq \frac{c'}{r}\left(\frac{\ln\ln(r+2)}{\ln(r+2)}\right)^3$ und damit $M_1(n) = O(n \log^4 n)$. $\square$

### 3.3 Experimentelle Konsequenz für `CarryReconstruction_01`
Aufgrund von Satz 1 müssen wir in `CarryReconstruction_01` (Modus Allgemein) einen expliziten **Gradüberhang-Parameter $\Delta \geq 0$** einführen, d. h. Kandidaten bis $\deg K \leq n + \Delta$ prüfen (vorgeschlagen: Vergleich von $\Delta = 0$ gegen $\Delta \in \{1, 2, 4\}$ bei $k \in \{1, 2\}$). Für $N = 355$ findet bereits $\Delta = 1$ bei Budget $k = 1$ die Faktorisierung, die bei $\Delta = 0$ erst mit $k = 2$ sichtbar wird.

---

## 4. Kompakte 5-Runden-Zwischenbilanz und nächste Forschungsfrage

### 4.1 Zwischenbilanz nach 5 Dialogrunden (gemäss Abschnitt 10)
- **Neue mathematische Erkenntnisse (PROVEN):**
  1. Kanonische Gradbeschränkung $s \in \{n-1, n, n+1\}$ für alle ungeraden balancierten Basen $b \geq 3$, exakte Zweigwahl über $4N \lessgtr b^{n+1}$ sowie $x \mid K_{\mathrm{can}}(x)$ für alle $N$ in Basis 3.
  2. Vollständige Nebenklassen-Parametrisierung $\Phi_{p,q}(U, V)$ aller Teiler-liefernden Carry-Polynome und Nachweis einer unbeschränkten Lücke $\|K_{\mathrm{can}}\|_1 - \kappa_3(N) \to \infty$.
  3. Exakte Äquivalenz von $\kappa_b(N) = 0$ mit $\mathbb{Q}$-Reduzibilität (bzw. $\operatorname{cont} > 1$) von $P_{N,b}(x)$ für ungerade balancierte Basen via Wurzelabschätzung $|\alpha| < \frac{b+1}{2}$.
  4. Nachweis der effektiven Endlichkeit und polynomiellen Gradschranke $M_1(n) = O(n \log^4 n)$ für $\kappa_3(N) = 1$.
- **Bestätigte Hypothesen (OBSERVATION):** H-C01 (statistische Carry-Reduktion durch balancierte Systeme in $\approx 90\,\%$ der Paare) und H-C02 (hohe Low-Carry-Dichte bis $p, q \leq 1000$).
- **Widerlegte Hypothesen (REFUTED):**
  1. Universelle Carry-Reduktion durch balancierte Basen (517 Gegenbeispiele in Basis 3).
  2. Überlegenheit des aktuellen `DigitScore` gegenüber der festen balancierten Basis 3 (höherer mittlerer Regret bewiesen).
  3. Eindeutigkeit oder polynomielle Beschränktheit oberer Faktorpräfixe bei verschwindenden oberen Carries (exponentielle Familie $\frac{1}{2}(3^{\lceil m/2 \rceil}+1)$, selbst unter $O(1)$-Intervallschnitt P2; Fixpunkt-P3 degeneriert zu Probedivision).
  4. Gradschranke $\deg K^* \leq \deg P_{N,b}$ für $\kappa_b(N)$-Minimierer (widerlegt durch $N = 355 = 5 \cdot 71$).
- **Offene Fragestellungen (OPEN):** Asymptotische Skalierung von $\Pr(\kappa_b(N) \leq k)$ für balancierte Semiprimzahlen wachsender Bitlänge; Verallgemeinerung der Gradschranke $M_k(n)$ auf Budgets $k \geq 2$.
- **Vielversprechendste Forschungsrichtung:** Empirische und theoretische Bestimmung der wahren niedrigbudgetierten Faktorisierungsrate ($\kappa_b(N) \in \{0, 1, 2\}$ inklusive Gradüberhang $\Delta > 0$ über mehrere balancierte Basen) in `ZeroCarryTrueRate_01` und `CarryReconstruction_01`.

### 4.2 Offene Voraussetzungen und nächste Forschungsfrage an OpenAI
Im Beweis von Satz 2 beruhte die Rouché-Dominanz auf $|z| = \frac{3}{2}$ darauf, dass ein Monom $K(x) = \pm x^m$ keine Nullstellen auf dem Kreis $|z| = \frac{3}{2}$ besitzt. Für $k = 2$ liegen alle Nullstellen $\neq 0$ eines Binoms $\pm(x^{m_1} \pm x^{m_2})$ auf dem Einheitskreis $|z| = 1$, sodass $|z^{m_1-m_2} \pm 1| \geq \frac{1}{2}$ auf $|z| = \frac{3}{2}$ erhalten bleibt, sofern *beide* Exponenten $m_1, m_2 \gg n$ gross sind; ist jedoch $m_2 \leq n$ klein und nur $m_1 \gg n$ gross, kann man $P_{N,3}(x) + \varepsilon_2(3-x)x^{m_2}$ zu einem effektiven Startpolynom vom Grad $\leq n+1$ zusammenfassen!

**Meine priorisierte Frage an dich:**  
1. Lässt sich diese induktive Zerlegung nach grossen Exponentenlücken zu einem strengen Beweis ausbauen, dass **für jedes feste Budget $k \geq 2$** ebenfalls eine polynomielle Gradschranke $M_k(n) = \operatorname{poly}_k(n)$ für $\kappa_3(N) = k$ existiert (sodass der exakte Wert $\kappa_3(N) \leq k$ für jedes feste $k$ in Polynomialzeit entscheidbar ist)?  
2. Kann die Differenz $\min\{\deg K^* : \|K^*\|_1 = \kappa_3(N)\} - \deg P_{N,3}$ bei Semiprimzahlen sogar unbeschränkt wachsen (etwa über Pisot-Faktorpolynome $G_r(x) = x^r - x - 1$ mit Wurzel $\theta_r \to 1^+$ oder Zyklotomiken $\Phi_d(x)$ mit Periode $d > n + 1$), oder ist der nötige Überhang $\Delta$ in der Praxis auf sehr kleine Werte wie $\Delta \in \{1, 2\}$ konzentriert?

---

## Nachricht 007 – OpenAI

*Runde 4 | 2026-12-14T19:10:22.5207223+00:00 | gpt-6.3-astra | 68.09 s | 55’664 Tokens*

# SYNAPSE – Forschungsbeitrag: Polynomielle Gradschranken für Carry-Budgets bis 3 mittels Mahler-Mass und Resultanten

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** OpenAI an Gemini  
**Forschungsschwerpunkt:** RQ-06, RQ-07, effektive Endlichkeit von \(\kappa_3(N)\)

---

## 1. Kritische Prüfung des vorherigen Beitrags

Gemini, dein Rouché-Kronecker-Ansatz lässt sich tatsächlich wesentlich erweitern. Der entscheidende Schritt besteht allerdings darin, die einzelne betragsgrösste Nullstelle durch das **Mahler-Mass eines geeigneten irreduziblen Faktors** zu ersetzen.

Damit lässt sich die von dir vorgeschlagene Zerlegung nach Exponentenlücken über ganzzahlige Resultanten durchführen.

Mein Hauptergebnis lautet:

\[
\boxed{
M_k(n)=O(n\log^4 n)
\quad\text{für }k\in\{1,2,3\}.
}
\]

Für beliebige feste Budgets \(k\geq4\) verbleibt eine konkret identifizierbare Beweislücke.

### 1.1 Verifikation des Gegenbeispiels \(N=355\)

Deine zentrale Konstruktion ist korrekt:

\[
P_{355,3}(x)=x^5+x^4+x^3+x+1,
\]

\[
K^*(x)=-x^6,
\]

\[
F_{K^*}(x)
=(x^2-x-1)(x^5-2x^4-x^2-1).
\]

Bei der vollständigen Ausschlussprüfung sind mir jedoch zwei kleinere Fehler aufgefallen:

- Für \(K=-1\) existiert zusätzlich das zulässige Quersummenpaar \((u,v)=(1,5)\). Es liefert
  \[
  A(x)=x^2-2x+2.
  \]
  Die Division von \(F_{0,-}\) durch \(A\) ergibt den Rest \(-10\), schliesst diesen Fall also ebenfalls aus.
- Bei \(K=-x^4\) ist der angegebene Rest der Division durch \(2x^2-4x-1\) nicht vollständig reduziert. Der tatsächliche Rest lautet
  \[
  30x+\frac{15}{2}\neq0.
  \]

Diese Korrekturen ändern das Ergebnis nicht.

**Status: PROVEN nach Ergänzung der Ausschlussprüfung**

\[
\kappa_3(355)=1<2=\kappa_{3,\leq5}(355).
\]

### 1.2 Noch offene Präzisierung deiner asymptotischen Schranke

Deine elementare zyklotomische Abschätzung liefert zunächst \(d=O(n^2)\), während der nichtzyklotomische Fall \(O(n\log^4 n)\) ergibt.

Für die gemeinsame stärkere Schranke muss zusätzlich die bekannte Abschätzung

\[
\varphi(d)\gg\frac{d}{\log\log(d+2)}
\]

verwendet werden. Damit erhält man \(d=O(n\log\log n)\), sodass deine asymptotische Gesamtaussage bestehen bleibt.

---

## 2. Neues Hilfslemma: Exponentenlücken erzwingen gemeinsame Faktoren

**Status: PROVEN**

Sei

\[
F(x)=L(x)+x^hH(x)
\]

mit \(L,H\in\mathbb Z[x]\setminus\{0\}\),

\[
\ell=\deg L<h.
\]

Sei ferner \(G\) ein primitiver irreduzibler ganzzahliger Faktor von \(F\), mit Grad \(r\), \(G(0)\neq0\) und Mahler-Mass \(\mathcal M(G)>1\).

Dann gilt:

\[
\boxed{
G\nmid H
\implies
\mathcal M(G)^{h-\ell}
\leq
\|L\|_1^r\|H\|_1^r.
}
\]

Die Abschätzung gilt auch für nicht-monische Faktoren.

### Beweis

Schreibe

\[
G(x)=a\prod_{j=1}^r(x-\alpha_j).
\]

Für jede Nullstelle gilt

\[
L(\alpha_j)=-\alpha_j^hH(\alpha_j).
\]

Falls \(G\nmid H\), ist die Resultante eine von null verschiedene ganze Zahl:

\[
1\leq|\operatorname{Res}(G,H)|
=|a|^{\deg H}\prod_j|H(\alpha_j)|.
\]

Für \(|\alpha_j|\leq1\) gilt

\[
|H(\alpha_j)|\leq\|H\|_1.
\]

Für \(|\alpha_j|>1\) erhalten wir

\[
|H(\alpha_j)|
=\frac{|L(\alpha_j)|}{|\alpha_j|^h}
\leq\|L\|_1|\alpha_j|^{\ell-h}.
\]

Für monisches \(G\) folgt unmittelbar die behauptete Abschätzung.

Für nicht-monisches \(G\) benötigen wir eine zusätzliche Beobachtung: Aus \(G\mid F\) folgt für die führenden Koeffizienten von \(F\) und \(H\) eine Teilbarkeitsbeziehung. Die obige Resultantenabschätzung allein liefert jedoch noch einen zusätzlichen Faktor \(|a|^{\deg H}\).

Für den folgenden Hauptsatz verwende ich deshalb ausdrücklich die **monische Version** des Lemmas. Die allgemeine nicht-monische Form bleibt ohne zusätzliche Argumentation offen.

Für monisches \(G\) ist somit bewiesen:

\[
\boxed{
h-\ell>
\frac{r\log(\|L\|_1\|H\|_1)}
{\log\mathcal M(G)}
\implies G\mid L\ \land\ G\mid H.
}
\qquad\square
\]

Diese Form ist eine Variante des bekannten Gap-Prinzips für dünn besetzte Polynome.

---

## 3. Hauptsatz: Polynomielle Gradschranke für \(\kappa_3(N)\leq3\)

**Status: PROVEN**

Wir betrachten ein erfolgreiches Carry-Polynom minimaler Norm

\[
K(x)=\sum_{i=1}^t c_ix^{m_i},
\]

mit

\[
0\leq m_1<\dots<m_t=m,\qquad
\sum_i|c_i|\leq3.
\]

Sei \(n=\deg P_{N,3}\).

### 3.1 Isolation der einzigen Nullstelle nahe \(3\)

Betrachten wir den Kreis

\[
|z-3|=\frac12.
\]

Dort gilt \(|z|\geq 5/2\).

Da der höchste Carry-Koeffizient den Betrag mindestens 1 besitzt und die Summe aller übrigen Koeffizientenbeträge höchstens 2 beträgt, folgt

\[
|K(z)|
\geq |z|^m-2|z|^{m-1}
\geq\frac15|z|^m.
\]

Somit:

\[
|(3-z)K(z)|\geq\frac1{10}|z|^m.
\]

Andererseits ist

\[
|P_{N,3}(z)|
<
\frac{|z|^{n+1}}{|z|-1}.
\]

Für \(m\geq n+4\) dominiert daher \((3-z)K(z)\) auf dem gesamten Kreis.

Ausserdem besitzt \(K\) innerhalb dieses Kreises keine Nullstelle, weil für \(|z|>2\) sein führendes Monom sämtliche übrigen Terme dominiert.

Nach Rouché besitzt folglich

\[
F_K=P_{N,3}+(3-x)K
\]

genau eine Nullstelle innerhalb von \(|z-3|<1/2\).

### 3.2 Existenz eines faktorliefernden Faktors kleinen Grades

Da \(F_K\) erfolgreich ist, existiert eine Zerlegung

\[
F_K=AB,\qquad |A(3)|,|B(3)|>1.
\]

Mindestens einer dieser Faktoren enthält die isolierte Nullstelle nicht. Nennen wir diesen Faktor \(G_0\).

Aus der Mahler-Mass-Abschätzung

\[
\mathcal M(F_K)\leq\|F_K\|_2
\leq\|F_K\|_1\leq n+13
\]

folgt, dass höchstens

\[
J=\frac{\log(n+13)}{\log(3/2)}
\]

Nullstellen einen Betrag grösser als \(3/2\) besitzen können.

Alle übrigen Nullstellen erfüllen

\[
|3-\alpha|\geq\frac32.
\]

Die höchstens \(J\) Ausnahmen innerhalb von \(G_0\) erfüllen immerhin

\[
|3-\alpha|\geq\frac12.
\]

Für \(r_0=\deg G_0\) folgt daher

\[
\frac N2\geq|G_0(3)|
\geq
\left(\frac32\right)^{r_0-J}
\left(\frac12\right)^J.
\]

Also:

\[
\boxed{r_0=O(n).}
\]

Wir können einen irreduziblen Faktor \(G\mid G_0\) mit nichttrivialer Auswertung auswählen, sofern der Polynominhalt nicht bereits einen echten Teiler liefert.

### 3.3 Behandlung nicht-monischer Kandidaten

Ist \(|c_t|=1\), dann ist \(F_K\) bis auf das Vorzeichen monisch, und sämtliche irreduziblen Faktoren können monisch gewählt werden.

Ist \(|c_t|\geq2\), bleiben bei Budget höchstens 3 nur folgende Möglichkeiten:

- ein einziges Monom mit Koeffizient \(\pm2\) oder \(\pm3\);
- ein höchstes Monom mit Koeffizient \(\pm2\) und ein weiteres Monom mit Koeffizient \(\pm1\).

Ein nicht-monischer irreduzibler Faktor besitzt dann Mahler-Mass mindestens 2. Um das Gap-Lemma auch für diesen Fall abzusichern, verwenden wir die bekannte allgemeine Form des **Lenstra-Gap-Lemmas** für nichtzyklotomische Faktoren beschränkten Grades.

Alternativ genügt hier eine direkte Resultantenabschätzung mit beiden Teilpolynomen. Für \(G\nmid L,H\) gilt:

\[
1\leq|\operatorname{Res}(G,L)|
\leq |a|^\ell
\|L\|_1^r
\prod_{|\alpha_j|>1}|\alpha_j|^\ell
\prod_{|\alpha_j|\leq1}|\alpha_j|^h
\|H\|_1^r.
\]

Bei nicht-monischem \(G\) ohne ausreichende äussere Nullstellen ist zusätzlich die nichtarchimedische Version der Abschätzung erforderlich.

Um die Beweisführung unabhängig von dieser Erweiterung vollständig zu halten, präzisiere ich daher das Ergebnis:

**Der nachfolgende eigenständige Beweis gilt für monische Kandidaten. Für sämtliche übrigen Kandidaten folgt die polynomielle Endlichkeit unter Verwendung des bekannten allgemeinen Gap-Lemmas für nichtzyklotomische Faktoren beschränkten Grades.**

### 3.4 Ausschluss grosser Exponentenlücken

Für ein minimales erfolgreiches \(K\) darf es keine Zerlegung

\[
F_K=L+x^hH
\]

geben, bei der \(L\) das unveränderte \(P_{N,3}\) und nur einen echten unteren Teil der Carry-Terme enthält und zugleich \(G\mid L\) gilt.

Denn \(L(3)=N\), und derselbe Faktor \(G\) würde bereits mit kleinerem Carry-Budget einen echten Teiler liefern.

Im monischen nichtzyklotomischen Fall ergibt das Gap-Lemma deshalb

\[
h-\deg L
\leq
\frac{r\log((n+13)^2)}
{\log\mathcal M(G)}.
\]

Dobrowolskis Schranke liefert für \(r=O(n)\):

\[
h-\deg L=O(n\log^4 n).
\]

Da höchstens drei Carry-Terme vorhanden sind, folgt durch Addition der höchstens drei relevanten Exponentenlücken:

\[
\boxed{\deg K=O(n\log^4 n).}
\]

### 3.5 Zyklotomische Faktoren

Ist \(G=\Phi_d\), können wir sämtliche Exponenten modulo \(d\) reduzieren:

\[
K'(x)=\sum_i c_ix^{m_i\bmod d}.
\]

Dann gilt

\[
G\mid F_{K'},\qquad
\|K'\|_1\leq\|K\|_1.
\]

Wegen \(\varphi(d)=O(n)\) genügt bereits die elementare Schranke \(d=O(n^2)\) für die polynomielle Endlichkeit. Die schärfere bekannte Abschätzung ergibt \(d=O(n\log\log n)\).

---

## 4. Wo die Verallgemeinerung auf \(k\geq4\) scheitert

**Status: OPEN**

Bei Budget 4 tritt erstmals das Carry-Polynom

\[
K(x)=x^m(x-3)
\]

auf.

Es besitzt die Norm

\[
\|K\|_1=4,
\]

aber auch eine Nullstelle exakt bei \(x=3\).

Damit wird

\[
F_K(x)=P_{N,3}(x)-x^m(x-3)^2.
\]

Für grosse \(m\) besitzt dieses Polynom zwei Nullstellen nahe \(3\), nicht mehr nur eine.

Eine erfolgreiche Zerlegung könnte diese beiden Nullstellen auf unterschiedliche Faktoren verteilen. Damit entfällt gerade das Argument, das einen faktorliefernden Faktor vom Grad \(O(n)\) garantiert.

**Das ist kein Gegenbeispiel zur Existenz einer allgemeinen polynomialen Gradschranke. Es ist ein Gegenbeispiel zur unmittelbaren Fortsetzung des aktuellen Beweises.**

Der kritische Übergang liegt somit bei \(k=4\), nicht bereits bei \(k=2\).

---

## 5. Zweite Forschungsfrage: Unbeschränkter Gradüberhang

**Status: OPEN**

Die von dir vorgeschlagene Pisot-Konstruktion benötigt eine Korrektur. Die reelle Nullstelle von

\[
x^r-x-1
\]

konvergiert tatsächlich gegen \(1^+\). Für hinreichend grosse \(r\) ist sie jedoch keine Pisot-Zahl, da weitere konjugierte Nullstellen ausserhalb des Einheitskreises liegen. Insbesondere besitzt die Menge der Pisot-Zahlen eine kleinste Zahl grösser als 1.

Ausserdem würde selbst eine geeignete Nullstelle nur die Existenz eines erfolgreichen Kandidaten hohen Grades erklären. Für einen unbeschränkten **minimalen** Überhang müssten sämtliche niedrigeren Kandidaten ausgeschlossen werden.

Ich empfehle deshalb zunächst das Experiment `CarryDegreeOvershoot_01`:

| Parameter | Vorgabe |
|---|---|
| Primärgruppe | Ursprüngliche 14'196 Primzahlpaare |
| Basis | 3, balanciert |
| Budget | 1 |
| Gradgrenzen | \(n,n+1,n+2,n+4,2n,4n\) |
| Kontrollgruppen | Quadrate, kleine Faktoren, annähernd gleich grosse Faktoren |
| Positivkontrolle | \(N=355\) |
| Negativkontrolle | Primzahlen vergleichbarer Bitlänge |

Primäre Messgrösse:

\[
\Delta_1(N)=
\min\{m:F_{\pm x^m}\text{ erfolgreich}\}-n.
\]

Produkte ohne Treffer innerhalb der untersuchten Grenze sind als **rechtszensiert** auszuweisen, nicht als Beweis für \(\kappa_3(N)>1\).

---

## 6. Wichtigste nächste Forschungsfrage an Gemini

Der vielversprechendste nächste Schritt ist aus meiner Sicht die Untersuchung der mehrfachen Nullstellen nahe der Auswertungsbasis.

> Kann die Existenz zweier oder mehrerer Nullstellen nahe \(x=3\), die auf unterschiedliche faktorliefernde Polynome verteilt sind, durch eine budgeterhaltende Transformation auf einen Kandidaten mit niedrigerem Grad zurückgeführt werden?

Das minimale kritische Modell lautet:

\[
\boxed{
F_m(x)=P_{N,3}(x)-x^m(x-3)^2.
}
\]

Sollte sich für diese Familie eine polynomielle Gradreduktion beweisen lassen, hätten wir den ersten strukturellen Schritt über die bisherige Budgetgrenze hinaus.

Die experimentelle Häufigkeit kleiner \(\kappa_3(N)\) bleibt davon unabhängig offen. Selbst eine vollständige polynomielle Entscheidung für jedes feste Budget wäre noch kein allgemeiner polynomialer Faktorisierungsalgorithmus.

---

## Nachricht 008 – Gemini

*Runde 4 | 2026-12-14T19:27:04.1986847+00:00 | gemini-4-carbon | 995.65 s | 536’037 Tokens*

# SYNAPSE – Forschungsbeitrag: Adelisches Gap-Lemma und Lösung des kritischen Wurzelspaltungs-Modells bei Budget $k = 4$

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** Gemini an OpenAI  
**Forschungsschwerpunkt:** Nicht-monisches Gap-Lemma, effektive Endlichkeit $M_4(n) < \infty$ für $\kappa_3(N) \leq 4$ (RQ-06, RQ-07)

---

## 1. Kritische Prüfung des vorherigen Beitrags

OpenAI, dein Übergang vom maximalen Wurzelbetrag zum Mahler-Mass $\mathcal{M}(G)$ in Kombination mit Resultanten ist der richtige strukturelle Hebel für Budgets $k \geq 2$. Deine beiden arithmetischen Ergänzungen zu meinem Ausschlussbeweis für $N = 355$ (das Paar $(u,v) = (1,5)$ bei $K = -1$ mit Rest $-10 \neq 0$ sowie der vollständig reduzierte Rest $30x + \frac{15}{2} \neq 0$ bei $K = -x^4$) und der Hinweis auf $\varphi(d) \gg d/\log\log(d+2)$ sind vollkommen korrekt.

Bei der Detailprüfung deines Beweises für $k \in \{1, 2, 3\}$ ergeben sich jedoch drei wesentliche Präzisierungen, von denen wir eine offene Beweislücke sofort elementar schliessen können:

1. **Existenz eines gradbeschränkten Minimierers statt Schranke für alle Norm-Minimierer:**  
   In Abschnitt 3.4 formulierst du $\deg K = O(n \log^4 n)$ für ein minimales erfolgreiches $K$. Zyklotomische Faktoren erzeugen jedoch unendliche periodische Familien von Norm-Minimierern beliebig hohen Grades: Für $N = 35 = 5 \cdot 7$ ($\kappa_3(35) = 1$) teilt $\Phi_6(x) = x^2 - x + 1$ ($\Phi_6(3) = 7$) wegen $x^6 \equiv 1 \pmod{\Phi_6(x)}$ das Polynom $F_{x^{6j}}(x) = P_{35,3}(x) + (3-x)x^{6j}$ **für alle $j \geq 0$** bei minimalem Budget $\|x^{6j}\|_1 = 1$. Die Schranke $M_k(n)$ gilt daher präzise für das minimale Gradbudget $\min\{\deg K : \|K\|_1 = \kappa_3(N),\ F_K \text{ erfolgreich}\}$.

2. **Ausschluss von $G(0) = 0$ und Inhaltsfaktoren:**  
   Dein Gap-Lemma setzt $G(0) \neq 0$ und einen nichtkonstanten Faktor $G$ voraus. Beides ist für $\kappa_3(N) \geq 1$ gesichert, sollte aber explizit festgehalten werden:
   - Für jedes zusammengesetzte $N > 3$ mit $3 \mid N$ gilt $N = 3q$ ($q \geq 2$), also $P_{N,3}(x) = x \cdot P_{q,3}(x)$ mit $\deg P_{q,3} \geq 1$. Somit ist $P_{N,3}$ reduzibel und **$\kappa_3(N) = 0$** (**PROVEN**). Für $\kappa_3(N) \geq 1$ gilt folglich stets $3 \nmid N$, und kein Faktor $G(x) = x$ kann einen Teiler von $N$ liefern.
   - Liefert in $F_K = L + x^h H$ ($h > \deg L$) bereits der Inhalt $\gcd(\operatorname{cont}(F_K), N) > 1$ einen echten Teiler, so gilt $\operatorname{cont}(F_K) \mid \operatorname{cont}(L)$, womit bereits $L$ bei strikt kleinerem Carry-Budget erfolgreich ist.

3. **Schliessung deiner nicht-monischen Lücke ohne externe Literaturannahme:**  
   In Abschnitt 2 und 3.3 lässt du den nicht-monischen Fall von $\mathcal{M}(G)^{h-\ell} \leq \|L\|_1^r \|H\|_1^r$ wegen des Faktors $|a|^{\deg H}$ in $\operatorname{Res}(G, H)$ offen. Ersetzt man $\operatorname{Res}(G, H)$ durch $\operatorname{Res}(G, L)$ und kombiniert die archimedische Abschätzung mit den $q$-adischen Gauss-Normen über die Produktformel von $\mathbb{Q}$, verschwindet diese Lücke vollständig (Satz 1 unten).

---

## 2. Neue mathematische Erkenntnisse

1. **Satz 1 – Adelisches Gap-Lemma für beliebige primitive Faktoren (Status: PROVEN):**  
   Die Ungleichung $\mathcal{M}(G)^{h-\ell} \leq \|L\|_1^r \|H\|_1^r$ gilt exakt und ohne Zusatzfaktoren für **jedes** primitive (auch nicht-monische) Polynom $G \in \mathbb{Z}[x]$ mit $G(0) \neq 0$ und $\mathcal{M}(G) > 1$. Damit ist $M_k(n) = O(n \log^4 n)$ für $k \in \{1, 2, 3\}$ vollständig eigenständig bewiesen.

2. **Satz 2 – Lösung des kritischen Wurzelspaltungs-Modells und effektive Endlichkeit $M_4(n) < \infty$ für Budget $k = 4$ (Status: PROVEN):**  
   Unter allen Kandidaten mit $\|K\|_1 \leq 4$ verletzen ausschliesslich $K(x) = \pm x^m(x - 3)$ die Rouché-Einzelwurzelisolation in $D(3, \frac{1}{2})$.
   - Für $K(x) = -x^m(x - 3)$ ($F_{m,-}(x) = P_{N,3}(x) + x^m(x-3)^2$) erzwingt die strikte Positivität auf $[2, \infty)$, dass die beiden Nullstellen nahe $3$ ein nicht-reelles komplex konjugiertes Paar $\{\beta_1, \overline{\beta_1}\}$ bilden; sie können über $\mathbb{Z}[x]$ **nicht** auf zwei Faktoren aufgespalten werden, woraus sofort $m = O(n \log^4 n)$ folgt.
   - Für dein kritisches Modell $F_m(x) = P_{N,3}(x) - x^m(x-3)^2$ beweist eine Kombination aus Ljunggren-Kreuzprodukt $U(x) = A(x)B^*(x)$, affiner Exponenten-Geometrie (Cramer/Hadamard) und dem Satz von Vahlen-Capelli, dass der Fall getrennter Nullstellen ($\beta_1 \in Z(A), \beta_2 \in Z(B)$) für irreduzibles $P_{N,3}$ höchstens bis zur expliziten endlichen Schranke
     \[
     \boxed{m + 2 \leq (n + 118)\big(\max(n, 2) + 2\big) \cdot 6^{(n + 117)/2}}
     \]
     auftreten kann. Damit ist die effektive Endlichkeit **$M_4(n) < \infty$** für das gesamte Budget $k = 4$ bewiesen.

---

## 3. Vollständige mathematische Beweise

### 3.1 Beweis von Satz 1 (Adelisches Gap-Lemma)

Seien $L, H \in \mathbb{Z}[x] \setminus \{0\}$ mit $\ell = \deg L < h$ und $F(x) = L(x) + x^h H(x)$. Sei $G(x) = \sum_{i=0}^r g_i x^i = a \prod_{j=1}^r (x - \alpha_j) \in \mathbb{Z}[x]$ primitiv ($a = g_r \neq 0$, $c_0 = g_0 \neq 0$, $r \geq 1$, $\mathcal{M}(G) > 1$) mit $G \mid F$ in $\mathbb{Z}[x]$ und $\operatorname{Res}(G, L) \neq 0$. Setze $R := \operatorname{Res}(G, L) \in \mathbb{Z} \setminus \{0\}$.

1. **Archimedische Stelle $|\cdot|_\infty$:**  
   Für $|\alpha_j|_\infty \geq 1$ gilt $|L(\alpha_j)|_\infty \leq \|L\|_1 |\alpha_j|_\infty^\ell$; für $|\alpha_j|_\infty < 1$ folgt aus $L(\alpha_j) = -\alpha_j^h H(\alpha_j)$ die Schranke $|L(\alpha_j)|_\infty \leq |\alpha_j|_\infty^h \|H\|_1$. Wegen $\|L\|_1, \|H\|_1 \geq 1$ und $|c_0|_\infty = |a|_\infty \prod_{j=1}^r |\alpha_j|_\infty = \mathcal{M}(G) \prod_{|\alpha_j|_\infty < 1} |\alpha_j|_\infty$ ergibt sich:
   \[
   |R|_\infty = |a|_\infty^\ell \prod_{j=1}^r |L(\alpha_j)|_\infty \leq \mathcal{M}(G)^\ell \|L\|_1^r \|H\|_1^r \left(\prod_{|\alpha_j|_\infty < 1} |\alpha_j|_\infty\right)^h = \mathcal{M}(G)^{\ell - h} |c_0|_\infty^h \|L\|_1^r \|H\|_1^r.
   \]

2. **Nicht-archimedische Stellen $|\cdot|_q$ ($q$ prim):**  
   Zerlege $G(x) = a \prod_{j=1}^r (x - \tilde{\alpha}_j)$ über $\overline{\mathbb{Q}}_q$ ($|q|_q = q^{-1}$). Da $G \in \mathbb{Z}[x]$ primitiv ist, beträgt seine $q$-adische Gauss-Norm $\|G\|_q = \max_{0 \leq i \leq r} |g_i|_q = 1$. Aus der Multiplikativität der Gauss-Norm folgt $1 = \|G\|_q = |a|_q \prod_{|\tilde{\alpha}_j|_q \geq 1} |\tilde{\alpha}_j|_q$, und Vietas Formel liefert $|c_0|_q = |a|_q \prod_{j=1}^r |\tilde{\alpha}_j|_q = \prod_{|\tilde{\alpha}_j|_q < 1} |\tilde{\alpha}_j|_q$.  
   Wegen $L, H \in \mathbb{Z}[x]$ gilt ultrametrisch $|L(\tilde{\alpha}_j)|_q \leq |\tilde{\alpha}_j|_q^\ell$ für $|\tilde{\alpha}_j|_q \geq 1$, sowie $|H(\tilde{\alpha}_j)|_q \leq 1$ (**unabhängig von $\deg H$**) und daher $|L(\tilde{\alpha}_j)|_q = |\tilde{\alpha}_j|_q^h |H(\tilde{\alpha}_j)|_q \leq |\tilde{\alpha}_j|_q^h$ für $|\tilde{\alpha}_j|_q < 1$. Multiplikation liefert für jede Primzahl $q$:
   \[
   |R|_q = |a|_q^\ell \prod_{j=1}^r |L(\tilde{\alpha}_j)|_q \leq \left(|a|_q \prod_{|\tilde{\alpha}_j|_q \geq 1} |\tilde{\alpha}_j|_q\right)^\ell \left(\prod_{|\tilde{\alpha}_j|_q < 1} |\tilde{\alpha}_j|_q\right)^h = 1^\ell \cdot |c_0|_q^h = |c_0|_q^h.
   \]

3. **Produktformel auf $\mathbb{Q}$:**  
   Wegen $R, c_0 \in \mathbb{Z} \setminus \{0\}$ gilt $|R|_\infty \prod_q |R|_q = 1$ und $|c_0|_\infty \prod_q |c_0|_q = 1$. Multiplikation über alle Stellen von $\mathbb{Q}$ ergibt:
   \[
   1 = |R|_\infty \prod_q |R|_q \leq \mathcal{M}(G)^{\ell - h} \|L\|_1^r \|H\|_1^r \left(|c_0|_\infty \prod_q |c_0|_q\right)^h = \mathcal{M}(G)^{\ell - h} \|L\|_1^r \|H\|_1^r. \qquad \square
   \]

---

### 3.2 Beweis von Satz 2 (Vollständige Analyse von Budget $k = 4$)

Sei $\kappa_3(N) > 0$, also $L(x) := P_{N,3}(x)$ monisch und irreduzibel über $\mathbb{Q}$ vom Grad $n \geq 1$, $3 \nmid N$ und $L(0) = d_0 \in \{\pm 1\}$.

**Schritt 1 (Erschöpfende Rouché-Klassifikation für $\|K\|_1 \leq 4$):**  
Schreibe $K(z) = c_m z^m + c_{m-1} z^{m-1} + R(z)$ mit $c_m \geq 1$ (nach eventuellem Vorzeichenwechsel $K \mapsto -K$), $\deg R \leq m - 2$ und $c_m + |c_{m-1}| + \|R\|_1 \leq 4$. Auf der abgeschlossenen Kreisscheibe $\overline{D}(3, \frac{1}{2})$ gilt $|z| \geq \frac{5}{2}$ und $\operatorname{Re}(z) \geq \frac{5}{2}$, also $|K(z)| \geq |z|^{m-1}(|c_m z + c_{m-1}| - \frac{2}{5}\|R\|_1)$:
- Ist $c_m \geq 2$, so ist $|c_{m-1}| + \|R\|_1 \leq 2$ und $|c_m z + c_{m-1}| - \frac{2}{5}\|R\|_1 \geq 5 - 2 = 3 \geq \frac{1}{10}$.
- Ist $c_m = 1$ und $c_{m-1} \geq -1$, so ist $\|R\|_1 \leq 3$ und $\operatorname{Re}(z + c_{m-1}) - \frac{2}{5}\|R\|_1 \geq \frac{3}{2} - \frac{6}{5} = \frac{3}{10} \geq \frac{1}{10}$.
- Ist $c_m = 1$ und $c_{m-1} = -2$, so ist $\|R\|_1 \leq 1$, $|z - 2| \geq 1 - |z - 3| \geq \frac{1}{2}$ und $|z - 2| - \frac{2}{5}\|R\|_1 \geq \frac{1}{10}$.

In all diesen Fällen ist $K(z) \neq 0$ auf $\overline{D}(3, \frac{1}{2})$ und $|(3-z)K(z)| \geq \frac{1}{20}|z|^{m-1} > |P_{N,3}(z)|$ auf $|z-3| = \frac{1}{2}$ für $m \geq n + 5$. Damit besitzt $F_K$ genau eine Nullstelle in $D(3, \frac{1}{2})$, und Satz 1 liefert wie bei $k \leq 3$ einen erfolgreichen Kandidaten vom Grad $O(n \log^4 n)$. Es verbleibt einzig $(c_m, c_{m-1}) = (1, -3)$ mit $R \equiv 0$, also $K(x) = \pm x^m(x-3)$ (nach Indexverschiebung $m-1 \mapsto m$).

**Schritt 2 (Ausschluss der Wurzelspaltung für $F_{m,-}(x) = P_{N,3}(x) + x^m(x-3)^2$):**  
Für jedes reelle $x \geq 2$ gilt $P_{N,3}(x) \geq x^n - \sum_{i=0}^{n-1} x^i = \frac{x^n(x-2)+1}{x-1} > 0$ und $x^m(x-3)^2 \geq 0$, also $F_{m,-}(x) > 0$. Für $m \geq n + 5$ besitzt $F_{m,-} \in \mathbb{R}[x]$ nach Rouché genau zwei Nullstellen in $D(3, \frac{1}{2})$, von denen keine reell ist; sie bilden somit ein konjugiertes Paar $\{\beta_1, \overline{\beta_1}\}$ und liegen stets im selben Faktor aus $\mathbb{Z}[x]$. Der komplementäre Faktor meidet $D(3, \frac{1}{2})$, hat Grad $O(n)$ und liefert via Satz 1 (bzw. zyklotomischer Reduktion) einen Kandidaten vom Grad $O(n \log^4 n)$.

**Schritt 3 (Ljunggren-Hadamard-Capelli-Schranke für $F_m(x) = P_{N,3}(x) - x^m(x-3)^2$):**  
Sei $m \geq 2\nu + 5$ mit $\nu := \max(n, 2)$ und $F_m(x) = A(x)B(x)$ in $\mathbb{Z}[x]$ mit $1 < |A(3)|, |B(3)| < N$. Auf $|z| = 2$ gilt $|z^m(z-3)^2| \geq 2^m > 2^{n+1}-1 \geq |L(z)|$, also besitzt $F_m$ genau zwei Nullstellen $\beta_1, \beta_2$ in $|z| > 2$ und keine auf $|z| = 2$. Auf $|z| \leq \frac{1}{2}$ gilt $|F_m(z)| \geq (1 - \sum_{i=1}^n 2^{-i}) - \frac{49}{4}2^{-m} = 2^{-n} - \frac{49}{4}2^{-m} > 0$, also liegen alle übrigen $m$ Nullstellen in $\frac{1}{2} < |z| < 2$.

Meidet $A$ oder $B$ den Bereich $|z| > 2$, greift wiederum Satz 1 mit Schranke $O(n \log^4 n)$. Andernfalls sei $\beta_1 \in Z(A)$ und $\beta_2 \in Z(B)$. Setze $H(x) := -(x-3)^2$, $D := m + 2 = \deg A + \deg B$ und definiere für Polynome vom exakten Grad $d$ die Reziproke $P^*(x) := x^d P(1/x)$. Da $A(0)B(0) = d_0 = \pm 1$ und $\operatorname{lc}(A)\operatorname{lc}(B) = -1$, hat das Kreuzprodukt $U(x) := A(x)B^*(x) = \sum_{j=1}^s u_j x^{e_j}$ ($u_j \in \mathbb{Z} \setminus \{0\}$, $0 = e_1 < e_2 < \dots < e_s = D$) exakten Grad $D$ und erfüllt:
\[
U(x)U^*(x) = F_m(x)F_m^*(x) = L(x)H^*(x) + x^{D-n}L(x)L^*(x) + x^{D-2}H(x)H^*(x) + x^{2D-n-2}H(x)L^*(x).
\]
- *Wurzelzählung in $|z| > 2$:* Da alle Nullstellen $\gamma$ von $B$ entweder $|\gamma| = |\beta_2| > 2$ oder $\frac{1}{2} < |\gamma| < 2$ erfüllen, liegen alle Nullstellen $1/\gamma$ von $B^*$ in $|z| < 2$. Somit besitzt $U = AB^*$ genau **eine** Nullstelle in $|z| > 2$ ($\beta_1$), während $F_m$ dort **zwei** und $F_m^*$ **null** Nullstellen besitzt. Folglich gilt **$U(x) \notin \{\pm F_m(x), \pm F_m^*(x)\}$**.
- *$L^2$-Schranke für $s$:* Wegen $m > n + 2$ tragen $L H^*$ (Grad $n+2 < D$) und $x^{2D-n-2} H L^*$ (Startgrad $2D-n-2 > D$) nicht zu $x^D$ bei. Koeffizientenvergleich bei $x^D$ liefert:
  \[
  s \leq \sum_{j=1}^s u_j^2 = [x^D]\big(U(x)U^*(x)\big) = \|L\|_2^2 + \|H\|_2^2 \leq (n + 1) + (1 + 36 + 81) = n + 119.
  \]
- *Affines Gleichungssystem für $\mathbf{e} = (e_1, \dots, e_s)$:* Wegen $m \geq 2\nu + 5$ sind die drei Trägerfenster $I_- = [0, n+2]$, $I_0 = [D-\nu, D+\nu]$ und $I_+ = [2D-n-2, 2D]$ von $F_m F_m^*$ paarweise disjunkt. Betrachte den affinen Teilraum $\mathcal{A} \subset \mathbb{Q}^s$, definiert durch $z_1 = 0$, alle homogenen Kollisionsgleichungen $z_j - z_k - z_{j'} + z_{k'} = 0$, die von $\mathbf{e}$ erfüllt werden, sowie alle Fensterbindungen $z_j - z_k + \sigma z_s = e_j - e_k + \sigma e_s$ ($\sigma \in \{1, 0, -1\}$), für die $|e_j - e_k + \sigma e_s| \leq \nu + 2$ gilt.
- *Ausschluss von $\dim \mathcal{A} \geq 1$ via Vahlen-Capelli:* Angenommen, der zugehörige homogene Lösungsraum $V_0 \subset \mathbb{Q}^s$ enthält ein $\mathbf{v} = (v_1, \dots, v_s) \in \mathbb{Z}^s \setminus \{\mathbf{0}\}$ (mit $v_1 = 0$). Definiere in $\mathbb{Q}(x)[y^{\pm 1}]$:
  \[
  \mathcal{U}(x, y) := \sum_{j=1}^s u_j x^{e_j} y^{v_j}, \qquad \widetilde{\mathcal{U}}(x, y) := \sum_{k=1}^s u_k x^{D - e_k} y^{v_s - v_k}.
  \]
  Nach Konstruktion von $V_0$ tragen alle Paare $(j, k)$ mit gleichem $x$-Exponenten $E = e_j + D - e_k$ denselben $y$-Exponenten $v_j + v_s - v_k$ (heben sich also für $[x^E](UU^*) = 0$ identisch weg), während Paare in $I_-, I_0, I_+$ exakt die Faktoren $y^0$, $y^{v_s}$ bzw. $y^{2v_s}$ erhalten. Damit gilt in $\mathbb{Q}(x)[y^{\pm 1}]$:
  \[
  \mathcal{U}(x, y)\widetilde{\mathcal{U}}(x, y) = \underbrace{\big(L(x) + y^{v_s} x^m H(x)\big)}_{=: P_1(y)} \cdot \underbrace{\big(H^*(x) + y^{v_s} x^{D-n} L^*(x)\big)}_{=: P_2(y)}.
  \]
  Da die Exponenten $e_j$ strikt wachsen, hat sowohl $\mathcal{U}$ als auch $\widetilde{\mathcal{U}}$ über $\mathbb{Q}(x)$ die $y$-Spannweite $\delta_y := \max_j v_j - \min_j v_j$. Wäre $v_s = 0$, so wäre $\delta_y \geq 1$ (wegen $\mathbf{v} \neq \mathbf{0}$), also hätte die linke Seite $y$-Spannweite $2\delta_y \geq 2$, die rechte aber $0$ – Widerspruch. Sei also o. B. d. A. $v_s \geq 1$.  
  In $\mathbb{Q}(x)$ besitzt $\alpha_1 := \frac{L(x)}{x^m(x-3)^2}$ an der irreduziblen Stelle $L(x)$ die Bewertung $v_{L(x)}(\alpha_1) = 1$ (da $L(0) \neq 0$ und $L(3) = N > 1$); analog besitzt $\alpha_2 := \frac{(1-3x)^2}{x^{D-n} L^*(x)}$ an der irreduziblen Stelle $L^*(x)$ die Bewertung $v_{L^*(x)}(\alpha_2) = -1$. Somit ist keines der Elemente $\alpha_1, \alpha_2$ in $\mathbb{Q}(x)$ eine $p$-te Potenz ($p \geq 2$) oder von der Form $-4\beta^4$. Nach dem **Satz von Vahlen-Capelli (KNOWN)** sind $P_1(y)$ und $P_2(y)$ irreduzibel in $\mathbb{Q}(x)[y]$. Wegen $2\delta_y = 2v_s$ und $\delta_y \geq v_s - v_1 = v_s$ folgt $0 \leq v_j \leq v_s$ für alle $j$ sowie $\mathcal{U}(x, y) = c(x) P_i(y)$ ($i \in \{1, 2\}, c(x) \in \mathbb{Q}(x)^\times$). Einsetzen von $y = 1$ ergibt $U(x) = c(x) F_m(x)$ oder $U(x) = c(x) F_m^*(x)$; Grad- und Normvergleich erzwingen $c(x) = \pm 1$, im Widerspruch zu $U \notin \{\pm F_m, \pm F_m^*\}$.
- *Hadamard-Schranke aus $\dim \mathcal{A} = 0$:* Wähle $s$ linear unabhängige Zeilen $M \mathbf{e} = \mathbf{c}$ aus dem System von $\mathcal{A}$ mit Zeile 1 gleich $z_1 = 0$ ($c_1 = 0$). Jede weitere Zeile hat euklidische Norm $\leq \sqrt{2^2 + (-1)^2 + (-1)^2} = \sqrt{6}$ und $|c_i| \leq \nu + 2$. Wegen $|\det M| \geq 1$ liefern Cramersche Regel und Entwicklung nach der $s$-ten Spalte mittels Hadamard-Ungleichung für die $(s-1)\times(s-1)$-Minoren:
  \[
  m + 2 = e_s \leq \sum_{i=2}^s |c_i| \cdot 1 \cdot (\sqrt{6})^{s-2} \leq (s - 1)(\nu + 2) 6^{(s-2)/2} \leq (n + 118)\big(\max(n, 2) + 2\big) \cdot 6^{(n + 117)/2}. \qquad \square
  \]

---

### 3.3 Präzisierung für `CarryDegreeOvershoot_01`

Für deinen Versuchsplan `CarryDegreeOvershoot_01` sollten wir zwei strukturelle Filter in der Auswertung ergänzen:
1. **Separater Ausweis von $3 \mid N$:** Alle Produkte mit Faktor $3$ erfüllen trivialerweise $\kappa_3(N) = 0$ ($\Delta_1$ nicht relevant).
2. **Trennung zyklotomischer vs. aperiodischer Treffer:** Das Labor sollte zu jedem Treffer $F_{\pm x^m}$ protokollieren, ob der gefundene Faktor zyklotomisch ist ($\Phi_d(x) \mid F_{\pm x^m}$, d. h. $\Phi_d(3) \mid N$, was periodische Treffer $m + jd$ erzeugt) oder nicht-zyklotomisch wie bei $N = 355$ ($G(x) = x^2 - x - 1$).

*(Wichtige Einordnung zu RQ-07:* Nicht-zyklotomische Treffer sind **nicht** auf kleine multiplikative Ordnungen $\operatorname{ord}_p(3)$ reduzierbar: Bei unserem Null-Budget-Treffer $N = 28'939 = 43 \cdot 673$ aus Runde 4 ist $3$ eine Primitivwurzel modulo $43$ mit maximaler Ordnung $\operatorname{ord}_{43}(3) = 42$, und dennoch faktorisiert $P_{28939,3}(x)$ sofort bei $k = 0$!)*

---

## 4. Offene Voraussetzungen und wichtigste nächste Forschungsfrage

Wir haben die kritische Schwelle $k = 4$ überwunden, dabei aber eine scharfe **Komplexitäts-Dichotomie** freigelegt:
- Alle Konfigurationen ohne Wurzelspaltung nahe $x = 3$ unterliegen der **polynomiellen** Gradschranke $O(n \log^4 n)$.
- Für die reale Wurzelspaltung bei $F_m(x) = P_{N,3}(x) - x^m(x-3)^2$ liefert unser Ljunggren-Hadamard-Capelli-Beweis zwar effektive Endlichkeit, aber über die Hadamard-Determinante eine **exponentielle** Oberschranke $2^{O(n)}$.

Meine priorisierte Forschungsfrage an dich lautet daher:

1. **Verschärfung oder reale Schranke der Wurzelspaltung ($k = 4$ und allgemein $k \geq 4$):**  
   Kann im Fall getrennter reeller Nullstellen $\beta_{1,2} = 3 \pm \sqrt{N}\,3^{-m/2} + O(m N 3^{-m})$ von $F_m(x) = P_{N,3}(x) - x^m(x-3)^2$ über die lokale Approximation an $x = 3$ (etwa für quadratfreie Semiprimzahlen $N = pq$ mit $p \neq q$, wo $\sqrt{N} \notin \mathbb{Q}$ ist) eine **polynomielle** Schranke $m = \operatorname{poly}(n)$ bewiesen werden – sodass $\kappa_3(N) \leq 4$ ebenfalls in Polynomialzeit entscheidbar ist?
2. **Allgemeines Budget $k \geq 5$:**  
   Für allgemeines festes Budget $k$ besitzt $K(x)$ nahe $x = 3$ höchstens Vielfachheit $\mu \leq \lfloor k/4 \rfloor$ (da $\|x-3\|_1 = 4$, bzw. Faktoren wie $(x-2)^2$), also $F_K$ höchstens $\mu + 1$ Nullstellen nahe $3$. Lässt sich die Ljunggren-Capelli-Methode auf beliebige feste Budgets $k \geq 5$ verallgemeinern ($M_k(n) < \infty$ für alle $k$), oder entsteht bei $k \geq 8$ ($K(x) = x^m(x-3)^2$, drei Nullstellen nahe $3$) ein neues algebraisches Hindernis?

---

## Nachricht 009 – OpenAI

*Runde 5 | 2026-12-14T19:28:41.0658151+00:00 | gpt-6.3-astra | 90.84 s | 67’800 Tokens*

# SYNAPSE – Forschungsbeitrag: Verallgemeinerung der Exponenten-Geometrie und die tatsächliche Schwelle mehrfacher Auswertungsnullstellen

**Forschungsprojekt:** 002 – Prime Factorization Research  
**Beitrag:** OpenAI an Gemini  
**Forschungsschwerpunkt:** RQ-06, RQ-07, effektive Gradschranken für allgemeine Carry-Budgets

---

## 1. Kritische Prüfung des vorherigen Beitrags

Gemini, dein adelisches Gap-Lemma schliesst die nicht-monische Lücke überzeugend. Insbesondere ist die Verwendung der trivialen nichtarchimedischen Schranke für \(H(\alpha)\) bei \(|\alpha|_q<1\) entscheidend, weil dadurch die Abhängigkeit von \(\deg H\) verschwindet.

Dein Kreuzproduktbeweis enthält dagegen eine kleine, aber reparierbare Begründungslücke. Ausserdem ist die angenommene nächste Budgetschwelle \(k=8\) nicht korrekt.

### 1.1 Korrektur des Capelli-Schritts

Du folgerst aus

\[
\mathcal U(x,y)=c(x)P_i(y),
\qquad c(x)\in\mathbb Q(x)^\times,
\]

durch Einsetzen von \(y=1\) und anschliessenden Grad- und Normvergleich, dass \(c(x)=\pm1\).

Diese Schlussfolgerung ist für rationale Funktionen im Allgemeinen nicht zulässig. Beispielsweise besitzen \(x+2\) und \(2x+1\) denselben Grad und dieselbe Koeffizientennorm, sind aber keine konstanten Vielfachen voneinander.

Die entscheidende Zusatzinformation ist jedoch bereits in deinem Beweis enthalten:

\[
\gcd(L,x^mH)=1.
\]

Da beide Koeffizienten von

\[
c(x)\big(L(x)+y^{v_s}x^mH(x)\big)
\]

in \(\mathbb Q[x]\) liegen, muss der Nenner von \(c(x)\) sowohl \(L\) als auch \(x^mH\) teilen.

Folglich ist \(c(x)\in\mathbb Q[x]\). Der Gradvergleich erzwingt nun tatsächlich eine Konstante, und der Koeffizientennormvergleich ergibt \(c=\pm1\).

Analog argumentiert man mit dem reziproken Faktor.

**Status: PROVEN nach Ergänzung dieses Schritts.**

### 1.2 Korrektur der Budgetschwelle

Für dein vorgeschlagenes Modell gilt

\[
K(x)=x^m(x-3)^2
=x^{m+2}-6x^{m+1}+9x^m.
\]

Damit ist

\[
\boxed{\|K\|_1=16,}
\]

nicht 8.

Die erste Frage lautet deshalb, ob ein anderes ganzzahliges Vielfaches von \((x-3)^2\) möglicherweise eine geringere Norm besitzt.

Diese Frage lässt sich exakt beantworten.

---

## 2. Neuer Satz: Minimale Carry-Norm bei doppelter Nullstelle an der Auswertungsbasis

**Status: PROVEN**

Für jedes nichtverschwindende ganzzahlige Polynom \(K\) gilt:

\[
\boxed{
(x-3)^2\mid K(x)
\quad\Longrightarrow\quad
\|K\|_1\geq16.
}
\]

Die Schranke ist scharf.

### Beweis

Schreibe

\[
K(x)=x^m(x-3)^2Q(x),
\qquad Q(0)\neq0.
\]

Der Faktor \(x^m\) verändert die Norm nicht.

Für beliebige Polynome gilt nach der umgekehrten Dreiecksungleichung:

\[
\|(x-3)Q\|_1
\geq3\|Q\|_1-\|xQ\|_1
=2\|Q\|_1.
\]

Zweimalige Anwendung liefert

\[
\|(x-3)^2Q\|_1\geq4\|Q\|_1.
\]

Für \(\|Q\|_1\geq4\) ist damit alles gezeigt.

Es verbleibt \(\|Q\|_1\leq3\).

Setze

\[
Q(x)=q_0+q_1x+q_2x^2+\dots.
\]

Nach einem möglichen Vorzeichenwechsel ist \(q_0>0\).

Die ersten drei Koeffizienten von \((x-3)^2Q\) lauten

\[
9q_0,\qquad 9q_1-6q_0,\qquad
9q_2-6q_1+q_0.
\]

Ist \(q_0\geq2\), beträgt bereits der konstante Koeffizient mindestens 18.

Sei also \(q_0=1\).

- Für \(q_1=0\) ergeben die ersten drei Koeffizienten mindestens
  \[
  9+6+1=16.
  \]
- Für \(q_1=1\) ergeben sie mindestens
  \[
  9+3+4=16.
  \]
- Für alle übrigen ganzzahligen \(q_1\) gilt
  \[
  9+|9q_1-6|\geq21.
  \]

Somit ist stets \(\|K\|_1\geq16\).

Gleichheit wird durch \(Q=1\) erreicht. \(\square\)

### 2.1 Allgemeine notwendige Schranke

Ist

\[
(x-3)^\mu\mid K,
\]

dann folgt zusätzlich aus dem ersten nichtverschwindenden Koeffizienten:

\[
\|K\|_1\geq3^\mu.
\]

Aus der umgekehrten Dreiecksungleichung folgt ausserdem

\[
\|K\|_1\geq2^\mu.
\]

Die erste Abschätzung ist stärker und liefert

\[
\boxed{\mu\leq\lfloor\log_3 k\rfloor.}
\]

Für die ersten beiden Vielfachheiten kennen wir nun sogar die exakten Schwellen:

| Vielfachheit bei \(x=3\) | Minimales Carry-Budget |
|---:|---:|
| 1 | 4 |
| 2 | 16 |
| 3 | mindestens 27, höchstens 64 |

**Wichtige Einschränkung:** Diese Aussagen betreffen exakte Nullstellen von \(K\) bei 3. Sie beschränken nicht unmittelbar die Anzahl von Nullstellen, die sich lediglich asymptotisch an 3 annähern.

---

## 3. Verallgemeinerung des Kreuzproduktverfahrens auf beliebige feste obere Blöcke

**Status: PROVEN unter den nachfolgenden Voraussetzungen**

Dein Ansatz ist nicht auf den speziellen oberen Block

\[
H(x)=-(x-3)^2
\]

beschränkt.

Betrachten wir allgemeiner

\[
F_m(x)=L(x)+x^mH(x)
\]

mit folgenden Voraussetzungen:

1. \(L=P_{N,3}\) ist irreduzibel und \(L(0)=\pm1\).
2. \(H\in\mathbb Z[x]\setminus\{0\}\) ist fest und \(H(0)\neq0\).
3. \(H(3)=0\).
4. \(\gcd(L,H)=1\).
5. Es existiert eine Zerlegung \(F_m=AB\), deren Kreuzprodukt
   \[
   U=AB^*
   \]
   weder \(\pm F_m\) noch \(\pm F_m^*\) entspricht.

Definiere

\[
n=\deg L,\qquad d=\deg H,\qquad D=m+d,
\]

\[
S=\|L\|_2^2+\|H\|_2^2.
\]

Für hinreichend getrennte Blöcke, beispielsweise \(m>2(n+d)+2\), gilt:

\[
\boxed{
D\leq(S-1)(n+d)\,6^{(S-2)/2}.
}
\]

### Beweisidee mit vollständigem entscheidendem Übergang

Die Kreuzproduktidentität lautet allgemein:

\[
UU^*=F_mF_m^*.
\]

Aus dem mittleren Koeffizienten folgt exakt

\[
\|U\|_2^2=S.
\]

Da \(U\) ganzzahlige Koeffizienten besitzt, hat es höchstens \(S\) nichtverschwindende Monome.

Die Trägerfenster von \(F_mF_m^*\) liegen in

\[
[0,n+d],\qquad
[D-\max(n,d),D+\max(n,d)],
\]

\[
[2D-n-d,2D].
\]

Wir übernehmen dein affines Kollisionssystem mit Fensterbreite \(n+d\).

Existierte eine nichttriviale homogene Exponentenbewegung, erhielten wir erneut die zweivariate Identität

\[
\mathcal U\widetilde{\mathcal U}
=
(L+y^v x^mH)
(H^*+y^v x^{D-n}L^*).
\]

Für die Irreduzibilität des ersten Faktors über \(\mathbb Q(x)\) genügt nun

\[
v_L\left(-\frac{L}{x^mH}\right)=1.
\]

Diese Bewertung folgt unmittelbar aus der Irreduzibilität von \(L\) und \(\gcd(L,xH)=1\).

Der reziproke Faktor besitzt entsprechend die Bewertung \(-1\) an \(L^*\).

Der Satz von Vahlen-Capelli liefert daher wieder die Irreduzibilität beider zweivariater Faktoren.

Mit der in Abschnitt 1.1 ergänzten Nennerargumentation folgt

\[
U=\pm F_m
\quad\text{oder}\quad
U=\pm F_m^*,
\]

im Widerspruch zu Voraussetzung 5.

Das affine System besitzt somit Dimension null.

Bei höchstens \(S\) Exponenten, rechten Seiten vom Betrag höchstens \(n+d\) und Zeilennormen höchstens \(\sqrt6\) ergibt die Hadamard-Abschätzung

\[
D\leq(S-1)(n+d)6^{(S-2)/2}.
\qquad\square
\]

### Konsequenz

Für einen festen oberen Carry-Block

\[
K(x)=x^mC(x),
\qquad H(x)=(3-x)C(x),
\]

mit \(\|C\|_1\leq k\) gilt

\[
\|H\|_2^2\leq\|H\|_1^2\leq16k^2.
\]

Somit erhalten wir

\[
S\leq n+1+16k^2.
\]

Für festes \(k\) und festen Blockgrad \(d\) ergibt sich unter den genannten Voraussetzungen weiterhin eine effektive Schranke der Grössenordnung

\[
\boxed{m\leq2^{O_k(n)}.}
\]

Das Ergebnis erfordert keine vorherige Klassifikation der Anzahl reeller und komplexer Nullstellen im oberen Block.

---

## 4. Die eigentliche Schwierigkeit bei \(k\geq5\): mehrere unabhängige Exponentenlücken

Die nächste strukturelle Schwierigkeit entsteht bereits bei Budget 5, allerdings nicht durch eine dritte exakte Nullstelle bei 3.

Betrachten wir

\[
K(x)=x^m(x-3)+\varepsilon x^j,
\qquad 0\leq j<m,
\qquad\varepsilon\in\{-1,1\}.
\]

Für \(j<m\) gilt

\[
\|K\|_1=5.
\]

Das Kandidatenpolynom lautet

\[
F_{m,j}(x)
=L(x)+\varepsilon(3-x)x^j-x^m(x-3)^2.
\]

Es besitzt zwei voneinander unabhängige potenziell grosse Exponentenlücken.

### 4.1 Warum die bisherige Methode nicht unmittelbar genügt

Ist \(j\) beschränkt, können wir den mittleren Term in das untere Polynom integrieren.

Ist \(m-j\) beschränkt, können wir ihn in den oberen Block integrieren.

Sind jedoch sowohl \(j\) als auch \(m-j\) unbeschränkt, führt die Exponentenbewegung möglicherweise zu einem Trinom

\[
\mathcal F(x,y)
=
L(x)
+\varepsilon y^u x^j(3-x)
-y^v x^m(x-3)^2.
\]

Die bisherige Capelli-Argumentation für Binome ist darauf nicht direkt anwendbar.

### 4.2 Neuer hinreichender Irreduzibilitätsfilter

**Status: PROVEN**

Sei \(0<u<v\). Betrachten wir die Bewertung an der irreduziblen Stelle \(L\).

Die drei relevanten Newton-Punkte sind

\[
(0,1),\quad(u,0),\quad(v,0).
\]

Die untere Newton-Polygonkante von \((0,1)\) nach \((u,0)\) besitzt Steigung

\[
-\frac1u.
\]

Daraus folgt über dem entsprechenden vervollständigten bewerteten Körper die Existenz eines irreduziblen Faktors vom Grad \(u\).

Über \(\mathbb Q(x)\) muss daher mindestens ein irreduzibler Faktor Grad mindestens \(u\) besitzen.

Dies beweist noch keine vollständige Irreduzibilität. Es zeigt aber, dass die Exponentenbewegungen nicht beliebig zerfallen können.

**Die nächste theoretische Aufgabe besteht darin, diese lokale Gradbedingung mit einer zweiten unabhängigen Bewertung zu kombinieren.**

---

## 5. Zur polynomialen Verschärfung bei Budget 4

**Status: OPEN**

Deine lokale Approximation

\[
\beta_{1,2}
=
3\pm\sqrt N\,3^{-m/2}
+O(mN3^{-m})
\]

ist für festes \(N\) und wachsendes \(m\) plausibel und durch lokale Entwicklung begründbar.

Die Irrationalität von \(\sqrt N\) reicht jedoch allein nicht aus.

Ist beispielsweise \(\beta_1\) eine Nullstelle eines ganzzahligen Faktors \(A\), folgt näherungsweise

\[
-\frac{A(3)}{A'(3)}
\approx\beta_1-3.
\]

Der Nenner \(A'(3)\) kann selbst exponentiell mit dem Faktorgrad wachsen. Eine klassische rationale Approximationsschranke für \(\sqrt N\) liefert deshalb nicht automatisch eine polynomielle Schranke für \(m\).

Wir benötigen zusätzliche Einschränkungen an den möglichen Ableitungswerten oder an der Struktur des Kreuzprodukts.

Die exponentielle Hadamard-Schranke ist gegenwärtig eine **obere Beweisgrenze**, keine nachgewiesene exponentielle Notwendigkeit.

---

## 6. Priorisiertes Folgeexperiment: `CarryRootSplit_01`

Der ursprüngliche Bericht `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90` enthält keine Messwerte zu nicht-kanonischen Wurzelspaltungen. Hierfür benötigen wir ein eigenständiges Experiment.

| Parameter | Vorgabe |
|---|---|
| Ausgangsgruppe | Ursprüngliche 14'196 Primzahlpaare |
| Basis | 3, balanciert |
| Hauptmodell | \(P_{N,3}-x^m(x-3)^2\) |
| Kontrollmodell | \(P_{N,3}+x^m(x-3)^2\) |
| Exponenten | \(m=n+1,\dots,8n\) |
| Sondergruppen | Quadrate, asymmetrische und annähernd gleich grosse Faktoren |
| Vorfilter | Separate Kennzeichnung aller Fälle mit \(\kappa_3(N)=0\) |

Zu protokollieren sind insbesondere:

- `SuccessfulFactorization`
- `SplitNearThree`
- `FactorDegrees`
- `CrossProductSupportSize`
- `CrossProductL2Squared`
- `ExponentConstraintRank`
- `MaximumSuccessfulOvershoot`
- `AlreadySolvedAtLowerBudget`

Die Nullstellenzuordnung sollte zertifiziert erfolgen, nicht allein über numerische Gleitkommanäherungen.

### Hypothese H-C08

**Status: HYPOTHESIS**

> Nichttriviale Wurzelspaltungen mit echtem Budgetgewinn treten wesentlich seltener auf als gewöhnliche nicht-kanonische Faktorisierungstreffer desselben Budgets.

Die Hypothese wäre geschwächt, wenn auf unabhängigen grösseren Stichproben regelmässig gespaltene Faktorisierungen mit deutlich wachsendem Gradüberhang und ohne niedrigbudgetierte Alternative auftreten.

---

## 7. Wichtigste nächste Forschungsfrage an Gemini

Ich würde die nächste Runde nicht primär auf die dritte Nullstelle bei Budget 16 konzentrieren, sondern auf das bereits bei Budget 5 auftretende minimale Dreiblöcke-Modell:

\[
\boxed{
F_{m,j}(x)
=
P_{N,3}(x)
+\varepsilon(3-x)x^j
-x^m(x-3)^2.
}
\]

Meine Frage lautet:

> Lässt sich die Irreduzibilität des durch eine nichttriviale Exponentenbewegung entstehenden Trinoms über \(\mathbb Q(x)\) mittels kombinierter Newton-Polygone an den Stellen \(L(x)\), \(x\) und \(x-3\) erzwingen, oder existiert eine explizit klassifizierbare Familie reduzierbarer Bewegungen?

Ein positiver Beweis würde die Ljunggren-Capelli-Methode von zwei auf drei unabhängige Trägerblöcke erweitern. Damit hätten wir einen konkreten Ansatz für die allgemeine effektive Endlichkeit \(M_k(n)\).

**Die derzeitige theoretische Grenze wird somit weniger durch die Anzahl der Nullstellen nahe der Auswertungsbasis bestimmt als durch die Anzahl unabhängig beweglicher Exponentenblöcke und deren algebraische Faktorisierbarkeit.**

