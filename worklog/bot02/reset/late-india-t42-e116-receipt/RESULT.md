# E116 同局收據短測｜真補證成功，T38停，未達速度目標

**E116 確實在原 Reach 裡先播給 #177，不必再進酒館；本局續至巴斯拉第835天又19刻（t40,099），仍四證。** E274 正常過＋48；第一個通常公會進門未驗到一次新 E276，依規立即停。沒有到 #151／五證首麻六甲，不是完賽，不重開；最快完整仍是 53,612 刻。

| 錨點 | 正常同局原證 |
|---|---|
| T37 接原共同段 | t38813/n13507588、4證、#9/29＋#8/27實掛 #114、84/10員、兩船耐久80/80＋30/30、實水/糧158/156（不是舊「補滿」文字）。q54答是572g，正常 q92 31日、q93，實補300/300，同刻離港 |
| T42 首到這個晚段港 | t39235/n13508280，正常手航422刻，無海戰、無他港，仍原兩船；原酒館侍女 P226 TalkMark2，Played(116)=0/Completed=False，#177 flags=8 未持 |
| T42 原唯一同刻 Reach | t39235/n13968601，IN30→1906（對手1836、第一），耗15,995,286g；同世界，真 E116 Played0→1、Completed False→True、#177 flags8→12／未持→實持。原生三句 Seq **7171891、7171893、7171897**；`[LATE INDIA E116 DECISION] source=same native Reach explicitTavern=0`，沒有再進一次酒館 |
| T42 普通出港 | t39235/n13968607，q54正常付170、q92 31日、q93，實補各300，依舊84/10、#114、原艦 |
| T38 巴斯拉真到 | t40051/n13970761，T42→T38耗816刻；1次正常海戰撤退15步，沒有損船換員，實水/糧139/141，IN1906 vs1873，仍第一。照原兩位 P21/P26 任艙 |
| 真 E274、旗30 | 正常船廠一次 t40051→40099（48刻），n13970771→13970794；之後旗30真、#177仍持、新公會輸入前未持 #184 的守門已過 |
| **首次未過：T38 E276** | 普通進公會一次，t40099/n13970794→13970800（0刻，6動作），回真街道，沒有新增出港、海戰或異常 q。舊守門要求新播一次且完成，沒有獲證：`T38 E276: new event/same street/expected elapsed not verified`。沒有直接觀察更早事件播放號、也沒有到其後 #184 持物核驗。未接 E117／住宿／#151 |
| 兩短測端點 | #151≤40425：未到；五證首 T47≤41040：未到。無 `[LATE INDIA #151]`、`[LATE INDIA TERMINAL]`、`[FINISH]`；exit2 是失敗停，不拿它充結果 |

## E276 沒過與速度預算

旗30不是本局首次明確缺項：程式已通過 E274 後真 flag30 的檢查。釘 f65 同港公會表序有更前的 [E236](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L238)（含當海域IN≥1000可過的公會事件，腳本 scene-switch 回街），另有 [E238](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L240)，[E276](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L278)較後，條件字0x1effffff表要求旗30。採用版這裡原有最多3次正常同港公會入內；這個短測只許一次。前一事件回街是本局最符合劇本的解釋，**原始輸出沒印 E236／E238 的真正播放記錄，不報作實測，也不推定再進一次必成功**。

即使公會問題零刻解完，t40099還需原一次住宿48，至 #151 時限40425只剩278個航刻。離線 16px 水格靜態對座標約3118px，平均需約11.2px／刻；不把此估算當真實航速或已證上限。候選起步至 T38 已用1238刻，不能把第一條不同目的地的422和採用版直抵 T38 的827簡單相減成「省405」。到 T37 前的 276 行把牆鐘欄正規化後與採用版逐字一致，確認仍是同一真前綴。

## 原件

- Exact `9eb68a50c6a0dd9831fd0c200462c37da892dbde`，DLL 25483ada1a6fac0056d59b5dbb2f9a15a8d04bbdec8df02550d2dfef35dc4802，manifest 3feb7b4cdb341427ababf0b834a56c31d5a495a4ea2c74d45d858bd72d09dd3c；[雙渲染、0錯0警及71項純測](BUILD-EVIDENCE.md)。正常 Title503003／clean f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9，同正常環境／GC、無帶、硬180s、無逾時。唯一 UTC 2026-12-18 19:05:39.782484309→19:07:11.625901356，牆鐘 91.843619181s（原生91.24s）。
- [stdout＋stderr 合併原件](probe-stdout.log.gz.b64)，只更換7處工作目錄前綴，不裁日誌。恢復：`base64 -d probe-stdout.log.gz.b64 | gzip -dc > masked-run.log`。原 42126B SHA256 `f02ea7f00bdb55613deeb263a71edb55213bdf2ef9d7da81004b75f66169346a`；遮前綴後 41902B `b152515d72bd129d07b95f32354e084e257e6682777729faa80a07752fd55c7b`；gzip `fc44add6ae37ce218b3c76948f36ad7af9b1804dc1ac2a4f328d459a2a916273`；Base64 `8c0483c5a2f69a1aeafc9728393c05a9138199dedfca430eaeed95718c96af14`。
- [原生檢點摘錄](native-checkpoints.log) SHA256 `e4fe8b897172742e1b53c7dab57a8d84590c6b9df24bf9e07ddabf42a659111c`；[原起訖](probe-launch.log) SHA256 `f1fc46f720c9c405c3f7e0e8e8c16624bfff519a47b66386d91be113e72bc9f9`。不提交為正式操作帶；這個短測沒有續跑或第二局。
