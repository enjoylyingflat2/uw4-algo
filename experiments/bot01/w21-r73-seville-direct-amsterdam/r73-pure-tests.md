# R73 final offline checks

Native runtime mechanically rejected each separately missing canonical flag without running game. Standalone C# project linked only R73Guard, not the game.

```text
PASS exact original T13 full state
PASS prior N at same t cannot activate
PASS later N at same t cannot activate
PASS held items must match
PASS unsafe supplies prevent departure
PASS hard exact 12250 boundary
PASS conjunctive gold/op budget
PASS actual E257 at time boundary
PASS late E257 is not a success
PASS wrong E258 type is not success
PASS wrong original native loan day fails
PASS actual held-to-consumed transition required
PURE PASS missing R3WIND_START => 78, no game command
PURE PASS missing R3WEST_INN => 78, no game command
PURE PASS missing R3WEST_CROSS => 78, no game command
PURE PASS missing R3WEST_CARGO => 78, no game command
PURE PASS missing R3WEST_E29 => 78, no game command
PURE PASS missing BASRA_REST => 78, no game command
PURE PASS missing R5CAP => 78, no game command
PURE PASS missing BOT02_MODE => 78, no game command
PURE PASS missing R5G => 78, no game command
PURE PASS missing R6CASH => 78, no game command
```
