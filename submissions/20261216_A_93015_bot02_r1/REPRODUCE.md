# 李華梅 A · 重播 93,015 刻

指定種子、AI 預先規劃。遊戲從標題「新遊戲」開始，至結局 E56 回到第一個標題等待點為止，沒有讀檔或拼接分歧。操作帶給影片用的 phase / goal / doing 不影響輸入；無推骰段。另見 STRATEGY.md、a_steps.md、a_compliance.csv 與 summary.json。

## 從兩個指定版本建置並驗收

Linux / Bash，需 git、gzip、Python 3、.NET 10 SDK，並具備兩個倉庫的存取權。交件只用 Uw4.Bot CLI，不需 Godot。下面從本組分支取回新增本資料夾的原始提交；即使後來另加文件，仍以此次版本為準。

```bash
set -eu
wd=$(mktemp -d)
cd "$wd"
git clone --single-branch --branch dot/tas-woodin https://github.com/enjoylyingflat2/uw4-game.git game
git -C game checkout --detach e63c7e7437531c3182a439eb2e4a905b3454ca9c
test "$(git -C game rev-parse HEAD)" = e63c7e7437531c3182a439eb2e4a905b3454ca9c
git clone --single-branch --branch bot02/huamei-a https://github.com/enjoylyingflat2/uw4-algo.git algo
sub=submissions/20261216_A_93015_bot02_r1
rev=$(git -C algo log --diff-filter=A --format=%H -- "$sub/run.tape.jsonl.gz" | tail -n1)
test -n "$rev"
git -C algo checkout --detach "$rev"
echo "$rev"
cd "$wd/algo/$sub"
echo '00c87e7b4cd3486ae7aa5c27c92b123d73640e24c887be5ece582779f3dad92f  run.tape.jsonl.gz' | sha256sum -c -
gzip -dc run.tape.jsonl.gz > "$wd/run.tape.jsonl"
cd "$wd/game"
dotnet build src/Uw4.Bot -c Release
dotnet run --project src/Uw4.Bot -c Release --no-build -- video-tape --replay "$wd/run.tape.jsonl"
cat "$wd/run.tape.selfreplay.txt"
python3 - "$wd/run.tape.selfreplay.txt" <<'PY'
import sys
d=dict(line.strip().split('=',1) for line in open(sys.argv[1]) if '=' in line)
assert d['total']==d['matched']=='84159' and d['end_ok']=='True'
assert d['first_diff']=='none' and d['end_rule']=='6d8f28fcd84d38bd'
assert 'TitleView' in d['end_flow']
PY
```

驗收必須結束碼 0，摘要與 84,159 筆操作全部匹配，終點簽章相同。路徑及耗秒會因機器而異。正式帶解壓後 SHA-256 為 `6ad5b990d79f3890006b9e6b96edf0d08ed8bb5d848caed32cc613cc19182b54`。

## 額外證據

逐步觀察物品旗從 9 轉為 14 的首筆，記為 summary.json 的 proof op，而不是拿到地圖、發現訊息或關閉最後一頁的步號。七證在 n83626 首次齊全，n83627 海上仍未觸發 E54/E56，系統通關紀錄三欄都是 0。回杭州後 E54、E56 均真，第一個等待點為 n84159、D1937+39、TitleView、英雄3，EndingsSeenMask=8、FairClearMask=8、ClearBonusPoints=8。原始操作器輸出及七證首持變化另見 ending.txt。正式 CLI 報告見 headless_replay.txt；此報告檢查操作與終點簽章，和當局畫面／系統通關紀錄的讀值分列。

