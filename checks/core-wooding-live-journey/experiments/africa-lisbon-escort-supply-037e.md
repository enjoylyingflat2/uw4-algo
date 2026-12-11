# 伍丁：里斯本護航船補給實測

Core [037ec12](https://github.com/enjoylyingflat2/uw4-game/commit/037ec1291b58cd34bdc516f5c8a6b9fc311e8f46)。這是既有五證加里斯本買漢尼拔戰記的同局分支；在 [購書與補給前版](https://github.com/enjoylyingflat2/uw4-algo/commit/1d2e7bc7bb961d3343db59bcd729b0f4d935a3b2) 的實驗程式上，追加 [護航改造補丁](africa-lisbon-escort-supply-037e.patch)。無存檔拼接；船廠、購物與靠泊走既有操作。

- 四艘實際沒有貨艙可改。改的是三艘護航船各兩個無人砲艙，不動旗艦、職務配置、帆和裝甲。改造 288 ticks（6 天），實際退款 540,000。三艘各所需船員 120→80。
- 卡宴 t103632 滿補給出港；旗艦水／糧 350／350，三護航船各 450／450。1,158 ticks 後實際靠泊聖約翰（t104790），五張真證和 E223 都在。分船餘量 154／121、247／224、263／247、285／266。
- 後續實際靠哈瓦那 t106848，公開整備後 t108960 出港，**首次韋拉克魯斯靠泊成功 t109291**，水／糧 1484／1476。t111216 斷糧是中途與 #54 交戰後的第二次返回嘗試，不是首次抵港。另一同局重播停在哈瓦那查收買：海圖有 #65 名稱但實際仍未發現，不能從哈瓦那先派；本段未達 E88。
- 後續停在首次靠泊 t109291 實測：韋拉克魯斯已發現、未憤怒，#19 中立且佔有 100%；查理持書但參謀室有效值 **195**（需 ≥200），當日酒館數值 **298**（選單需 >298）。兩道門都不過，沒有派案、付款或再出海。不可把後段角色數值回套到此時點。
- 08:00 復核（`cc978dd2` 只改文件，執行仍為 `037ec129`）：首次韋拉克魯斯 t109291 實際總督府只列 0／1／7，沒有推薦信；零過天退出，持股仍 0／100。輸出 SHA-256 `65dfba09f11d63f066e7e8420df8dd995a782b26f5ea4bdd22eb640cbff0c4f5`。
- 獨立的較晚分支（同 Core）從既有首都 4%＋牙買加 t122830 敵股0，改去已有我方88%的特盧希優。t122920 真的進海戰，失敗點仍在牙買加港外；未靠特盧希優、未清它剩下的10%。未交戰、未把另一局的清零合併。用既有 `escante-peace-capital-first-merida` 對照改去除 `--africa-escante-jamaica-direct66`，加 `--africa-escante-jamaica-70-after-peace`；輸出 SHA-256 `f235c54facff20d147acf2a3b65370e9e002a95842adeba5e1d056ff72aa86cc`。
- 同一首航只讀實際市場：里斯本、聖約翰、哈瓦那的艦隊都沒有貨艙；首抵韋拉克魯斯隨隊只剩 #16 的 **1 個空貨艙**。本港流行大砲 #91、熱度32，但持股0時無資格開買賣車（含賣出）。順路已達100%的卡宴三個後續快照均無流行品；不能假設有可裝16件並在≥80%持股港賣出的推薦信路線。無額外交易、改艙或天數；輸出 SHA-256 `a6bdf50abbbfc516fbc8114818df9665bf6e9c53272e665efcec7a61dafb664b`。
- 首訪劇情接續：E97、E181 都在實靠韋拉克魯斯 t109291 觸發，E181 不過天；同一合法參謀配置推算195仍低於當天酒館門檻298，普通造謠也不能派。繼續必要波多韋羅航段，t109579 遇艦，未下戰鬥指令、未靠港，E183／E185 未觸發；#19 仍真中立，首都持股0／100。沒有試第二次酒館或等日。
- **戰後續航修正（同 Core）已實跑。** 原 Bot 在 t109774 的戰後位置 (10757,8325) 無條件折返韋拉克魯斯，直線穿陸；在原版公開戰鬥倖存後，不重打或拼接存檔，只把下一步改成[從當前水域往原任務港](porto-post-contact-keep-destination-037e.patch)。170 ticks 後真靠波多韋羅 t109944，船隊水／糧 1129／1133，正常酒館 E183；聖約翰 E185 t110258，後續五真證與 E121/#187 t113896。這比另一條已驗早線 E121 慢 1,548 ticks；是修正卡死的分岔，不是最快。t115000 聖約翰清掉 #18 股份後缺安全進下一港的條件，未到 E88。使用本頁實跑參數另加 `--porto-keep-on-after-battle`。輸出 SHA-256 `c1f4350a827c0e902ef3751185a420d2dc20b833b843623e15fb4104ee13282a`。
- 原始重播輸出 SHA-256：`63e39bd45305d7bda2731c110e37df1d2d8138e70ca8218b31fd76881380a166`。

實跑參數（空白分割）：
```sh
--cash-rich --neon-light --neon-east --defer-saeki --fund-sea --malacca-map --short-ruins --fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --continue-china --gyeongseong --hangzhou-finance --hangzhou-war-deck --live-saeki --arm-long --escort --half-battle --anchor --proof197 --west-bridge --combine-east-africa --west-saint-george --fund-africa --fund-africa-mask --fund-africa-proof --north-after-three --alex-after-four --med-proof-after-four --atlantic-after-five --india-prep-before-E222 --fresh-stjohn --peace-new-world-five --carib-peace-escort --five-e88 --direct-e187-veracruz --cayenne-early --cayenne-early-downstream --cayenne-fast-trim --cayenne-early-sj-stage --e88-early-peace-market --e88-early-declare-18 --e88-early-santo --e88-early-santo-port --e88-early-santo-retreat --santo-cover-one --santo-cover-overlap --santo-cover-win --santo-supported-next --santo-supported-jamaica --santo-jamaica-clearance --santo-jamaica-havana --santo-supported22 --santo-supported22-approach --santo62-after-depart --santo62-high-berth --santo-july-observe --santo-july41-entry --santo-july41-fight --santo-sequential19 --santo-sequential19-declare-santo --santo-sequential19-observe-santo --santo-sequential19-santo-north70 --santo-sequential19-santo-north70-resume --santo-sequential19-santo-north70-clear --santo-sequential19-direct70to66 --santo-sequential19-direct70to66-win --santo-sequential19-direct66to64 --santo-sequential19-isolated23-preview --santo-sequential19-isolated23-battle --santo-sequential19-first-vacancy65 --santo-sequential19-first-vacancy65-north --santo-sequential19-capital65-second23 --santo-sequential19-capital65-service --cap65-docked23-window --cap65-docked23-fight --cap65-third-win-first-discovery-market --cap65-third-win-post67-jamaica64 --cap65-third-win-jamaica64-accept-regain --cap65-third-win-jamaica64-observe-crossing --cap65-jamaica-isolated38-single-fight --cap65-jamaica-after38-result3 --cap65-jamaica-result3-wet-egress --cap65-jamaica-final43-contract --cap65-jamaica-continue-normal-docked-market --cap65-jamaica-public-resupply-yard --cap65-jamaica-ordinary-next-month-harbor --cap65-jamaica-east-santo-repair --cap65-jamaica-hazard-exit-santo-repair --cap65-maracaibo68-normal-market --cap65-maracaibo-to-owned-merida --merida66-open67 --merida66-duel38 --merida66-duel-exit --porto67-service-return66 --porto67-return66-fight --merida66-final65 --final65-fight23 --final65-emergency-egress --cap65-staff-early --cap65-staff-submit --cap65-staff-campaign --cap65-staff-neutral --terminal-newworld-proof --return-with-true-198 --terminal-direct-havana-refill --west-africa-after-lisbon --east-of-cape --cape-lean --cape-entertainer --cape-entertainer-offshore --safe-socotra-after-cape --india-proof-after-carib --india-goa-direct-after-map --india-calicut-escorts --hormuz-coast-rejoin --india-basra-escorts --adaptive-hormuz-aziza --true198-cape-wind-trim --india-all-east-via-karachi --india-skip-calicut-after-map --africa-optional-fleet-sidepass
--africa-sidepass-north-refill
--africa-sidepass-north-no-oslo
--africa-sidepass-lubeck
--med-65-bypass
--africa-lubeck-adaptive-cayenne
--africa-lubeck-cayenne-wind-return
--africa-lubeck-post-refit-fill
--africa-lubeck-early18
--africa-lubeck-santo-first
--africa-lubeck-jamaica-havana
--africa-havana-immediate
--africa-havana-capital-push
--africa-jamaica-wartime-visit
--africa-jamaica-one-port-siege
--africa-jamaica-allow-one41
--africa-jamaica-military-market
--africa-jamaica-to-havana-terminal
--africa-havana-terminal-one22
--africa-havana-terminal-santo-repair
--africa-havana-terminal-observe-natural19
--africa-escante-after-real18
--africa-escante-maracaibo-first
--africa-escante-porto-next
--africa-escante-porto-settle
--africa-escante-porto-overlap
--africa-escante-porto70-next
--africa-escante-porto70-speed-port
--africa-escante-70-merida-next
--africa-escante-merida-isolated-port
--africa-escante-merida-accept-truce
--africa-escante-peace-market-prep
--africa-lisbon-book-experiment
 --astra-lisbon-escort-supply
```
