# W11＋東亞幾何收尾：不同標題種子，4 新局全數回標題，未破原最快

本次四個新局均七證＋E54＋E56＋TitleView，逐局原始簽章可查。正常資源、可見舵；沒有修改遊戲、注入狀態、讀寫 RNG 或接手前綴。僅從遊戲標題以當局 uint 種子開始；`--notape`，不是正式錄帶或重播驗收。主角3，遊戲 f65a9713691fa784f2ab7332ec59044dd190a08a，data 8f495a4803c97ec0fa1136b9，Sprint 1418fa6b842810bcf05d77ae959f0a05cdea835c。

|seed|T29 早萊姆|#149|F19解散|E29|#154|#148|#150|#151|#152|#153|首標題|天+刻|操作數|wall秒|rs|
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
|503003|True|10716|18185|20133|26511|32889|39660|41738|51804|55259|55596|D1158+12|14138809|–|8cb49786e4440289|
|503004|True|10265|17507|20284|26691|32603|39721|41866|52264|55581|55937|D1165+17|13341134|93.678|9fc6154997011170|
|503005|True|10856|18888|21296|27637|33685|41311|43404|53924|57617|57957|D1207+21|13837397|96.874|c4a462c84f643ed8|
|503006|False|10279|19961|21785|28384|35729|42791|45071|55478|59208|59547|D1240+27|15117695|109.215|166ed4ffb89ce48c|
|20261124|False|10581|20844|22927|29306|37753|44706|46691|56896|60738|61062|D1272+06|14214773|99.841|eb676dec82ea5c71|

- 503003 來自 [R4 原對照](r4/eastasia-return.md)，非本次第5局。分段以事件行的絕對刻數對比，非階段結束天數。例：503004 F19 真解散 t17507；抵哈瓦那處理完 E298 已是 t17731。
- 503004 第1證快451刻、F19 解散快678刻。哈瓦那整備完 t18451，比對照 t19177 早726刻；但幽靈船 E34 第20次靠港才出（D412+44），對照只要8次（D409+40）。打完 E29 反慢151刻。#148 又早286刻，#150 再慢61刻。到首標題慢341刻＝7天5刻。若試變化，先改觸發的航次，而不是增加砲台或練等。
- 503006／20261124 在聖喬治 T29 出現種類9但物品是 #9 咖啡樹而非 #21 萊姆，未收錯單，走倫敦備用線。兩者第一證都比 503003 快，全程卻慢3951、5466刻。資料支持做全局比較，並未證明所有差額均由萊姆所致。

## 執行與資料

[啟動器](w11-seeds.py) @4768b62a7b76d96da72d6a7a6d66e19a92d47415；[四局 stdout 與 UTC 計時](w11-seeds.json.gz.b64) @3563c31405fc144ea0916778e7ffb816b93ef2ce。只編譯一次4.881s，兩局為一批。新種子在 Bot `R2Options.cs` 的 Research 工廠，從明確參數讀出 uint，透過 `TapeSession → HeadlessVideo.StartAtTitle`。工作目錄、輸出均獨立。四組編譯來源清單 SHA256 同為 f7cda591762d6236cfe3a1ce1bd5af5612382fd55d73b6ef9756b021a49c055a。
```sh
# 依 r4/eastasia-return.md @9bb0d62c9b65722d65eb5d1fbf36d6e75e508793 解出 geometry3.py，
# 以 r3/india-cargo.py @af5091d1669fcaeb746bb74108f1bfa7a3b91fa2 生成的 W11 原始碼為底。
python3 geometry3.py "$W11" prepared
python3 w11-seeds.py prepared "$GAME" new-outputs 503006 20261124
python3 w11-seeds.py prepared "$GAME" new-outputs 503004 503005
```
```python
import base64,gzip,hashlib,json,pathlib
raw=base64.b64decode(pathlib.Path("w11-seeds.json.gz.b64").read_bytes())
assert hashlib.sha256(raw).hexdigest()=="649875d2d25cb795685dbf2765f5f3c10975fdb0f5708cc3849997ba1e9edb45"
for seed, row in json.loads(gzip.decompress(raw)).items():
    log=row["log"]
    assert hashlib.sha256(log.encode()).hexdigest()==row["metadata"]["run_sha256"]
    print(seed,row["metadata"]["run_s"],next(s for s in log.splitlines() if s.startswith("[FINISH]")))
```
