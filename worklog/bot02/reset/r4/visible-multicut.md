# R4 / 真舵戰術驗證：近戰提早，新大陸之外輸回去

李華梅 503003，Core f65a9713691fa784f2ab7332ec59044dd190a08a，Sprint 1418fa6b842810bcf05d77ae959f0a05cdea835c。只改演算法與觀察；正常資源從標題出發，未注入、未竄改亂數，VisibleSteering 映射，--notape，不是官驗成績。兩個新試驗都拿到七證、E54、E56、回標題。

|節點（累計刻）|R5 joint99 對照|v 近戰|v2 近戰再略過來回里約|
|---|---:|---:|---:|
|F19|18746|18154|18154|
|#154|26929|26571|26660|
|#148|34960|34640|34634|
|F12|40964|41527|41693|
|#150|41864|42166|42218|
|#151|43831|44875|45248|
|F16|50545|52844|52867|
|#152|55229|56853|56918|
|#153|58816|60586|61145|
|E56→Title|59158|60937|61411|

- v：t17545→17561 見 F19 #23 近身時，向敵旗艦靠攏，T65/T66 敵股從 71/3 降為 69/1。F19 早 592 刻；#154 仍早 358 刻，但 #148→F12 多 883 刻，#150→#151 多 742 刻，#151→F16 多 1,255 刻。E56 D1269+25（rs a1707cc399aa602f；14,231,346 操作）總慢 1,779 刻。編譯 4.772s，CLI 111.459s，引擎 111.08s。**保留短戰消股原理，但不指定每局必戰**，不同時序影響後段，不能把局部快直接當全局收益。
- v2：只在 v 上刪 T69→V2→V7 與回程的兩次 V2 停靠。V17 的 E301（需 E127，即記錄索引 126）早 17 刻；V4 回 V7 耗 1,096 刻，較 938 刻多 158 刻，返 V7 已一船而 v 為兩船。T69 的 E128 反晚 128 刻，#154 晚 89 刻。E56 D1279+19（rs 81ed77e59decb959；14,160,480 操作），比 v 多 474 刻。編譯 4.827s，CLI 112.696s，引擎 112.28s。**不採**。此對照沒有分別隔離去程與回程停靠效果。
- T69 並非繞路。以 #154 海搜點 (10948,8996) 及 V17 (11242,10964) 作 endpoints。16px 格心、8 鄰、水格、不切陸角、限定美洲；量的是幾何距離，不是航行刻數，也不涵蓋風、補給與事件。V17 至 T67 的路徑南界 y16008，不可直穿巴拿馬。V17→T69→#154 約 12,426+6,438 = 18,864px，經 T71 約 15,222+3,642、經最近 T67 約 18,684+180，三者都是 18,864px；固定經 V4→V7→V2 三者也同為約 19,275px。先在 T69 觸發 E128 並補給可行，單換靠證的碼頭沒有幾何收益。

## 複跑
同目錄 visible-multicut.json.gz.b64（提交 678fb19b6f71a4af684549093b536d1d173d34ad）含這兩局所有額外腳本、編譯輸出、report、stdout。從乾淨資料夾操作，安裝 .NET 10 SDK，GAME=絕對 pinned game root，SOURCE=絕對 pinned tools/huamei-b-sprint。對照 R5 joint99 的 rs 為 177a7341a1d49df3；本包只收錄 v、v2。

```sh
python3 - <<'PY'
from pathlib import Path as P
import base64,gzip,hashlib,json,shutil
d=base64.b64decode(P("visible-multicut.json.gz.b64").read_bytes())
assert hashlib.sha256(d).hexdigest()=="faea8ce92b6c037660ffb82680c60f6078287c521b4b2f359dcc9fe13963ce48"
for k,v in json.loads(gzip.decompress(d)).items():
    if type(v)==str:
        P(k).parent.mkdir(exist_ok=True,parents=True)
        P(k).write_text(v)
    else:
        assert hashlib.sha256(v["stdout"].encode()).hexdigest()==v["report"]["log_sha256"]
        print(k,v["report"]["finish"])
for j in ("v","v2"):
    for f in ("run.py","f19.py"):shutil.copy(f,P(j,f))
for f in ("visible.py","cargo.py","cape.py","audit/VisibleSteering.cs"):
    P("v2",f).parent.mkdir(exist_ok=True,parents=True)
    shutil.copy(P("v",f),P("v2",f))
PY
python3 v/visible.py v ui "$GAME" "$SOURCE" v/jointfight joint99
python3 v2/visible.py v2 ui "$GAME" "$SOURCE" v2/jointskip joint99
```

## 地圖計算（在 GAME 根執行，輸出各港 V17→港、港→#154、兩段合計、固定經 V4/V7/V2 合計）
```python
import math, json, heapq
c=open("data/world_cellclass.bin","rb").read(); t=json.load(open("data/town_statics.json"))
W=2500; assert len(c)==W*1250
points={f"T{i}":(t[i]["sea_entry_x"],t[i]["sea_entry_y"]) for i in range(61,72)}
points.update(V17=(11242,10964),V2=(15152,12576),V7=(13280,14336),V4=(11818,14284),goal=(10948,8996))
p={name:y//16*W+x//16 for name,(x,y) in points.items()}
def water(a):
    dest=set(p.values()); q=[(0,p[a])];cost={p[a]:0}; parent={}
    while dest and q:
        d,i=heapq.heappop(q)
        if d!=cost[i]:continue
        dest.discard(i)
        if not(250<i%W<1150 and 350<i//W<1110):continue
        for dx,dy in ((0,1),(0,-1),(1,0),(-1,0),(1,1),(1,-1),(-1,1),(-1,-1)):
            j=i+W*dy+dx
            if c[j]==2 or c[i+dx]==2 or c[i+W*dy]==2:continue
            dd=d+(16*math.sqrt(2) if dx*dy else 16)
            if dd>=cost.get(j,math.inf): continue
            cost[j]=dd;parent[j]=i;heapq.heappush(q,(dd,j))
    if dest:raise RuntimeError(dest)
    if a=="V17":
        i=p["T67"]; path=[i]
        while i!=p[a]:
            i=parent[i];path.append(i)
        print("V17 -> T67, southernmost grid center y =",max(i//W*16+8 for i in path))
    return {b:cost[p[b]] for b in p}
a=water("V17");b=water("goal");v=water("V7");r=water("V2");s=water("V4")
for port in sorted([p for p in points if p.startswith("T")],key=lambda q:a[q]+b[q]):
    print(port,*[round(y) for y in (a[port],b[port],a[port]+b[port],a["V4"]+s["V7"]+v["V2"]+r[port]+b[port])])
print("direct water to #154",round(a["goal"]))
```
