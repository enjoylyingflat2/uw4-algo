# R70 standalone no-game checks

The standalone test program links the pure gate in the observer patch, with no game references. It passed 13 cases. The shell only checks environment and never launches in the negative tests.

```text
PASS same-tick two N early passes without observing or stopping
PASS same-tick one N early passes without observing or stopping
PASS time alone cannot stop a prior N
PASS exact (t,N), real dock and street and prefix open
PASS exact (t,N), wrong screen fails
PASS exact (t,N), no preceding native T50 dialogue fails
PASS exact (t,N), missing frozen prefix fails
PASS wrong tick at exact N fails
PASS same-clock later N cannot arm
PASS preceding observation t41108, capital 50 continues
PASS observed 50 to 53 stops before another operation
PASS exact neutral upper t41109 stops
PASS crossing in an indivisible original op is reported outside the exact endpoint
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
