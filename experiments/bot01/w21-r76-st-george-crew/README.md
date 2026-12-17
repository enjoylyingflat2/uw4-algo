# R76 — retain the existing 84/10 crew at Saint George

**Rejected overall despite a real local saving.** One authorized ordinary-player full campaign starting at Title, f65a9713691fa784f2ab7332ec59044dd190a08a, data `8f495a4803c97ec0fa1136b9`, seed 503003, original ten flags and normal #94/#105 funding. Clean [R71](https://github.com/enjoylyingflat2/uw4-algo/tree/5e760150ad633be788d35331327f2718a0d1b5b2/experiments/bot01/w21-r71-t50-capital-buff) base only; does **not** stack R75. R76 D1123+11/t53915/n14152472/`a99481b07b832383`/$8,937,288, all seven/E54/E56/first Title, exit 0. **+1063t (22d7) over canonical R71 D1101+4/t52852.** No official tape (`--notape`), no state import or Core/main/Windows changes.

## Native purchase/sale and crew evidence

1. Original prefix identical through 689 raw lines after normalizing elapsed clock fields. At true T29 native street t33703/n13521575 $28,430,736, #176 held, E293/E99 complete, old four hulls #9/#8/#18/#19 with 111/13/25/25. R76 took the original pier, original fill and DockCrewAlloc; the visible four rows showed 174 and exact capacity/required 184/74, 21/6, 44/19, 44/19.
2. Same four CrewAlloc actions, only flagship destination value changes 40→84. The visible final draft showed 94 assigned and 80 unassigned. The original native q77 confirmation left world crew unchanged until accepted, then original dock commit set 84/10/0/0 at the same t33703. No new crew bought.
3. Original two sales at the same t33703, actual enabled ShipSelect rows #18 at $9,900 and #19 at $9,900, both uncrewed and no cargo, both ship records become empty type40. Remaining #9/#8 crew 84/10, same figures and captains, P23 vice. Regular original pier supply after sale: $450, flagship 250/250, eagle wing 50/50, total 300/300, 31 days, t33703/n13521603. The original R71 same two-ship departure readiness was t33895; **192 ticks saved locally**. R71 raw lacks individual recruitment receipts; do not claim four separately observed hires.

## Measured downstream comparison

| Genuine checkpoint | R71 | R76 | R76 − R71 |
|---|---:|---:|---:|
| #176 before original pier | 33703 | 33703 | 0 |
| Transport sales and original full replenishment | 33895 | 33703 | -192 |
| #157 at Sofala | 35473 | 35021 | -452 |
| #150 acquired | 36006 | 35583 | -423 |
| #184 at Basra | 37093 | 36789 | -304 |
| #151 acquired | 38063 | 37710 | -353 |
| Five-proof T47 | 38656 | 38308 | -348 |
| First T50 scouting complete | 40236 | 39817 | -419 |
| F16 true collapse, native E112 | 44547 (T50) | 46168 (T53) | +1621 |
| E263 | 44672 | 46586 | +1914 |
| E105 starts | 45833 (attempt 1) | 47878 (attempt 10) | +2045 |
| E113 | 46853 | 48950 | +2097 |
| #152 acquired | 48309 | 50398 | +2089 |
| #153 acquired | 52523 | 53574 | +1051 |
| First Title | 52852 | 53915 | **+1063** |

The shift first reversed decisively in the F16 campaign. The first actual estate at T50 included T93 5%, T84 100%, T51 69%, T52 43%, T53 70%, T83 62%, and T50 100%. The original static R71 T50 specialization was unactivated (unchanged code); after the first wave F16 moved the capital to T84, and the original fallback eventually got E112 natively at T53. R68 did not activate either. E263→E113 independently cost 183 more ticks than R71; the move after E113 recovered 1,034 ticks. These are campaign observations, not attribution of all later changes to one NPC or independent guaranteed savings.

## Audit artifacts
`r76-adapter.patch`, pure-source fixtures (22/22), offline build, exact ten flags (each missing flag rejected), whole source manifests and game/data hash checks, local single-process launcher and strict Title parser. PID72 ran once from UTC 2026-12-17 18:02:05.133008971 to 18:03:51.586266663 = **106.453257692 seconds** (runner 106.0s), offline build 5.059s, errors 0. Original command `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`. The repository includes original numbered excerpts; the full original remains separately frozen 914 lines / 451,011 bytes, SHA-256 `5066d7b7772492a184c573bb9b24c362cd0c74f71ead4329bc87cad346538df4`. No repeat was launched.
