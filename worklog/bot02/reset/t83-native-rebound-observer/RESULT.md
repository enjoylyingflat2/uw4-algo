# T83 — first F16 share rebound (diagnostic, not a finish)

**Measured:** The first increase at T83 (Makassar, 馬加撒) was on the same accepted native advance that reported the named F16 fleet attacking and T83 surrendering. This supports a native siege participating in the first rebound, rather than diagnosing an economic repurchase from the percentage alone. It does not establish exclusive causation for every share point, raw fleet mode, or that a different policy would improve the whole run.

## Exact lineage and receipt

- Adopted E113 53,612 baseline; the only observer source variant is exact `51b1249adae68bdc926d589ca924f6e35c1bcdac`, manifest `6ecdcfda1092c4fd296e50b157567ea3fbd747e0d72fd62cea91b4ba77386473`, DLL `8968d3d42ca2ac2a6d70f9aefe7d129fcff2b05990b6164429283fcb8a456079`. Clean game `f65a9713691fa784f2ab7332ec59044dd190a08a`, fp `8f495a4803c97ec0fa1136b9`, PASS 5 fixtures and 6651/6651 smoke replay separately verified before start.
- One normal Title seed 503003, no tape/sign, adopted environment plus `BOT02_T83_OBSERVE=1`, 180 s hard cap. No retry. Starts 2026-12-18T20:41:27.735847390Z, last captured stdout write `2026-12-18T20:43:08.652974726Z` (100.920274701 s since recorded launch timestamp), native `RESULT_JSON.sec` 100.35 s. Timestamp endpoint is stdout modification time, not independently captured process-exit timestamp.
- Native terminal marker and JSON below are decisive. The outer runner returned exit 2 and logged a shell quoting error in the post-run receipt writer (after native JSON); no independent PIPESTATUS or [EXIT] line was recovered. The completed stdout log is intact. No production `[FINISH]` (0), no tape, no claim of a new fastest/official run.

## Same-prefix and first edge

The existing adopted stdout, with wall elapsed normalized and observer lines excluded, matched through all three predeclared lines. The measured start was n=13989461/t=43886, T83 known; player 100%, F16 0%, visible MD 842. There were 468 consecutive observed original operations after this start. The first F16-positive edge was at t=44142/D919+30, n=13989929, player physically in T53 (Ambon), after the original `CommercialInvest` queued its dialogue at t=44094. The original `AdvanceDialog` at n=13989929 advanced 48 ticks. Its full native receipt slice had exactly two consecutive rows: q100 Seq7190473 “馬加撒城正在砲擊庫恩商會艦隊。” and q98 Seq7190474 “馬加撒城投降了……。”. At that point the chart showed player 88%, F16 10%, two unshown/unallocated percentage points not assigned by the observer, and MD 741. No earlier F16-positive or selected q95–103/358 receipt was recorded inside the scoped window; no extra action was sent after terminal. It stopped 96 ticks before the original T53-clear endpoint by design, not as a gain.

```text
normal stdout through 302: same, sha256=af044b218b65e666fe7e7999c990035aa07d05d4ec415689b06cca83cd76f0ac
normal stdout through 305: same, sha256=b323a32c407aa07b89e11c3824882d4f660d064b42900cb55b7e5c5da2da93c9
normal stdout through 308: same, sha256=bdc3b1b5c197015582b24583eb0ccec2f77bbf26365789812c8ad08750490265
[T83 OBS ANCHOR] n=13988418 t=42763 port=50 view=TownSceneView/Action native=Submit/AdvanceDialog exact=True
[T83 OBS ANCHOR] n=13989068 t=43490 port=84 view=TownSceneView/Action native=Submit/LeaveFacility exact=True
[T83 OBS ANCHOR] n=13989461 t=43886 port=83 view=TownSceneView/Action native=Submit/LeaveFacility exact=True
[T83 OBS START] n=13989461 t=43886 c=T83(馬加撒) F16=庫恩商會 chartRows=3:100 MD=842
[T83 OBS STEP] n=13989928 t=44094 class=Submit/CommercialInvest ok=True view=InvestmentPadView/EventDialog port=53 dialogs=1 scanned=1 full=True
[T83 OBS STEP] n=13989929 t=44142 class=Submit/AdvanceDialog ok=True view=PalaceMenu/Menu port=53 dialogs=2 scanned=2 full=True
[T83 OBS NATIVE] n=13989929 t=44142 seq=7190473 q=100 馬加撒城正在砲擊庫恩商會艦隊。
[T83 OBS NATIVE] n=13989929 t=44142 seq=7190474 q=98 馬加撒城投降了……。
[T83 OBS SHARES] n=13989929 t=44142 c=T83 3:100→3:88|16:10
[T83 OBS MD] n=13989929 t=44142 c=T83 842→741
[T83 OBS DELTA] n=13989929 t=44142 F16=0→10 player=100→88 cause=native-siege-same-op noFleetModeInference=True
[T83 OBS TERMINAL] status=first-at-least-10 cause=native-siege-same-op n=13989929 t=44142 port=53 F16=10 first=13989929/44142/10/native-siege-same-op diagnosticOnly=True finish=False
RESULT_JSON:{"seed":503003,"ok":false,"day":919,"remTick":30,"tick":44142,"ops":13989929,"gold":13321067,"sec":100.35,"rs":"","err":"[T83 OBS STOP] first-at-least-10; no next native input @ at Gem01Runner.TapeSession.T83Stop(String status, String cause, Int32 pct) in <CLOUD-WORKSPACE>/t83-native-rebound-verified-build/stage/TapeSession.cs:line 168","splits":{"seg1a_malacca":73,"seg1b_149":223,"seg2a_cayenne":274,"seg2b1_f19":376,"seg2b2_154":532,"seg3_148":658,"seg4_151":859},"flags":{"v4":true,"skipLon":true,"dualNow":true,"f64NoRem":false,"sell86":true,"singleIndia":true,"f16Factor":0.88,"f16Cap":440000}}
```

## Artifacts

- [Sealed raw stdout](probe-stdout.log.gz.b64): `base64 -d probe-stdout.log.gz.b64 | gzip -dc`. Unaltered local capture SHA-256 `da0bf4a756420d796091686121e8589c1ad01c564238fec84a8ec41fe2ed68f2` (100157 bytes); repository-safe text masks only absolute cloud-working-directory prefixes, SHA-256 `115bd9308ffa5a1855f476bf4b7657d859eee24cac1d7670db59da04739fb42a` (99805 bytes, 798 lines); compressed payload SHA-256 `25e27e8849ac8baf486c14d0e8a7e744ebab79ea9be29b35e3f889f6024bd50a`. No other lines have been omitted from the archived stdout.
- [Launch / timing receipt](probe-launch.log), [visible native edge and stdout checks](visible-edge.log), retained same tree as original [preflight](PREFLIGHT.md) and [source diff](t83-native-rebound.cs.diff).
