# R4｜先從安勃那壓掉泗水反買

**正常資源開局、不注入；操作等價性與官驗待核。** 無帶新局、沒有改 Core、不讀亂數。舊 `SoloMax RESEARCH` 標頭不是起始錢：打開 `ui/relay.py` 可核對它移除 ResearchInit()、改以標題新局和 R6Open 操作。種子 503003，f65a9713691fa784f2ab7332ec59044dd190a08a，8f495a4803c97ec0fa1136b9。特別待核是原 Sprint 的 SteerRudder 任意角能否由實際介面輸入。這不是正式 B 版交件。

| 真資源實驗 | F16 解散 | #152 | #153 | E54+E56、七證回標題 |
|---|---:|---:|---:|---:|
| 5be7d8e R6.3+x2+mix | 1122+38 | 1197+0 | 1276+23 | 1281+29 |
| R4=early | 1089+29 | 1165+0 | 1243+6 | **1250+34，60,034 刻** |
| R4=detour | 未解散 | — | — | D1130+16 T82 撤退超300步失敗 |

* D0 #94 售3次至16萬，D10+16 離岸空搜三萬次，五位成員合成等級200，D30+16 #105 售736次至56,008,102，三段各自不走時。
* 對照 D1037+19 已清掉泗水，D1045+10 敵反買10%。在安勃那 D1054+13 就決定用4封壞話處理，不等到繞完回頭買。D1058+13 發完，D1089+29 庫恩退場；成本4天已經計入，整局淨省 **1,483 刻（30日43刻）**。留到 T52 才處理再繞回該港的另一方案未完成。
* early：14,166,041 操作，結束標記 `2ff9609d0bc4d3ff`，引擎 105.72s / CLI 106.061s，編譯另 5.962s。detour：105.16s / 105.516s，編譯 6.072s。
* 單改動在 [real.py](real.py) 的 TryCover84；[完整輸出](ui-sea.stdout.log) SHA256 `2a88f2b063b5d5c5dc35bbacf9995114724d69d0df2679094b934d72d2629dd3`。

## 重現

SOURCE 指向 `codex/huamei-b-sprint` 之 1418fa6b842810bcf05d77ae959f0a05cdea835c 版 `tools/huamei-b-sprint/` 原始內容。GAME 指向上述 f65 版根目錄，兩者用絕對路徑，.NET 10。壓縮檔包含兩次完整日誌、build、report 及 6 支實作檔案；解包只還原這 6 支到全新資料夾：

```sh
python3 - <<'PY'
import pathlib,json,gzip,hashlib,base64
P=pathlib.Path
blob=base64.b64decode(P('ui-sea.json.gz.b64').read_bytes())
assert hashlib.sha256(blob).hexdigest()=='ca7e9a655cec76f633c90501de35814ec99597a052710b6cba5c86effc312a29'
r=json.loads(gzip.decompress(blob))
P('repro/ui').mkdir(parents=True)
for k in ('real.py','f19.py','run.py','ui/relay.py','ui/run.py','ui/R6Relay.cs'):
    (P('repro')/k).write_text(r[k])
for k in ('early','detour'):
    assert hashlib.sha256(r[k]['stdout'].encode()).hexdigest()==r[k]['report']['run_sha256']
PY
cd repro
R4=early python3 real.py ui "$GAME" early 56000000 --source "$SOURCE"
R4=detour python3 real.py ui "$GAME" detour 56000000 --source "$SOURCE"
```

### 另：早期揭港反例（舊滿值診斷，不與上述成績混算）

[x2-scout](x2-scout.json.gz.b64) 19 局中 3 局到片尾，16 局中斷於萊姆。T57→50→51→47 比 D27+4 晚 8 日38刻、最後靠 27 批公會委託在0刻花3,095,400拿到 #21，片尾 D1327+20。改走 T57→83→84→50→51→47 晚 11 日29刻，片尾 D1319+12；再加 T47 提早壞話令庫恩退場 D1123+2→1118+20，反而片尾 D1321+35。早期探港本身已提高成本，沒有整局收益，故不移植。
