# R4 / 印度洋：初段先收 #177，回程在巴斯拉合圖

**局部採用候選，整局不換版。** seed503003、Core f65a9713691fa784f2ab7332ec59044dd190a08a、data fingerprint 8f495a4803c97ec0fa1136b9、Sprint source 1418fa6b842810bcf05d77ae959f0a05cdea835c。沿 W9 可見舵，正常開局資源自然由遊戲操作獲得，沒有注入或碰亂數狀態。--notape，不是正式 B 官驗。

## 可重測的發現

1. E116 不需要 #184。華梅觸發資料第 115 筆（零基）是 T42 卡利亥特酒館，要求全印度勢力第一（0xa5436000）及 P226 TalkMark=2（0x70e20c02）。原開局 E100 送碗後已滿足第二項。保留開局 T42→T38 買 #167→T42 裝大鷲像 #114，不拿掉這段：#114 真正加手航 10%（Core SailingRules.cs:565）。裝完後、離開印度前正常請酒 330,600 筆操作，勢力 30→1388，對手最高1308，花 10,743,720 金但不加刻，第 73 天 27 刻即得 #177。
2. E117 是印度洋旅館，不固定在卡利亥特。返巴斯拉照原規則拿 #184，D861+7 在 T38 旅館立即合出 #158，然後不再去 T42。洋面現有港路計算（16px 格心、不切角、不計風）：T38→T42 3,985px＋T42→#151 2,980px；T38→#151 3,111px。此距離只用於選候選，實際試跑如下。
3. 同一局，只憑現有持物條件合圖，仍須招查理、準備同伴、經波斯灣等。D870+22 確實拿到 #151。#184→#151 實際少 523 刻（10天43刻），不是從理論推的。早拿 #177 改變後續時序；W9 對照顯示非洲與 F16 仍可能回吐，不可相加假定節省。

|節點（累計刻）|W9|R4 pre-pick|差（負＝快）|
|---|---:|---:|---:|
|早 T42 出發|3531|3531|0|
|#149|10716|10449|-267|
|#154|26511|25638|-873|
|#148|33020|32649|-371|
|#150|39867|40170|+303|
|T38 #184|40994|41335|+341|
|#151|41964|41782|-182|
|抵 T47|42581|42423|-158|
|F16 正式解散|48075|48622|+547|
|E54/E56 七證回標題|56208|56438|+230|

D1175+38，n14,128,085，rs=`bb32172eb0bd8492`。編譯 5.100s、引擎 107.79s、CLI 108.148s。未超過 W9 D1171+0；可獨立移植而非即刻改最佳路線。

## 複跑方式

先用 W9 準備命令產生其乾淨解包的 .cs 與 .csproj（`bot02/huamei-b@d49a5fef9f3f2ae20bcb589f8711a13f73f451f9`，`worklog/bot02/reset/r3/west-cape.py`；原 W9 log `visible-west-cape.log`）。本目錄 `prepick-177.py`（`bca467f63451288681ae2d3fea0eb44872c8ce81`）複製並 SHA 校驗 W9 後只改 MainCampaign.cs 和 CampaignAfricaIndia.cs。

```sh
python3 prepick-177.py /absolute/w9/ prepared
cd prepared
export BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0
export R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1
export R6CASH=56000000 DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6
time dotnet build Sprint.csproj -c Release -p:GameRoot="$GAME" -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers
time timeout 580 dotnet bin/Release/net10.0/Sprint.dll r2 "$GAME" "$PWD" --notape
```

同目錄 `prepick-177.stdout.log`（`4d5ca025e091aa23c3ed2898d93e754ca877862b`），SHA256 `3fd9c33351b0af9900eaf6a3014c4e81a07626f583b4bb5a18540e756c03cfc9`。證明「拿得到、少繞道」，不等於保證整局快。
