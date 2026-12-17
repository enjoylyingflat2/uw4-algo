# R59 final native-click correction: P28 training verified; continuation gated at T81

Pinned f65a9713691fa784f2ab7332ec59044dd190a08a / data 8f495a4803c97ec0fa1136b9 / title 503003 / normal R56 resources. This is a **short** single-run experiment, not a whole campaign, record, or official tape. Nothing on Core/main/Windows was edited, no new war or training loop.

Base R56 evidence: ffedb528dcfd4cffc0f01140e36c56ed7a9bab0b. First reconstruct R56, apply the exact original adapter at c09f64720dcc879338496080d690b164429b1bfc/experiments/bot01/w21-r59-depart-menu-stop/r59-as-run.patch, then apply `r59-only-native-choice.patch`. The second diff adds **only** the normal button at native `DepartMenu`: enabled index 0 labelled 「出海」 → ordinary `SelectDepartMenu(0)` as in f65 PierFlow.cs:25–29,84–89 and the already-present original helper. All other .cs/csproj bytes match the first copy. No additional game attempts. The full original unrelated adapter stop is preserved separately and still untested.

| Actual checkpoint | t / n | Observed |
|---|---|---|
| E142 at first T57 | 644 / 125659 | R56 t653, 9 ticks earlier. P28 healthy, 94 leadership / 99 S6; #9 full 80 HP, 84 sailors vs 74 required. |
| Own normal T57 departure | 644 / 125665 | 50 gold total for both stores 225→250; normal Ocean frame, heading 175, no time charge. |
| Proven offshore before/after 30,000 | 654 / 125789→245791 | (33987,6018), no land/treasure per original functions, exact same t and gold. Each search matched original result dialogs. Six people level 200; P28 healthy 400/400 and can actually be listed as proxy commander; fatigue 0→100. Helm 122→390, lookout 125→400, max turn 5→11. |
| Same native T57 dock + normal supplies | 668 / 245974 | 24 game ticks round trip, fatigue 80 exactly, 84/74 crew, hull 80/80, water/food 250/250, no wait and no further extra payment. Signature 475003fc47dd42d5. |
| T81 stop | 1081 / 246749 | R56 T81 t1254, 173 ticks earlier here. 84/74 crew, hull 80/80, supplies 172/174 and 20 days, fleet fatigue 64; all six original allied people now person state 1 (native **疲勞**, not wounded/sick). P28 still eligible, uses actual 380/380; not the required healthy state 0. First visible failing checkpoint hard stopped: no T47/E134/P25 and no proof of healthy continuation. Signature 95cf9c32cc208baa. |

State 1 applies the original 95% skill multiplier (AbilityRules.cs:75–81), and the actual in-game label is 疲勞 (DeckFlow.cs:24,505), distinct from fleet fatigue. Native daily deterioration can mark a nominally healthy person as fatigued depending on actual/current vs maximum HP (SeaHazardRules.DailyHealth.cs:136–145); the recorded snapshots do not expose the precise transition or roll, so this does not attribute it to a specific event. No new rest, route, siege, or gameplay change was attempted. The experiment supports bringing P28 into the existing training batch and returning normally, not satisfying the full approved E134 gate.

Build 5.838 s, 0 errors / 2 inherited R54 warnings; one final run started 22:17:51.078, ended 22:17:57.499 Asia/Taipei, run 6.418 s, exit2. Full log SHA256 93c754014243776bb5b5a1f79366f78ec381f5f9d6de5673538ea4bd8ada9469; exact correction SHA256 37bde4f734cf54b0bb092261a3a912bf8d30757884b441d7a74599f65a6aa376.
