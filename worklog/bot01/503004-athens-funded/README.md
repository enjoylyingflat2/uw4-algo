# 未完賽｜第 1,466 天到雅典，一次性收益 35,200 金

指定種子 503004，自標題開局，延續熱那亞。亞力山卓 E221 正常送禮、開金字塔。以可見選項答 E89 謎題（知道／我們是人類／2 人），真得 #27 殘月彎刀，只出售這件新武器，公會實收 35,200 金。指定版劇本未發現後續強制持有要求；代價是放棄它的武器加成，無刷循環。送禮後收 #16，按實際疲勞住宿，再靠雅典公會付 1,500 買 #164。

終點第 1,466 天餘 29 刻，53,894 金、兩船57／15人、五貨艙、50日糧；有 #153、#164，仍 1／7。與未賣刀的同終點真局相比多 35,200 金、晚一刻；地中海 E106 限時尚未開始。另已在隔離真操作確認里斯本 E175 也可領書與正常出售，尚未併入本帶。

本卷官方從標題重播 69,398／69,398 一致，未做真人實機驗證。於本資料夾復原與原帶逐位元組一致的連續操作：

```sh
{
  cat header.json
  cat ../503004-basra/tape-part*.gz | gzip -dc | sed -n '2,41300p'
  cat ../503004-capeverde-return/suffix-part*.gz | gzip -dc | sed -n '1,18254p'
  cat ../503004-lisbon/suffix-part*.gz | gzip -dc | sed '$d'
  cat ../503004-genoa/suffix-part*.gz | gzip -dc | sed '$d'
  cat suffix-part*.gz | gzip -dc
} > run.tape.jsonl
```

再以指定遊戲 `video-tape --replay`。產帶程式 `tools/bot01-lowfreq-athens-funded/Ship.csproj` 的第三個參數是完整綠角錄帶；程式從標題重執行前綴，不載入遊戲狀態。
