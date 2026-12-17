# f65 官方前綴小樣本通過：32,768 步，未完賽

乾淨 Core `f65a9713691fa784f2ab7332ec59044dd190a08a`、指紋 `8f495a4803c97ec0fa1136b9`、Title 503003、原 R71 十旗。這是 R71 開頭的正常原生動作，非完整 R71 成績。錄帶到 t0、T54 正常廣場，0/7、金80,000，不是片尾。

|階段|真測結果|
|---|---|
|單次錄製|PID28，2026-12-17 18:49:20.187440→18:52:22.745781 UTC，exit 0，外部牆鐘 **182.558s**，wait4 307,364KiB（300.16MiB）|
|單次官方 CLI|PID29，18:53:19.243852→18:56:29.317291 UTC，exit 0，外部牆鐘 **190.073s**，wait4 387,964KiB（378.87MiB）；CLI 自報 **189.6s**|
|正式工具比對|**32,768/32,768，first_diff=none，end_ok=True**；末規則簽 `06651b8d2f89aa08`、末流程 `e1|pMenu/PlazaMenu|m4:0,1,2,7|tPlazaMenu/PlazaMenu|dq0|aw0|ev1|bp1` 皆一致|
|原文|32,770 行／10,334,753 bytes；SHA-256 `1628b124771f713d8373faff2f269584aaff7a70edf485c937773e07b0fee57c`，官驗前後一致|

[官方原報](replay/prefix.tape.selfreplay.txt)｜[官方stdout](replay/replay.stdout.txt)｜[實錄](replay/record.stdout.txt)｜[頭尾與逐筆獨立檢查](replay/tape-validation.json)｜[完整量測](replay/comparison.json)｜[壓縮原帶](raw/prefix.tape.jsonl.gz)。工作目錄前綴已換成代號，未改各報的讀數或 tape 內容。

牆鐘兩個程序工作合 372.631 秒，**不含**編譯、審查或換程序等待；CLI 秒數含讀已解壓文字並重播，不含 gzip 解壓／編譯／啟動。峰值差不可當作單純讀檔成本，沒有另跑 load-only。用這段 172.40 op/s 直外推 R71 14,164,033 筆，約錄 21.92h、驗 22.82h；只表量級，並不保證全程，尤其不同狀態的簽章成本、非推骰操作、整帶載入與 RAM 未測。

原 [最小 adapter/launcher patch](r71-formal-prefix.patch) 只用相同標題開場和原 #94 買賣至首個合法零時廣場，原 canonical、Core、main、Windows 未動。原外圍 Python 的 validator 漏給 `last=x`，錄製 exit 0 後誤印 `DENY tape bounded operation count`，**當時官方未啟**。保留原卷不重錄，獨立核每步後才用 [唯一 CLI continuation](r71-formal-existing-tape-replay.py) 補純 validator accumulator；[誤拒對帳](replay/validator-continuation.json)。16MiB、錄 300s、驗 900s 都未觸限。

## 重現官方比對

```bash
work=$(mktemp -d)
gzip -dc raw/prefix.tape.jsonl.gz > "$work/prefix.tape.jsonl"
test "$(sha256sum "$work/prefix.tape.jsonl" | cut -d' ' -f1)" = 1628b124771f713d8373faff2f269584aaff7a70edf485c937773e07b0fee57c
test "$(git -C "$game" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
dotnet run --project "$game/src/Uw4.Bot" -c Release -- video-tape --replay "$work/prefix.tape.jsonl"
```

這一回官方只驗當時錄出的原文。gzip 是其後的可重建擷取，未另啟 Replay。正式 B 完賽另須依 SUBMISSION 由實際提交的 gzip 解壓，從 Title 完整重播到七證、E54／E56、首次回 Title，不能用這段或原 R71 無帶結果代替。
