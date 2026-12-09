# 交易

**計算器回傳：** 可買量、按原報價是否付得起、結算後的現金與貨艙、商路淨利／日。不要拿報價當成交，也不要把持股、貨位或折扣單獨當收益。

| 要算的項目 | Core 規則 |
|---|---|
| 價格 | `PriceRules:GetBuyPrice,GetSellPrice,CalcCorePrice`。買本港已開槽用當月槽價；賣本港特產從基礎買價右移一位起算，非本地才用海域售價；麗璐最後 ×105/100 取整。品級及熱度保留原整數運算，熱度100/101的倍率200%/199%。 |
| 補貨 | `TownEconomyRules:RestockTownSpecialties`。依品類只在符合的月重設庫存與購入量。新庫存為 `(BaseSupply×(EconomyDev÷50+100)÷100)&255`，不加舊庫存。 |
| 配額 | `TradeCartRules:GetBuyQuota,UpdateOverbuyDoublePrice`。正常量取庫存與「持股×完整補貨量整除100，再扣本期已買量」的低值。零配額、本期未買且有貨可試一份，仍需合法進入交易所。符合主計長條件時可超買，只有超出部分雙倍。 |
| 付款與議價 | `SettlementRules:SettleTrade,Bargain`。先按原報價的淨支出檢查現金，才有可能由實際主計長議價；同次進交易所最多成功一次，重開購物車不恢復。成功交易通常佔一日。 |

**同一市場狀態跨港定點（Core `dd96b814`）：** [兩港結算測例](../../checks/core-two-port-trade/DotBTwoPortTests.cs) 從倫敦副本同一個世界跑 A 買、B 賣且買、A 賣清，再開第二個 A 買單，四筆皆驗金庫差額。A 商品庫存／已買／配額從 70／6／8 → 69／7／7；中間兩筆不重置，第二次買完才到 68／8／6。B 庫存／已買由 70／0 變 69／1 後保留。換港是測試設定，時間採 `RequestOnly`，**未跑海程或第二個完整循環**，不可拿來算日利。Windows 獨立副本一例通過；重現時只把測例放固定 Core 獨立副本 `src/Uw4.Core.Tests/Unit/`，用 `dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release --filter FullyQualifiedName~DotBTwoPortTests`。

**兩個最小反例：** 偶月類別、補貨基礎20、發展500、舊庫存3：1月仍3，2月變22而非25。買1000賣400，符合50%議價條件的情境：現金599仍不能先成交，有600才可；成功實扣530，失敗600，期望565不是現金門檻。這兩例為讀碼手算，未做同案定點。

**商路比較：** 真正買量還受貨艙、現金、各站庫存約束；同港第二次靠泊不能重用第一輪的存貨。比較第一圈和長循環；航行、補給與修理都算進日數和現金。同一單先算原價買入減同單賣出收入作資金門檻，成功每單過一日；開窗、空單、取消或拒絕不算成交。[同完工日但因月初而差一份配額的例子](investment-shares.md#港口工單排序同日完成也不一定同配額)。

**兩港一圈：** 空艙開局1000，A 買 2X×100→800；B 同單賣 2X×150 並買 2Y×90→920；A 賣 2Y×120→1160。假設無折扣、合法可買，航行8日、另付40，空艙收尾淨利120、共11日（3筆交易），約10.91金／日。這是抽象手算，非實際行情。第二圈帶入金庫、逐船貨物的品級與買價、港槽庫存／本月已買、類別價格指數／海域基價／流行熱度，以及新日期。[配額入口](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/TradeCartRules.cs#L98-L112)手算：完整供給50、20%份額，先買6，庫存44但本月正常配額只剩4；只有進到該品類真正補貨月才重置，不能把任意月份變更當補滿。每次成交會改變下一圈的庫存和價格；[Core 結算](https://github.com/enjoylyingflat2/uw4-game/blob/df589d12e05e0310e9b1ba2cd5129d680f414112/src/Uw4.Core/Rules/SettlementRules.cs)先買後賣更新，不能直接把第一圈收益乘圈數。

## 北海搶先，還是在地中海先攢本錢？

拉斐爾 [固定開局](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/saves/newgame_0.json) 只在里斯本、休達各 20%，北海為零；開場 E46 沒改北海港。北海可先手動抵達，但[交易所正常入口](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Flow/TradeHouseFlow.cs#L350-L379) 驗入門時持股大於零，不能把購物車的「零正常配額試買一格」當零持股入口。先在[王宮／總督府簽約](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/PalaceRules.cs#L39-L132)拿 1%，各花一日，起始倫敦 2,250、布利斯特 825、阿姆斯特丹 1,750、布魯日／南特各 1,050（未算航程、月結與 NPC 變動）；零持股先做普通商投不買到份額。倫敦克利福德持 80%，也不能預設在北海每港都容易擴股。

| 首趟候選（固定開局、未跑） | 每格買→賣 | 目前正常配額 |
|---|---:|---:|
| 里斯本→休達：槍砲 #90 | 1,277→2,333 | 5 |
| 休達→里斯本：毛皮 #101 | 700→1,464 | 5 |
| 倫敦→布利斯特：毛織品 #51 | 582→1,860 | 0 |
| 布利斯特→倫敦：牛肉 #6 | 450→1,150 | 0 |

[價格](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/PriceRules.cs#L25-L88)・[配額](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/TradeCartRules.cs#L98-L141)按初態手算，北海列是未簽約的理論報價，不是可交易收益。即使拿滿倫敦開局剩餘的 20%，毛織品的完整補貨量 48，單期正常只可買 9 格；**25 格艙位不等於 25 格都有高利貨可買**，要混貨、換港、等補貨或提高持股再比較。從 3 萬到 100／200 萬，以 730 日算，資金須平均每天淨增約 1,329／2,699；這是找路線用的門檻，不是已達到的回報。下一步對照兩地達到首筆持續買量的日子，以及買船改艙、補給、早期劇情的機會成本，不能用單格利差選區域。

**先加一艘，還是直接湊滿？** 用同一開局固定報價、各港皆已持 20% 的情境，依正毛差與普通配額混貨，買賣都計入；北海 20% 是用來同條件比較，**不是起始可用持股**。不含港口取得、船員、補給、修理或時間成本。

| 艙位 | 倫敦⇄布利斯特毛差 | 里斯本⇄休達毛差 |
|---|---:|---:|
| 5 | 9,610 | 9,100 |
| 10 | 16,942 | 13,862 |
| 25 | 30,141 | 21,822 |

25 格去程都裝得滿，但回程在這組價格／配額只值得買 7／9 格，不能拿單格差價直接乘 50。10 格北海去程 9 格毛織品＋1 格砲，回程 3 格牛肉＋4 格劍；地中海是 5 格槍砲＋5 格杏仁，回程 5 格毛皮＋4 格椰子油。以 [9,400 複製船](ship-refit.md#拉斐爾開局的-25-貨格一艘模板再複製) 從 5 格增到 10 格，此固定案例每圈增 7,332／4,762，兩處都至少 2 個完整、仍能按同價同配額成交的往返才抵船價；不是保證 2 圈淨回本。若不計其他成本，5 格北海航線連交易時間最多約是地中海的 1.06 倍才不輸每日日利；滿 25 格是 1.38 倍。實際用各自淨額與通行時間重算，讓到港重開價與補貨決定是否買下一艘。

**同日截止的北上門檻：** [固定期限計算器](../../calculators/FixedHorizonTradeComparison.cs) 只計完整往返；給各路每圈天數／淨額、前置天數／現金、共同比較日，反推候選最多能多花多久、多少錢。例：假設兩處 10 天一圈、截止 100 天、北海只先扣入場費下限 3,075，前表 5／10／25 格分別能容納 0／10／20 天的北上與前置總延遲；5 格連簽約兩天都不夠容納。只用來篩候選：3,075 **不會**給兩港 20%，10 天也不是某條航線的實測。需把提高持股、夥伴偏航、跨月與船員納入實際參數。[路網](https://github.com/enjoylyingflat2/uw4-game/blob/d24d9134e6001c9d1b8a900a77f8b960846599fd/data/sail_routes.json) 里斯本→南特→布利斯特→倫敦表內距離 4,358（#8、#4、#0 取相應方向），不是到達天數；各節點還須有持股才能用整條自航。雲端 `dotnet run --project checks/fixed-horizon-trade/Smoke.csproj -c Release` 的 8 個獨立檢查通過。

**別把往返當進度。** 杏太郎同局重播有兩次綠角／希拉雷奧湟空航，693 個動作只兩次開交易後取消，無成交、事件旗標或物品變動；同局真正賣貨則清 20 格、入帳 27,382。路線若再次回到同港，應分開記成交、必要前置、可達性改變與合法補給；發現空轉才重估，不能光因經過同一補給港就判失敗。案例源自 [Core 既有重播，第二百五十二批](https://github.com/enjoylyingflat2/uw4-game/blob/df589d12e05e0310e9b1ba2cd5129d680f414112/docs/reviews/core-audit/CORE_TRIAGE.md)，未另跑種子，未驗替代路徑。

**完整 Core 補貨／報價定點（`dd96b814`）：** [倫敦 #51 測例](../../checks/core-restock-and-quote/DotBRestockAndQuoteTests.cs) 固定 20% 股、發展 9936。三月未補貨，庫存／本月已買／正常配額維持 70／6／8；十月符合補貨，變 74／0／14。只執行補貨再開價，單價仍 727；另把品類指數由 100 變 120，舊清單還是 727，重開才是 873。兩項狀態不可混用：翻月不保證重置配額，有貨也不保證漲跌，開價要看當下行情。前例直接呼叫補貨與開價，指數 120 是控制條件。另一例由 `WorldClock.AdvanceTickAsync` 跨 9/30 末格至 10/1（13103→13104），庫存 74、購入量 0、份額不變、配額 14；該固定狀態下指數 120→117，舊報價仍 873，重開變 851。兩例在 Windows 獨立副本皆通過，未驗兩港循環。重現：將測例放固定 Core 獨立副本的 `src/Uw4.Core.Tests/Unit/`，執行 `dotnet test src/Uw4.Core.Tests/Uw4.Core.Tests.csproj -c Release --filter FullyQualifiedName~DotBRestockAndQuoteTests`。

**手動的定點對照（既有考卷，未重跑）：** [倫敦零持股、無主計長](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/exams/trade/flow/flow_trade_0014.exam.json#L1303-L1339) 試買一份 #99，扣 825，庫存 42→41、本月購入 0→1、品類價格指數 100→101、前進一日，結算不擲骰。未覆蓋再買或跨月。

**可重用的對照（未重跑）：** [漢堡地方艦隊既有測例](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core.Tests/Rules/W64SiegeTradeAndLoadTests.TradeAndLoad.cs#L131-L179) 賣一格三級南瓜得 2,160。買入量 q、售後買前單價 p：貨艙記原價 p，購入量加 q、庫存減 q；地方艦隊費用另記折扣，投資只看營收扣買貨所剩。這不是玩家手動交易或跨月補貨的證據。手動路線不能借用地方艦隊折扣。

**下一個定點（設計，未執行）：** 同月同一世界、一格空貨艙。A 商品供給／庫存 4、持股 50%，買一份 X 後庫存 3、本月已買 1、正常配額 2→1。B 先在購物車勾賣 X 騰貨位，再買 Y；同單結算只請求前進一日，金庫應為原本金 − A 買價 + B 賣價 − B 買價，且 A 的兩個計數不變。回 A 重建報價後配額仍應是 1。用當下 Core 報價對答案；測例只隔離交易狀態，不假裝驗了航行或月初補貨。購物車先勾賣是為騰艙，成交後的市場副作用仍照 Core 先買後賣。

**角色差異不是全面禁用：** 伍丁 #5 的[改艙](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/RemodelSession.cs#L167-L185)跳過禮拜室 #18，不能預設靠「改禮拜室→派傳教士→免費試用」催流行；[免費試用](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/PlazaRules.cs#L351-L366)本身查有無傳教士與可用貨，不另查主角。固定[伍丁開局](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/saves/newgame_5.json)的 107 筆世界船與 [39 份標準藍圖](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/data/ship_build_specs.json)均無此房；特訂只複製現役或停泊樣船，不能從無到有。日後劇情或船轉移能否合法提供，尚無證據，不進預設候選。伍丁仍可賣已流行商品，也可在符合主計長／年度明星貨條件時走[另一廣場推銷入口](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/PlazaRules.cs#L248-L270)。[流行品成交的海域影響](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/SettlementRules.cs#L132-L172)一般每份 +1、麗璐 +2，和麗璐固定售價倍率分開結算。

[同艙起點與公開廣場四案](../../checks/core-role-plaza/Program.cs)在 Core `40d76c3990688ce34a3e1948e72ff348b1965b36` 通過：從房型 17 改下一個，拉斐爾有禮拜室 18＋有人，會出現免費試用；伍丁跳至 19，免費試用不出現。另用同貨、同港分別有／無足夠會計能力的配置，兩角都只有會計條件成立才出現「推銷流行品」。這驗的是**可用選項**，沒按推銷、未證一定起流行。讀碼：自然流行仍可照常利用；推銷有不同結果與勢力條件，不可預記一定有流行或一定升市佔。

## 第一個可呼叫的單筆結算：固定報價、無議價

- **輸入：** 已合法開交易所、由 Core 購物車驗過的船艙及掛單、已報買賣總額、國庫、是否確認、實際商品槽庫存／本月已買／配額資料。此版不預覽亂數；議價未關閉、有流行獎勵或要算跨日市場，回傳待對照，不報推算成交。
- **判定順序：** 買賣皆空 → 空單；現金低於原報價的 `max(0,買−賣)` → 拒絕；不確認 → 取消。這三種不寫回船艙／國庫／庫存、不請求過日。現金剛好等於淨支出可成交。
- **成交輸出：** 資金依原報價結算並限在 Core 上限，回寫已確認貨艙；按商品槽各自的剩餘可買量／試買例外更新庫存與本月已買，未出現在購物車的槽不變。回傳「請求過 1 日」及「須重新向 Core 報價」；不是自行跳過一日，也不能拿第一筆的報價算第二筆。見 [Core 拒絕和成交](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/SettlementRules.cs#L75-L123)、[商品槽寫回](https://github.com/enjoylyingflat2/uw4-game/blob/dd96b81408e8e2dd0a79388c8728e685b42c9844/src/Uw4.Core/Rules/SettlementRules.cs#L249-L279)。

最小對照：用上文倫敦 825 的既有考卷驗正常成交；另做同單買 1,000 賣 400、現金 599／600、取消的相鄰反例。已實作 [`ManualTradeSettlement.Evaluate`](../../calculators/ManualTradeSettlement.cs)。雲端 .NET 10 執行 `dotnet run --project checks/manual-trade/Smoke.csproj -c Release`，8 個獨立檢查通過（含照既有倫敦考卷快照、差一金與剛好、空單、取消、配額和不模擬議價）。這只執行計算器，不是新跑 Core 考卷；市場副作用、航行與跨月尚未串。

**證據：** [交易報價與補貨的固定讀碼記錄](https://github.com/enjoylyingflat2/uw4-algo/blob/6954acf939ca90c0601d21ed0559312f93483bf4/docs/systems/trade.md)、[成交與議價的固定讀碼記錄](https://github.com/enjoylyingflat2/uw4-algo/blob/290dfb5627b67b96f9e8629e608a9ce03f7636a7/docs/systems/trade.md)。同版跨月清零、零配額、本金門檻待對拍。

### 同一公開交換流程：拉斐爾與伍丁

[同一個重跑入口](../../checks/core-wooding-hormuz-trade/Program.cs)在 Core `40d76c3990688ce34a3e1948e72ff348b1965b36` 以兩角各四個固定場景通過；DLL 的預設參數是伍丁，附 `raphael` 走拉斐爾。每角各港都有「買／賣確認」對「取消」對照。伍丁巴斯拉／荷姆茲一份 5 級乳酪實扣／實收 440／1,383；拉斐爾里斯本／休達一份 5 級杏仁為 800／1,534。固定已持股場景、不預設新合約，取消皆不扣錢或變更存貨。里斯本正常配額 7 件，本例只有 1 件；不能把 734 和 943 各自直接乘裝滿的艙數。目的港是同規格貨物的獨立固定抵港複本，不含途中價變、補給、船員或航日。共用規劃以畫面所報港口、商品、品級、當月配額、持股與議價角色做輸入，不用角色專屬路線常數。

**麗璐的加成是遊戲規則，不是 AI 權重。** [同一測例](../../checks/core-wooding-hormuz-trade/Program.cs)附 `lil-control`，固定拉斐爾市場、持股、船、杏仁品級與其他狀態，僅切換主角價格參數。Core `40d76c3990688ce34a3e1948e72ff348b1965b36` 雲端對照：里斯本買仍付 800；休達主隊畫面與實收由 1,534 到 1,610，兩地取消不動帳。這不是跑麗璐開局；只隔離 `floor(1534×105/100)`。依[價格程式](https://github.com/enjoylyingflat2/uw4-game/blob/40d76c3990688ce34a3e1948e72ff348b1965b36/src/Uw4.Core/Rules/PriceRules.cs)，不能把主隊加成套到直接報海域價的非特產據點查價或地方艦隊；後兩項是讀碼，不是本測例結算。
