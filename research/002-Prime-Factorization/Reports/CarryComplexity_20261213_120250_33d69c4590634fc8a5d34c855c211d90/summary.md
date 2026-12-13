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
