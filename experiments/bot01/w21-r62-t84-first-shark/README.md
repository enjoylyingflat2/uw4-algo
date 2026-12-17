# R62: first Surabaya shark departure — guard did not activate

**Single clean, normally funded `--notape` R56 comparator. No additional player actions, no improvement, no formal tape.** From pristine first T84 street the ordinary departure's E105 roll was predicted as 725 and its observed post-state matched exactly; the first departure produced no shark. No proved prefix of up to 12 ordinary same-shop non-trend talks could achieve the accepted 0–70 roll while keeping the plaza exit harmless. The probe made **zero** plaza entries, shop clicks, or other inserted player actions. Normal play continued to the first Title.

| Milestone | Tick | Day + tick | Actual proof |
|---|---:|---|---|
| Existing normal T47 departure and E263 approach began | 46362 | 965+42 | Original route and fleet |
| First T84 dock / original first departure | 46732 | 973+28 | t46732/n13983779/rsf805dc155f9e9bfc at clean street; native 4/5 scans, no new events. First native departure at n13983786, seed3046980331, OceanSceneView, no E105 |
| Shark step 0 | 46851 | 976+3 | On 7th normal departure, actual #62/type36 shark HP500. Player ship slots #9/18/19 type29/3/3 HP100/58/58, crews157/104/104; flagship role9=P24 |
| Shark won; #4 actually held | 47639 | 992+23 | Real fight lasted 788 ticks |
| Back at T84 | 47678 | 993+14 | #4 held |
| Shark fin bought | 47726 | 994+14 | #4 consumed and one fin cargo |
| E113 | 47941 | 998+37 | True at T47 |
| Title | 53454 | 1113+30 | n14181944, 7,388,861 gold, rs643e9be76b360a94; all #148–154, E54/E56, first TitleView |

Against R56 all endpoint tick/op/cash/signature values are exact matches. **0 ticks saved.** Even instantaneous E105 on the same first ordinary Surabaya departure could at most remove the 119 ticks from t46732 to t46851 of this route's pre-fight wait, holding the rest fixed. 489 is the T47-to-step0 interval and includes the necessary 370-tick original voyage; it is not the maximum this single action could save. This experiment does not assert combat outcome or later engine dynamics would be unchanged if a branch were enabled.

## Read-only calculation

Actual T84 `RngState=205357384`; local unsigned 32-bit copy `state = 214013*state + 2531011`, draw `((state>>16)&32767)%mod`. No player input to calculate this table. Entering Plaza would take one rand(2); each eligible ordinary non-trend shop takes two calls (nonzero `rand(10000)` gift guard, then `rand(4)`). If live Plaza exit rolls E65, it uses the first value below (require 100 or more), and E105 uses the next. If E65 does not roll, E105 uses the first. The original direct route uses neither Plaza nor E65, hence 725 rather than any table row. This explanatory table covers both E65 possibilities; it does not infer E65 lock from a missed branch.

| Eligible clicks | First draw (E105 if no E65; otherwise E65) | E105 if exit rolls E65 | Gift draw on next click |
|---:|---:|---:|---:|
| 0 | 430 | 754 | 1430 |
| 1 | 121 | 739 | 4121 |
| 2 | 686 | 933 | 5686 |
| 3 | 673 | 147 | 1673 |
| 4 | 687 | 183 | 9687 |
| 5 | 633 | 613 | 633 |
| 6 | 725 | 354 | 2725 |
| 7 | 916 | 238 | 9916 |
| 8 | 720 | 828 | 9720 |
| 9 | 145 | 205 | 1145 |
| 10 | 872 | 74 | 872 |
| 11 | 100 | 704 | 8100 |
| 12 | 660 | 272 | — |

Best possible within this admitted scope is 100 (no E65, 11 clicks) or 74 (with E65=872, 10 clicks), both above 70. Scope was closed; no further pushes. Before considering a branch the runner checks native original T84, campaign state, personnel, hull/manning, stock, lawful port interaction, no nearby native combat participants, and refuses uncertain event side effects. All extra safeguards sit in the private BOT01 adapter only. No Core, main, Windows, world writes, or test entries.

## Reproduction and raw artifacts

- Apply [r62-canonical.patch](r62-canonical.patch), exactly SHA256 `b5cc8d44b3265ae3baf7979b7f1bb850e9f68e26c5019f4eb9a4dc71ee286746`, over clean [R56](https://github.com/enjoylyingflat2/uw4-algo/tree/ffedb528dcfd4cffc0f01140e36c56ed7a9bab0b/experiments/bot01/w21-r56). It touches only BOT01 `CampaignSeaEastEnd.cs`, `TapeSession.cs`, and `R62Shark.cs`. Patch applied cleanly in a precheck and was separately archived at `1dd349d4d4b59509209767ffaf0490b5d33279c0`.
- Exact game core `f65a9713691fa784f2ab7332ec59044dd190a08a`, data fp `8f495a4803c97ec0fa1136b9`; title seed `503003`. Build R56's `Sprint.csproj` offline (.NET 10) with `GameRoot` pointed to pinned f65. Original flags: `R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000`; `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`.
- One actual process, PID 40, from Taipei 22:53:37.113640574 to 22:55:31.330640418 on 2026-12-17; exit 0, build wall 5.782 s, run wall 114.218 s. There was no game launch during the earlier disconnected pre-build.
- [Complete raw log](full.log.gz) expands to 176,869 bytes, SHA256 `8d7edec44283a480b50ce070b397f272d3b0a95470aebae804510bf320e57b82`. Also [exact evidence lines](gate-and-ending.log), [build output](build-offline.log) and [run metadata](execution.txt).
- The generic runner's banner calls the inherited campaign A and leaves RESULT_JSON.rs empty under `--notape`. The matching research signature comes from the final `[FINISH]` and `split seg5_end`; neither output is official replay validation.
