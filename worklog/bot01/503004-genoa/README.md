# 未完賽｜第 1,414 天在熱那亞置辦亞力山卓的禮物

指定種子 503004。從標題實際重走同一局，前 64,514 步與里斯本卷相同。經休達與阿爾及爾，於第 1,414 天餘 16 刻在熱那亞公會付 2,000 金取得 #136。21,277 金、兩船57／15人、五貨艙、36日糧。東亞證仍持有（1／7），地中海 E106 限時任務尚未開始。

官方重播 66,796／66,796 一致，未做真人實機驗證。下一段往亞力山卓送禮、驗一次性普通遺跡收益，再走雅典地圖。於本資料夾重建與原帶逐位元組一致的連續操作：

```sh
{
  cat header.json
  cat ../503004-basra/tape-part*.gz | gzip -dc | sed -n '2,41300p'
  cat ../503004-capeverde-return/suffix-part*.gz | gzip -dc | sed -n '1,18254p'
  cat ../503004-lisbon/suffix-part*.gz | gzip -dc | sed '$d'
  cat suffix-part*.gz | gzip -dc
} > run.tape.jsonl
```

再以指定遊戲 `video-tape --replay`。產帶程式在 `tools/bot01-lowfreq-genoa/Ship.csproj`，第三個參數為完整綠角錄帶；從標題重執行輸入，未用存檔續錄。
