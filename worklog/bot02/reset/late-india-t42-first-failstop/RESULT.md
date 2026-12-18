# 晚印度 T42→T38 唯一短測｜止於 T42，未達標

**第817天又19刻（t39,235 / 4證）在卡利亥特 T42 停止。第一段航行成功，升勢力也成功；未確認從該次補升後的 #177 狀態，因此沒有送下一次進酒館或向巴斯拉出港。** #151 和預定五證 T47 均未達，未完賽；採用最快不變，仍是 53,612 刻。未重跑，沒有正式操作帶。

| 同局錨點 | 原生實測 |
|---|---|
| T37 真原始街道 | t38813 / n13507588、四證，同 #9/29 與 #8/27實掛 #114，員額84/10、耐久80/80及30/30；水／糧158/156、續航16日。這證實原「補滿」只是標籤 |
| T37 唯一原生補給與離港 | q54實付572、同刻 t38813/n13507594，真 q92 31日、q93；水／糧300/300，正常 Ocean/Action、無招募維修 |
| T42 真到港 | t39235/n13508280，航程422刻；無退戰、無他港，續航22日，水214／糧215，同艦與員額 |
| T42 一次移位的 `Reach` | 原地 **0刻**，IN `30→1906`、對手1836、名列第一。金28,828,940→12,833,654（−15,995,286），n13508280→13968601；窗 q93=0、戰畫面0、異常0 |
| 首停｜T42 | t39235/n13968601、`no extra raise/stock/elapsed allowed, native E116 door not proved`。不發外層下一次 E116 造訪，不去 T38 |
| #151 ≤40425、五證首 T47 ≤41040 | **均未達**；沒有 `[LATE INDIA #151]`、`[LATE INDIA TERMINAL]` 或 `[FINISH]`。exit 2 是此失敗停，不是成功 |

## 首停能確認什麼

日誌證明仍在 T42、沒花一刻、已達原設定目標且排名第一，沒有額外出港或海戰。守門另外要求 P226 TalkMark2 及 **未持 #177**；最後輸出沒有各自列印 P226 或 E116/持物，不能把未列印當成證明未觸發，不宣稱已拿 #177。

最吻合的**靜態解釋**不是航路或錢不夠，而是「原生酒館反覆進門」與新守門互斥。原 `Reach` 每輪叫 `TreatTavern`，每次先走原生 `EnterFacility(4)`；[Core 在設施流程開始前掃事件](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/TownFlow.cs#L69-L81)。[一般請客每輪至多 +1](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TavernCargoRules.cs#L509-L550)，所以從 30 去1906必先經過第一名門；[E116 僅需第一及 P226 TalkMark2，正常酒館可事先發出](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L118)，不像直到 Reach 結束才可播。若內部進門已原生給 #177，後置 `!Item(177)` 正會停。本局沒有該物或 E116 played 的直接輸出，所以仍分類未確認；不事後放鬆門、不重試。已從相同採用版逐行比較到 T37，共 **276** 行，僅正規化牆鐘 `elapsed=` 欄位就全部相同。故第一航腿422刻有真起點，但不能跟前往不同港的原827刻相減當成整段節省。

## 真實執行與原件

- exact `370a1abd607f8f1edc64b4ba3b171362506d30be`／f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9，正常 Title503003、無帶、原 env/GC；[雙渲染與0錯0警、55/55純測原件](BUILD-EVIDENCE.md)。已核 exact DLL `e625b6407dbf0bdfb3bfb830c09e3aefac5f22ea109b725d38f76bb6606e2e93`，manifest `644d60f12381ec5c888c6b4baf0c1e250f479ad9e070d33c3a8b12e160870a1d`，獨立目錄，硬180s，未逾時。真起訖 UTC 2026-12-18 18:34:10.270810532→18:35:37.859278330，牆鐘 **87.587900138 秒**，原生程式87.06s，exit2。 
- [全部 stdout＋stderr](probe-stdout.log.gz.b64)，僅在6處堆疊／錯誤文字用 `<CLOUD-WORKSPACE>/` 取代工作目錄前綴，無別的裁切。恢復：`base64 -d probe-stdout.log.gz.b64 | gzip -dc > masked-run.log`。真原件 37229B SHA256 `f4a962f3da9a8b15c42d048ceae5a60538eb20bb02369916bf6c4a4eef38b9c7`，分享 37037B SHA256 `c4331bfb31b3147104df0d9109c3dbf64cd496af7d2eebce018986fc05c6540d`，gzip `52675e6844413c93b1e3f221afad8d9630e3616430ba516a176adc1bec5cfe86`，Base64 `15b380154033d9491367fa993c155b1956bba9788b21a8f0d19bfded94bd54cb`。 
- [原生檢點摘錄](native-checkpoints.log) SHA `04678507ced3ac26d232e7c7d48a60e4e6558efa93cfb008c64cb9cddafad15f`；[原啟訖](probe-launch.log) SHA `54ade1b598c48b5aafc561b010de6fa869f1a3707bf0561a37b41e4865398061`。沒有另跑隨機狀態或保存機密工作區內容。
