# T83 delayed first clear — rejected by a different port's real siege

**Short, unfinished and not adopted.** Deferring T83 (馬加撒) did not prevent the first observed player-held port from rebounding in this comparison. After truly clearing T53 and T52, F16 besieged **T84 (泗水)** while the main fleet was sailing to T83; the first T83 landing saw T84 at F16 10%. The short comparison stopped before buying a share at T83. No T51, E112, cap98 or complete run was reached. Fastest completed B remains **53,612** (no change).

## Single run and measured endpoints

Exactly `ad3f18c4eed3a64ff731671dae3d0661f0b62cf0`, DLL `f8ef339ecca2fac27bb3590f864c3944a591378fa22bf592816ef4755b9bfe87`, manifest `e58622055e7652f88ffbe7845376e54630d28b5390dd6ca0cdfd7c87a05c6277`, normal Title 503003, clean pin f65 and 8f495a. Original environment plus `BOT02_T83_DEFER_CLEAR=1`, `r2 --notape`, no tape/no sign, 180 seconds hard timeout. No duplicate or retry. Native start `2026-12-18T20:56:19.015543Z`; command exited `2026-12-18T20:57:53.830247Z`; **94.814524589 wall seconds**, exit **2** (our scoped stop), engine JSON 94.24 seconds. The actual stop is independently recorded as D929+31/t44623/n13990871 at ordinary T83 TownSceneView/Action, five proofs, F16 cap50. No production `[FINISH]` and no short positive terminal.

| Checkpoint | Native evidence |
|---|---|
| Same original T84 clear | t43490/n13989068, 5/7, #168, F16 war/cap50, T84 player100/F16 0; same #9/29 and #8/27 with mounted #114, crew 84/10, HP80/30. Adopted stdout through T50 L302 and T84 L305 matches after elapsed normalization. |
| Same original zero-tick encounter | Native hand departure (32552,10824), t43490→43490/n13989068→13989074, NavalBattleView/Action, q93=0, no extra dock. Normal 22-tick original retreat to Ocean, positive q2024 Seq7190446 “提督，我們脫離戰線！”; pair and eagle retained. |
| T53 first native clear | T84→T53 337t including retreat; native street t43827/n13989860; first clear t44067/n13989891, F16 0/player100. |
| T52 first native clear | T53→T52 67t; native street t44134/n13990243; first clear t44374/n13990274, F16 0/player100. At this endpoint F16 holds T50:11, T51:60, T83:89; T84 is still player100/F16 0 and MD2034. |
| T52→T83 then halt | 249t, one accepted native T83 dock q72 Seq7190483, no T93 dock (ordinary Manado invitation declined). Within this helper, Seq7190481 q100 “泗水城正在砲擊庫恩商會艦隊。” and Seq7190482 q98 “泗水城投降了……。”; first external chart on landing T84 player100→88/F16 0→10, MD2034→1924; F16 T50 grows 11→15, while T83 remains89. No new relief, plans or purchase after the stop. |

The native pair and charts affirm a **named T84 siege participates in the rebound**. The observer brackets this between t44374 and t44623, not an invented exact tick or identification of an enemy ship/internal Mode. Those extra changes do not establish that the named siege exclusively caused every percentage change or eliminated the original T83 vulnerability. No optimizing by splicing segment times, and no claim the run could have reached the endpoint cutoff. The early main-route order is the only changed variable.

## Readback and stdout

- 302 same=True sha256=af044b218b65e666fe7e7999c990035aa07d05d4ec415689b06cca83cd76f0ac
- 305 same=True sha256=b323a32c407aa07b89e11c3824882d4f660d064b42900cb55b7e5c5da2da93c9

- [Complete masked stdout](run.stdout.log.gz.b64): `base64 -d run.stdout.log.gz.b64 | gzip -dc`. Original capture SHA-256 `6f0ced44190b4071bfe4b1de20aacebc1509daed98de3fd1bd5758b3430364f8` (67162 bytes), published text SHA-256 `4f4e4bc29a2927e37b5ebb1632694468b8e7d54e627e286053f2af843fb869e0` (66938 bytes, 386 lines). Compressed content SHA-256 `a023b2dd25240f822d038ebf9b747bb8966f9bcad8ef0c24b7cb561a655c5bc5`. Only absolute cloud working directory prefixes were masked, no event or output lines removed.
- [Launch and exact process exit](run.receipt.log); [scoped chart / native events](run.visible-windows.log); [original clearance limits, patch and compilation proof](PREFLIGHT.md).
