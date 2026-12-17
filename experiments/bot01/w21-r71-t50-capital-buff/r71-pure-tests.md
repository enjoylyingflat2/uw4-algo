# R71 pure checks

Game-free standalone C# test links the guard from the patch; no Core/Sprint game references. Negative shell tests do not start the game.

```text
PASS exact first native 20 to 4
PASS same tick wrong previous N unchanged
PASS same tick wrong later N unchanged
PASS missing real amount pad unchanged
PASS world or flags mismatch unchanged
PASS base amount must be 20
PASS ordinary second native 3 preserved against live request 16
PASS wrong second pad original continuation
PASS cannot impose unaffordable original three
PASS all other calls keep normal amount
PASS first native return preserves 48-tick step
PASS fallback first is not accepted as candidate
PASS second native return permits original outer departure
PASS no forced departure with wrong world shares
PASS no forced departure with extra time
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
