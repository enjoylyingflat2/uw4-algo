# E265: roe requirement and fin debit are distinct

Astra 6.2 pinned f65 source/data audit, no game and no Core edit.

- `data/event_all_triggers_3.json`: after E263, at T47 facility5, E264 condition `0x80150001` requires at least one #21 (fin); E265 condition `0x80140001` instead requires at least one #20 (roe). `EventConditions.Fleet.cs` uses actual cargo slots.
- Both event scripts contain `0x7015FFFF`, the signed class7 decrement for #21, not #20. In E264 it is instruction7 at +204; E265 instruction8 at +272, following the 30,000 reward.
- The pinned remake's protagonist cargo writer removes only matching #21. If only #20 is held, the E265 path as written leaves #20 in cargo; if both are held and E265 is selected, it takes #21. This does not establish event selector priority when both routes are eligible, or eligibility for repeat rewards.

This is a source-level discrepancy, not a confirmed remake-only bug or usable shortcut. Original EXE before/after cargo in an isolated roe-only native E265 run has not been verified. Don't change Core, count it toward B, or make the early roe route look feasible based on this. It is useful as a parity question if there is a naturally available original save.
