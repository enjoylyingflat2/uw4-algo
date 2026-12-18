# 李華梅 Bot02 B｜晚印度 T42→T38：exact isolated build-only，未開遊戲

依 [策略 exact 1dc99de](https://github.com/enjoylyingflat2/uw4-algo/blob/1dc99de3d62c5d224b75d19924ee6cee5315b830/worklog/bot02/reset/r3/late-india-t42-first-preflight.md) 與 [採用的 53,612 真完整局](../t47-e113-receipt/RESULT.md)。只換晚印度的小塊順序，原 T37→T38→T42→#151→T47，候選 T37→T42→T38→#151→T47。不是早印度、早買 #177、杭州114、W28 或雅典路線。僅 `CampaignAfricaIndia.cs` 增隔離支，原航行/碼頭/旅館/勢力助手、Core/其它 14 檔逐字不動。先跟策略＋獨審對同一樹，未准一次遊戲。  

1. **真接續**：正常 Title503003/f65/8f495a，同採用版跑至 T37 t38813/n13507588，錢28,829,512、F12 cap98、四證、#71 未持無情報、#177/184/158/151 均未持且 #151 無情報、E116/117/274/276 未完成、旗30未設。T37 真街道、原 #9/29 與 #8/27實掛114、原隊、P21＋P7/P26/P16任一。印兩艦員額、水糧、耐久、艙位、裝備、賬、兩勢力與真畫面，不把歷史字樣「補滿」當讀資。沿用原 `DepartManual(true)`，各起步必須同刻、唯一真 q92/q93、普通 Ocean/Action，實水與糧各達原 `FullSupplyLoad`，不新增募兵、修理、救援或他港。 
2. **唯一 T42**：原普通可見航法入真街道，P226 TalkMark2、原生酒館可用。若 IN≥1000且第一，不空刷；否則只移植一次原 `Reach(3,max(1000,當下最大對手+70))`，仍零刻，不再開第二次、買股或組其它港。合法原生入酒館一次、E116 新完成一次且實持葉 #177；非預期劇情選項沒有新自答。原補給離港赴 T38，若在可檢點已不可能保留兩筆48刻，即不再輸入。 
3. **唯一 T38**：保持原生 P21＋同一原 helper 優先 P26/P16/P7 的正常任艙，不引入替補或丟其它原有官員；禁止第二次升勢力。原生船廠單進 E274 新完成／真48刻／旗30；原公會 E276 單進／0刻／真 #184。原生印度洋 `region=3/facility=8` E117 在此同港進旅館一次真完成，耗 #177/#184、實持 #158、#151 情報真開，不把對話當取得。再執行一次原 `BASRA_REST=1`，核 q1387 Yes、q1388、48刻各正確，不提前、不住宿第二次、不把月結錢差當多住宿。三處新調位的事件入口均明確拒新 choice，而原助手不改。 
4. **真短測判準**：海搜 #151 ≤40425 而且五證真持、原艦／原官員仍在普通海面。其後真首 T47 normal street ≤41040，尚無 E112/E263，不輸入任何東南亞下一階段動作，只有 `[LATE INDIA TERMINAL] positive=True` 算短測過關；採用版對位40617／41232。以例外標識短測停止；exit2 本身不代表通過，也不是完整通關。各航段用原 helper，只觀測正常退戰；事件、異常 q、拒出重新救、增募/修、額外停泊或船員及裝備實有變化在最早外層返回點攔停，不假稱攔在舊 helper 首個既有正常回應前，不新增救場。未修改共用路徑、引擎、隱藏亂數、Core或旗標。 
5. **不灌水**：可走性與劇情靜態已核；沒有證據這個次序真能在新時程升勢力、保持滿補、觸發事件且早192刻。原三段真海腿827/474/407；8向同實港座標少693.69px（5.97%），16向策略模型少約736px，判準保真。這些是幾何，不是測得遊戲時間。 

## 一次遊戲的預檢（仍未授權）

只讀通過、再由根明確放行後才從原正常開局跑一局；引擎只許 exact assembly `259b22349cc29e336fa5f94889d92951767f4f0c6abe025e4a79d955b9836261`、manifest `9bc668e5195c7e6d39ac75034abcc83a1553d0bcbd935c6ac6f12c2ef8bc52b5`、f65 tracked clean 且 sample fingerprint/fixture 接受。保持採用版 env：`R3WIND_START=loan BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R6CASH=56000000 DOTNET_GCHeapHardLimit=68000000 DOTNET_GCConserveMemory=6`。全新輸出目錄、`timeout --signal=KILL 180s dotnet "$EXACT_DLL" r2 "$PINNED_GAME" "$NEW_OUT/unused-no-tape" --notape`，印真 launch/start/exit/hashes；不重試。現已完成 [build-only](BUILD-EVIDENCE.md)，沒有握到任何上述候選的真遊戲結果。
