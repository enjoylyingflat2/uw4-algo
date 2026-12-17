# R64 補跑：F4 首次布魯日入股，由 #8/P39 已停泊後進場投資

**診斷成功，不是完賽。** 在精確 R58 原輸入上只修正觀測器臂門，不改任何玩家政策。首 R64 因同刻對話尚未播完過早停，原檔在 [0239b170](https://github.com/enjoylyingflat2/uw4-algo/tree/0239b170e2999637b48eff5b9cb76e276310281c/experiments/bot01/w21-r64-f4-first-t3)，保留兩次各自完整原檔。這是唯一核准的補跑，已退程序，沒有第三次。

| 既有動作觀測窗（左開右閉） | 原角色／狀態變化 | 日期和股份 |
|---|---|---|
| 29303／n13433194 | 真 T1 TownSceneView/Action 啟用，先前 n13433180 的 Inn/EventDialog 保留原輸入不啟用 | T0 我96/F4 0；T1 我5/F4 95；T3 flags3／已知開港、F1 54、F4 0、我0 |
| (29591,29639]／n13433245→13433246 | #8/P39 詹姆玆‧克利福德在 T1(19624,4312) 停泊 mode1；後 mode2 朝 T3、出海、route104 | 唯一午夜29616，9/10；T3 仍0 |
| (29927,29975]／n13433299→13433300 | #8/P39 原往 T3 mode2 且 AtSea；後真停 T3 海路點(20248,4312)，route201，非 AtSea，仍 mode2 | 唯一午夜29952，9/17；**到港本身沒有買**，T3 仍沒有 F4 股份（F1 55） |
| **(30023,30071]／n13433323→13433324** | 主隊在 T1 的原生 `AdvanceDialog()`；**唯一 #8/P39 已停 T3 且 mode2→1**，艦表和座標維持（另 #24/#25/#46仍不在T3，#42遠處不活躍） | 唯一午夜30048，9/19、不是月初。**T3 F4 0→5**，F1仍55，F4首都仍T1 |

這是正常泊港的 mode2 進場買股，**不是月初直接寫股、不是 T1 壞話本身生出 T3、不是抵港當刻**。釘版 `NpcFleetRules.Tick.cs:657–662,757–760` 指向停港日結派發，`NpcFleetRules.Trade.cs:16–56` 的 `NpcInvestShare` 買最多5點並回 mode1，`TownShareRules.cs:512` 是首次寫進空欄。上表是原生動作前／後觀測，30048 是該動作唯一午夜及機制推定時點，而不是獨立逐刻 Core 探針。費率依實 T3 經濟3,039、武裝1,900，單位 `1519+950=2469`、五點預期12,345；F4帳庫實減12,513（436,048→423,535），餘168不強行歸因。沒有月初、涉T3在途計謀／新事件／事件掃描。當次唯一到期係 T1 K8 slot4, expiry30023，該港 F4 4→1，和 T3 買入是同日不同結算。全段沒有經過月初 t29184/30624。

## 純性、停止和證據

- 舊已發表的 t17887 / n13163283 / RuleSig `72f7228f44a64ddb` 原樣，真 `EnterFacility(2)` 後 n13163284 正常船廠選單。R58 的 F19、E127、哈瓦那E298、鬼船E29、#180、#154、倫敦 t27320／E261 共八錨皆吻合。
- 精確起點第一次舊動作是原生 `EnterFacility(7)`。其各自讀取：動作前 `abaf7a03c1f07202→abaf7a03c1f07202`，動作後 `5c9a41a7ddb67f74→5c9a41a7ddb67f74`，兩側 FlowSig 也各自不變。正常遊戲動作本身有變化，並非讀取不變等於輸入不變。
- 首陽性 t30071 / n13433324 即拋診斷停止。原 R58 的 `WithHuameiAsStaff` finally 清理原樣嘗試一次 `OpenDeck`；TavernMenu 拒絕，故程序最後 n13433325 但同 tick=30071、同 T3=5、同 RuleSig `9ed6f0441b2ec83e` 和同 FlowSig，沒有後續成功操作／遊戲進展。程序 exit2 / RESULT_JSON ok=false 是研究止點，不是丟存檔或完賽失敗。
- [初始／終點時鐘純測](unit.log) **14/14**，推遲同刻早操作、阻擋錯畫面及超界，末刻未達原 n 不會提前停。編譯單測需用獨立小專案，不加到 Sprint 的 .cs 收集裡。
- [完整原始 log](full.log.gz) 解開 876,524 bytes SHA256 `5b43cd7bdb71dee786ed25939ed83c87b2f615bf7c40a6e530538bbea32b219b`，壓縮 Git blob `706f4803d0f17a81a35792277465285b619e366d`。[關鍵未改原行](gate.log)／[建置](build-offline.log)／[執行](execution.txt)。PID46 台北 2026-12-17 23:26:01.138118844→23:27:41.275752999，單次 build 5.628s／0 errors（4 nullable warnings），run 100.134s。
- 基線 [R58](https://github.com/enjoylyingflat2/uw4-algo/tree/2d5a6b505ec34b0b4c62fc6a507bd97ca0525fb1/experiments/bot01/w21-r58-veracruz-transport)，[canonical patch](r64-canonical.patch) SHA256 `8ad9b2711ed03bea780459948510cac717ee469dbc3c2f61d201a7d9d3796806`；若以首 R64 copy 為底，只套 [pair-only patch](r64-pair-only.patch) SHA256 `29e9212ac102c1a19fc0952df56f7eb6f682856503e20ace822884516570e951`，兩版本 TapeSession 相同。補跑以前 patch和純測已封 `a748b97ef9ebe7f9591914b6b57e0fdedf64080b`。Core `f65a9713691fa784f2ab7332ec59044dd190a08a`／data `8f495a4803c97ec0fa1136b9`／標題503003，用原 R58 `R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000`；正常 launcher `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`。不動 Core/main/Windows/亂數。
