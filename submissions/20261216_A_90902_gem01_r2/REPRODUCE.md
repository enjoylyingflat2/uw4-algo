# 重現指令（REPRODUCE）

本文件提供從零抓取指定版本倉庫、建置官方無頭重播器、解壓本交件操作帶並逐筆驗收的完整指令（Bash，可複製貼上執行；亦附從標題重產同一操作帶的選用指令）。

## 一、環境需求

- Git
- .NET 10 SDK（`dotnet --list-sdks` 須含 `10.0.x`）
- `gzip`

## 二、官方無頭重播驗收（必做）

假設工作目錄為空資料夾，以下指令依序抓取 `uw4-algo`（`gem01/huamei-a`）與本輪新版遊戲 `uw4-game`（分支 `release/core-1216`，commit `f65a9713691fa784f2ab7332ec59044dd190a08a`），解壓本交件之 `run.tape.jsonl.gz` 並執行官方無頭重播：

```bash
set -eu

# 1. 取得演算法倉庫與本交件資料夾
git clone -b gem01/huamei-a https://github.com/enjoylyingflat2/uw4-algo.git
algo="$PWD/uw4-algo"
sub="$algo/submissions/20261216_A_90902_gem01_r2"

# 2. 取得本輪新版遊戲倉庫（release/core-1216 @ f65a9713691fa784f2ab7332ec59044dd190a08a）
rev=f65a9713691fa784f2ab7332ec59044dd190a08a
git init -q uw4-game && cd uw4-game
git config core.autocrlf false
git remote add origin https://github.com/enjoylyingflat2/uw4-game.git
git fetch -q --depth 1 --filter=blob:none origin "$rev"
git sparse-checkout set src generated data saves tools docs/dot-tas
git checkout -q --detach FETCH_HEAD
test "$(git rev-parse HEAD)" = "$rev"
game="$PWD"

# 3. 建置官方重播器
dotnet build "$game/src/Uw4.Bot" -c Release

# 4. 於乾淨暫存目錄解壓正式帶並執行官方無頭重播
work=$(mktemp -d)
gzip -dc "$sub/run.tape.jsonl.gz" > "$work/run.tape.jsonl"
dotnet run --project "$game/src/Uw4.Bot" -c Release --no-build -- video-tape --replay "$work/run.tape.jsonl"

# 5. 檢視重播報告（應與交件內 headless_replay.txt 一致）
cat "$work/run.tape.selfreplay.txt"
```

### 預期通過輸出

- 程序結束碼為 `0`
- `total=136477`、`matched=136477`
- `first_diff=none`
- `end_ok=True`
- 帶頭 `hero=3`、`seed=503224`、`commit=f65a9713691fa784f2ab7332ec59044dd190a08a`、`data=8f495a4803c97ec0fa1136b9`
- 終點規則簽章 `end_rule=b7669cb387a4bbff`

## 三、從標題重產同一正式帶（選用）

若需從演算法原始碼重跑產生完全相同的簽章帶（耗時約 13–14 分鐘；加 `--notape` 僅跑速通驗證約 19 秒）：

```bash
work_gen=$(mktemp -d)
dotnet build "$algo/src/Gem01Runner/Gem01Runner.csproj" -c Release -p:Uw4GameDir="$game"
dotnet "$algo/src/Gem01Runner/bin/Release/net10.0/Gem01Runner.dll" r2 "$game" "$work_gen" \
  --seed=503224 --fleet65=1 --f16first=1 --sign
```
