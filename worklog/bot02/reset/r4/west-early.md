# R4＋R3 West｜較早宣戰會不會更快？

**正常資源開局、不注入；操作等價性與官驗待核。** 沿用 [試驗環境](ui-sea.md)；R3 west 首次西行拿 #51、#21 並把 E257 租借期與新大陸重疊。四線均為種子 503003；進東南亞前共同抵 T47 D935+37。下列皆由標題走到七證、E54、E56、Title，沒有銜接不同局。

| 線 | F16 解散 | #152 | #153 | 結束 | 刻 | 引擎 / CLI / 編譯秒 |
|---|---:|---:|---:|---:|---:|---|
| R3 west 對照 |1075+21|1151+31|1230+36|1237+47|59,423|CLI 117.843，編譯 4.356|
| w3 全揭＋補信 |1048+34|1139+13|1216+43|**1223+46**|58,750|103.23 / 103.591 / 4.493|
| wdirect 只揭 T50 |1116+47|1218+25|1317+40|1323+0|63,504|123.12 / 123.833 / 17.879|
| warc 宣戰信在途探 T84、T83 |1069+21|1158+35|1240+42|1248+22|59,926|109.63 / 110.038 / 5.551|

[全揭＋補信日誌](west-early.stdout.log)：T53 清完尚無反買，D1008+41 在 T52 清完才看到 T84 被拿回 10%，D1012+41 向泗水寄出 4 封壞話，沒有回頭買。庫恩退場提早 26日35刻，後程拿回部分時間差，**整局省14日1刻**。終點碼 `219175d049428ec3`，14,180,519 操作，7,447,105 金。

只揭一港雖然 D941+31 已取 #168，比全揭 D968+47 早27日16刻；當時 T50、T84 都滿股，T84 入港前連退三次、T53 過程滿股又未揭。改成 D942+31 宣戰，信在途補揭 T84、T83，改道不再強制原地等壞話，挽回74日26刻，仍慢於全揭，故停止這條路。兩個失敗執行同留：wearly 115.186s 中止(-9)，w2 加入 0x45000000 GC 上限在 13,689,378 操作觸發明確 OutOfMemory，均未報成績。w3 無此上限獨立重跑。

## 重現

先按 [ui-sea.md](ui-sea.md) 還原到 repro，再在本目錄補五個腳本。[額外證據](west-early.json.gz.b64) 包含五次執行所有可用日誌、報表和五支切換腳本；不共用執行中狀態。

```sh
python3 - <<'PY'
import pathlib,json,gzip,hashlib,base64
P=pathlib.Path
blob=base64.b64decode(P('west-early.json.gz.b64').read_bytes())
assert hashlib.sha256(blob).hexdigest()=='a95fa527bcab4b798a973e2ebeaa822388b1d2382b7d5114c5a485911dfcc25f'
r=json.loads(gzip.decompress(blob))
P('repro/r3').mkdir()
for k in ('r3/west.py','r3/wdirect.py','r3/warc.py','arc.py','direct.py'):
    (P('repro')/k).write_text(r[k])
for k in ('wearly','w2','w3','wdirect','warc'):
    assert hashlib.sha256(r[k]['stdout'].encode()).hexdigest()==r[k]['report']['run_sha256']
PY
cd repro
R4=early python3 r3/west.py "$GAME" w3 56000000 --source "$SOURCE"
R4=early python3 r3/wdirect.py "$GAME" wdirect 56000000 --source "$SOURCE"
R4=early python3 r3/warc.py "$GAME" warc 56000000 --source "$SOURCE"
```
