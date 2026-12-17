# R75 — skip late Sofala vacancy purchases after the native African prerequisite is already complete

**Rejected normal-player whole-campaign comparator.** One run from Title, f65a9713691fa784f2ab7332ec59044dd190a08a, game data `8f495a4803c97ec0fa1136b9`, same 503003 seed, ten original environment flags and normal funding/visible controls. Full proof but no official submitted tape (`--notape`). No Core, main, Windows, state import, safety changes or retries.

- R75 **D1105+4 / t53044 / n14162673 / 3eb20c427392fc89 / $8,841,635**, exit 0, seven ownership flags, E54/E56 and first Title. **192 ticks (4 days) slower** than [R71](https://github.com/enjoylyingflat2/uw4-algo/tree/5e760150ad633be788d35331327f2718a0d1b5b2/experiments/bot01/w21-r71-t50-capital-buff) D1101+4/t52852/n14164033/059b3fe65db87269. Keep R71.
- Actual single difference: after the original voyage into late T34 completed the native E49, ignore the original optional vacancy buyout only with all admission conditions. Captured real street frame t35233/n13524775: F12 capital98/relation4/no positive shares globally; E49 done, #176+#183 true, E119 not started; true Africa first 1028 (highest **active** competitor 512; raw comparison's F12 field can still show the defeated force's 995 historical counters), shares ours=5 with 95 vacant, pier open, full-native supply quote $782, $28,442,561 on hand, stock water/food 34/42, normal 84/10 crew and 80/30 durability. R71 raw line 698 shows the same t35233 still inside the last E49 dialogue; R75 waited for **original** natural return to street, not extra input. The first 698 raw lines match R71 after ignoring elapsed wall fields.
- Native E119 at t35233 produced map #157 (+240t early) and used the two halves. Existing mid-dialog snapshot still reports E119=false; later true #150 at t35762 explicitly reports both E49 and E119 completed, #157 and #150 held and the two halves consumed. Original dock supply still performed; later water/food 198/197 at #150 (from 34/42 at admission). No second T34 action or delayed compensation.
- The original R71 T50 specialization was **unactivated**, its static hard anchor unchanged. This does **not** explain the measured regression: F16 actually collapsed 286 ticks earlier, at T51 not T50, and E263 was 349 ticks earlier. Difference turns in the normal shark window: original R71 E105 triggered on departure attempt 1 (t45833), R75 attempt 19 (t45941). From original first departure t45440→E105 was 393 ticks vs R75 t45043→E105=898 ticks (+505); full E263→E113 increased by 544 ticks (2181→2725). No forced roll/seed or additional adjustment. R56's inherited T84 19-bag branch still triggered, but its next-day readback had enemy zero and vacancy 1 (not held enemy 1), so native fallback remained; nothing there was changed for R75.

| Genuine checkpoint | R71 | R75 | R75 − R71 |
|---|---:|---:|---:|
| #157 after E119 dialogue | 35473 | 35233 | -240 |
| #150 acquired, E119 completed | 36006 | 35762 | -244 |
| #184 at Basra | 37093 | 36869 | -224 |
| #158 at Calicut | 37612 | 37389 | -223 |
| #151 acquired | 38063 | 37789 | -274 |
| Five-proof Malacca | 38656 | 38392 | -264 |
| F16 true collapse | 44547 | 44261 | -286 |
| E263 | 44672 | 44323 | -349 |
| E105 enters fight | 45833 | 45941 | +108 |
| E113 | 46853 | 47048 | +195 |
| #152 acquired | 48309 | 48473 | +164 |
| #153 acquired | 52523 | 52688 | +165 |
| First Title | 52852 | 53044 | **+192** |

## Reproduction and evidence
Apply `r75-adapter.patch` to an isolated clean reconstruction of pinned R71. Canonical source manifest `r71-source-sha256.txt` is validated before accepting the only modified existing source, `CampaignAfricaIndia.cs`; the two added files are a pure guard and read-only logger. R71 T50 and all other operational source bytes match. The launcher defaults to preflight with no gameplay; confirmed sole `--launch` action used `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`. Native pure gates 21/21, all ten missing flags independently rejected, pinned data and empty prelaunch game slot validated. The source of the C# tests and project are provided as text for inspection. Build 5.318 seconds, zero errors. PID72, 17:54:21.566642890 to 17:56:06.456539591 UTC on 2026-12-17 (**104.889896701 s wall**, game reported 104.4). Original full raw retained separately: 883 lines, 431,833 bytes, SHA-256 `052ef940fd6788f31f16e51d1d43f57dcb197d00830fddd5de3caa1b7ea13556`. Repository evidence is original line-numbered extracts, not a complete action tape. Result verification matches the FINISH line to the first native Title milestone, not the legacy empty RESULT_JSON signature field.
