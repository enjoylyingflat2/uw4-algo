# Actual Lisbon patrol telemetry — controller attempt rejected
Unchanged true title 503003 / hero3 / pinned effective f65. Madeira E50 and t7873 confirmed again. Applied opt-in FLAG19_LISBON_EARLY_AVOID=1 on this leg only. Normal controls, no fighting, no retreat, unchanged hard 384 floor; no Core changes. The generic controller starts at 175 and suppresses close to port, too late for this experiment's guard.

```text
[FLAG19-AVOID] t=7952 contact=54 commander=82 force=26 contactXY=19214,6041 delta=-3,2 mode=8 target=31 d=573 side=-1 h=214 forecast=504 ordinary=410
[FLAG19-AVOID] t=7958 contact=54 commander=82 force=26 contactXY=19196,6055 delta=-3,2 mode=8 target=31 d=542 side=-1 h=211 forecast=511 ordinary=423
[FLAG19-AVOID] t=7965 contact=54 commander=82 force=26 contactXY=19175,6070 delta=-3,2 mode=8 target=31 d=542 side=1 h=119 forecast=513 ordinary=403
[FLAG19-AVOID] t=7977 contact=54 commander=82 force=26 contactXY=19139,6096 delta=-3,2 mode=8 target=31 d=554 side=1 h=124 forecast=527 ordinary=404
[FLAG19-AVOID] t=7989 contact=54 commander=82 force=26 contactXY=19103,6123 delta=-3,2 mode=8 target=31 d=566 side=1 h=128 forecast=540 ordinary=412
[FLAG19-AVOID] t=7999 contact=54 commander=82 force=26 contactXY=19071,6146 delta=-4,2 mode=8 target=31 d=583 side=-1 h=3 forecast=545 ordinary=411
[FLAG19-AVOID] t=8012 contact=54 commander=82 force=26 contactXY=19032,6175 delta=-3,2 mode=8 target=31 d=593 side=-1 h=227 forecast=529 ordinary=408
[FLAG19-AVOID] t=8018 contact=54 commander=82 force=26 contactXY=19013,6189 delta=-4,2 mode=8 target=31 d=572 side=-1 h=230 forecast=510 ordinary=420
[FLAG19-AVOID] t=8024 contact=54 commander=82 force=26 contactXY=18995,6203 delta=-3,3 mode=8 target=31 d=567 side=-1 h=237 forecast=510 ordinary=410
[FLAG19-AVOID] t=8030 contact=54 commander=82 force=26 contactXY=18976,6216 delta=-4,2 mode=8 target=31 d=557 side=-1 h=241 forecast=485 ordinary=389
[R54-STOP] t=8036 n=11782452 T30 FLAG19 Lisbon t=8036: no admissible bounded turn, nearest=547, original forecast=386
```

At t8036 our fleet was at (18411,5964), healthy 84/10 crew and W/F324/326,47/47, signature c720436436a3101f. Gap 547 attained but prediction/turn horizon stopped, Lisbon not reached. The stop predicate joins no admissible turn and hit bounded-turn cap; do not claim which without evidence. Repeated side release/retrigger is not progress toward berth. Identity above is commander and RAW fleet force field, not effective allegiance. Track broadly SW toward T31. Next trial requires distinct time/geometry choice that uses this evidence; do not stretch the same repulsion logic or lower the floor. Best complete R94 remains 1075d32.
