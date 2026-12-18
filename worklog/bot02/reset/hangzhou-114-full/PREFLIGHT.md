# 杭州 114 同一局整線｜隔離準備／build-only 結果，不是發車許可
基線為 [採用 E113 53,612t](../t47-e113-receipt/RESULT.md) exact sources manifest `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`，f65a9713691fa784f2ab7332ec59044dd190a08a，資料8f495a4803c97ec0fa1136b9，原 Title 503003，無帶。[策略讀回](https://github.com/enjoylyingflat2/uw4-algo/blob/99acb2944fa459a8ddeb5632a4b1c9c13c0ce82e/worklog/bot02/reset/r3/hangzhou-114-full-preflight.md)；[原生短局證據](https://github.com/enjoylyingflat2/uw4-algo/blob/6170a20c78c5929b6ca440e3f10d1f67389fff00/worklog/bot02/reset/hangzhou-orig-sailors-failstop/RESULT.md)。

## 唯一玩法改動與唯一豁免
- 採用 E113 的完整 Program、CampaignRound2 順序，沒有呼叫短局 Program。只移植短局已真證的杭州原船塢 native Open 並直接驗初員/現員/Total/Target114、未配0，原唯一 #9/29型、需74/cap≥114、#94 原三售、原兩艘已售、滿耐久，未通在下筆調整／任何問答前停。只把原單筆 70 設為114，原 native Adjust/Confirm/DockCommit 各一次，不清答意外 q；真場景完成才 set Applied。
- 同次 TapeSession 的 T54→T57→T81→首T47 僅保留短局可見觀測／失敗門，沿原訓練（五人海/商各100）、配船、航舵、補給/修理，且真 #142/E142/P28。真街道未開始 E132/#105 才記 first T47，合法通過會**繼續原原生 E132/#105 和後半**。t≤1312 或舊短局 t1032/n246924 只是顯示局部對照，完全不影響採用時刻豁免，不依 t1032 還原存檔或外部旗。
- 採用 E113 exact 來源逐讀只找到 t46461 會硬 throw；只在 `ReferenceEquals(ts, _origin) && Applied && ReachedT47` 允許該歷史值不同。原 T47、#168、E112/E263、F16 cap98、五張真證、未持#4、T84已知＋正股＋原店＋商業≥500，仍全部必要；source suffix 實比較位元同，且後面的 #4／T84 q884、21號貨／E264、#178、E113 原守門不動。另記實 t/n 和可見條件，非豁免疾病／歷史不同其它時限、不得等回刻或補救。沒有放寬 W29 季風／舊 E113 招募固定良性選用門；scope 不符會原 fallback，不能把已失去的基準優勢加算。
- 原 late [FINISH] 碼逐字，必須完整 **真七證 E54 E56 first TitleView、末簽**且 t<53,612 才採用，t≤47,999 才過1000日。原一次更快的短局 1032/−424 刻不外推，不讀寫 RNG、未入舊分支/Core/main/W28、不錄製正式帶。

## Build-only 根據
`python3 build-only.py "$ADOPTED_E113_STAGE" "$PINNED_CORE" "$NEW_BUILD_DIR"`。兩個乾淨渲染 manifest 相同，`2f0374490e90c4d205a7a038f8b63d0c9c6521f3477bd915f0f7a42ca93c118a`，source diff `d54d01fda111bdd60cd5413b43337ffb2a91a5eb67afe32000dcf74fd8743f10`，assembly `c27ced36e43cebe7209fc6b1234ecccbe15e13d81e836269e8ed9ab8f28f685b`。0錯0警、27/27 無 UW4 引用的純 q/原盤與同-session陰陽測（原23＋新的四組），工具牆鐘8.752987s，不是跑局。參見[雙來源 manifest、compiler、synthetic transcripts及硬時刻初篩](BUILD-EVIDENCE.md)。
 
若**再獲審與根明示執行**才允許一個獨立 full title process，`timeout --signal=KILL 180s dotnet "$DLL" r2 "$PINNED_CORE" "$NEW_RUN_DIR" --notape`，沿原設定 `BOT02_MODE=x2 R5G=mix R5CAP=joint99 R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R6CASH=56000000 R3WIND_START=loan`。保留真各證、F12/F16,E263/E113 scope、W29終航 scope、#179、首Title全欄。這頁沒有授權發車；現在沒 Native、沒 Title、沒有整局結果。
