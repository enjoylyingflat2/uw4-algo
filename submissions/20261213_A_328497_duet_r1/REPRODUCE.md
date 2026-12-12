# 重現：李華梅 A 版 r1（種子 29，第 6843 天）

需要 .NET 10 SDK、git、gzip。以下指令照順序貼上即可，只重播已交的這一局。

```bash
set -eu
mkdir -p uw4-repro && cd uw4-repro
git clone https://github.com/enjoylyingflat2/uw4-game.git
git -C uw4-game checkout e63c7e7437531c3182a439eb2e4a905b3454ca9c
git clone https://github.com/enjoylyingflat2/uw4-algo.git
git -C uw4-algo checkout duet/huamei-a
game=$(pwd)/uw4-game
sub=$(pwd)/uw4-algo/submissions/20261213_A_328497_duet_r1

work=$(mktemp -d)
gzip -dc "$sub/run.tape.jsonl.gz" > "$work/run.tape.jsonl"
dotnet run --project "$game/src/Uw4.Bot" -c Release -- video-tape --replay "$work/run.tape.jsonl"
cat "$work/run.tape.selfreplay.txt"
```

通過的條件：結束碼 0、`total` = `matched` = 242532、`first_diff=none`、`end_ok=True`。

## 想從頭再產一次這捲帶（選做）

帶子是 `duet/HuameiBot` 路線 Bot 產生的，同一個 commit、同一組設定會得到同一捲帶：

```bash
cd uw4-algo/duet/HuameiBot && dotnet build -c Release
env $(cat "$sub/env.txt") dotnet bin/Release/net10.0/HuameiBot.dll run --game "$game" --seed 29 --stage route \
  --max-days 9000 --minutes 50 --tape run.tape.jsonl --log run.log
```

合規表、操作表和里程碑表由 `duet/tools/mkpkg.py` 從帶子產生：

```bash
dotnet uw4-algo/duet/HuameiBot/bin/Release/net10.0/HuameiBot.dll scan --game "$game" --tape run.tape.jsonl \
  --events 105,263,264,266,300,114,54,56 > scan.txt
python3 uw4-algo/duet/tools/mkpkg.py run.tape.jsonl out scan.txt
```
