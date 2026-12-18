# R94 opening clock and sail audit

Baseline t51632, t10887 first #149. Alexandria E137/E221/E120/E121 + #175 all t8930, Istanbul E269/P18 t9330, Ceuta E92 t9815; return E93 and E122 t10641. The round trip is 485+826=1311 genuine ticks; the 31-day threshold is a ceiling, not a wait. T11 E175/#83 was already admitted on June 17, no wait. No paid or idle task to overlap in the timed loop. The eastbound 826 ticks include 19 actual retreat ticks and logged 11 blocked ticks; changing its clock would need a genuinely faster ordinary route.

61 actual path snapshot points from R94 `[航行 …] Dn+x pos=… h=…`, 10 before the first #149 window. Decode climate_zones.bin LE u16 first 5000 bytes, ocean_currents.bin, sail_tables.json; grid 800px, cols50, rows25, native 365-day calendar, layer 1 from day-of-year 181. For each snapshot repeat offset 0..20 and gust 0..1 (both bounded by pinned WeatherRules); compute optimized full-sail thrust for angle 0..63,193..255 and resulting reciprocal time (1−baselineSpeed/newSpeed). Equal weights per observed point, not uniform per route tick. Same type29 hull bucket flags3, no differential modifiers, native ShipRules/SailPower and SailingRules/CalcShipRawSpeed. Headcount/eagle/currents physically matter; skills are not an independent cruise multiplier.

|Rig|Avg 61 points|Avg per-point worst / best weather effect|Positive point means|
|---|---:|---:|---:|
|15/13/13|−8.28%|−15.51% / −4.62%|3|
|15/13/15|−22.71%|−97.01% / −9.75%|3|
|13/15/13|−10.43%|−34.48% / −4.14%|7|
|13/15/15|−24.78%|−103.79% / −9.22%|7|
|15/15/15|−38.16%|−113.84% / −15.10%|7|

This model holds headings fixed, optimizes across all legal angles, treats weather states uniformly (no exact offset records), and normalizes hull to the opening flags, so it is not a trajectory forecast. An added later mast refit takes 96t before any sea benefit, and no alternative earns a launch. Before #149 the fore-square rig loses on all 10 snapshot means. Retain 13/13/13.

Independent Africa worker: E99/#176 t33247→#150 t35272 has only 96 non-motion ticks (two actual +23 hires); start pool 50, target 94, optimal untreated native receipt at price928 ≤24. T34 E49/E119/#157 is zero-clock. No additional run.
