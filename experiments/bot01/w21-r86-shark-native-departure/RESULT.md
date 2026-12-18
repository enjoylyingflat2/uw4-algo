# R86 — native T84 shark departure: new BOT01 research best
**D1093+3/t52467**, seed503003 from true title, Core f65a9713691fa784f2ab7332ec59044dd190a08a, end-rule signature **528d3c32972e6c19**; seven actual certificate flags #148..154, E54/E56 and first Title, 14,140,655 ops and 8,912,262 gold; 112.16s driver elapsed. **Research only, no official tape/replay.** R71 t52852 → minus385t / 8d1; R85 t53299 → minus832t. Strict sub-1000 cutoff47999 still needs4468t.
## Runnable provenance
Start from canonical R71 driver and data, use exact cumulative relative Bruges adapter (R82 only, not R81 crew retention), R84 Havana native inn variant, R85 search-screen guard, then r86-vs-r85.patch. Use R71 canonical ten env pins except R3WEST_E29=4 plus R82_PEACE_BRUGES=1. Core git clean, no edits; no save splice or injections. Release net10.0, offline with -p:DisableTransitiveFrameworkReferenceDownloads=true. From copy: dotnet bin/Release/net10.0/Sprint.dll r2 <pinned-game> <new-output-dir> --notape.
## Actual native intervention
Only first T84 shark DepartMenu. Guard real dock/Inn/current party story/cap clear/visible active same-port NPC slot fill absence, one read-only LCG projection, bounded at64. No die/state writing. Native cancel→leave pier→ordinary Inn enter/leave without lodging→reopen true DepartMenu; check unchanged WorldTick, hull/crew/stores, cash, event count and eligibility each cycle. Tags 推骰. If coverage not justified, untouched normal departure/fallback, not fake battle.
R85 exact same setup into first T84 choice t45570; R86 observed starting state1337576502 predicts441 (>70). After13 native zero-time Inn entries, state3679397642 predicts61, no game-tick increment; ordinary SelectDepartMenu(0) where scene valid immediately showed NavalBattleView with NPC monster62, actual E105 first departure at t45570. R85 had triggered on 36th t46582 and R71 on first t45833. Changes are public actions plus analysis; no forced dice. 
Early checkpoints same as R85 (E34 improvement, #151 t37365, F16 true collapse t44252, E263 t44381). R86 E113 t46611, #152 t48035, #153 t52216, then verified native Title at t52467. Route time gains are measured whole campaign, not all attributable to a single event.
Raw log is Base64-encoded gzip, not a video tape. Digests:
```
41afa40a7340129e32b34cebf2a6d7a35349926290e108b0ad7015c673e1d252  full.log
3cc681d22b1b364ddd58db44e86052155cd97c983c910949eaf065d120452e53  r86-vs-r85.patch
2026-12-18T05:19:04,728490750+00:00
2026-12-18T05:20:57,287631810+00:00
0
```
