# R99｜大阪只付成功請酒：實測停在首次離場

Pinned f65a9713691fa784f2ab7332ec59044dd190a08a / data 8f495a4803c97ec0fa1136b9 / 李華梅 Title 503003. Baseline reconstructed R94 (973aef66), unchanged R6CASH=56000000, final patch 6d68c831, single run. Release build 0 errors, 3 prior warnings. No tape.

Native indication:
```
[R99] paid fixture #1 native q1010 quote=255 influence=175->176 tick=48068 visited=67
[R2 ERROR] seed=503003 D1001+20 T59 金=14,507,227: R99 Osaka native influence: native exit changed receipt context
```

The first receipt verifies debit 255 and EA +1 without advancing the game clock; 67 ordinary Inn visits. Post-leave broader Stable() gate passed, but the subsequent combined check (town idle, unchanged RNG, cash, influence) failed. Output does not isolate which clause failed. Exit 2, 131.05s, n13,956,130, 6/7, no ending. No aggregate savings, no game-time improvement, no evidence of a Core defect. Don't relax the guard or repeat the same campaign just to add telemetry; trace ordinary tavern exit first. R94 independent best t51632 stays unchanged, strict <1000 gap 3633 ticks.

Separate read-only structural check: first Basra needs #167 before T42 E295/E101 yields #114 (used on escort in later sailing); t36365 late Basra E274–E276 site locks and T42 E116 block combining / moving the process to other Gulf ports. Pinned direct route only 74px less than via T42 before reserves. No validated structural win from that rearrangement.
