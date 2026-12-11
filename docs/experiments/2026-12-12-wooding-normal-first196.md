# 伍丁正常資金：第一張真證 #196

**第1,219.375遊戲日（t58530）同局實搜 #196，現金66,989。** 正常 E37 170,000，無注資。官方 Core `ad30c4836f3b84629275493bf224439c28a5c6e1`／執行快照 `1a250461ced88daefe0a8557ff6c244b6bf9fcb3` 只差審查文件，本局至杭州 E154未啟動。

同局從[勢力1,795／49,012金](2026-12-12-wooding-normal-guild-claim.md)續走安勃那／德爾納特貨運，投資選實報價，沒有注資。t55568 德爾納特區勢力2,040／現39,740，真 E229；t56887 吉阿丁真 #178／56,137，碼頭 E259 合 #159。t58530 出海實搜 #196，不以圖當證，比富錢組同證（t19444）晚814.29日。

同一場回德爾納特現行6物資艙補到300/300；澳門 t61341真泊、水糧48/52、疲勞64，取得 #170；實休養後到京城 t62234 真 #186，再實付1,000買 #169；回杭州 t63102、現金92,414，實 E16。後續富錢路常用16萬級整備不能照搬，**尚無 #197 或正常資金結局**。

在[前階重播](2026-12-12-wooding-normal-guild-claim.md)完全套完 `--auto-budget` 的源檔（SHA-256 `803312cc4bb68fca7fad595c3132e3bc1134724eb1ab18ac4669f2982f936057`）再套[精確補丁](patches/2026-12-12-auto1-normal196.patch)。保留完整編譯，但從標準腳本**移除兩項** `--cash-rich`、`--hangzhou-finance`，並保留現有 `--continue-china --gyeongseong`：

```bash
cd checks/core-wooding-live-journey
sed 's/--cash-rich //; s/--hangzhou-finance //' replay-first-clear.sh > replay-normal196.sh
GOA=10 JAK=0 PAL=2 bash replay-normal196.sh /path/to/uw4-game \
  --india-hormuz-direct-karachi --manila-safe-wind --canary-safe-wind --med-space44 \
  --med-exit182 --med-west182 --cayenne-calendar --porto-early-exit --john-first-havana \
  --santo-flex --flex-floor --malacca-loop --trade-west --return-mixed --back-47 \
  --pre-spice --first-earned --earn-grow --spice-earn --renew --next-owned \
  --two-month --auto-budget --terminal52
```

正常日誌 SHA-256 `09acf815d2f3b3c4ce74cd59d0cde222af264a28f28c34ecb1e1e9e569a16440`；最終源 SHA-256 `66bce7f2f49385ec12925824c8b6fde064a85a30329e6243cd224daa1f7f3a36`。
