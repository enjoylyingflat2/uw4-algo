# 城門11更正：真第一證 #149 在 10,418 刻，短測達標
**一次正常遊戲，1/7，非完賽。** `[MED TERMINAL] positive=True #149=True t=10418 n=13049248 goal=10524 base=10716`。D217+2，較原 #149 t10716 早 **298 刻（6 天 10 刻）**，較短門10524早106。先前只到第一門，本版在同一新 Title 局實拿第一證後即照預審停；最快完整研究仍 [53,612t](../t47-e113-receipt/RESULT.md)，沒有把298從整局成績扣掉。

採用 [exact 8f632f8d625653d79f5530df5f1afb15b03a31b0](https://github.com/enjoylyingflat2/uw4-algo/blob/8f632f8d625653d79f5530df5f1afb15b03a31b0/worklog/bot02/reset/t15-istanbul-gate11-followup/PREFLIGHT.md) 的 febf33d30f300a2e3431c085db27b05c963471018945dddfc5f234ceeb8c9b28 程式、逐檔源 manifest 27885ea180746a253b2a8ccfb148fc155e9bef4e9ad946994b659a8b80549f08；f65a9713691fa784f2ab7332ec59044dd190a08a／8f495a4803c97ec0fa1136b9、正常 Title503003／原 E113 env 和 GC、無帶、未改源/Core/主線、沒有第二次。對[前次誤驗短局](../t15-alexandria-athens-order/RESULT.md)，從啟動頭到 E267 native 返回街道的 stdout 僅去牆鐘後完全逐字相同（SHA `749d9dbd0c7e5457a446a65cc0eeac80ed002ceeff9573ce3b28721375771cd7`）。

| 真關口 | 基準 | 本次 | 實際證據 |
|---|---:|---:|---|
| T15 原熱那亞錨 | 7990 | 7990 / n12649689 | 原 #136 與同雙艦9/8，水手84/10、HP80/30、正常 q54 98金。 |
| T25 #175/E120/E121 | 8816 | 8679 / n13045775 | 原空股購入3天（144刻、國庫淨減78,620）及原 Reach；q54 313金，E137/P16/E221，#175真，這刻尚未買#164。 |
| T19 直接櫃檯 #164 | 已在較前完成 | 8847 / n13046167 | q1260「1500」真Yes，q1271實1,470，零刻、實扣與真實持有。不接委託。雅典原 q54 74金。 |
| T22 E269 同態／E106 | 9264 | **9031** / n13046578，E106 n13046584 | 早233刻，低於9072。四物與原事件/兩艦俱真，E106前65535；真出港一次後 stamp188，E130碼頭真 q54 72金。 |
| T12 E92＋回到 T22 E93 | 9797／10514 | 9520 / n13047404；**10215** / n13048594 | E92同戳真設17，T12補給q54 184金；E93一次、同戳經24日、旗33／門11真，17仍真。 |
| T22 原唯一城門 E267→E91 | 原真完成 | 10215 / n13048619 | n13048602 唯一調查 index1；q297 seq6624886「發現了洞窟修道院」、q298 seq6624887「勢力值上昇了５！」，無需q302。真遺跡8 False→True、同次 E267與E91各新增一次、#182 False→True 且#175仍持。沒有另進9或重進11。 |
| 原 E122→#149 | 10716 | **10418 / n13049248** | E122 t10215/n13048628 真耗 #175/#182 → 真#156，後 q54 262金照原滿補W/F300/300。海搜203刻，正常 OceanScene／原29和27／僚艦真#114，84/10人、HP80/80與30/30、兩類水糧254/254，真持 #149 立即停。 |

拆帳：T15→等價 T22/E269 1274→1041（−233）；T22→T12→T22 1250→1184（−66）；E93至真#149 202→203（+1），合計−298。候選改動窗口各腿沒有原生海戰幀或所監看的額外募兵/救援；這是觀測結果，不是舊共用助手在任何情形都保證中途攔截。機器 UTC 2026-12-18T16:20:19.661453468Z→16:21:40.666254629Z，81.004801秒。原 driver 用預期 `[MED COMPLETE SHORT]` 終止而 exit2，成功依 true native terminal，沒有 E54/E56 或 Title 首返，不是程序差錯/完賽。

## 永久證據
- [真 launch / exit](probe-launch.log)｜[原生日誌節錄（含 q、逐艘和股份）](native-checkpoints.log)｜[全部 stdout/stderr](probe-stdout.log.gz.b64)；环境原檔33617 bytes，SHA256 `e641b517e94fafda1e2da03ba3fd7cb5c52e8ec265b679d07ad6ce397db457c3`。Git 共享版只替換 4 個 traceback cloud 根路徑，解壓 33489 bytes、SHA256 `28eb7b9c251bdb4a678beac41e4afd1bb9dcf7b4053fb83ccf4b218dd59ed449`、gzip `19a28c02516ba401c3c0e8550ecbcacb5caae4e62784a55b9ea55186f5fd58e8`，Base64檔 `6d3c90361eaca9b808a1bb24d0ba7385c0f04386ca66970dfbc583addba15118`。讀法 `base64 -d probe-stdout.log.gz.b64 | gzip -dc`。
- [實跑15件完整 Bot 源包](exact-source.tar.gz.b64)（全部 .cs/專案文字，無 Core、seed dump、裝置資料、原素材或操作帶），gzip SHA256 `332731ea849e5758525d7010ab9cf0f525b51ef371bb0142954b90c7da8e411f`、Base64 `adac35105688f4832e3abe7be5ddb21dda4335e76b19aab75724ad56acbb7b70`。解壓後逐份 [source manifest](source-manifest.sha256) 核對，exact build [歷史檔](BUILD-EVIDENCE.md)可重建。沒有額外開遊戲或延長本局。
