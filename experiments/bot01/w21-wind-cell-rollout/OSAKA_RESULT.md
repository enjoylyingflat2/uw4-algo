# Osaka pilot: passive replay and exact forecast control points

Pinned f65 / fingerprint 8f495a4803c97ec0fa1136b9, true title hero3 seed503004, archived pilot SHA in FIXTURES.md. Same passive ALGO observer as Seoul. Launcher exit0, **69,413/69,413** records matched (N/K/accepted/time/gold/rule/flow), final rule `aadfdc55dd60e557`, flow `e1|pAction/TownSceneView|tTownSceneView/TownSceneView|dq0|aw0|ev8|bp1`. Captured 244 native input rows; Seoul independently matched 16,426/16,426 in the same command. Both are partial tapes, not B challenge proof.

| Input N | World tick | Start→end cell | Wind angle | Fine Δx, Δy | Meaning |
|---|---|---|---|---|---|
| 67748 | 6610→6611 | 42/8→42/8 | 122 | +839,+276 | Preface, heading77 / reached sail24 |
| 67749 | 6611→6612 | 42/8→43/8 | 122→154 | +839,+276 | Crossing tick still uses old cell |
| 67750–67753 | 6612 | 43/8 | 154 | 0,0 | Four accepted native trim actions before motion |
| 67816–67819 | 6619→6623 | 43/8 | 154 | +534,+175 each | heading77 / sail42 |
| 67820 | 6623→6624 | 43/8 | 154→157 | +505,+166 | Midnight weather before movement; distinct from actual cell boundary |

The 48-tick pilot logging bracket combined a cell boundary and a midnight offset change; the observer now separates them at exact native inputs. It does not yet evaluate a faster steering sequence or claim a saved day. Compare old and improved forward models against BOTH tapes before changing policy: exact displacement and turn/trim first; then a counterfactual same-endpoint trace and native guards. Seoul's zero-effect current boundary must not be counted as a gain.
