# 補給與航行：面板天數不等於可達

> Core 研究快照：`7b957b017b92c1942ad9326abda80cb2218bec50`。本頁只完成所列項目的讀碼與手算，不是實跑結果。系統驗收待定點 Core 對照；未執行 Bot 或種子。

- `Rules/PierRules.cs:FullSupplyLoad,SailableDays,WaterPrice,FoodPrice,PortSupplyCalcAndSpread`：每物資艙 100 空間，水糧共用。碼頭顯示 `floor(min(水,糧)×10/全隊水手)`，它沒有涵蓋每艘船的短缺或海上分支。
- `Rules/FleetDailyRules.cs:ConsumeDailySuppliesAsync,DailyUse,Deduct,UpdateSeaFatigueAsync`：各船先查本船水糧，缺額才向他船借；兩類短缺可能額外累積 3 點疲勞，即使艦隊合計仍有物資。
- `Sailing/SailingRules.AutoSail.cs:IsPassableForPlayer,AutoSailPath`：玩家自動航線端點要有正持股，不是海圖上最近或外交友好就能通過。手動路線另估，不能套同一條最短路。
- `Rules/SupplyVillageRules.cs:MenuItems,Supply,BeginStop`：村莊補給逐船把水和糧各設成 `50 × 船的物資艙數`，停靠重設航次起算。住宿、修船、招人各有村型條件；偶數村可住宿、編號為 3 倍數修船、5 倍數招人。分欄建模，不能視為「能補水就全都能補」。

## 介面與交界
輸入：逐船水、糧、船員、物資艙、耐久、疲勞、甲板人員，航法、持股、天候、敵情、港村服務。先判斷路線是否可達，再回傳估計到港天數、剩餘資源與修理／招募/停靠能力的風險。交易週期與事件期限共用同一時間預估。遠航、探索和海戰改裝後應重新估算；改一格可能改變安全中停，不只是線性增加天數。

## 定點對照（手算；待 Core）
- 兩艘各 20 水手、無廚師／倉管／節糧或特殊狀態，預期各耗水糧 2。比較水與糧各自分成 [0,8] 與 [4,4]：預期兩種耗後皆各剩 4，但前者觸發兩類缺額並增加疲勞，後者無。對答案要同時核對逐船欄和全隊疲勞。
- 2 物資艙、配水 50%、40 水手：補滿是 100 水、100 糧、顯示 25 天。從空艙補滿，在普通糧價情況，免費水區預期 200 金，分區 9..12 大港 300、小港 400；饑荒糧價以 5 取代 2。另測村莊覆寫而非在舊存量上往上加。
- 尚待追：手動方向/風帆/海流逐 tick、暴風與遇敵的合法風險估計、到港及停港是否跨日、疲勞的其他加減項。未校準正確性前不承諾精確 ETA。

## 第二輪：把借用量與疲勞分開驗

Core `5428524bb603e82517995bfc050d36f3369ab873` 讀碼：先扣本船，缺額在借用前標記，供應船依 `ShipInstanceIds` 艦隊槽位順序走。現成的 `FatigueHundredTests.SeaConditionChangesDailyFatigueComparedWithCalm` 真正走 `rules.FleetDaily.ConsumeDailySupplies()`，可借定點配置，不能拿它代替借用順序的斷言。碼頭部分補給與村莊另有測試，也不能代替海上日耗。

三艘各 20 人，省耗效果全部為零，狀態 27，水糧分別都是 [0,6,6]：各種類一天後按船身 ID 預期 A=0/B=2/C=4；只交換 B/C 所在槽位則 A=0/B=4/C=2。均配 [4,4,4] 對照：三案兩種補給總剩各為 6、碼頭皆顯示剩 1 天；原本缺水糧的前兩案預期額外增加 3 疲勞。保留同樣外部條件、起始疲勞 20 以避開上限；只對一天，不跑新局。以上是新增定點預測，還沒執行，不算通過。

## 實測：換槽位讓不同船借出，但面板一樣
Windows 獨立副本，Core `5428524bb603e82517995bfc050d36f3369ab873`。自加一個定點測試，唯一測試 1 過、0 敗、0 略過；下表三組斷言均過。

| 供應配置／槽序 | 水與糧各自的剩餘量（A/B/C） | 面板 | 相對均配疲勞 |
|---|---|---|---|
| 集中，A/B/C | 0/2/4 | 1 日 | +3 |
| 集中，A/C/B | 0/4/2 | 1 日 | +3 |
| 均配，A/B/C | 2/2/2 | 1 日 | 0 |

規劃要保留逐船物資和槽序，不能只用全隊面板。這是 Core 行為，不是原版已逐步對拍，也不是整套航行已驗收。可重跑的測例下附；僅放入獨立驗證副本的測試專案（不是遊戲運行策略），以 `--filter FullyQualifiedName~DotBResearchSupplyTests` 執行。

```csharp
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Core.Tests.Flow;
using Uw4.Core.Tests.Infrastructure;
using Uw4.Data;

namespace Uw4.Core.Tests.Unit;

public sealed class DotBResearchSupplyTests
{
    [Fact]
    public void FleetSlotOrderChangesDonorButNotTotalOrSailableDays()
    {
        (int[] Water, int[] Food, int Fatigue, int Days) Run(int[] initial, byte[] order)
        {
            World world = new TestWorldSource().CreateNewGame(0);
            var ctx = new RuleContext(world, BaseWorldCache.Texts, new ScriptedPrompt(Array.Empty<PromptAnswer>()), GameOptions.Original);
            var rules = new RuleBook(ctx);
            var fleet = world.Fleets[world.PlayerFleetId];
            Array.Fill(fleet.ShipInstanceIds, (byte)Uw4Constants.NO_SHIP);
            Array.Fill(fleet.MobileShipIds, (byte)Uw4Constants.NO_MOBILE_SHIP);
            Array.Fill(world.FlagshipCabinPersonIds, (byte)Uw4Constants.NO_PERSON);
            for (int i = 0; i < 3; i++)
            {
                fleet.ShipInstanceIds[i] = order[i];
                var ship = world.Ships[i];
                ship.CaptainPersonId = (byte)Uw4Constants.NO_PERSON;
                ship.SailorCount = 20;
                ship.Water = ship.Food = (ushort)initial[i];
                ship.SpecialFlags = 0;
                Array.Fill(ship.RoomTypes, (byte)0);
            }

            fleet.NavigationFlags = 8;
            fleet.Fatigue = 20;
            fleet.PosY = 1000;
            world.PlayerFleetStatus = 27;
            world.PlayerFleetVoyageStartTick = world.WorldTick;
            Assert.Equal(0, rules.Ability.GetRoleStat(12, 6, 0));
            Assert.Equal(0, rules.Ability.GetRoleStat(14, 0, 0));
            rules.FleetDaily.ConsumeDailySupplies();
            var actual = (Water: world.Ships.Take(3).Select(x => (int)x.Water).ToArray(),
                Food: world.Ships.Take(3).Select(x => (int)x.Food).ToArray(),
                Fatigue: (int)fleet.Fatigue, Days: rules.Pier.SailableDays());
            return actual;
        }

        var uneven = Run([0,6,6], [0,1,2]);
        var swapped = Run([0,6,6], [0,2,1]);
        var balanced = Run([4,4,4], [0,1,2]);
        Assert.Equal(new[] {0,2,4}, uneven.Water);
        Assert.Equal(new[] {0,4,2}, swapped.Water);
        Assert.Equal(new[] {2,2,2}, balanced.Water);
        foreach (var result in new[] {uneven, swapped, balanced})
        {
            Assert.Equal(result.Water, result.Food);
            Assert.Equal(6, result.Water.Sum());
            Assert.Equal(1, result.Days);
        }
        Assert.Equal(balanced.Fatigue + 3, uneven.Fatigue);
        Assert.Equal(uneven.Fatigue, swapped.Fatigue);
    }
}
```

## 出港：遊戲允許，不代表這條路應該走

重新核對 Core `d380ba6b8a015df6ba54770207d4a96e0a6e9541` 的 `src/Uw4.Core/Rules/PierRules.cs:DepartureCheck,SailableDays`。任一艘船 0 水手時拒絕（Msg29）；船員不足、待修、疲勞≥30 都只發警告。面板 ≤5 日／6–15 日各有不同警告，>15 無低補給警告；0 日只屬極低補給警告，不會被這個入口拒絕。此處只說該檢查，不推論所有劇情或設施都允許出港。

Core 審計 [第二百二十七批](https://github.com/enjoylyingflat2/uw4-game/blob/d380ba6b8a015df6ba54770207d4a96e0a6e9541/docs/reviews/core-audit/CORE_TRIAGE.md) 記載：原版倫敦流程題 `flow_b2_0007` 顯示 0 日仍成功出海，32 ticks 後才耗盡水糧。這是引用 Core 維護紀錄，不是 Dot B 自行重跑；它也不代表 0 日可安全到港。與上節本機逐船實測（`5428524b`）分開記錄。

計算器應分欄回傳「出港操作是否存在」「警告類別」「逐船物資與至下一個可靠補給點的風險」。第一欄直接編碼硬門檻，第三欄才是策略判斷；不把 Bot 自訂的安全預算寫成遊戲禁止。待對拍 0/5/6/15/16 日、0 水手的六個臨界案例，不需開新局種子。
