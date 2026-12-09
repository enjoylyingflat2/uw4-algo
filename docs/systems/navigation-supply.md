# 航行與補給

**規劃輸出：** 能否出港、每段估時、逐船水糧／疲勞、下一個可補給／修船／招募的點。面板天數不能代替安全航程。

## 可出港與可到達

- 任一艘船 0 水手禁止出港；缺員、待修、疲勞或低補給都是 `PierRules.DepartureCheck` 的警告，不是硬擋。原版倫敦案例顯示剩 0 天仍可出港，不代表能安全到港。
- 自動路線的可通過港要有己方正持股。路網優先項是表內距離，不是航行天數；手動航法另外算。見 `SailingRules.AutoSail.cs:IsPassableForPlayer,AutoSailPath`、`SailRoutes.cs`。

## 估時

`AutoSailBudget` 每 tick 以旗艦×2、其餘×1分別平均四帆力後取整。令橫帆合計 SQ、縱帆 LA，風減航向取 0..255；96..160（含端點）用 `LA/24+SQ/40`，其餘 `LA/16+SQ/8`。結果再乘旗艦人員有效能力、經兩次整除及桅數修正；划槳限疲勞<50 或戰中，缺員按即時有效水手降速，最低 4 像素/tick。細算保留原順序，48 ticks = 1 日；有節點時須分段處理餘額和整數座標，不能用總路程除平均速度。

**靜態對照：** SQ240／LA96、能力合計800、2桅、3船中2艘有划槳室、必需120人、疲勞49：滿員非逆風20、逆風7 像素/tick；60人為15/5。固定無岔水平560像素的粗估為總 28/80 或 38/112 ticks；只驗公式，非對實際到達時點的保證。

自動步進只用當前風向，不把晴／暴風直接乘進航速。800×800 海格、半年季節和風偏移可改逆風分類；每步先過世界時鐘再走船，所以午夜斷糧可在位移前取消自動航行。輸出分開記「無干擾估時」和「遇敵、風暴磨損、物資耗盡能否續跑」。見 `SailingRules.ConditionsAt`、`OceanFlow.cs`、`SeaHazardRules.cs`。

## 補給

- `PierRules:SailableDays` = `floor(min(全隊水,糧)×10/水手)`；每物資艙 100 空間。港口水價、饑荒糧價另計。
- `FleetDailyRules:ConsumeDailySuppliesAsync,Deduct` 先扣本船，缺口先標記，再依槽序借。已實測：三艘各20水手，水／糧分別 [0,6,6] 時，換兩艘供應船的槽序令剩餘從 [0,2,4] 變 [0,4,2]；均配 [4,4,4] 則剩 [2,2,2]。三案面板都 1 日，不均配多 3 疲勞。
- `SupplyVillageRules:Supply,MenuItems` 把每船水、糧各覆寫成 50×物資艙，不是相加。村莊補給、住宿、修理和招募是分開的，路線不能把它們視為同一服務。

**證據：** [實測與可重跑測例](https://github.com/enjoylyingflat2/uw4-algo/blob/c6015f4edcf4ae6319f93bc567ea159110fc38d8/docs/systems/navigation-supply.md)（Core `5428524b`）；[新版出港讀碼與原版審計引用](https://github.com/enjoylyingflat2/uw4-algo/blob/c115f6553b54fb6b9b20c807bcaafd740bc2a907/docs/systems/navigation-supply.md)；[自動航行公式](https://github.com/enjoylyingflat2/uw4-game/blob/d380ba6b8a015df6ba54770207d4a96e0a6e9541/src/Uw4.Core/Sailing/SailingRules.AutoSail.cs)。風向估時案例、手動航法和干擾仍待對拍。
