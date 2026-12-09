# 投資、佔有率與勢力：分開付錢、買股、發展

> 對照 `uw4-game` commit `7b957b017b92c1942ad9326abda80cb2218bec50`。只有讀碼與手算，待定點 Core 實測；尚不勾驗收。

## 公式和事件次序

1. `Rules/InvestmentRules.cs:CalcInvestRange,ExecuteCommercialInvest`：商業單價取目前商業發展度整除 2、下限 1。每次出資上限為 20 格價與現金兩者較低；付錢、入投資池、調持股，然後要求前進一天。投資池和買到的點數不是同一個欄位。當前 0% 時只入池，普通商業投資不會替你開第一格。
2. `Rules/TownShareRules.cs:RecalcTownShares,ApplyIncrease`：有持股時先吃空份額；如無空份額，一般投資只能擠交戰方，並保留其本據地現役艦隊數相當的最低份額。不能拿 `(100 - selfShare) × 單價` 當成交易必定可成；須追各持股槽、外交、本據地艦隊和買股後重算。事件通道不能拿來假扮普通投資。軍事投資與拉斐爾優惠另追王宮入口；尚未完成對照。
3. `Rules/TownEconomyRules.cs:ConvertTownInvestAccum,ConvertPool`：跨月才把池換成發展。換算基數 10（100% 獨占）或 20；每滿 1000 發展提高一檔單位成本，每檔扣到下一檔為止。正的零頭在該檔仍可增 1 點；處理後池清零。商業發展可打開預先定義的特產；兩項發展總增量為 `Δ`，各佔有者另外得到整除 `份額 × Δ ÷ 2000` 的區域勢力，受上限限制。這不是購股當下的勢力變動。 [全港月初步驟](https://github.com/enjoylyingflat2/uw4-game/blob/6360f5757a00012ede1384c84a146e60c05a12e1/src/Uw4.Core/Rules/TownEconomyRules.cs#L109-L134)不取玩家位置，故可和航行重疊；沒有實際發展增量就無此加分，不能將持股或等待本身算成每月收益。只能使用已知持股和投入預測，別把競爭者未揭露的投資池當作已知。

## 固定案例（下列是預測，不是遊戲實測）

月末持有 79%、空餘 21%、商業發展 500、商業池 0；排除其他勢力、劇情、武裝池與額外發展。最後一天花 5,000 商投，占比應先到 99%；月初仍非獨占，這筆池的換算貢獻應為 +250。若其他月初更新不改商業發展，第二筆 1% 預期 375 而非 250。對照從 80% 開始、同樣花 5,000，先到 100% 再翻月，換算基數 10，這筆池的換算貢獻預期 +500。用前後快照另記獨占稅、月初影響、池與勢力，再確認交易價。這解釋了為何「同月投滿」不是 UI 一次操作，更不是每次必定優於買貨／趕路。

另做三個反例：0% 投資不應拿到第一格；滿港兩勢力和平不應買走他方點數；滿港敵對本據地保底時，不能付錢假設可達 100%。最後一例要明別「有足夠現金」「能合法拿股」與「值得為那幾點勢力等月結」三種問題。

**兩個角色參數（Core `dd96b814` 讀碼）：** [拉斐爾軍投](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/PalaceRules.cs)在王宮／總督府以標準步長 ×80/100 取整、下限 1；軍事發展 251 時是 125→100，500 金可請求 5 點而非 4 點，仍看實際可拿股。商投不套同一折扣。[主角保護港](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/TownShareRules.cs)則阻擋非玩家普通增持，不能當成自動簽約、開港或劇情無敵：主角 0/1/2/3 分別 #86/#87/#88/#89，6 為 #89、90、92、94、95、96，4/5 此項無保護。未做同案定點驗證。

## 規劃介面

輸入日期、池與商武發展、各持股槽、外交、艦隊數、手頭現金、剩餘必要支出。輸出不只金額，還包括交易步數、跨月狀態、可達上限、後續商路變化及何時達到事件門檻。以到結局的路徑比較「現在投入」「保留現金先跑一趟」「改走有空份額的港」，而非用固定每百分點權重。

## 第二輪：現有測試對照與覆蓋缺口

以 Core `5428524bb603e82517995bfc050d36f3369ab873` 讀測例，其中基線已跑月結單元；其他功能考卷在此尚未重新執行。

- `MonthlyInvestmentLedgerTests.TownSettlementConvertsBothPoolsAndCreditsOnlyTheLocalRegion` 直接走轉換：發展度 4900/3900→5126/4051，兩個池 25001/13001→0；只加本地勢力 1000→1011/1007。
- 考卷 `ExecuteCommercialInvest_0004`：巴斯拉 #38 的 8805 交易，股 66→71、池 0→8805、現金 500000→491195。 `CalcInvestRange_0006/7` 同港商 1750、軍 1800。這些不是跨月連投測試。
- `RestockTownSpecialties_0001/2/3` 港 0 的 1／3／10 月樣本驗了槽位庫存，例如 3 月槽 0 42→44、槽 1 70→74；既有十二題沒有從非零 `MonthlyBought` 證實清零。待加 D0：偶月分類 7、已開槽、Base20/Dev500，初始庫存 3、購入 4，1 月兩欄保留，2 月預測 22/0；同港未開放槽應保留。
- 待加 D1：月底進交易，核對舊級距、扣款和過一天；由遊戲日期入口跑到月結，再打開下一筆看新單價。只跑一個隔離定點 fixture，不開種子新局。

既有入口：`dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release --filter 'FullyQualifiedName~MonthlyInvestmentLedgerTests|DisplayName~RestockTownSpecialties_|DisplayName~CalcInvestRange_|DisplayName~ExecuteCommercialInvest_'`，保留 Core 快照的 `exams/` 和 `data/`。

## 港口工單排序：同日完成也不一定同配額
Core `d380ba6b8a015df6ba54770207d4a96e0a6e9541` 手算。2/25 中午國庫4600、非獨佔港商業發展2049、我方70%，池0；1點投資1024、過1日。假設合法改艙含房型與一項帆種更換，費2000、過4日；沒有其他國庫/股份變動。商品每月補貨、基礎補量100。

| 3/2 同樣現金1576、股份71%、改艙完 | 商業發展 | 庫存 | 買入正常配額 |
|---|---:|---:|---:|
| 先投資→改艙，池趕上3/1 | 2067 | 141 | 100 |
| 先改艙→投資，池未趕上 | 2049 | 140 | 99 |

`ShipyardRules.RemodelSettle` 確認後立即扣款並套改造、再過工期；跨 3/1 時 `TownEconomyRules.ConvertTownInvestAccum` 先於補貨。此例 A 不是保證賺更多：還要依當日報價、現金和空艙再截一次。這是可重算的抽象例，非歷史港口或實測。

**隔離月結的最小對照（未執行）：** 商業發展 49、持股 49% 且有空股、投資池 0，已開商品基礎供給 101 且該月補貨。只投一點花 24，先變 50% 並入池，再請求過一日。若先投才跨月，池 24 使發展 +2 至 51，補貨庫存 102，正常配額 51；若跨月才投，庫存 101、配額 50，款項仍在池。比對同樣的兩步與現金，僅交換順序；不引入別的投資或購物。只讀到過日請求不等於真的跑了月結，需另外對拍。公式對照固定 [Core 月結](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/TownEconomyRules.cs#L602-L641)。

**戰時的第一股要先拿，買完離店重開才算持有市場。** 同版[既有考卷](<https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/exams/trade/func/ExecuteCommercialInvest.json>) `0002`：伍丁已持 20%，戰時商投 7,000 把 20／80 改成 25／75，並要求前進一日；`0005`：原持 0% 即使付 4,953，一樣只有投資池、拿不到首股。[既有交易所回歸](<https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/src/Uw4.Core.Tests/Unit/TradeHouseShareGateAuditTests.cs>) 證實進門時的 1% 可在店內暫留資格，離店重進後才按新 0% 拒買。這兩檔不是本批新跑、也不證明 NPC 一定反投。實驗要取得**投資自帶的第一個午夜後**的持股，重新進交易所核合法入口，再量現金；不能用扣款當成持有、舊畫面當成仍可營運，或另外等一晚才當成同一午夜。從 0% 談合約也仍有限制，見[現有正式回歸](<https://github.com/enjoylyingflat2/uw4-game/blob/64abc277ad89318c2d6d151334e6fd861ba2f64e/src/Uw4.Core.Tests/Unit/WartimeInvestmentAuditTests.cs>)，不是宣戰就必能買。
