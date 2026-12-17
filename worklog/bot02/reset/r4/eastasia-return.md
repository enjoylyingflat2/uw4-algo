# R4／華梅東亞收尾：前置不能塞進京城，實測兩種收官航路

對照 bot02/huamei-b@af5091d1669fcaeb746bb74108f1bfa7a3b91fa2 的 W11（`worklog/bot02/reset/r3/india-cargo.py`、`india-cargo.log`），種子 503003，正常資源從標題開局，可見舵，Core f65a9713691fa784f2ab7332ec59044dd190a08a，data fingerprint 8f495a4803c97ec0fa1136b9，釘 Sprint 1418fa6b842810bcf05d77ae959f0a05cdea835c。未改 Core、未讀或變更亂數、未注入狀態，--notape，不是官驗 B 成績。

## 哪些硬鎖、何時能移動

- 京城 T57 的 E142 乙鳳／#142 不產生 E278 所需旗4。旗4 要東南亞廣場 E141；大阪 E278 還要酒館櫻子 P231 TalkMark>0。這是 trigger 明文，不是 Bot 自己加的第六證門檻。
- 大阪 E278 → 澳門酒館 E279／碼頭 E280／總督府 E281 → 大阪 E282 開城門（`0xa23b0b01`）。E277 城門內容先查 #171（卡利亥特公會）；E96 進大阪遺跡後設旗34，科爾夫 E305 需該旗（`0x22ffffff`），才給 #179。不能只因 V22 可到達，就把大阪澳門劇情刪掉。上述 E 編號是資料 event_number，`required_events` 陣列用零基記錄索引；例如 E282 吃的 280 = E281。
- #152 不是 E278 門檻，理論上可整段前移；但水格估算即使允許首趟到 T81 就立旗4，改 T81→大阪→澳門→T47，扣掉原初段航路和後段省下的大阪⇄澳門，淨多約 **2,874px**。若到 T47 才先往大阪，淨多約 **5,592px**。這是幾何估算，不等於天數。因不是順路且風場未知，不開整局去賭。
- E108 可在杭州先拿 #186（東亞第一、對 F17 適當關係或解散），E109 必須 #179+#186、在東亞碼頭合 #160，才能搜 #153。幾何光把合圖港從杭州挪到泉州，V22→港→證只少約 428px（澳門近似），還要早期另外滿足 #186 及開港；不優先。
- E54 七證到手；E56 在杭州 T54 且 E54 已跑。僅拿到 #153 不能報完賽。#153 到杭州 198 個直線取樣點中 169 個陸地，不能直切，水格路約 1,999px。`eastasia-wet-distance.py` 是不切陸角的八鄰 Dijkstra 下界模型（16px 格心、不計風錨、敵艦及天候，非實況刻數）。

## 兩個獨立 W11 全程對照

W11：大阪二訪 D1112+47 (t53423)，V22 #179 D1133+45 (t54429)，#153 D1151+11 (t55259)，E56 回標題 D1158+22 (t55606)，rs e6ccd7ca419b7d0d。
1. **不靠北海道 V18**：確可在真操作中到達 V22 並取證物。大阪離港兩艘、讀得續航 16 天，直航 1034 刻（21天26刻），相比靠 V18 的 1006 刻多 28 刻；兩艘仍在，不把慢因武斷歸於缺糧。V18 住宿可即時消疲勞、修船可回耐久（SupplyVillageRules.cs），跳站並不只是移除選單。終局 D1159+29 t55661（慢55刻），rs 19808314f8ebce0f，七證/E54/E56/Title。編譯 4.889s、引擎 95.81s、CLI 96.131s。不採。

2. **只縮短 #153→杭州**：在原可航行格、不切角與原真舵控制下，最後一程把尋路的格邊成本換成幾何距離；不切陸地，也不另加補給港。拿到 #153 時與 W11 同為 **t55259／n14,138,012**，最後 **347→337 刻**，省 **10 刻**。結果 **D1158+12 t55596，rs 8cb49786e4440289，n14,138,809，七證/E54/E56/Title**；編譯 4.797s、引擎 102.43s、CLI 102.780s。滿帆航行，起點 (32375,7739)、終點 (33477,6629)。這是固定前綴下的小改善，不是大段突破。
3. **排除無效對照**：最早一輪幾何版在非末航分支也誤調了轉 float 的位置，導致 A* tie-breaking 改變，#148 之前已不同。它雖到 D1225+37 並回標題，**無效**，不拿它的 335 刻跟 W11 比。修正時非末航直接保留原式 `(float)(stepPx[d] / pxpt) * penalty`，不是 `(float)(stepPx[d] / pxpt * penalty)`。同資料包留下無效版本與中間一次編譯錯誤，兩者沒有納入對照。

## 複跑與合併方式

在 W11 ref 原生成器跑到已產生程式目錄，或從該 ref 生成完全一致的 `.cs` 檔，設變數 `W11` 為該絕對路徑、`GAME` 為釘住且已建好的 Core 根。包 `eastasia-return.json.gz.b64`（提交 `c8148c4da5f4d0306a3dcb32349cac570768ec88`）含兩個有效方案、獨立完整日誌/編譯記錄；`geometry3.py` 會校驗 W11 主要來源 SHA。幾何版可單獨移植，勿同時跳 V18。

```sh
python3 - <<'PY'
import json,gzip,hashlib,base64,pathlib
p=pathlib.Path
d=base64.b64decode(p("eastasia-return.json.gz.b64").read_bytes())
assert hashlib.sha256(d).hexdigest()=="c925e3606194d683e69e9a8dff1bb18fdeb2c13edac226cf9e4cbba6bbe978d5"
obj=json.loads(gzip.decompress(d))
for name in ("geometry3.py","skip-v18.py"):
    p(name).write_text(obj[name])
for group in ("geometry3","skip-v18"):
    x=obj[group]
    assert hashlib.sha256(x["run.log"].encode()).hexdigest()==x["sha256"]
    p(group+".reference.log").write_text(x["run.log"])
PY
python3 geometry3.py "$W11" prepared
cd prepared
export BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0
export R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1
export R6CASH=56000000 DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6
time dotnet build Sprint.csproj -c Release -p:GameRoot="$GAME" -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers
time timeout 580 dotnet bin/Release/net10.0/Sprint.dll r2 "$GAME" "$PWD" --notape
```

V18 對照改用 `python3 skip-v18.py "$W11" other` 並在 other 編譯執行，互相獨立。幾何版 raw stdout SHA256 `e7f52263e0717aa317369af19241d1f777f963e303d967afa594850d53496e94`；V18 raw stdout SHA256 `57c44b147403dcf0be9f1ee3a7dade6fc58ae2d4c7d3958b67a2fd49ad186eb5`。
