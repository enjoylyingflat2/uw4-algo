# 李華梅 B｜T32→T13 短測一次：HOLD，未驗收

**確實走到 T13 的原生進港後事件畫面，t7566＝D157+30，從綠角出海後 528 刻。還不能算到達可操作的街道，更沒拿到 E58／P17／#124 或離開 T13。** 短測白名單看到未知互動對話，在送出「繼續」之前停止。已停止，不重試；既有 Bot02 53,612 刻成績沒有改變。

| 實測 | 證據 |
|---|---|
| 標題／Core／資料 | 李華梅 3／seed 503003／`f65a9713691fa784f2ab7332ec59044dd190a08a`／`8f495a4803c97ec0fa1136b9`；原 E113 環境加短測唯一旗標；無帶、非官驗 |
| 精確程式 | `6c2d77e937f52fb2ae386916f58d89cd19e4977b`，同 [預檢與雙審規格](PREFLIGHT-v2.md)，Sprint.dll `19d40bfb53b1c5040ffed6b5c6ab422b36a5b37004b9cd11b5d2192f34c63506` |
| 原錨點 | T32 街道 t7038／n12647470，53,529,281 金，碼頭前15天 |
| 原生手動出港 | t7038／n12647476。q54「用５４０枚金幣來補充嗎？」答是，q92 31 天及 q93「離開綠角。」；29 型 250水/250糧、84員、80/80；27 型 50/50、10員、30/30 |
| 第一停點 | t7566／n12648573，T13 `EventBackView/EventDialog`，沒有 msg ID，未知互動對話；53,528,741 金（僅淨少 T32 補給 540）。候選在原幫手接收 T13 原生進港確認後的第一個不被識別的對話停下。原輸出沒記該句或 cue ID，**不能判斷是否真 E58 或是另一個事件** |
| 及格線 | 實際 T13 出港 ≤7577。停點還剩 11 刻，但沒取得 E58/P17/#124、未見 T13 原生出港或逐船水糧，不把原先 t7769 出港和這次 t7566 當作同端點節省 |
| 真時鐘 | UTC 2026-12-19T07:57:31.380913+00:00 → 2026-12-19T07:58:43.423967+00:00；72.042179s，原程式 71.61 秒；rc2，非 180 秒超時 |

不能以本次結果斷言這條路不可行，也不能宣稱省了四天。不放寬對話條件或猜測跳過；若日後要再查，先用現有原生素材辨識該事件，不在本授權下追加任何操作。

### 機器記錄

```json
{
  "start_utc": "2026-12-19T07:57:31.380913+00:00",
  "status": "one-shot",
  "hard_s": 180,
  "commit": "6c2d77e937f52fb2ae386916f58d89cd19e4977b",
  "receipt": "0675666f1b1b586a2580d4db5defa76885131015",
  "dll_sha256": "19d40bfb53b1c5040ffed6b5c6ab422b36a5b37004b9cd11b5d2192f34c63506",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "seed": 503003,
  "no_tape": true,
  "options": {
    "R3WIND_START": "loan",
    "BOT02_MODE": "x2",
    "R5G": "mix",
    "R5CAP": "joint99",
    "R3WEST_INN": "0",
    "R3WEST_CROSS": "1",
    "R3WEST_CARGO": "1",
    "R3WEST_E29": "3",
    "BASRA_REST": "1",
    "R6CASH": "56000000",
    "DOTNET_GCHeapHardLimit": "68000000",
    "DOTNET_GCConserveMemory": "6",
    "UW4_SHORT_T32_T13": "1"
  },
  "end_utc": "2026-12-19T07:58:43.423967+00:00",
  "wall_s": 72.042179,
  "returncode": 2,
  "raw_stdout_sha256": "d58deb46ac4edd3c4cd2498d5ca400eb2189c5ac9213fecab1dacdc94ee6f4af"
}
```

原 stdout 9936 bytes／83 行，SHA-256 已在機器記錄。以下保留全部內容，**只遮 10 次私人工作目錄**，未裁事件、數字及順序：解碼後 9766 bytes、SHA-256 `f077d8708886294e3afa98aa93de011ff756dab9f130b37802d3f91d8a3c504d`；gzip SHA-256 `f25c282fba44aae6d1da6f7a4c49f652cc4348f97e75e8b05d4cce7b5d97d81b`。將單行內容另存再用 `base64 -d log.b64 | gzip -dc`。
```text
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
```
