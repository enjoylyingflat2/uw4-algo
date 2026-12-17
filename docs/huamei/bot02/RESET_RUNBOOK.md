# Bot02 B｜從乾淨目錄重現，再比較整局
2026-12-17 台灣。**釘版研究對照已跑通；滿值與正常開局均已從標題跑通。即時最佳看 [交接](brain_handoff.md)；正式帶尚未提交。** 開工 17:07:26 至第一個實跑回報 17:10:17 是 2 分 51 秒；程式內側計時 23.99 秒。這是現有完整程式的重現，不是從零發明整套策略所花的時間，也沒有產帶。

## 操作順序
1. [x] 固定來源。主規則 [README §2、§8](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/README.md)、[環境](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/docs/DEV_GUIDE.md)、[交付](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/docs/SUBMISSION.md)。只用雲端、獨立輸出，舊證據不重寫。升版先驗 5 fixtures、指紋 8f495a4803c97ec0fa1136b9、範例 6651/6651；不符停止回報。
2. [x] R0 從標題跑完整局，不能還原歷史前綴。來源 [Sprint 1418fa6](https://github.com/enjoylyingflat2/uw4-algo/tree/1418fa6b842810bcf05d77ae959f0a05cdea835c/tools/huamei-b-sprint)，只在自己的複本附加終點觀測；控制碼不變。R0 503003，遊戲 61,200 刻＝D1275+00、1,712,732 步，七證、E54、E56、標題皆真，末簽 700108e2ec3e50ed，餘金 51,390,175，exit 0。這不是新紀錄。此模式初始金 99,990,000、入隊兩項經驗各 300,000，不是正式開局。
3. [x] R1 只測跨站成本：保塞維亞 #111 和參謀室，T13→T2 直走，刪南特整站；若補給不足，僅留下南特補給、跳過買股和喝酒。保留 #162、#128 及北海勢力 700。比較 #154、#148、E56；短測過關不等於候選勝出。**皆否決**：R1 #154 早 12 天 46 刻，之後 #148 反晚，第 1144 天 26 刻四證敗局。R1b #148 早 1 天 28 刻，最後卻是 67,836 刻（D1413+12），比對照慢 138 天 12 刻。
4. [x] R2 刪重複北海折返：兩港空股僅約 144 勢力，單靠買空股不夠。西行 T29 公會先買 #165，請酒補非洲勢力到 500，經過 T32 北順撈 #51 (18096,7664)，清掉已聞情報的優先權。過地中海 #149、塞維亞 #111/參謀室後直航 T29，檢查 #191、#21、剩餘勢力與委託，依 [KB03](https://github.com/enjoylyingflat2/uw4-algo/blob/4e63d68754dc84c00b148e73143a28afaddad4ed/kb/03_劇情條件.md) 接取第 9 類 #21 委託、取消、聖多美外搜萊姆後往新大陸；拿 #154 後再阿姆斯特丹買禮物和地圖、倫敦 E256/257。用事件實況決定借藥日，不能硬等 E258。若委託不可取得，記首次真失敗點與旗標，保基線路，不用編造事件。先看 E127 和 #180 都完成是否早於 D465+2，再看 #154、#148、片尾。[盲驗](https://github.com/enjoylyingflat2/uw4-algo/commit/eaebdb695e71bcc11011f2b10517b5bf72ef06c5) 進出 0 起試，10 次中 #21 但全局 D1449+07，否決。改測 F19 外港留敵 1% 撤獨佔、發 K8 清末股。
5. [x] [R3 北海](../../../worklog/bot02/reset/r3/results.json)：借藥還期前 9–16 日預發 K4，搭配 K8 先破布里斯托、是否停戰、E261 即時保股。8 次 7 完賽，最好 D1357+40，否決。[R3v](../../../worklog/bot02/reset/r3/vmg.py) 改順逆風交替的淨前進速度，從不同證物節點測手航。E93 不優先：手航 1313 刻，即使六港自動瞬間航行，扣 6 日簽約後最多也只省 21 天 17 刻。
6. [x] [R4](../../../worklog/bot02/reset/r4/) 早清 F16：首趟麻六甲預先認識目標、宣戰、清七港，後程分開補 #168 與 E263；判 F16 退場及與原 T47 往返額外天數，若多花逾 95 天轉試早期破產。
7. [x] [R5](../../../worklog/bot02/reset/r5/keep.py) 打完鯊魚不要先砍到 40 人再重募。旗艦改留 150 人，不足則受可用人數與容量限制。實跑 D1269+00，七證/E54/E56/標題真，R3v 重跑 keep150 同末簽。
8. [x] [R6](../../../worklog/bot02/reset/r6/) 正常標題 40,000，用杭州 #94 售回、離岸訓練，先驗不同金額的第一個真缺口與 600 秒內完整無帶局。
9. [ ] 正式 B 不得有研究初值，正常操作取得資源。記首次持證 148–154，推骰段標「推骰」。齊證、E54、E56 並首次回標題才可收帶。正式壓縮帶解壓後無頭重播：exit 0、total=matched=ops、first_diff=none、end_ok=True。按 SUBMISSION §1 交正式資料夾。不拼帶、不用診斷帶申報。

## 可直接重現 R0、R1、R1b（僅研究）
取本分支 [程式與指紋表](https://github.com/enjoylyingflat2/uw4-algo/blob/b6ea7bb02569788955425b35c4b14c6edf912939/worklog/bot02/reset/run.py)；已建好 Release 的乾淨 GameRoot 與獨立輸出目錄，Python 3.10+、.NET 10、Git。從本專案根目錄執行（下列為有 Git 時的重現方法），路徑不能是遊戲樹：
```bash
set -eu
: "${GameRoot:?set absolute path to uw4-game}"
test "$(git -C "$GameRoot" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
git fetch origin codex/huamei-b-sprint
base=$(mktemp -d)
git show b6ea7bb02569788955425b35c4b14c6edf912939:worklog/bot02/reset/run.py > "$base/run.py"
python3 "$base/run.py" "$GameRoot" "$base/r0" r0
python3 "$base/run.py" "$GameRoot" "$base/r1" r1 & p1=$!
python3 "$base/run.py" "$GameRoot" "$base/r1b" r1b & p2=$!
wait "$p1" || test "$?" -eq 3
wait "$p2"
printf '%s\n' "$base"
```
[實跑 R0 原始文字](../../../worklog/bot02/reset/r0.stdout.log)。核 report.json 的 matches_baseline、finished、observed_sig；R1 中途敗局，預期 exit 3，另核 run.log。R1b 變慢仍需 finished=true。r2 的 RESULT_JSON 自身只查七證/E56/Title，額外觀測 E54 和末簽不可省。舊 Sprint 程式來源含 Gem01 先前作品；保留作者與釘版。無帶執行不等於官方重播。

## 重現 x2mix、北海與正常資金三個對照
沿用上節的 GameRoot（釘版）、已 fetch 的 Sprint，以及本分支最新工作樹，從根目錄執行。只需原始 15 檔，不續任何存檔。每局寫新目錄，完成看輸出的四個旗標、tick 與末簽。
```bash
set -eu
base=$(mktemp -d)
src="$base/src"
mkdir -p "$src"
git archive 1418fa6b842810bcf05d77ae959f0a05cdea835c:tools/huamei-b-sprint | tar -x -C "$src"
lab=worklog/bot02/reset
# 改初值研究。單一程式整局，一個候選或三個獨立進程。
python3 "$lab/r5/ghost.py" "$GameRoot" "$src" "$base/e29" x2mix x2join x2helm
# 獨立檢查 R3 的 F19 基準、獵鯊兩個半徑、F4 預寄兩種時機
python3 "$lab/r3/x2.py" "$GameRoot" "$base/north" "$src"
# 真資金，無帶。不可把以上分段拼入。
python3 "$lab/r6/route.py" "$GameRoot" "$base/ui" 56000000 --source "$src"
printf '%s\n' "$base"
```
- x2mix 預期 58,615 刻、1dfe5d5e08f55c55；控制 x2join 58,965、x2helm 59,241。x2.py 的全零組為 59,375，671d37bf3457fb93。
- UI 56M 預期 65,676 刻，7625371e5e93d392。程式標題保留上游研究字串，以 TapeSession 是否保留 ResearchInit、實際金額和操作序列為準。壓縮前尚需重新產帶與官驗。

## 可見轉舵新基準：不注入、無帶，未官驗
從已釘版的輸入重跑；不把舵角替換套到舊帶。接上節的 `lab`、`src`、`base` 與 `GameRoot`，保留 [VisibleSteering.cs 6a1d93e](https://github.com/enjoylyingflat2/uw4-algo/blob/6a1d93e8a0ae548cbe48930e222e98a8c0f95fff/worklog/bot02/reset/audit/VisibleSteering.cs)。
```bash
python3 "$lab/r5/visible.py" "$lab" "$lab/r6" "$GameRoot" "$src" "$base/v1232" joint99
grep -E '^\[(FINISH|VISIBLE-STEER-SUMMARY)\]' "$base/v1232/joint99.log"
```
期望 59,158 刻、177a7341a1d49df3、四旗標 True；14,201,221 操作，操舵按分類加總 17,594。此數是新跑，並非原輸出覆寫。單機同時只開負擔得起的局數，每席最多一局。人工把堆積上限壓在約 1.15 GiB 的長局曾到巴斯拉掉出 OutOfMemoryException，不能當作遊戲敗局。

### 最快核過輸出：W11 + R4 末航 D1158+12
- [可重現指令、末段補丁、資料包 SHA](https://github.com/enjoylyingflat2/uw4-algo/blob/9bb0d62c9b65722d65eb5d1fbf36d6e75e508793/worklog/bot02/reset/r4/eastasia-return.md)。如下方 W11 原入口產生乾淨程式後，對照兩份 C# 檔雜湊，依該文用 `geometry3.py` 建**獨立**輸出。只在第七證拿到後那一航切換幾何成本；不是將舊帶截尾。
- #153 時 55,259 刻、14,138,012 步應與 W11 一致；片尾 55,596 刻、14,138,809 步、8cb49786e4440289、七證/E54/E56/Title 真。原始 stdout SHA256 `e7f52263e0717aa317369af19241d1f777f963e303d967afa594850d53496e94`。未官驗。不要採同資料包內較早的錯誤 float 版本。
  
### 大改序與收尾對照 W12–18
用 [ce696df](https://github.com/enjoylyingflat2/uw4-algo/tree/ce696df182410860ea713b72127da777a5d87991/worklog/bot02/reset) 各自從標題開。W14 保留負例，**不要作為漫無上限的續跑目標**。每次選一個腳本，輸出使用新資料夾，未完賽先看第一個卡點。
```bash
route=nw-first  # 或 nw-med-loan、north-first、north-open、hold-london、bristol-pincer、spice-cover
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
  R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
  python3 "$lab/r3/$route.py" "$GameRoot" "$base/$route" 56000000 --source "$src"
grep -E '^[[]FINISH[]]|[[]W1[2345678][]]|F4\(cap=61|ERROR' "$base/$route/run.log"
```
- W12、W13：新大陸第一，兩局 #154 都在 D461+08，第二證 #149 分別 D569+33 和 D545+23，片尾 56,799 / a12702b648f21885、57,199 / fdda4f92f1eb4a0c。W13 實測先滅 F4 再返倫敦還藥。
- W14：地中海後先在北海開戰。T61 哈瓦那變成 F4 本據，未揭圖時船與信的候選都會錯過它，原演算法空轉。W15 在倫敦前先揭 T3，若出現北海外部股就及早終止，非改動遊戲。這是實驗停損，不是新規則。實測 W15 在 D336+36 完成 F4 解散，D411+29 已交軍貨，最終 60,567 刻、d0969ac380401a30。
- W16／17：hold-london 留敵4%避免 T1 單港跨海；bristol-pincer 進 T1 測能否提前發信，條件未開。前兩證沿用 W11 同參數；兩局皆在 D648+20 再出 T3、T4 股，同為 59,859 刻、90f24d6edd3f5e4a，均不採。參見 [對照表](../../../worklog/bot02/reset/r3/west-reports.json)。
- W18：spice-cover 在 T52 實際寄到 T83 一封 K8。預期 D1005+14 才清 F16，D1160+32 完，55,712 刻、4ad053f80f514853。只對照不取代 W11。[原始日誌](../../../worklog/bot02/reset/r3/spice-cover.log) 的 SHA256 為 1961560a818fa7a593338ef729bcc8e6bce0f8336700bd83e84029ff784369f7。

### W21 現有最快：首次倫敦借藥後才換長航風時路網
用 [a06d127](https://github.com/enjoylyingflat2/uw4-algo/tree/a06d12732a4760fd79b26e8d4b57f9ebee24b923/worklog/bot02/reset) 所有 reset 的程式。不能從舊局讀檔；從標題跑，保留 503003。設定 `R3WIND_START=loan` 才是採用的 W21；不設會變成從第一趟就可能啟用16方向的 W19（較慢對照）。
```bash
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
  R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
  python3 "$lab/r3/wind-after-loan.py" "$GameRoot" "$base/w21" 56000000 --source "$src"
grep '^\[FINISH\]' "$base/w21/run.log"
```
期望第一次倫敦借藥 t12339、n13145896，之後出現 35 筆寬路網規劃；片尾 **D1121+09、53817刻、rs=e721a34a1a4fe406**，七證、E54、E56、首次回標題全為真。原始日誌 SHA256 `4097342d77381690f57d7f45f47cfbf1ac563d46f9611207e19f37955832fb38`。實測102.782秒（建置另4.608秒），14,190,191操作。[W11/W19/W21 對照](../../../worklog/bot02/reset/r3/wind-reports.json)。**無帶全局，未官驗。**

### W22/W23 布利斯特先持股的失敗對照
同 W21 的環境（尤其 `R3WIND_START=loan`）與新輸出目錄，入口改 `r3/bristol-stake.py`（W22）或 `r3/bristol-outer.py`（W23），遊戲與指定 Sprint 來源都不變。W22 預期 D273+20 簽1%，D603+07 失股，最終 D1213+39／58,263刻／975abefc9457d1fb。W23 應看到 D597+07 有股先赴戰時布利斯特，三撤退後返航受阻，D659+00／31632刻 CrewGoneMenu（2/7）。後者用來定位真普通艦封港，不作新續跑點。

### W21 同策略指定六個種子
先按 W21 指令在新目錄建好並確認來源齊，再用同分支 `r3/seed-block.py VERIFIED_W21_DIR "$lab" "$GameRoot" NEW_STAGE_DIR`。被核過的 C# 整包 SHA 為 `a2720a63a2dd70a4b0f9f18c268c11e206b6802179027132e438d40bb860416b`。腳本引用既有 `w11-seeds.py` 的編譯及終點邏輯，除了合法標題 seed 與每局輸出目錄外不改 W21。僅 503007～503012，兩局一批；以每局真 `[FINISH]` 為準，只驗最快時也保留慢局和未完賽，不按 #149 或單場覺得快就篩掉。

### W11 基準：一次完整重跑，D1158+22
直接取 [af5091d1669fcaeb746bb74108f1bfa7a3b91fa2](https://github.com/enjoylyingflat2/uw4-algo/tree/af5091d1669fcaeb746bb74108f1bfa7a3b91fa2/worklog/bot02/reset) 的 reset 下所有程式。來源和環境沿用本頁上節，無須先跑 W9。不要以跨局續帶或修改遊戲狀態取代重跑。
```bash
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
  R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
  python3 "$lab/r3/india-cargo.py" "$GameRoot" "$base/w11" 56000000 --source "$src"
grep -E '^\[FINISH\]|\[W1[01]\]|★★★第.證' "$base/w11/run.log"
```
期望 [日誌](../../../worklog/bot02/reset/r3/india-cargo.log) 開局 16 萬（3 售）、第 496 刻五人海商各 100、麻六甲 736 售，倫敦 D608+04 軍貨前移，卡利亥特 D861+00 本地補 7 點；整局 55,606 刻、e6ccd7ca419b7d0d、14,138,677 步，七證／E54／E56／首次標題都真。原始日誌 SHA256 152b3485a7df07f9139d41ed7201e3e6f3eb2b6f40eb4a94aeac7aa984110737。**56,000,000 是正常買賣目標，不是起始注入。** W10 負例把入口與輸出改為 early-cargo.py、w10，預期多繞 T77、D1214+40。正式錄帶驗收另見 SUBMISSION。

### W9 一局，D1171+00
同一個 [d49a5fef9f3f2ae20bcb589f8711a13f73f451f9](https://github.com/enjoylyingflat2/uw4-algo/tree/d49a5fef9f3f2ae20bcb589f8711a13f73f451f9/worklog/bot02/reset) 可取生成器及原始輸出。前述 `lab` 需含 run.py、f19.py、relay-x2-mix.py、r6/{run.py,relay.py,R6Relay.cs}、audit/VisibleSteering.cs、r3/west-cape.py。已對照雲端實跑檔案，內容相同（僅五檔本次測試複本多一個末尾空白行）；不用雲端暫存做復原。
```bash
DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6 \
  R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 \
  python3 "$lab/r3/west-cape.py" "$GameRoot" "$base/w9" 56000000 --source "$src"
grep -E '^\[(FINISH|VISIBLE-STEER-SUMMARY)\]|★★★第.證' "$base/w9/run.log"
```
腳本會設 BOT02_MODE=x2、R5G=mix、R5CAP=joint99、R6CASH=56000000，非起始金。起始資金不注入。預期 14,135,310 次操作，56,208 刻、e89f5056bcbf3eb4、七證 E54 E56 title 真。原始 [日誌](../../../worklog/bot02/reset/r3/visible-west-cape.log) SHA256 8385ebb211ae77fa9645317c301f0ad43fe6a35a55f4fdbd9db2dbba5b4437c5；新跑含 elapsed，勿按整檔 SHA 比速度或判同步。舊 Sprint 抬頭仍有 RESEARCH/A，判據為實際開局金、R62-TRAIN、轉向明細及 [FINISH]。**不是錄製／提交指令。**

### 備援：東非重疊與提前借藥各自的對照
以下各自從標題出發，不接續舊結果；一列跑完再跑下一列。相依的完整生成器、自有補丁與日誌在同一 `worklog/bot02/reset/` 目錄下。不要用上一節已建置的 DLL 取代這兩支生成器。
```bash
BASRA_REST=2 python3 "$lab/r5/return.py" "$lab" "$lab/r6" "$GameRoot" "$src" "$base/v1223" joint99
grep -E '^\[FINISH\]' "$base/v1223/joint99.log"
R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 python3 "$lab/r3/west4.py" "$GameRoot" "$base/v1229" 56000000 --source "$src"
grep -E '^\[FINISH\]' "$base/v1229/run.log"
```
預期同 seed 503003，第一局 [rest2](../../../worklog/bot02/reset/r5/rest2.log) 58,727 刻、74141822da47b157；第二局 [WEST4](../../../worklog/bot02/reset/r3/visible-west.log) 59,001 刻、ac2885e3ed513fab。兩局都要求七證、E54、E56、首次 title 四欄 True。前者 T37 K8 在途即前往 T34 取圖，巴斯拉住兩夜。後者倫敦提前借出萊姆，跨洋來回後直接領回，巴斯拉住一夜。

## 以下為舊舵研究對照：正常資源、不注入，輸入不可原樣交付
接上面的 `lab`、`src`、`base`，使用本分支整棵 worklog/bot02/reset，並以乾淨環境執行。每行都是從標題跑一整局，**不用全跑才能得到第三行**。對照時不可混用 R4／R5 等外部環境開關。R4 程式在子目錄，需要把 reset 加入 Python 搜尋路徑。
```bash
BASRA_REST=0 python3 "$lab/relay-x2-mix.py" "$lab/r6" "$GameRoot" "$base/u1281" 56000000 --source "$src"
PYTHONPATH="$PWD/$lab" R4=early python3 "$lab/r4/real.py" "$lab/r6" "$GameRoot" "$base/u1250" 56000000 --source "$src"
python3 "$lab/r5/cargo.py" "$lab" "$lab/r6" "$GameRoot" "$src" "$base/u1223" joint
python3 "$lab/r5/cape.py" "$lab" "$lab/r6" "$GameRoot" "$src" "$base/u1213" joint99
python3 "$lab/r3/west.py" "$GameRoot" "$base/u1237" 56000000 --source "$src"
```
- 1281：61,517 刻，11a40c938ad0bbf2。#105 麻六甲接力至 5,600 萬＋新大陸 99% ＋E29迴旋 47＋打鯊 46、留150人。這次不走早萊姆。
- 1250：60,034 刻，2ff9609d0bc4d3ff。在 T53 看到 T84 被反買10%，當場四封壞話，後續不必返回。
- 1223：58,735 刻，492c41cc133a74dc。舊舵對照；要測可見舵請改用前節。 1281 主線改北海取貨。若發現缺料，原線保留補貨，不把未達成交付當作捷徑。
- 1213：58,261 刻，8b30a3964c3c0f78。T35 只佔99%，T36 發信。沿用舊轉舵的研究線，不是正式輸入；見 [B02-068](findings.md)。
- 1237：59,423 刻，bbd2cec17ef4565d。改在首趟非洲 T32 開勢力、清 #51、T29 首訪委託接消取萊姆，先倫敦借藥才渡洋。不同路徑不拼帶。比較時查 `[FINISH]` 內的末簽、四門、真刻與 `[R3WEST]` 的在場狀況，不使用無帶模式舊字串或空 rs 欄。
- [ ] 交付前先核轉舵等價、請酒推骰段標記與逐步簽章，操作不等價先改控制器再重跑，不能只改日誌或借用舊末簽。

## 避免再丟工
- 模型、責任、程式 commit、參數、起訖與第一個失敗點跟著每個候選一起交接；研究跑可以沒有大帶，必須明標。起跑前先查磁碟；若只能留暫存，先把能從零重建的程式差異、設定存入自己 Git 分支，跑完立即保存小摘要與驗收輸出，讀回對照。
- 研究與建置分開計。單一已建置實驗從程序啟動到退出，預期 1–3 分鐘內，超過 600 秒即中止該實驗，回報卡在載入、哪一關或收尾；不把產帶、官驗或開發時間併進遊戲耗時。以整局終點判斷；候選失敗一次先處理首個真阻塞，無效變體回退，少一張證不能跟完整局比。
- 正式錄帶務必先有足量持久空間；gzip 封帶另存，從持久副本核對筆數、端點與雜湊，公開正式四件。暫存、截圖、歷史訊息或單一雜湊都不是可恢復的完整副本。