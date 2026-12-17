# W21｜非洲軍貨與 F12：能不能首訪做完、免走第二次？

2026-12-17。唯讀對照 f65 ＋ W21，同一主角，未開新局。D天＋刻，一天48刻。結論：**早接軍貨不省遊戲刻；現有路線不能把第二次聖喬治與東非直接刪掉。**

## 硬門逐條核對

1. **聖喬治 T29 初始沒有城門。** [初始狀態](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/saves/newgame_3.json) 的 T29 `facility_bitmask=447`，位元 11 未開；[月結商業發展](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/TownEconomyRules.cs#L573-L598) 只解鎖保護港的一般設施，表內無城門位元 11。掃 [華梅 306 段劇本](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_scripts_3.json) 的 5.0 效果，T29 城門設起只找到 E293 i26（`0xa21d0b01`；[效果實作](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventWorldEffects.cs#L434-L445)）。
2. **發現遺跡才發材料。** [規則](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/RuinFacilityRules.cs#L69-L86) 只將遺跡10配給 T29，初始未探；帶 #165 進城門才過 E288 的入口，回街上觸發 E99（條件 `e000000a`＝[遺跡10已探索](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventConditions.World.cs#L66-L70)）。E99 i37 是唯一直接給 #176 的腳本。#165 可提早買（W21 D130+00 已有），它不開城門；#176 不是公會普通存貨。
3. **三批軍貨是實際佔用貨艙。** [觸發表](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json) 的 `required_events` 儲存零基記錄序號，依 [CompletedRecord](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventEngine.Trigger.cs#L203-L205) 解碼：E290（T29 公會，非洲勢力≥1000）→ E291（甲冑貨93×5）→ E292（洋槍貨90×5）→ E293（大砲貨91×2）。[條件類8](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventConditions.Fleet.cs#L89-L118) 數玩家各船貨格；各段 i0 扣掉相應貨格。船廠裝砲不是這個貨號。公會一般買貨委託 [生成](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/GuildRequestRules.Generate.cs#L207-L224) 只記需求，[接單](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/GuildRequestRules.cs#L540-L560) 不配貨。
4. **正常早線找不到兩箱大砲來源。** 遍歷 [城鎮特產](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/town_statics.json) 每港五格：91 只在倫敦 T0／哥本哈根 T9；90 在 T0/T3/T11/T13；93 在 T8/T13/T15/T95（江戶初始未營業且未達商業門檻）。即使首航另湊出 5 甲冑，W21 在首次 T29 前未訪任何既有軍火港，初始貨艙也沒有這三類現貨。這排除原線普通採買及改船硬湊，不聲稱窮盡所有可能的商船戰利品；對戰利品若無 **實際兩箱可在首航合法到手** 的畫面及時間戳，不當路線收益。
5. **F12 與軍貨可分做，卻不能互替。** T34 E49 只認非洲第一，且 F12 已解散或宗主是玩家；i47 給 #183。E119 在任何非洲碼頭同查 #176/#183，合成 #157 後才開 #150 情報；首訪可先清掉 F12、甚至先取 #183，但不是省掉聖喬治的理由。不把別的 NPC 臣服或短期停戰當成玩家已完成。

## 實測反例及不可冒算的天數

- [W21](wind-after-loan.log)：D130+00 首訪 T29，真拿 #165 與萊姆情報；D658+43 #148／T8 裝妥 5／5／2；D695+26 回 T29，勢力643→1002、E290/291/292/293、開遺跡、#176 **同在 t33386**；D699+26 退下臨時運輸船；D793+25 F12解散、#157；D803+14 #150。先開委託最多提前一串操作，**原等候已是 0 刻**。北海 #148 到 T29 的 1759 刻是航行＋必經補給，不是交軍貨時間。
- [R6.10](../r6/findings.md) 已做完整前置清除，回程 T29 F12 實際本據98、沒有殘股（精確解散日未量）；仍到 T29 交軍貨，仍到 T34 才合圖；整局 D1339+41。不能把 R6.9 回購的失敗誤報作「早清永遠不可能」，也不能算第二訪消失。
- [W15](west-reports.json) 已做「#148→T29 先交貨→新大陸→開普敦」，新大陸後不回倫敦、也不回 T29，是真的省掉回頭；仍要繞好望角，總 D1261+39，非新捷徑。比同族 W21 慢 6,750 刻（140日30刻），不是無資料的待測策略。
- W21 並沒有靠等接任務走完非洲。若 T29 只是從非洲南下回印度的中途，省靠港也不能把同一段環非洲航程都刪掉。若真要把整個好望角往返拿掉，需提出另一條同局能達 #184、#150、#154 的水路與順序；不能把已做的提早清港或早交貨重複計成新收益。

## 何時才值得跑新候選

二擇一才進實跑：（甲）用當前正式版本、可見操作，證明在首次 T29 前可實得 5/5/2，或另有真可用的 T29 城門開法，並列取得與補給增加的航日；（乙）提出一張完整路線，實際移除一次跨區折返，且仍滿足 F12／E119 與哈瓦那 P21→巴斯拉 #184 的順序，先以正規路網、海面補給上限、劇情必訪港驗證。局部只早拿 #183、任務釘在公會、臨時敵對或同一補信改日，一律不另開局。

下一個可區別的唯讀問題：把太平洋替代入口放進必訪港圖，先查 **E127 必在加勒比解掉 F19，E301 才能在 V17 給 #187，以及 E128 是否真能從太平洋合法靠到同區碼頭**。若三道都要再繞同一段南美，反向周遊不算更短；到此停止，等新事件、正常補給點或同局秒錶證據，而不是再掃港和種子。
