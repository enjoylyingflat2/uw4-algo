> 這份說明從遊戲倉庫 `docs/dot-tas/replays/README.md` 複製過來。帶子 `.gz` 和指令只在遊戲倉庫原位置有效。伍丁的 `uw4-action-tape/1` 才用 `tape-replay`，不要改檔名充當影片帶。

# 伍丁第 222 天北海證：固定操作紀錄

- 資料：[`wooding-503005-day222.tape.json.gz`](./wooding-503005-day222.tape.json.gz)，標準 `uw4-action-tape/1` JSON 的 gzip 壓縮版。
- 引擎基準：[Core `cc27a5706853dfe73adfe7e1196551cc7c984783`](https://github.com/enjoylyingflat2/uw4-game/commit/cc27a5706853dfe73adfe7e1196551cc7c984783)。本分支承接該版，TAS 只改玩家操作，沒有改引擎。
- 正常 `newgame_5`、伍丁、seed 503005、開局資金 170,000。動作完整從開局到 #192 落袋；不含後續綠角、非洲，也不是七證通關。
- 第 222 天、t10679、85,891 金、215 人、E179 沒完成。重播結果 224,740 動作零不一致、14/14 檢查點一致；最後狀態標記 `ec97e9aa87880391`，沒有讀骰選動作。
- gzip SHA-256 `ece9861de475ba04df7f20b8ac39ffe692ffbc28c6ec2888b38b40f348db98a2`
- 解壓 JSON SHA-256 `a91602b688b8643c7e20d13aa27b291628510268b6999531a9da0243952e6e38`

在 repo 根目錄，用 Python 3 及 .NET 10 SDK：

```sh
python -c "import gzip,shutil; shutil.copyfileobj(gzip.open('docs/dot-tas/replays/wooding-503005-day222.tape.json.gz','rb'),open('wooding-day222.tape.json','wb'))"
dotnet run --project src/Uw4.Bot -c Release -- tape-replay wooding-day222.tape.json
```

重播不需要亂數預測器；後者只用來**找新路線**。[亂數工具與合法操作順序](../../../tools/dot-tas-rng/README.md) · [分段實測與對照](../WO0_ROUTE_EVIDENCE.md)
