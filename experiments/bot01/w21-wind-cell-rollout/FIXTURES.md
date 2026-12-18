# Wind-cell rollout native fixtures

Astra 6.2 found two existing archived pilot tapes with genuine sailing inputs and observed endpoints. Both f65, data 8f495a4803c97ec0fa1136b9, title hero3 seed503004, sibling live.log. This is a source/artefact audit, not a fresh replay.

- `pilot-manila-osaka/east-n67286-osaka-open/run-20261217T014034Z/T59-Actual-Osaka.tape.jsonl`, sha256 `e0fb5e3852f095bb8fdbd1cdd434f6c153733341f09d90ba6fa02888ed74a8b8`. Accepted SailStep/TurnSail/SteerWheel, n67577→67820, t6576 pos34204,6965 cell42/8 wind122/10 rs26bbe5973a13756b → t6624 pos34455,6965 cell43/8 wind157/10 rs1aa9e24091525d3e. Osaka berth t7133/n69413 rs aadfdc55dd60e557.
- `pilot-manila-osaka/east-n15913-seoul/run-20261217T005820Z/T57-Bowl-True.tape.jsonl`. n16146→16217 at t5040 pos33744,6411 cell42/8 wind122/10 → t5088 pos33817,6305 cell42/7 wind122/11, raw current input 1615→2368; Seoul t5212/n16376 pos34051,6008 rs4ba90ef7af1582de.

Telemetry samples bound a crossing to 48 ticks; no exact boundary tick or fine-scale per-input displacement. Do not interpolate them. Replay existing input with a passive per-step observer, split before midnight, and compare against the prior signed checkpoints. These pilot legs validate transition-model fidelity only; **not** evidence that a new controller is faster or that any candidate completed the full B challenge. Official e63 6651 sample has ordinary sail moves but no archived x/y or weather evidence needed to identify a cell boundary without replay; BOT02 W29 weather pair is seasonal, same cell, not this test.
