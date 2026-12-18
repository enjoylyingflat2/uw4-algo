# F17 incoming truce diagnostic — no alternative receipt

**No candidate.** The unchanged original route crossed the scoped window and reached native Osaka streets. There was **no positively identified F17 incoming truce question q382** in the window t49762 to first Osaka street t50553 (no matching named prompt or receipt), so there is nothing to change from No to Yes for this route. Do not extrapolate beyond the single scoped seed/run. Neither a new route nor any game time saving was tested. Current B best remains **53,612 ticks**.

## Measured original route, exact native observations

| Original state/action | Native evidence |
|---|---|
| Manila scope start | t49762/n14001560 T49 street, #159, E141, F17 at war. |
| Sixth proof #152 | t49914/n14002064, true ordinary sea HUD (33782,8509), waters 205/202, 13 days, original #9/29 crew144, #8/27 crew10 with mounted #114; F17=2. |
| Native Hangzhou dock | q72 Seq7191035 “停靠在杭州嗎？” Yes; t50137/n14002600, F17=2, true streets; sea before (33486,6632) W126/F126/8 days. From #152, **223 ticks**. |
| Original Hangzhou dispatch #1 | Native named q1304→1315 Seq7191043→7191044; debit 1,000 and t50137→50185 after next original dialog action. |
| Original Hangzhou dispatch #2 | Native named q1304→1315 Seq7191046→7191047; debit 1,000 and t50185→50233. |
| Original Hangzhou dispatch #3 | Native named q1304→1315 Seq7191049→7191050; debit 1,000 and t50233→50281. |
| Native Hangzhou release | q93 Seq7191053, t50281/n14002639, sea (33486,6632), W/F 250/250, 16 days; F17 remains at war. Three verified sends together **3,000 gold and 144 ticks**. |
| F17 genuinely accepts a player-originated truce | t50544/n14003335 offshore (34948,6168): native named q373 Seq7191064 “親筆信已送到來島家。” → q384 Seq7191067 “來島家同意停戰了。” The same original operation shows F17 **2→0**. This establishes an accepted player-originated letter, not which dispatch produced it or whether a prior dispatch was relevant. |
| Native first Osaka streets | q75 Seq7191070 “在大阪停靠嗎？” Yes; t50553/**n14003355**, F17=0, original two ships and #114, before any Osaka facility; E278 still untouched. Last leg **272 ticks** (normal observed retreat 24 of that window); #152→native T59 **639 ticks**. |

Original uninstrumented stdout logged its T59 after returning from its sailing helper at **n14003356**, one native operation after the observed first genuine street frame but at the same tick. The diagnostic's explicit earlier-street fail-stop therefore reported “first clean T59 street arrived before exact operation”; it did not send that next operation, reach an Osaka facility, or represent a divergence in arrival tick. Original ordinary stdout normalized exactly through both T49 and #152. This is an absence over the original route until arrival, not a claim about other seeds or future letters. No geometry is run: without an eligible receipt there is no meaningful candidate input.

## Single-run receipt and archives

Exact `05cce7f94eb64e39e5a96117e6bbb12c505b1eef`, DLL `e6e5a6dcb4ad368e02ea40c2ffc9aa22ffbfb548b17f816d70de1359a3b3dd97`, original Title 503003, clean f65, fingerprint 8f495a4803c97ec0fa1136b9. Normal adopted environment and `BOT02_F17_INCOMING_OBSERVE=1`, no tape/sign, 180-second cap. Native executed once `2026-12-18T21:39:29.082274Z`; process returned 2 at `2026-12-18T21:41:07.882538Z` after **98.800053889 seconds** (native JSON 98.22 seconds). No retry and no `[FINISH]`.

- 357 same=True sha256=4edc8841b936a7f5f05d1abfbcb6a0730234e8e3a73aad9e774a0832c1b8c4ec
- 358 same=True sha256=760583ffd6d313a4704f9b9b1bf6091be7f7cad7eba2c250bfa46a9f25eec035

- [Complete masked stdout](run.stdout.log.gz.b64), recover with `base64 -d run.stdout.log.gz.b64 | gzip -dc`. Original SHA-256 `438437e39d8f9e419f28550fb63e2051686b38ca134d00dec71ad9ec905a3c94` (48781 bytes); published plain UTF-8 SHA-256 `6381591974e733cf6a3627dbe79ee60080da4d500cb97596c38b61c4de649130` (48525 bytes, 390 lines); compressed payload SHA-256 `89cc6b82988641bdcdf47856a73275b8a3bed70fd4698fe338391dd2bc33d86e`. Only absolute cloud workspace path prefixes were masked; no original output lines removed.
- [Launch and exit receipts](run.receipt.log) and [native diagnostic observations](run.visible-receipts.log). [Exact unchanged-input observer](PREFLIGHT.md).
