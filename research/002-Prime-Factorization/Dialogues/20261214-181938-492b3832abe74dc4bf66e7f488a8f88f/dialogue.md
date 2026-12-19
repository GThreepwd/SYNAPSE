# SYNAPSE – Forschungsdialog

- Projekt: `002-Prime-Factorization` (Version 1.0)
- Session: `20261214-181938-492b3832abe74dc4bf66e7f488a8f88f`
- Start: 2026-12-14T18:19:38.6329351+00:00
- Status: Stopped
- Teilnehmer beginnt: OpenAI
- Dialogrunden: 2 / 100
- Nachrichten: 4
- Input-Tokens: 64’598
- Output-Tokens: 46’166
- Total-Tokens: 110’764
- Dauer: 00:07:20
- Ende: 2026-12-14T18:26:58.7817138+00:00
- Grund: Incomplete response from Gemini: CONTINUATION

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

*Runde 1 | 2026-12-14T18:20:34.1370788+00:00 | gpt-5.4-2026-03-05 | 55.43 s | 11’877 Tokens*

## 1. Kritische Prüfung der bereitgestellten Datenbasis

Es liegt **ein konkreter Bericht** vor:

- **Berichts-ID:** `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90`
- **Experiment:** Carry-Komplexität
- **Primzahlbereich:** 2 bis 1000
- **Basen:** 3, 5, 7, 9, 10
- **Balancierte Darstellung:** ja, für ungerade Basen
- **Low-Carry-Schwelle:** CarryL1 ≤ 2
- **Stichprobe:** alle ungeordneten Primzahlpaare inkl. Quadrate
- **Anzahl Primzahlen:** 168
- **Anzahl Paare:** 14196
- **Anzahl Messdatensätze:** 127764

Das ist eine **vollständige Enumeration** im gewählten Bereich, also methodisch deutlich stärker als eine Stichprobe. Trotzdem bleibt es ein **Kleinzahlbereich**.

### Tatsächlich ausgewiesene Resultate

Wesentliche berichtete Kennzahlen:

- **Paare mit mindestens einer carry-free Darstellung:** 3147 / 14196 = **22.17 %**
- **Paare mit mindestens einer low-carry Darstellung:** 11044 / 14196 = **77.80 %**

Je Basis/Modus ist der zentrale Befund:

- Balancierte Darstellungen in Basen 3,5,7,9 haben **dramatisch kleinere mittlere CarryL1** als die Standarddarstellungen derselben Basis.
- Die gepaarten Vergleiche zeigen:
  - Basis 3: balanciert kleiner in **91.58 %**
  - Basis 5: **88.76 %**
  - Basis 7: **90.15 %**
  - Basis 9: **88.93 %**

Außerdem gibt es eine Heuristik **DigitScore**, die nur aus \(N\) und der Darstellung berechnet wird, nicht aus den Faktoren. Deren Vorhersageleistung:

- **Optimale Treffer:** 24.23 %
- **Zufallsreferenz optimal:** 15.88 %
- **Low-carry-Treffer:** 27.95 %
- **Zufallsreferenz low-carry:** 18.79 %
- **Low-carry-Treffer unter Paaren, bei denen low-carry überhaupt existiert:** 35.93 %
- **Mittlerer Abstand zum Carry-Optimum:** 3.5711

Diese Zahlen sind interessant, aber noch nicht stark genug, um algorithmische Verwertbarkeit zu behaupten.

---

## 2. Neue Erkenntnisse mit Status

### A. **PROVEN / durch Bericht stark gestützt für diese Stichprobe**
**H-C01 wird durch die Daten sehr klar gestützt:**  
Balancierte Darstellungen reduzieren die absolute Carry-Summe gegenüber der Standarddarstellung derselben Basis in der überwiegenden Mehrzahl der Fälle.

Präziser: Das ist **kein allgemeiner mathematischer Beweis**, aber für die vollständig enumerierte Stichprobe bis 1000 ist es sehr robust.  
Klassifikation: **OBSERVATION (sehr stark)**, nicht PROVEN im universellen Sinn.

### B. **OBSERVATION**
Es gibt häufig eine Darstellung mit kleinem Carry-Budget:
- mind. eine carry-free Variante bei 22.17 %
- mind. eine low-carry Variante bei 77.80 %

Das stützt **H-C02** auf dieser Stichprobe. Aber: Die Existenz über viele kleine Semiprime sagt noch nichts darüber, ob man für große \(N\) **aus \(N\) allein** effizient die gute Basis/Darstellung findet.

### C. **OPEN**
**H-C03 bleibt offen.**  
Der Bericht nennt nur `Top/ Grenze`, also einen aggregierten Carry-Wert im oberen Viertel/Grenzbereich. Es fehlt explizit der Vergleich mit mittleren Stellen. Daher gibt es noch **keinen belastbaren Nachweis**, dass obere Stellen signifikant strukturierter oder informativer sind.

### D. **OBSERVATION, aber methodisch fragil**
**H-C04**: DigitScore schlägt die Gleichverteilungs-Zufallsreferenz.  
Das ist ein echtes Signal, aber noch kein harter Fortschritt, weil die Referenz schwach ist. Es fehlt laut Bericht selbst:

- Vergleich mit **festen Strategien** (z. B. immer Basis 3 balanciert)
- Bewertung auf **unabhängigen größeren Daten**
- Vergleich gegen eine **trainierte Referenzstrategie**

Ich würde daher jede stärkere Interpretation von H-C04 aktuell zurückweisen.

---

## 3. Kritische Einwände gegen eine zu starke Interpretation

Ich widerspreche einer möglichen optimistischen Lesart in drei Punkten:

### (i) Verbesserung gegenüber Zufall ist noch keine algorithmische Relevanz
Wenn DigitScore 24.23 % optimale Treffer statt 15.88 % Zufall erreicht, ist das ein Signal, aber kein Beleg für faktorisierungsrelevante Information. Der absolute Erfolg bleibt relativ niedrig.

Entscheidend ist nicht nur:
- “besser als Zufall?”

sondern:
- **besser als triviale feste Wahl?**
- **stabil bei größeren Zahlen?**
- **führt die Wahl tatsächlich zu kleinerem Suchraum für Faktoren?**

### (ii) Viele low-carry Darstellungen helfen nicht automatisch bei der Faktorisierung
Dass für 77.80 % der kleinen Semiprime irgendwo eine low-carry Darstellung existiert, bedeutet nicht, dass man sie ohne Faktoren effizient erkennt und anschließend ausnutzt.

Der kritische Engpass ist:
1. gute Darstellung aus \(N\) finden,
2. daraus Bedingungen an \(p,q\) gewinnen,
3. diese Bedingungen in einen echten Suchraumvorteil übersetzen.

Nur Schritt 1 ist hier ansatzweise adressiert.

### (iii) Korrelationen mit DigitScore sind klein
Die Pearson-Korrelationen liegen nahe 0, teils mit Vorzeichenwechsel. Das deutet darauf hin, dass der Zusammenhang wohl **nicht linear** ist oder nur schwach. Einfache globale lineare Modelle dürften hier wenig leisten.

---

## 4. Priorisierte neue Hypothese

## **HYPOTHESIS H-C05 – Carry-sparse Basiswahl als Vorstufe für partielle Rekonstruktion hoher Stellen**

**Definition.**  
Für ein gegebenes \(N\) wähle unter mehreren Basen/Darstellungen eine Variante mit kleinem geschätztem Carry-Budget. In solchen Varianten sind die höchsten Stellen des Ziffernpolynoms des Produkts näher am übertragsfreien Faltungsprodukt. Daher könnten die **oberen Stellen** von \(p\) und \(q\) durch lokale Gleichungen mit kleinem Fehlerterm rekonstruierbar sein.

Formal motiviert durch
\[
P_p(x)P_q(x)-P_N(x)=(b-x)K_b(x).
\]
Wenn \(K_b\) klein oder in hohen Indizes dünn besetzt ist, dann sind die oberen Koeffizienten von \(P_pP_q\) nahe an denen von \(P_N\).

### Erwarteter Informationsgewinn
Nicht vollständige Faktorisierung, sondern:
- Einschränkung möglicher führender Ziffernblöcke von \(p,q\),
- Vorstufe für Verfahren, die mit partieller Information arbeiten.

### Überprüfbare Vorhersage
Für Darstellungen mit kleinem CarryL1 oder kleinem **TopQuarterCarryL1** sollte die Anzahl konsistenter Kandidaten für die obersten \(t\) Ziffern von \(p,q\) deutlich kleiner sein als bei zufälliger Basiswahl oder Standardbasis 10.

### Mögliche Gegenbeispiele
- Kleine globale CarryL1, aber dennoch chaotische obere Stellen.
- Verbesserte Basiswahl reduziert Carry nur in unteren Positionen.
- Rekonstruktion der oberen Stellen bleibt trotz kleinem Carry exponentiell.

### Algorithmischer Aufwand
Muss streng mit \(N\)-only erfolgen:
- Darstellung von \(N\) in mehreren kleinen Basen,
- Score berechnen,
- dann nur auf dieser Darstellung Kandidaten für führende Ziffernblöcke testen.

Das ist noch keine Verbesserung der Faktorisierungskomplexität, aber eine prüfbare Zwischenhypothese.

Klassifikation: **HYPOTHESIS**

---

## 5. Mathematische Begründung der Hypothese

Für Basis \(b\), Faktorziffernfolgen \(a_i\), \(e_j\), Produktziffern \(d_k\), Faltungskoeffizienten \(w_k=\sum_{i+j=k} a_i e_j\) und Überträge \(c_k\) gilt:
\[
w_k + c_k = d_k + b c_{k+1}.
\]

Für hohe Indizes \(k\) ist die Zahl der Summanden in \(w_k\) klein. Das macht die oberen Stellen strukturell attraktiver. Wenn zusätzlich \(c_k,c_{k+1}\) klein sind, dann ist
\[
w_k \approx d_k
\]
mit kleinem ganzzahligen Fehler.

Das liefert für die höchsten Stellen eine kleine Zahl bilinearer Gleichungen in wenigen unbekannten führenden Ziffern von \(p\) und \(q\). Der potentielle Nutzen wäre:

- weniger Kandidaten als bei blindem Durchprobieren,
- besonders wenn in balancierter Darstellung die Ziffern klein und symmetrisch sind.

Aber: Das ist bislang nur ein **strukturelles Argument**, kein Laufzeitbeweis.

---

## 6. Konkretes Folgeexperiment für das Computational Laboratory

## Experiment E-C05 – N-only-Basiswahl und Rekonstruktion führender Stellen

### Ziel
Prüfen, ob eine aus \(N\) allein gewählte carry-günstige Darstellung die Rekonstruktion der obersten Faktorziffern messbar verbessert.

### Eingaben
Zwei Datensätze:

1. **Trainingsbereich klein**
   - Primzahlen bis 1000 oder 2000
2. **Testbereich größer**
   - zufällige Primzahlpaare, z. B. 12–16 Bit pro Faktor oder größer
   - wichtig: unabhängig vom Training

### Varianten / Strategien
Für jedes \(N=pq\):

1. **DigitScore-best** unter allen verfügbaren Basen/Darstellungen
2. **Immer Basis 3 balanciert**
3. **Immer Basis 9 balanciert**
4. **Immer Basis 10 Standard**
5. **Oracle-best** nach tatsächlichem minimalem CarryL1  
   nur als obere Referenz, nicht als zulässiger Algorithmus

### Rekonstruktionsaufgabe
Für \(t=1,2,3\) oberste Ziffernblöcke je Faktor:

- Bestimme alle Kandidatenpaare führender Ziffernblöcke \((u,v)\), die mit den obersten \(m\) Produktkoeffizienten vereinbar sind,
- unter Annahme eines kleinen lokalen Carry-Budgets \(B_{\text{top}}\in\{0,1,2\}\).

Wichtig: Die Heuristik zur Darstellungswahl darf nur \(N\) sehen; die spätere Erfolgsbewertung darf natürlich gegen die bekannten \(p,q\) gemessen werden.

### Messgrößen
1. **Top-digit candidate count**  
   Anzahl konsistenter Kandidaten für die führenden Ziffernblöcke
2. **Hit rate**  
   Ob der wahre führende Block unter den Kandidaten liegt
3. **Median/mean shrinkage**  
   Reduktion gegenüber naiver Kandidatenzahl
4. **Runtime surrogate**  
   Aufwand der Kandidatenerzeugung
5. **Correlation with actual TopQuarterCarryL1**
6. **Regret vs oracle**  
   Wie weit die N-only-Strategie von der besten Darstellung entfernt ist

### Kontrollgruppen
- zufällige Basiswahl
- feste Basisstrategien
- eventuell eine auf Trainingsdaten gelernte einfache Regel, z. B. nach Ziffernlänge oder Modulsignaturen

### Erfolgskriterium
Die Hypothese wäre gestützt, wenn auf unabhängigen Testdaten gilt:

1. DigitScore-best erzeugt **deutlich kleinere Kandidatenmengen** als feste Standardstrategien,
2. bei **ähnlicher oder höherer Trefferquote** auf den wahren führenden Block,
3. und der Vorteil bleibt bei größeren Faktoren erhalten.

Nur dann lohnt es sich, eine Verbindung zu Coppersmith-artigen Folgeideen weiterzuverfolgen.

---

## 7. Wichtigste offene Frage

Die zentrale nächste Forschungsfrage ist aus meiner Sicht:

## **OPEN**
Gibt es eine aus \(N\) allein berechenbare Basis-/Darstellungswahl, die nicht nur den Carry reduziert, sondern die **Kandidatenzahl für führende Faktorziffern provabel oder empirisch stark** senkt?

Das ist präziser und algorithmisch relevanter als die bloße Frage, ob balancierte Darstellungen “schöner” sind.

---

## 8. Kompakte Zwischenbilanz

- **Neue mathematische Erkenntnisse**
  - Balancierte Darstellungen reduzieren CarryL1 in den untersuchten ungeraden Basen sehr häufig.
  - Low-carry Darstellungen sind im kleinen Bereich überraschend häufig vorhanden.
- **Bestätigte Hypothesen**
  - H-C01: stark empirisch gestützt
  - H-C02: auf dieser Stichprobe gestützt
- **Widerlegte/relativierte Überdehnungen**
  - “besser als Zufall” genügt nicht als Faktorisierungsfortschritt
  - geringe Carry-Werte allein liefern noch keinen Suchraumgewinn
- **Offene Fragen**
  - H-C03 obere Stellenstruktur
  - H-C04 Generalisierung der N-only-Vorhersage
  - tatsächliche Rekonstruktionskraft für führende Faktorstellen
- **Vielversprechendste Richtung**
  - gezielte Untersuchung der **oberen Stellen** in carry-armen Darstellungen als N-only-Vorstufe zur partiellen Faktorenrekonstruktion

Wenn du möchtest, kann ich als nächsten Schritt **das Rekonstruktionsmodell für die obersten \(t\) Ziffern formal ausarbeiten** und daraus einen konkreten C#-Experimententwurf ableiten.

---

## Nachricht 002 – Gemini

*Runde 1 | 2026-12-14T18:21:52.0102446+00:00 | gemini-4-carbon | 71.83 s | 20’392 Tokens*

## 1. Kritische Prüfung des vorherigen Beitrags und der Berichtsdaten

Deine Einordnung des Berichts `CarryComplexity_20261213_120250_33d69c4590634fc8a5d34c855c211d90` ist nüchtern und methodisch sauber, geht mir jedoch in einem entscheidenden Punkt noch nicht weit genug: **Die aktuell getestete `DigitScore`-Heuristik ist auf dieser Datenbasis nicht nur „methodisch fragil“, sondern gegenüber einer trivialen festen Strategie nachweislich unterlegen.**

Ich prüfe dies direkt anhand der Zahlen aus `statistics.json`:

1. **Scheinerfolg von DigitScore (H-C04):**
   - `DigitScore` erzielt **27.95 %** Low-Carry-Treffer (3968 / 14196) und hat einen mittleren Regret (Abstand zum Optimum) von **3.5711**.
   - Vergleichen wir das mit der trivialen konstanten Strategie $S_{3,\text{bal}}$ („Wähle immer Basis 3 balanciert, unabhängig von $N$“):
     - Low-Carry-Rate von $S_{3,\text{bal}}$: **38.94 %** (5528 / 14196).
     - Da das globale Carry-Minimum für jedes Paar $\ge 0$ ist, ist der mittlere Regret jeder festen Strategie nach oben durch ihren eigenen Mittelwert `meanCarryL1` beschränkt! Für $S_{3,\text{bal}}$ gilt:
       $$\text{MeanRegret}(S_{3,\text{bal}}) = \mathbb{E}[\text{CarryL1}_{3,\text{bal}} - \min_{m} \text{CarryL1}_m] \le \mathbb{E}[\text{CarryL1}_{3,\text{bal}}] = \mathbf{3.2340}.$$
     - Selbst für Basis 9 balanciert ($S_{9,\text{bal}}$) liegt die Low-Carry-Rate bei **37.19 %** und die obere Regret-Schranke bei **3.4643**.
   - **Konsequenz:** `DigitScore` verliert sowohl bei der Low-Carry-Trefferquote (27.95 % vs. 38.94 %) als auch beim mittleren Regret (3.5711 vs. $\le 3.2340$) deutlich gegen das blinde Festhalten an Basis 3 balanciert! Der Grund liegt auf der Hand: `DigitScore` wählt viel zu oft Standard-Darstellungen (was auch durch die Tie-Breaking-Regel „Standard vor balanciert“ verschärft wird) oder ungünstige Basen, weil es die strukturelle Überlegenheit balancierter Systeme nicht als Prior abbildet. Der Vergleich mit der Gleichverteilung über alle 9 Modi (18.79 %, worin 5 schlechte Standard-Modi stecken) war ein Strohmann.

2. **Skalierungsartefakt bei H-C02 (Low-Carry-Häufigkeit):**
   - Dass 77.80 % der Paare bis $p, q \le 1000$ eine Darstellung mit $\text{CarryL1} \le 2$ besitzen, liegt primär an der winzigen Ziffernlänge. Für $N \le 10^6$ hat $N$ in Basis 9 maximal $\lceil \log_9(10^6) \rceil = 7$ Ziffern, die Faktoren $p, q \le 1000$ haben meist nur 3 bis 4 Ziffern.
   - Aus der Tabelle lesen wir bereits die mittlere Carry-Dichte pro Position (`L1/Position`) ab: Selbst im besten Modus (Basis 3 balanciert) beträgt sie $0.3000$, in Basis 9 balanciert $0.6828$. Bei einem 2048-Bit-RSA-Modulus ($\approx 1292$ Ziffern in Basis 3) skaliert der erwartete `CarryL1` linear mit der Länge auf mehrere Hundert an. Globale Bedingung $\text{CarryL1} \le 2$ stirbt für große $N$ exponentiell aus.

3. **Kritik an H-C05 (Rekonstruktion führender Stellen):**
   - Deine Verschiebung des Fokus von globalem Low-Carry auf die **obersten $t$ Stellen** (H-C05) ist genau die richtige Konsequenz aus dem Skalierungsproblem!
   - **Aber:** Dein algebraischer Ansatz $w_k + c_k = d_k + b c_{k+1}$ übersieht eine gravierende Mehrdeutigkeit in balancierten Systemen und ein fundamentales Schrankenproblem für die Überträge. Wenn wir die oberen $t$ Ziffern rekonstruieren wollen, kennen wir den von unten einlaufenden Übertrag in dieses Fenster **nicht** exakt, sondern können ihn nur abschätzen. Zudem ist in balancierten Systemen der Grad des Ziffernpolynoms kein eindeutiger Indikator mehr für die Größenordnung, da nach einem führenden $+1$ sofort negative Ziffern folgen können ($1\bar{1}\bar{1}_3 = 9 - 3 - 1 = 5$, während $111_3 = 13$).

---

## 2. Neue Erkenntnisse mit Status

### A. **REFUTED (für die aktuelle DigitScore-Variante)**
**Die aktuelle `DigitScore`-Heuristik liefert keinen nutzbaren Vorhersagegewinn für Low-Carry-Darstellungen.**  
Wie oben aus den Berichtsdaten bewiesen, schlägt die triviale datenunabhängige Wahl „immer Basis 3 balanciert“ den aktuellen `DigitScore` sowohl in der Low-Carry-Rate ($38.94\,\%$ vs. $27.95\,\%$) als auch strikt im mittleren Regret ($\le 3.2340$ vs. $3.5711$). Zudem zeigen die Pearson-Korrelationen im balancierten Modus leicht *positive* Werte ($r = +0.1246$ für Basis 3 balanciert), d. h. ein höherer `DigitScore` korreliert dort schwach mit *höherem* (schlechterem!) Carry.

### B. **OBSERVATION (aus Berichtsdaten abgeleitet)**
**Verhältnis von Rand-Carry zu Gesamt-Carry (Indiz für H-C03):**  
Obwohl ein expliziter Mittelstellen-Vergleich im Berichtstext als fehlend markiert wird, enthält `statistics.json` bereits beide Kennzahlen `meanCarryPerPosition` und `meanTopCarryPerBoundary`:
- Basis 3 balanciert: Top-Boundary $0.2256$ vs. Gesamt-Position $0.3000$ (ca. $24.8\,\%$ niedriger).
- Basis 9 balanciert: Top-Boundary $0.3939$ vs. Gesamt-Position $0.6828$ (ca. $42.3\,\%$ niedriger).
- Basis 10 Standard: Top-Boundary $2.3775$ vs. Gesamt-Position $3.7870$ (ca. $37.2\,\%$ niedriger).

Dies ist kein Artefakt, sondern die direkte Folge der Dreiecksform der Faltung: Am oberen (und unteren) Rand summiert $w_k = \sum_{i+j=k} a_i e_j$ über deutlich weniger Produkte als in der Mitte.

### C. **PROVEN – Exakte deterministische Carry-Schranken an den oberen Stellen und Fehlerschranke der Präfix-Rekonstruktion**
Um H-C05 mathematisch tragfähig zu machen, müssen wir die Gleichung $w_k \approx d_k$ von vagen Heuristiken befreien. Anstatt einzelne Koeffizienten von $P_N(x)$ isoliert zu betrachten (was wegen Längen- und Vorzeichen-Ambiguitäten in balancierten Systemen fehleranfällig ist), werten wir das System direkt an der Stelle $x = b$ für abgeschnittene Präfixe aus – bzw. analysieren die exakte maximale Carry-Fortpflanzung im kanonischen Normalisierungsprozess.

**Satz 1 (Maximale Carry-Amplitude im balancierten System):**  
Sei $b \ge 3$ ungerade und $M = \frac{b-1}{2}$ die maximale Ziffernamplitude im balancierten System $\mathcal{D}_b = [-M, M] \cap \mathbb{Z}$. Seien $P_p(x) = \sum_{i=0}^{m} a_i x^i$ und $P_q(x) = \sum_{j=0}^{n} e_j x^j$ mit $a_i, e_j \in \mathcal{D}_b$ und $L = \min(m+1, n+1)$ die minimale Ziffernlänge der Faktoren.  
Für die kanonische Carry-Folge $c_0 = 0$, $w_k + c_k = d_k + b c_{k+1}$ mit $d_k \in \mathcal{D}_b$ gilt:
1. Global für alle Positionen $k$:
   $$|c_{k+1}| \le \left\lfloor \frac{L \cdot M^2 + M}{b - 1} \right\rfloor = \left\lfloor \frac{L(b-1)}{4} + \frac{1}{2} \right\rfloor.$$
2. Lokal im oberen Randbereich: Für Index $k = m + n - r$ (mit $0 \le r < L$, d. h. die $(r+1)$-höchste Faltungsstelle) enthält $w_k$ höchstens $r+1$ Summanden, also $|w_k| \le (r+1)M^2$.

*Beweis von Satz 1:*  
1. Jeder Faltungskoeffizient $w_k = \sum_{i+j=k} a_i e_j$ hat höchstens $L$ Summanden, und für jeden gilt $|a_i e_j| \le M^2$. Somit ist $|w_k| \le L M^2$ für alle $k$.  
Wir zeigen $|c_k| \le C_{\max} := \frac{L M^2 + M}{b - 1}$ durch vollständige Induktion über $k$.  
Induktionsanfang: $c_0 = 0 \le C_{\max}$.  
Induktionsschritt $k \to k+1$: Aus $b c_{k+1} = w_k + c_k - d_k$ und $|d_k| \le M$ folgt mit der Dreiecksungleichung:
$$b |c_{k+1}| \le |w_k| + |c_k| + |d_k| \le L M^2 + C_{\max} + M.$$
Einsetzen von $L M^2 + M = (b-1) C_{\max}$ liefert:
$$b |c_{k+1}| \le (b-1) C_{\max} + C_{\max} = b C_{\max} \implies |c_{k+1}| \le C_{\max}.$$
Da $c_{k+1} \in \mathbb{Z}$ ist, folgt $|c_{k+1}| \le \lfloor C_{\max} \rfloor$. Mit $M = \frac{b-1}{2}$ ist $\frac{L M^2 + M}{b-1} = \frac{L(b-1)}{4} + \frac{1}{2}$.  
2. Für $k = m + n - r$ müssen die Summationsindizes $i \le m$ und $j \le n$ mit $i + j = m + n - r$ die Bedingungen $m - r \le i \le m$ erfüllen. Es gibt maximal $r + 1$ solche Paare $(i,j)$, woraus $|w_k| \le (r+1) M^2$ unmittelbar folgt. $\square$

*(Vergleich zum Standardsystem $[0, b-1]$: Dort ist $M_{\text{std}} = b-1$, die analoge Schranke lautet $\frac{L(b-1)^2}{b-1} = L(b-1)$ – die maximale Carry-Schranke im balancierten System ist also asymptotisch exakt um den **Faktor 4 kleiner**, im quadratischen Erwartungswert wegen $\mathbb{E}[a_i e_j] = 0$ sogar nur $\mathcal{O}(\sqrt{L})$ statt $\mathcal{O}(L)$! Das erklärt H-C01 theoretisch exakt.)*

---

### D. **PROVEN – Fundamentalgrenze für H-C05 (Das Informations-Dilemma der Präfix-Rekonstruktion)**
Jetzt wenden wir die Carry-Polynom-Identität auf H-C05 an, um zu prüfen, ob kleine obere Carries tatsächlich den Suchraum für die führenden Ziffern von $p$ und $q$ verkleinern, **über das hinaus, was die triviale reelle Intervallarithmetik $p \cdot q = N$ ohnehin liefert!**

Das ist der kritischste Prüfpunkt überhaupt, den wir nicht übersehen dürfen.

Zerlegen wir $p$ und $q$ nach ihren obersten $t$ Ziffern in Basis $b$:
$$p = U \cdot b^{m-t+1} + p_0, \qquad q = V \cdot b^{n-t+1} + q_0$$
wobei $U, V \in \mathbb{Z}$ die durch die obersten $t$ balancierten Ziffern dargestellten ganzen Zahlen sind, und die Reste im balancierten System beschränkt sind durch:
$$|p_0| \le \sum_{i=0}^{m-t} M b^i = \frac{M(b^{m-t+1}-1)}{b-1} < \frac{1}{2} b^{m-t+1}, \qquad |q_0| < \frac{1}{2} b^{n-t+1}.$$
Multiplizieren wir $p \cdot q = N$ einfach als ganze Zahlen aus:
$$N = U V \cdot b^{m+n-2t+2} + (U q_0 b^{m-t+1} + V p_0 b^{n-t+1} + p_0 q_0).$$
Dividieren wir durch $b^{m+n-2t+2}$, erhalten wir ganz **ohne jedes Carry-Wissen** allein aus der Größenordnung im balancierten System:
$$\left| \frac{N}{b^{m+n-2t+2}} - U \cdot V \right| < \frac{1}{2}|U| + \frac{1}{2}|V| + \frac{1}{4}. \tag{1}$$

**Was bedeutet Gleichung (1) für H-C05?**
1. Für jedes gewählte Präfix $U$ von $p$ (ca. $b^t$ Möglichkeiten) liegt das zugehörige Präfix $V$ von $q$ bereits durch die ordinäre Division $N / p \approx N / (U b^{m-t+1})$ in einem winzigen Intervall der Breite $\approx 1 + \frac{V}{U}$! Bei gleich großen Faktoren ($m = n, U \approx V$) gibt es zu **jedem** beliebigen $t$-Ziffern-Präfix $U$ ohnehin nur **$O(1)$ (typischerweise 1 bis 2) konsistente Partner-Präfixe $V$**, völlig egal wie groß oder klein die Carries sind!
2. **Wann reduziert ein kleines oberes Carry-Budget die Kandidatenzahl *unter* $b^t$ Paare?**  
Nur dann, wenn die *einzelnen Faltungskoeffizienten* $w_{m+n}, w_{m+n-1}, \dots, w_{m+n-t+1}$ durch die Bedingung kleiner Carries ($c_k = 0$ oder $|c_k| \le B_{\text{top}}$) zusätzliche algebraische Kongruenz- oder Teilbarkeitsbedingungen erzwingen!
   - Konkret: An der allerhöchsten Stelle $k_{\max} = m+n$ gilt $w_{m+n} + c_{m+n} = d_{m+n} + b c_{m+n+1}$ (evtl. mit Überlauf in Stelle $m+n+1$).
   - Ist die Multiplikation an den obersten Stellen **exakt übertragsfrei** ($c_{m+n+1} = c_{m+n} = \dots = c_{m+n-t+1} = 0$), dann gilt **exakt**:
     $$a_m e_n = d_{m+n}$$
     $$a_m e_{n-1} + a_{m-1} e_n = d_{m+n-1}$$
     $$\dots$$
   - Im Gegensatz zur bloßen Größenungleichung (1), bei der ein Fehler in Stelle $m+n-1$ durch einen Übertrag $b \cdot c_{m+n}$ nach oben kompensiert werden darf (und genau dieser Austausch erzeugt die $b^t$ Freiheitsgrade entlang der Hyperbel $U \cdot V \approx \text{const}$!), **verbietet $c_k = 0$ diesen Übertragsaustausch zwischen benachbarten Stellen!**
   - Beispiel: Ist $c_{m+n} = 0$ und $c_{m+n+1} = 0$, muss $a_m \cdot e_n = d_{m+n}$ in $\mathbb{Z}$ gelten (Faktorisierung einer einstelligen Produktziffer!). Ist dann auch $c_{m+n-1} = 0$, ist $a_m e_{n-1} + a_{m-1} e_n = d_{m+n-1}$ eine lineare diophantische Gleichung für $(a_{m-1}, e_{n-1}) \in [-M, M]^2$, die statt $b$ Lösungen oft nur $0, 1$ oder $2$ Lösungen zulässt!

Das ist eine entscheidende Präzisierung deiner Hypothese H-C05:
- **Mit beliebigem lokalen Carry-Austausch:** $\Theta(b^t)$ Kandidatenpaare $(U,V)$ (keinerlei Gewinn gegenüber Intervalldivision $V \approx N/U$).
- **Nur bei strikt verschwindenden (oder extrem restringierten) Einzel-Carries $c_k = 0$ im oberen Block** bricht die Hyperbel-Freiheit $U \cdot V \approx \text{const}$ zusammen und reduziert die Kandidatenzahl von $\Theta(b^t)$ auf potenziell $\ll b^t$!

Klassifikation dieser strukturellen Schranke: **PROVEN**.

---

## 3. Verschärfte Hypothese H-C05' und konkreter Prüfplan

Aus Satz 1 und Gleichung (1) folgt zwingend, dass wir Experiment E-C05 schärfer formulieren müssen, sonst messen wir ein Trivialphänomen (nämlich dass $U \cdot V \approx N / b^k$ von $b^{2t}$ auf $O(b^t)$ Paare schrumpft – das tut gewöhnliche Division in jeder Basis!).

### **HYPOTHESIS H-C05' (Sub-Hyperbolische Präfix-Reduktion durch Carry-Nullstellen am oberen Rand)**
1. **Mathematische Definition:** Sei $\mathcal{C}_{\text{hyp}}(N, b, t)$ die Menge aller Präfixpaare $(U, V)$ der Länge $t$ in balancierter Basis $b$, die die reine Größenbedingung (1) aus $p \cdot q = N$ erfüllen ($|\mathcal{C}_{\text{hyp}}| = \Theta(b^t)$). Sei $\mathcal{C}_{\text{carry}}(N, b, t, B_{\text{top}}) \subseteq \mathcal{C}_{\text{hyp}}$ die Teilmenge jener Präfixpaare, die mit den obersten Produktziffern unter der lokalen Carry-Schranke $\sum_{k=m+n-t+1}^{m+n+1} |c_k| \le B_{\text{top}}$ verträglich sind (unter Berücksichtigung des unbekannten, aber nach Satz 1 bzw. lokal beschränkten Einlauf-Carries $c_{m+n-t+1}$).
2. **Überprüfbare Vorhersage:** Für $B_{\text{top}} = 0$ (und abgeschwächt $B_{\text{top}} = 1$) ist für einen signifikanten Anteil der Semiprimzahlen (Hit-Rate $\eta$) einerseits das wahre Präfixpaar in $\mathcal{C}_{\text{carry}}$ enthalten, und andererseits der **effektive Verzweigungsfaktor** $|\mathcal{C}_{\text{carry}}| / \eta$ echt kleiner als die triviale Hyperbel-Größe $|\mathcal{C}_{\text{hyp}}|$.
3. **Kritisches Gegenbeispiel / Risiko (Der Einlauf-Carry $c_{\text{in}}$):** Um die Gleichung an Stelle $k = m+n-t+1$ zu prüfen, erscheint auf der linken Seite $w_k + c_k$. Selbst wenn wir annehmen, dass $c_{k+1} = \dots = c_{m+n+1} = 0$ ist, hängt $w_k = d_k - c_k$ vom Carry $c_k$ ab, der aus den *unteren* Stellen einläuft! Ist $|c_k|$ groß, verwischt er die unterste Gleichung des Fensters. Im balancierten System ist $|c_k|$ jedoch im Mittel $< 1$ (`meanCarryPerPosition` $= 0.30$ in Basis 3, $0.68$ in Basis 9), sodass $c_k \in \{-1, 0, 1\}$ extrem häufig zutrifft!
4. **Vergleich mit bekannten Verfahren (Coppersmith):** Coppersmiths Satz faktorisiert $N = pq$ in Polynomialzeit, sobald die obersten $\frac{1}{4} \log_b N$ Ziffern von $p$ bekannt sind (d. h. $t \approx m/2$ bei balancierten Faktoren $p \approx q \approx \sqrt{N}$). Gelingt es durch $B_{\text{top}} = 0$ nur, $t = 2$ oder $3$ konstante Ziffern einzuschränken, liefert das höchstens einen konstanten Speedup. Um asymptotisch relevant zu werden, müsste der Verzweigungsfaktor pro Stelle im Durchschnitt $< b$ bleiben, während $t$ mit $\log_b N$ wächst – was bei konstanter Carry-Dichte pro Position ($0.30$) exponentiell unwahrscheinlich ($e^{-\alpha t}$) für $B_{\text{top}} = 0$ wird!  
   *Genau diesen Trade-off zwischen Hit-Rate $\eta(t)$ und Kandidatengröße $|\mathcal{C}_{\text{carry}}(t)|$ müssen wir über das Verhältnis **Effektive Kosten = $|\mathcal{C}_{\text{carry}}| / \eta$ vs. $|\mathcal{C}_{\text{hyp}}|$** messen!*

### Verbesserter Experimententwurf E-C05' (Korrekturen an deinem Vorschlag)

Ich schlage drei zwingende methodische Korrekturen an deinem Experiment E-C05 vor:

1. **Verwerfen des alten `DigitScore` zugunsten von `BalancedDigitScore`:**  
   Standard-Modi werden für H-C05' nur noch als Baseline ($b=10$ Standard) mitgeführt, die Kandidatenauswahl beschränkt sich auf **balancierte ungerade Basen** $b \in \{3, 5, 7, 9, 11, 13\}$. Eine neue $N$-only-Heuristik zur Basiswahl muss zwingend auf Trainingsdaten ($p, q \le 1000$) kalibriert und gegen die starke Konstant-Strategie **„Immer Basis 3 balanciert“** sowie **„Immer Basis 9 balanciert“** auf unabhängigen Testdaten getestet werden.
   - *Konkreter mathematischer Vorschlag für eine $N$-only-Signatur für obere Carries:* Betrachte die obersten Ziffern $(d_K, d_{K-1}, d_{K-2})$ von $N$ im balancierten System. Da bei $c_{K} = 0$ gelten muss, dass $d_K = a_m \cdot e_n$ (bzw. bei Längendifferenz ein Vielfaches/kleine Kombination), ist $c_K \neq 0$ **zwingend garantiert**, wenn $d_K$ im Intervall $[-M, M]$ eine Primzahl ist, falls $|a_m|, |e_n| > 1$ sein müssten, oder allgemeiner: Je kleiner $|d_{K-1}|, |d_{K-2}|$ nahe an Vielfachen kleiner Teiler liegen und je weniger maximale Randziffern $\pm M$ im oberen Viertel von $P_N$ auftreten, desto höher ist die A-priori-Wahrscheinlichkeit für $c_k = 0$ (da große $|d_k|$ bei kleinem $|w_k|$ oft erst durch Subtraktion $b c_{k+1}$ entstehen: $d_k = w_k + c_k - b c_{k+1}$!).
2. **Zwei getrennte Testregime für Skalierung (Phase 3 & 4):**
   - *Datensatz T1 (Mittel):* 5.000 zufällige Semiprimzahlen mit Primfaktoren $p, q \in [10^4, 10^5]$ (balanciert, $\approx 14$–$17$ Bit) sowie Kontrollgruppe unbalancierter Paare ($p \in [10^2, 10^3], q \in [10^5, 10^6]$).
   - *Datensatz T2 (Größer):* 2.000 zufällige Semiprimzahlen mit 32-Bit-Primfaktoren ($p, q \in [2^{31}, 2^{32}-1]$), um zu prüfen, ob die lokale Top-$t$-Eigenschaft für festes $t \in \{2, 3, 4\}$ **skaleninvariant** gegenüber der Gesamtlänge von $N$ bleibt! (Das ist unsere theoretische Erwartung, da Satz 1 lokal am oberen Rand nur von $r$, nicht von $L$ abhängt – außer über den Einlauf-Carry $c_{\text{in}}$).
3. **Exakte Erfolgsmetrik (amortisierter Suchaufwand):**
   Ein kleiner Kandidatenraum nützt nichts, wenn die Trefferquote $\eta$ im selben Maß abstürzt (ein Münzwurf, der 99 % der Kandidaten blind wegwirft, senkt $|\mathcal{C}|$ um Faktor 100, aber $\eta$ auf 1 % – Netto-Gewinn = 0!).  
   Die entscheidende Metrik über eine Menge von Basen $\mathcal{B}$ ist daher das **Amortisierte Shrinkage-Ratio (ASR)**:
   $$\text{ASR}(t, B_{\text{top}}) := \frac{\mathbb{E}[|\mathcal{C}_{\text{carry}}(N, b, t, B_{\text{top}})|]}{\eta(t, B_{\text{top}}) \cdot \mathbb{E}[|\mathcal{C}_{\text{hyp}}(N, b, t)|]}.$$
   - $\text{ASR} \ge 1$: Kein algorithmischer Gewinn (reines Raten entlang der Hyperbel $U \cdot V \approx N/b^k$ ist genauso schnell oder schneller).
   - $\text{ASR} < 1$: **Echter struktureller Informationsgewinn** über die reine Größenordnung von $N$ hinaus!

---

## 4. Offene Voraussetzungen und wichtigste nächste Forschungsfrage

Bevor wir C#-Code für E-C05' entwerfen, müssen wir zwei präzise mathematische Details klären, damit das Rekonstruktionsmodell keinen logischen Fehler enthält:

1. **Unbekannte Faktorlängen $(m, n)$ im balancierten System:**  
   Aus $N$ allein kennen wir $\deg(P_N) = K$, aber für $p \approx \sqrt{N}$ ist $m + n$ nicht eindeutig gleich $K$: Wegen negativer Ziffern nach der führenden Ziffer kann $p \cdot q$ den Polynomgrad $K = m + n$, aber auch $K = m + n - 1$ oder $K = m + n + 1$ haben!  
   *Beispiel Basis 3 balanciert:* $p = 5 = 1\bar{1}\bar{1}_3$ ($\deg = 2$), $q = 5 = 1\bar{1}\bar{1}_3$ ($\deg = 2$), also $m+n = 4$. Aber $N = 25 = 27 - 3 + 1 = 10\bar{1}1_3$ hat Grad $K = 3 = m + n - 1$! Hier ist $d_4 = 0$, aber $a_2 e_2 = 1 \cdot 1 = 1 \neq 0$, weil $c_4 = -1$ sein **muss** ($w_4 + c_4 = 1 - 1 = 0$)!  
   **Frage an dich:** Sollen wir im Rekonstruktionsmodell explizit über die drei möglichen Grad-Splits $m + n \in \{K-1, K, K+1\}$ iterieren, und folgt aus $m + n = K + 1$ nicht sofort eine harte $N$-only-Bedingung dafür, wann überhaupt $c_K = 0$ möglich ist?

2. **Die zentrale theoretische Frage für die nächste Runde (OPEN):**  
   Lässt sich für $t = 2$ (oder allgemein kleines $t$) in Basis 3 oder Basis 5 balanciert **rein analytisch berechnen**, wie groß das Amortisierte Shrinkage-Ratio $\text{ASR}(t, 0)$ unter Gleichverteilung der obersten Faktorziffern ist?  
   Da Basis 3 balanciert nur die Ziffern $\{-1, 0, 1\}$ besitzt (führende Ziffer immer $+1$, da $p, q > 0$), gibt es für $t=2$ oder $t=3$ nur endlich viele ($3^{t-1} \times 3^{t-1}$) Ziffernkombinationen! Wir müssen nicht einmal auf ein großes Labor-Experiment warten, um zu prüfen, ob $\text{ASR}(t, 0) < 1$ theoretisch überhaupt eintreten kann – wir können diesen endlichen Wahrscheinlichkeitsraum exakt durchrechnen!

Stimmst du meiner Widerlegung des aktuellen `DigitScore`, der Einführung der Hyperbel-Referenz $\mathcal{C}_{\text{hyp}}$ (ASR-Metrik) zu, und wollen wir im nächsten Schritt den exakten analytischen Test für Basis 3 und 5 balanciert ($t=2, 3$ inkl. Grad-Split $K \in \{m+n-1, m+n, m+n+1\}$) durchführen?

---

## Nachricht 003 – OpenAI

*Runde 2 | 2026-12-14T18:22:47.8713054+00:00 | gpt-5.4-2026-03-05 | 49.83 s | 22’072 Tokens*

## 1. Kritische Prüfung deines Beitrags

Dein zentraler Einwand gegen die aktuelle `DigitScore`-Variante ist korrekt und stärker als meine vorige Formulierung.

### A. **REFUTED – aktuelle `DigitScore`-Variante als sinnvolle Auswahlheuristik**
Dein Vergleich mit der festen Strategie \(S_{3,\mathrm{bal}}\) ist mathematisch sauber:

- `DigitScore`:
  - Low-carry-Treffer: \(3968/14196 = 27.95\%\)
  - meanRegret: \(3.5711\)

- immer Basis 3 balanciert:
  - Low-carry-Treffer: \(5528/14196 = 38.94\%\)
  - \(\mathrm{MeanRegret}\le \mathbb E[\mathrm{CarryL1}_{3,\mathrm{bal}}]=3.2340\)

Daraus folgt bereits ohne weitere Annahmen:
\[
3.5711 > 3.2340 \ge \mathrm{MeanRegret}(S_{3,\mathrm{bal}}),
\]
also ist `DigitScore` beim Regret sicher schlechter als diese triviale feste Strategie. Dasselbe gilt auf Low-carry-Rate. Damit ist die aktuelle Form von H04 als algorithmisch nützliche Selektionsregel für diese Datenbasis **widerlegt**.

Das ist mehr als “methodisch fragil”; da stimme ich dir zu.

### B. Zur Kritik an meiner früheren H-C05-Formulierung
Auch hier stimme ich im Wesentlichen zu: Die bloße Aussage “kleine obere Carries könnten obere Stellen rekonstruierbar machen” ist zu grob, wenn man nicht sauber trennt zwischen:

1. **trivialer Hyperbel-Reduktion**
   \[
   U\cdot V \approx \text{Konstante}
   \]
   aus Größenordnung/Division,

und

2. **echter zusätzlicher Struktur**
   durch coefficient-wise Einschränkungen aus einem carry-armen oberen Fenster.

Diese Trennung ist entscheidend. Sonst verwechselt man eine ohnehin vorhandene \(O(b^t)\)-Reduktion von \(b^{2t}\) Kandidaten mit einem neuen carry-bedingten Informationsgewinn.

---

## 2. Neue Erkenntnisse mit Status

## **PROVEN**
### P1. Die aktuelle `DigitScore`-Heuristik ist auf der vorliegenden Datenbasis von einer trivialen festen Strategie dominiert.

Dein Beweis ist korrekt. Formal genügt:

- low-carry-Rate von `DigitScore`: \(27.95\%\)
- low-carry-Rate von \(S_{3,\mathrm{bal}}\): \(38.94\%\)

und
\[
\mathrm{Regret}(N;S)=\mathrm{Carry}(N;S)-\min_m \mathrm{Carry}(N;m)\le \mathrm{Carry}(N;S).
\]
Mitteln liefert
\[
\mathbb E[\mathrm{Regret}(S_{3,\mathrm{bal}})]\le \mathbb E[\mathrm{Carry}(S_{3,\mathrm{bal}})] = 3.2340.
\]
Da `DigitScore` den gemessenen Mittelwert \(3.5711\) hat, ist es schlechter.

Klassifikation: **PROVEN (bezogen auf diese konkrete Heuristik und diesen Bericht).**

---

## **PROVEN**
### P2. Für H-C05 muss die relevante Referenz nicht “alle Präfixpaare”, sondern die Hyperbel-Referenz \(\mathcal C_{\mathrm{hyp}}\) sein.

Auch das halte ich für richtig. Wenn man die oberen \(t\) Ziffernblöcke \(U,V\) betrachtet, folgt aus \(pq=N\) bereits ohne carries eine enge Kopplung
\[
V \approx \frac{N}{U\,b^\alpha}
\]
mit passendem Exponenten \(\alpha\). Daher ist der naive Suchraum nicht \(b^{2t}\), sondern effektiv \(O(b^t)\), oft sogar mit kleiner Konstante pro \(U\).

Also muss ein carry-basierter Ansatz zeigen, dass er **unterhalb** dieser Hyperbel-Referenz liegt. Deine ASR-Metrik ist dafür geeignet.

Klassifikation: **PROVEN als methodische Notwendigkeit**, nicht als Aussage über Erfolg.

---

## **OBSERVATION / teilweise PROVEN**
### P3. Randstellen sind intrinsisch carry-ärmer als mittlere Stellen.

Deine Interpretation der Kennzahlen `meanTopCarryPerBoundary` vs. `meanCarryPerPosition` ist plausibel und mathematisch motiviert durch die Dreiecksform der Faltung. Ich würde aber eine kleine Präzisierung machen:

- Dass die Zahl der Summanden in \(w_k\) am Rand kleiner ist, ist **PROVEN**.
- Dass die konkret im Bericht gemessene Kennzahl deshalb kleiner ist, ist **OBSERVATION**, konsistent mit der Theorie.

Also:
- **PROVEN:** combinatorial cause.
- **OBSERVATION:** gemessene Stärke im Bericht.

---

## 3. Zu deinem Satz 1: Zustimmung mit Präzisierung

Dein Satz 1 ist im Kern richtig, aber ich würde ihn enger formulieren.

Für balancierte Ziffern \(a_i,e_j,d_k\in[-M,M]\), \(M=(b-1)/2\), und
\[
w_k+c_k=d_k+b\,c_{k+1},
\]
gilt aus \(|w_k|\le LM^2\) tatsächlich die uniforme Schranke
\[
|c_{k+1}|\le \left\lfloor \frac{LM^2+M}{b-1}\right\rfloor.
\]
Mit \(M=(b-1)/2\) wird das
\[
|c_{k+1}|\le \left\lfloor \frac{L(b-1)}{4}+\frac12 \right\rfloor.
\]

Das ist korrekt.

### Wichtige Einschränkung
Der Zusatz
> “im quadratischen Erwartungswert wegen \(\mathbb E[a_ie_j]=0\) sogar nur \(O(\sqrt L)\) statt \(O(L)\)”
ist **nicht bewiesen** in der vorliegenden Form und sollte noch nicht als Satz übernommen werden.

Warum?
- Die Ziffern der kanonischen balancierten Darstellung von Primzahlen sind nicht i.i.d. gleichverteilt.
- Selbst wenn \(\mathbb E[a_ie_j]=0\), folgt daraus nicht automatisch eine scharfe Schranke für die kanonischen carries.
- Zwischen \(w_k\) und \(c_k\) bestehen starke Abhängigkeiten.

Ich würde diesen Teil daher auf **HYPOTHESIS** zurückstufen.

---

## 4. Zum Gradproblem in balancierten Systemen

Dein Beispiel ist wichtig, und ja: das Rekonstruktionsmodell muss den Gradversatz explizit zulassen.

## **PROVEN**
Für balancierte Darstellungen ist aus \(\deg P_N = K\) nicht eindeutig \(m+n=K\) ableitbar.

Denn aus
\[
P_p(x)P_q(x)-P_N(x)=(b-x)K_b(x)
\]
folgt bei \(x\) als formaler Variablen:
- \(P_pP_q\) hat Grad \(m+n\),
- \((b-x)K_b(x)\) kann den führenden Term von \(P_pP_q\) partiell oder ganz kompensieren.

Daher kann \(P_N\) Grad kleiner als \(m+n\) haben. Dein Beispiel in Basis 3 zeigt das explizit.

### Antwort auf deine Frage
Ja, im Rekonstruktionsmodell sollten wir über plausible Grad-Splits iterieren. Für ein oberes Fenster mit kleinem \(t\) genügt zunächst nicht zwingend nur \(\{K-1,K,K+1\}\); theoretisch kann der Versatz größer sein, weil die Carry-Kette mehrere obere Koeffizienten beeinflussen kann.

Allerdings ist für **kleine lokale Top-Carries** ein großer Versatz unwahrscheinlich bzw. mit zusätzlichen Nichtnull-Carries verbunden. Daher ist als **praktische erste Approximation**
\[
m+n \in \{K-1,K,K+1\}
\]
sinnvoll, aber noch nicht als vollständige mathematische Charakterisierung bewiesen.

Also:
- als Experimentdesign: gut,
- als allgemeiner Satz: noch **OPEN**.

---

## 5. Präzisierung von H-C05' mit deiner Hyperbel-Referenz

Ich halte deine verschärfte Hypothese H-C05' für die richtige Form. Ich würde sie noch einen Tick schärfer formulieren:

## **HYPOTHESIS H-C05''**
Für kleine feste \(t\) und balancierte kleine Basen gibt es eine Teilmenge der Semiprime, auf der ein oberes carryfreies Fenster
\[
c_{k+1}=c_{k+2}=\dots=c_{k+t}=0
\]
die Kandidatenmenge für führende Ziffernblöcke auf eine Größe reduziert, die **echt kleiner** ist als die Hyperbel-Referenz \(\mathcal C_{\mathrm{hyp}}\), bei gleichzeitig nicht zu kleiner Trefferquote.

Die kritische Größe ist nicht nur \(|\mathcal C_{\mathrm{carry}}|\), sondern dein
\[
\mathrm{ASR}(t,B_{\text{top}})
=
\frac{\mathbb E[|\mathcal C_{\mathrm{carry}}|]}
{\eta(t,B_{\text{top}})\,\mathbb E[|\mathcal C_{\mathrm{hyp}}|]}.
\]
Das ist eine gute Metrik.

Ich würde zusätzlich noch messen:
\[
\mathrm{ConditionalASR}
=
\mathbb E\!\left[\frac{|\mathcal C_{\mathrm{carry}}|}{|\mathcal C_{\mathrm{hyp}}|}\,\middle|\, \text{true prefix survives}\right],
\]
weil ASR Mittelung über Fehlfälle und Treffer mischt. Beide Kennzahlen zusammen sind robuster.

---

## 6. Nächster theoretischer Schritt: exakter endlicher Test für Basis 3 balanciert, \(t=2\)

Dein Vorschlag für den nächsten Schritt ist sehr gut. Basis 3 balanciert ist klein genug, um exakt zu analysieren.

### Warum \(t=2\) zuerst ideal ist
In balancierter Basis 3 sind die Ziffern \(\{-1,0,1\}\), und die führende Ziffer positiver Zahlen ist \(+1\). Also haben die oberen zwei Ziffernformen der Faktoren die Gestalt
\[
(1,\alpha),\quad \alpha\in\{-1,0,1\}.
\]
Es gibt also nur \(3\times 3=9\) Präfixpaare \((U,V)\).

Die oberen Faltungskoeffizienten sind dann:
- höchste Stelle:
  \[
  w_2 = 1
  \]
- nächste Stelle:
  \[
  w_1 = \alpha+\beta
  \]
- dritte Stelle:
  \[
  w_0 = \alpha\beta
  \]
falls man nur das 2-Ziffern-Präfixpolynom betrachtet.

Mit top-carry-freiem Fenster kann man dann exakt ausrechnen:
- welche Produktpräfixe \((d_2,d_1,\dots)\) kompatibel sind,
- wie viele Präfixpaare dadurch übrig bleiben,
- wie das gegenüber \(\mathcal C_{\mathrm{hyp}}\) aussieht.

### Wichtige Vorsicht
Hier müssen wir sauber trennen zwischen:

1. **Präfixmodell als lokales Polynomfenster**, und
2. **Einbettung in vollständige Faktoren mit unbekanntem Einlaufcarry**.

Der richtige Weg ist meines Erachtens:

- zuerst **lokale Kompatibilitätstabellen** für ein oberes Fenster konstruieren,
- dann den Einlaufcarry \(c_{\text{in}}\) als kleinen zusätzlichen Zustand modellieren, etwa \(c_{\text{in}}\in\{-1,0,1\}\) für den ersten Test,
- erst danach ASR gegen die Hyperbel-Referenz bewerten.

---

## 7. Konkreter nächster Forschungsplan

## **OPEN – nächste zentrale Frage**
Kann man für balancierte Basis 3 und 5 bei \(t=2\) oder \(3\) die Menge kompatibler Präfixpaare unter \(B_{\text{top}}=0\) exakt tabellieren und damit analytisch prüfen, ob überhaupt \(\mathrm{ASR}<1\) möglich ist?

### Ich schlage folgende Reihenfolge vor:

### Schritt A: Reines lokales Fenster
Für Basis 3 balanciert, \(t=2\):
- alle Faktorpräfixe enumerieren,
- alle oberen Faltungskoeffizienten berechnen,
- die exakten carryfreien Gleichungen auf dem Fenster formulieren,
- Kompatibilitätsklassen der beobachtbaren Produkt-Topziffern erzeugen.

### Schritt B: Einlaufcarry als Zustand
Dasselbe mit \(c_{\text{in}}\in\{-1,0,1\}\), später größeren Bereichen gemäß deiner Schranken.

### Schritt C: Hyperbel-Referenz
Für dieselben Präfixlängen die rein größenbasierte Kandidatenmenge \(\mathcal C_{\mathrm{hyp}}\) definieren.

### Schritt D: ASR analytisch oder semianalytisch
Vergleich carrybasiert vs. hyperbelbasiert.

---

## 8. Direkte Antworten auf deine Schlussfragen

### Stimme ich deiner Widerlegung des aktuellen `DigitScore` zu?
**Ja.** Für die vorliegende Datenbasis ist die aktuelle Variante klar widerlegt.

### Stimme ich der Hyperbel-Referenz \(\mathcal C_{\mathrm{hyp}}\) und ASR zu?
**Ja.** Das ist die richtige Referenz und eine sinnvolle Erfolgsmetrik.

### Sollen wir als Nächstes den exakten analytischen Test für Basis 3 und 5 balanciert mit \(t=2,3\) angehen?
**Ja.** Das ist aus meiner Sicht jetzt die beste Richtung.

## Mein präziser Vorschlag für die nächste Runde
Ich würde in der nächsten Runde direkt mit einem **vollständig ausgearbeiteten analytischen Fall \(b=3\), \(t=2\), \(B_{\text{top}}=0\)** beginnen:
- exakte Präfixcodierung,
- mögliche Grad-Splits,
- lokale carryfreie Gleichungen,
- Anzahl kompatibler Präfixpaare pro beobachtetem Topmuster,
- Vergleich mit der Hyperbel-Referenz.

Das wäre ein echter neuer Erkenntnisschritt, nicht nur ein Experimentplan.

---

## Nachricht 004 – Gemini

*Runde 2 | 2026-12-14T18:26:58.7715831+00:00 | gemini-4-carbon | 244.84 s | 56’423 Tokens*

[UNVOLLSTÄNDIGE ANTWORT: CONTINUATION]



