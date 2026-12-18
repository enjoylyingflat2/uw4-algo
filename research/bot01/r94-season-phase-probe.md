# R94 existing route: native seasonal phase audit

Pinned Calendar uses 365 days. Climate layer 1 begins at day-of-year 181 (zero-based) and changes back at next Jan 1. Wind direction daily random drift is clamped 0..20; gust is 0..1. Current tables do not switch season. Existing SailEngine caches ConditionsAt at the phase of planning, not future month phase. This pass enumerates legal environmental bounds as a read-only stress test, not an observed forecast (uniform samples; no RNG weights).

| Interval | Start–end | Actual phase changes |
|---|---:|---|
| Callao V17→V4→V7 | 21992–23642 | None, first layer; next at 26208, 2566t after arrival |
| T68→V13 Atlantic | 25799–26436 | Layer 0→1 at 26208 |
| T29→T34 | 33343–34865 | None; next at 35040, 175t later |
| T34→#150 | 34865–35272 | Layer 1→0 at 35040; whole search 407t |
| Korfu V22→Hangzhou | 49576–50944 | None, second layer; next at 52560, 1616t after arrival |

Optimistic full-sail speed envelopes evaluated for 42 offset/gust combinations and native pinned current; actual coordinates+headings from R94 published samples, hull weight10 / weight12 after armor, #114. Key contrast: Korfu samples D1045/1050/1055/1060 have actual-layer means 6.59/6.61/4.05/8.69 px/t vs other-layer 10.40/9.77/7.11/7.54. Swapping the phase would require an actual future calendar (33+ days even after arrival), so it is not a basis for replacing the existing large leg. South American samples alternate sign by cell; no reachable phase switch within the leg. Atlantic actual means 9.73/8.54/10.07, and opposite-layer comparison 10.57/9.14/8.35: no demonstrated slow-cell opportunity of 500t. Africa proof sample on day 730 actual3.15 vs previous9.98; next layer favors the opposite tradeoff, but total 407t rules out 500t from this alone.

No continuous waypoints/weather/turn state in the archived trace; a simulation cannot turn best-offset or aggregate contrast into a proven route budget. No ranked ≥500t time-dependent candidate, no new game. If revisited, require a same-title measured route pair and native passage/returns, never enforce weather overrides.
