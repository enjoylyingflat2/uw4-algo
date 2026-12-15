# 重播：李華梅 A 版，D1960+2，BOT02 衍生

需要 .NET SDK 10.0.404，以及兩個私人 GitHub 倉庫的讀取權限。這是重播一局，不是重跑搜尋。不需要原版遊戲檔、Godot、存檔或隨機狀態重設。不使用 GitHub Actions。

    git clone --branch bot01/huamei-a https://github.com/enjoylyingflat2/uw4-algo.git
    git clone https://github.com/enjoylyingflat2/uw4-game.git
    game=$(cd uw4-game && pwd)
    git -C "$game" checkout --detach e63c7e7437531c3182a439eb2e4a905b3454ca9c
    run=$(cd uw4-algo/submissions/20261215_A_94082_bot01_r1 && pwd)
    work=$(mktemp -d)
    gzip -dc "$run/run.tape.jsonl.gz" > "$work/run.tape.jsonl"
    cd "$game"
    dotnet run --project src/Uw4.Bot -c Release -- video-tape --replay "$work/run.tape.jsonl"

若 GitHub 只放完整帶的順序分片，先用：

    cat "$run"/parts/run.tape.jsonl.gz.part* > "$work/run.tape.jsonl.gz"
    gzip -dc "$work/run.tape.jsonl.gz" > "$work/run.tape.jsonl"

若 GitHub 只放末段差量，需先按前序 worklog 的 D1838 續帶說明，取得 SHA256 7675a8cba0b51b86369fa697dbf480f17484910e76dd1c38439613c1ab68712f 的完整 D1838 文字帶。其最後一行為舊結尾；去掉後接順序分片：

    head -n -1 d1838.jsonl > "$work/run.tape.jsonl"
    cat "$run"/from-d1838.jsonl.gz.part* | gzip -dc >> "$work/run.tape.jsonl"

驗收：完整 gzip SHA256 7a69ccbff587a52917bb6a4225406bfa6aeef635ea6f4cb068c1dd054f943fd5。解壓或差量接回後 SHA256 063afa0100ed54acf39bf69f43cb78d33fc12796717198e959f67be0d59a94c1。資料指紋 8f495a4803c97ec0fa1136b9；期望 85571/85571、first_diff=none、end_ok=True、結尾 fe6a55452ffa1ffe，WorldTick=94082、TitleView、七證皆持有。實際獨立重播報告另存 headless_replay.txt；沒有報告不得把這些期望值當作已驗。
