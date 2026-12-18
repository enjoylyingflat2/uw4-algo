# P14 索法拉｜只修編譯／未開局

- 錨點：`5951eeb04dffc561f687e6e64335bba38cadb03e` 審查原版保留；其實際編譯失敗 transcript/manifest/終止紀錄固定在 `56af66c3bd2c136396fa724abd1602af81785f61/worklog/bot02/reset/p14-sofala/`。
- 這版唯一変更見 [compilefix-only.cs.diff](compilefix-only.cs.diff)。將 `CampaignMed.cs` 兩處無法存取的分類器，換成本地一個唯讀函式，**逐字對應** f65 `src/Uw4.Core/Rules/FleetQueries.cs:42–47`。無司令用公開 NO_PERSON/NO_FORCE，主角用 PlayerPerson.ForceId，其他用 Persons[CommanderPersonId].ForceId；不看快取 Fleet.ForceId、不加角色／旗號／越界 fallback、完全維持 Enemy 的指定司令和 optional inactive guard，及終點活躍 fleet 計數。原有 `old != null` 實際守門不動，只在該舊引用加 C# `!` 讓編譯器認出。副作用、棋局、操作、報表時鐘、原證據守門、短測時限與 (q99) 都未改。生成後和先前 P14 的唯一內容差是 `CampaignMed.cs`；`TapeSession.cs` 逐字保留 `415aa901e1cbf021be90fb0815b1f494f778b691c43ea666a05635bee814287d`。
- Pinned f65 `f65a9713691fa784f2ab7332ec59044dd190a08a` tracked source 乾淨；已核驗封存的樣例記錄：data `8f495a4803c97ec0fa1136b9`、PASS 5 fixtures、6651/6651 self replay，**本次未重跑樣例或任何遊戲**。W29 原源 manifest `f642af2ee8746d3fb45a8ae5d9181e94a2e4fca82238436d5fd26800d455f1db`、中立 `../w11-seeds.py` `d9a58417886969739ca645112e4c867176c030b38a9c2be7e199d5f69c0ef865` 均過守門。
- 實際 build-only：UTC 2026-12-18 03:44:11.633673 → 03:44:16.475757；MSBuild 4.46s、build 子程序 4.742590s、從 render 至報告 4.859757s。.NET SDK 10.0.100，**Exit 0，0 warnings／0 errors**。產出的 `Sprint.dll` SHA256 `0ce8d9cb9a42113d34fd9be7c9417ad8f1486797fada0f1d8457f4b436623599`，來源 manifest `b3f073f1e395d683a07ce42a9328545e40221ba9f879c0d0ff8f80b64db0fccf`。組件沒有啟動，沒有 seed 執行資料夾或遊戲事件。無新成績；W29 53,721 ticks 不變。
- 記錄僅遮罩私人工作目錄，其他編譯輸出、命令與時序不變。

| 檔 | 原件 SHA256 | Git 記錄 SHA256 |
|---|---|---|
| p14-sofala.py | `14d80f7ec38ca2a6e1766e527ca0d91d9f42bbc4488f212e169c7d81e84391a8` | `14d80f7ec38ca2a6e1766e527ca0d91d9f42bbc4488f212e169c7d81e84391a8` |
| build-only.py | `bcaa58f35de54b840b23cc1acd114f6acb1b4cd9b299c765641964cefbcb775b` | `bcaa58f35de54b840b23cc1acd114f6acb1b4cd9b299c765641964cefbcb775b` |
| compilefix-only.cs.diff | `7929f402e648570d9e7d03a84934673e5dd376345b2ad33617e752df16f8945e` | `7929f402e648570d9e7d03a84934673e5dd376345b2ad33617e752df16f8945e` |
| compiler.log | `c5a1040265b6ddacf20155282ef1e3e0cfeea930f4387793b5be9a58af939e5c` | `b547512df739b2a477d2ec45573deadaf0de5b496eedcb1f11ff6f31445d7472` |
| sources.sha256 | `b3f073f1e395d683a07ce42a9328545e40221ba9f879c0d0ff8f80b64db0fccf` | `b3f073f1e395d683a07ce42a9328545e40221ba9f879c0d0ff8f80b64db0fccf` |
| build-report.json | `68b49d31ad55cbd51222355c7b9a39e91f1a1fb05f34ed3f4243c1455b46d606` | `4beef5a45d74a77a3a6303699f57700977fcf266392e7cef5c7feb207bfc8c79` |

### 兩個完全分隔的入口

1. **只有編譯**（本次執行一次）：`python3 build-only.py EXACT_W29_SOURCE PINNED_GAME NEW_BUILD_STAGE`。確認生成器、父層中立 harness、Core、樣例先前證據；AST 只取 `adjust` 定義以前，不會執行遊戲入口；新的 stage 不得存在。真命令見 `build-report.json`。
2. **短探針**（本版尚未核准，不曾執行）：`python3 p14-sofala.py EXACT_W29_SOURCE PINNED_GAME NEW_PROBE_STAGE`，需相鄰父層為上述中立 harness，新的獨立目錄，不共用 build-only stage；只有經策略/根另行明示才啟動既定 seed503003，照舊限 T32／t7600、付費/新增日上限。成功編譯不會自動開始。
