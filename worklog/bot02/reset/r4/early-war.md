# F16 開局海戰破產｜未完賽，停止此排列

**正常雙劍能點中庫恩主力，不等於高等級就能全滅。** 同 seed、Core、滿值研究開局，未改規則，僅對照非正式帶。D37–41 時 #20 主力在 T53 安勃那或附近，離本據 T50 雅加達太遠，不應在雅加達空等。改從 T84→83 接近後可點中。下列 6 次短測（無 E56）：
 
| PRE | 真實交戰 / 截止 | 結果 |
|---|---|---|
|w2d|D47+4 海上雙劍點到主力，國庫102302→101072|29+27 雙砲，D52+40 GameOver|
|w4d|D66+27 回 T50|未接敵，停止|
|w4cd|D65+36 遭遇，99847→119638|旗四砲僚二砲曲射，D69+46 GameOver|
|w4e|D70+43 回 T50|未接敵，停止|
|w4ce|D49+25 主動點擊，國庫104092→101519|29+兩艘7型，三艦各四砲，曲射，P14/28艦長，D54+5 只剩一艘7型/10HP，D56+33 再戰 GameOver|
|w4cze|D50+39 直接 T84 接戰，97709→103079|同配置，首戰失1艘，D61+34 第三戰 GameOver|

全程未觀察到主力全滅或被迫重建。國庫數據為起訖，**不是**重建費；raw=170,106,172,108,107 是 NPC 船碼，舊 d 日誌中的 ships=106=80 是無意義的同號玩家索引，不可當敵方損血。應讀戰鬥畫面 targetHP、leadHP，只能代表當下對象。操作試圖繞弱僚、戰損大便反覆接戰，並非早戰路線下限。此局未轉破產，優先轉攻全局時序。

兩份補丁擇一套至本目錄 README 所列乾淨 sprint source（不是 sweep.patch 之上），用相同 PRE 與 --notape 執行。僅戰術可行性短測，抵 T50 未散即主動停止；若成功清家，須另接後續船隊恢復與 #168、E263 勢力。最後附完整 stdout，含額外 9 次編碼/位置探針（1–5秒），分為改錯槽25、診斷讀 NPC 船碼越界、只測 T50，均非戰鬥成績。

## d：29+27
```diff
--- a/MainCampaign.cs
+++ b/MainCampaign.cs
@@ -91,6 +91,30 @@
         var flagShip = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
         Console.WriteLine($"  [7型旗艦] type={flagShip.ShipTypeId} req={ts.Rules.Ships.RequiredCrew(flagShip)} rooms={string.Join(',', flagShip.RoomTypes)} cabins={string.Join(',', ts.World.FlagshipCabinPersonIds.Take(16))}");
 
+        string wp = Environment.GetEnvironmentVariable("PRE")??"";
+        if(wp.StartsWith("w")){
+            ts.DrinkInTavern("R4:認識 F16");
+            foreach(var s in ts.Bot.PlayerShips) Console.WriteLine($"[R4] {s.ShipTypeId} {string.Join(',',s.RoomTypes)}");
+            ts.SendDiplomacyLetter(4,16,1,"R4:首趟宣戰 F16");
+            CampaignCaribbeanPart2.Arm(ts,wp);
+            ts.DepartManual(true,"R4:戰庫恩");
+            sail.FightCoen=true;
+            sail.SailToPort(50,mode,35,"T50 庫恩");
+
+            if (!Held(ts,168)) ts.BuyGuildItem(168,"香油");
+            LogM("R4: T50 first return");
+            foreach(int port in new [] {84,83,53,83,84,50}) {
+               if(ts.World.Forces[16].CapitalTownId==98 || ts.Day>65) break;
+               ts.DepartManual(true,"R4:戰庫恩");
+               sail.SailToPort(port,mode,35,"R4→"+port,maxRetreats:4);
+               LogM("R4: 追擊 T"+port);
+               if(port==50) break;
+            }
+            sail.FightCoen=false;
+            if(ts.World.Forces[16].CapitalTownId!=98) throw new InvalidOperationException("R4 停：T50偵察尚未清家");
+            ts.DepartManual(true,"R4:回T47"); sail.SailToPort(47,mode,35,"→T47");
+        }
+
         // 4. 麻六甲(T47) → 卡利亥特(T42)：送碗 E100、買 #171、廣場收塞維 P25 (E134)
         ts.Phase = "印度與大鷲像";
         ts.Goal = "目標：卡利亥特交碗收塞維、巴斯拉收阿爾買 #167、返卡利亥特取大鷲像 #114 裝僚艦";
--- a/CampaignCaribbeanPart2.cs
+++ b/CampaignCaribbeanPart2.cs
@@ -363,6 +363,73 @@
     }
 
     /// <summary>僅用可見海戰畫面座標 (NavalBattle.Ships) 繞圈側舷砲沉幽靈船 (FleetId=62) 直到 E29 成立。</summary>
+    public static void Arm(TapeSession ts,string wp){
+        int guns=wp.Contains('4')?4:2;
+        foreach (int k in new[]{0,1}){
+            var ship=ts.Bot.PlayerShips.ElementAt(k);
+            int left=guns-ship.RoomTypes.Count(r=>r==8);
+            var slots=(k==0 ? new[]{10,17,9} : new[]{10,9}).AsEnumerable().Take(left).Select(i=>(i,8)).ToArray();
+            RemodelShipsRooms(ts,[k],slots,"砲戰");
+        }
+        if(wp.Contains('c')) TryEquipCulverinAtHavana(ts,2);
+        RecruitToTargetCrew(ts,125,"R4");
+        ts.SupplyAtPier("R4滿補");
+        MainCampaign.SeatOfficer(ts,14,4,"備艦長");
+        AppointEscortCaptains(ts,[14],"R4:僚艦");
+    }
+    public static void FightCoen(TapeSession ts, SailingEngine sail, bool hasCulverin = false)
+    {
+        int around = 0;
+        int lastCmd = -999;
+        double targetDist = hasCulverin ? 75.0 : 46.0;
+        for (int n = 0; n < 2800; n++)
+        {
+            ts.ClearDialogs();
+            if (ts.Session.Pending.Screen == ScreenId.BoardingView)
+            {
+                ts.Submit(new ContinueBoarding(), "庫恩白兵");
+                ts.ClearDialogs();
+                continue;
+            }
+            if (ts.Session.Pending.Screen == ScreenId.DuelView)
+            {
+                ts.Submit(new ContinueDuel(), "庫恩一騎討");
+                ts.ClearDialogs();
+                continue;
+            }
+            if (ts.Session.Pending.Screen != ScreenId.NavalBattleView || false)
+                break;
+
+            var nb = ts.Session.Screen.NavalBattle;
+            if (nb == null) break;
+            var lead = nb.Ships.FirstOrDefault(x => x.FleetId == ts.World.PlayerFleetId && x.MobileSlot == 0);
+            var ghost = nb.Ships.Where(x=>x.FleetId==20 && x.Durability>0).OrderBy(x=>x.MobileSlot==0?1:0).ThenBy(x=>x.Durability).FirstOrDefault();
+            if (lead == null || ghost == null) break;
+
+            if (n % 4 == 0)
+            {
+                int dx = (int)Math.Round(ghost.FineX - lead.FineX);
+                int dy = (int)Math.Round(ghost.FineY - lead.FineY);
+                double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
+                int bearing = ts.Rules.Sailing.Atan256(dx, dy);
+                if (around == 0) around = SailingEngine.SignedAngle(lead.Heading - bearing) < 0 ? -1 : 1;
+                int h = (bearing + around * (int)Math.Clamp(66 - 0.85 * (dist - targetDist), 16, 102)) & 255;
+                if (lastCmd == -999 || Math.Abs(SailingEngine.SignedAngle(h - lastCmd)) > 5)
+                {
+                    int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128.0));
+                    int wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128.0));
+                    ts.Submit(new SteerWheel(wx, wy), $"庫恩側舷繞射 h={h} d={dist:F0} slot={ghost.MobileSlot} targetHP={ghost.Durability}", sea: true);
+                    lastCmd = ts.Rules.Sailing.Atan256(wx, wy);
+                }
+                sail.TrimBattleSails(lead.Heading, allowDeadzone: false);
+                if (n % 100 == 0)
+                    Console.WriteLine($"    [庫恩戰] step={n} D{ts.Day}+{ts.RemTick} slot={ghost.MobileSlot} targetHP={ghost.Durability} leadHP={lead.Durability} dist={dist:F0}");
+            }
+            ts.SeaStep(1, "庫恩砲戰步");
+        }
+        ts.ClearDialogs();
+    }
+
     private static void FightGhostShip(TapeSession ts, SailingEngine sail, bool hasCulverin = false)
     {
         int around = 0;
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -424,6 +424,11 @@
     /// 航行到指定港口並靠港（或抵達海面座標 targetTownId == null）。
     /// 完全只看可見海面、靜態地圖、自身狀態，不讀敵艦內部命令或骰子。
     /// </summary>
+    public bool FightCoen;
+    void CoenStatus(string why){
+        var f = W.Fleets[20];
+        Console.WriteLine($"[R4] D{_ts.Day}+{_ts.RemTick} {why} T50={W.TownStatics[50].SeaEntryX}:{W.TownStatics[50].SeaEntryY} fleet20={f.PosX}:{f.PosY}/m{f.ActionOrderMode} g={W.Forces[16].TreasuryGold} raw={string.Join(',',f.ShipInstanceIds)} ships={string.Join(',',f.ShipInstanceIds.Where(i=>i<W.Ships.Length).Select(i=>$"{i}={W.Ships[i].Durability}"))} us={string.Join(',',_ts.Bot.PlayerShips.Select(x=>$"{x.ShipTypeId}/{x.Durability}/{x.SailorCount}"))}");
+    }
     public LegStats SailToPort(
         int targetTownId,
         SailMode mode,
@@ -473,6 +478,23 @@
         {
             _ts.ClearDialogs();
 
+            if(FightCoen && _ts.Session.Pending.Kind != PendingKind.YesNo){
+                if(_ts.Session.Pending.Screen==ScreenId.OceanSceneView && _ts.RemTick==0) CoenStatus("sea");
+                if(_ts.Session.Pending.Screen==ScreenId.OceanSceneView && W.BattleParticipantSlots.Skip(1).Any(s=>s.FleetId==20) && W.Fleets[20].ActionOrderMode!=6){
+                    _ts.Submit(new OpenBattleTargetSelect(),"R4雙劍",sea:true); _ts.ClearDialogs();
+                    if(_ts.Session.Screen.BattleHotspots?.Any(x=>x.TargetKind=="npc_fleet"&&x.TargetId==20)==true){
+                        CoenStatus("click");
+                        _ts.Submit(new SelectBattleTarget("npc_fleet",20),"R4選庫恩",sea:true); _ts.ClearDialogs();
+                        if(_ts.Session.Pending.Kind==PendingKind.YesNo){_ts.Answer(true,"宣戰");_ts.ClearDialogs();}
+                    } else if(_ts.Session.Pending.Screen==ScreenId.IntoBattleView){
+                        _ts.Submit(new CancelBattleTargetSelect(),"R4取消",sea:true); _ts.ClearDialogs();
+                    }
+                }
+                if(_ts.Session.Pending.Screen==ScreenId.NavalBattleView && _ts.Session.Screen.NavalBattle?.Ships.Any(x=>x.FleetId==20)==true){
+                    CoenStatus("fight");CampaignCaribbeanPart2.FightCoen(_ts,this,(Environment.GetEnvironmentVariable("PRE")??"").Contains('c'));
+                    CoenStatus("after");
+                }
+            }
             // 靠港詢問處理
             if (!acceptDock && (W.Towns[targetTownId].TownFlags & 2) != 0 && _ts.Session.Pending.Screen == ScreenId.OceanSceneView && _ts.Session.Pending.Kind != PendingKind.YesNo)
             {
--- a/CampaignSeaEastEnd.cs
+++ b/CampaignSeaEastEnd.cs
@@ -1124,6 +1124,7 @@
         bool all7 = Enumerable.Range(148, 7).All(id => Held(ts, id));
         bool e56 = ts.Session.EventRecordState(56).Completed;
         bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;
+        Console.WriteLine($"[FINISH] tick={ts.Tick} rs={ts.Driver.SignNow()} seven={all7} E54={ts.Session.EventRecordState(54).Completed} E56={e56} title={atTitle}");
         Console.WriteLine($"\n==========================================================");
         Console.WriteLine($"  ★★★ gem01 李華梅 A 版 全程標題完賽總結 ★★★");
         Console.WriteLine($"  完賽判定: all7={all7} E56={e56} AtTitle={atTitle}");
```

## e：29+7+7
```diff
--- a/MainCampaign.cs
+++ b/MainCampaign.cs
@@ -75,7 +75,7 @@
         ts.Phase = "麻六甲換船";
         ts.Goal = "目標：麻六甲觸發 E132 變現 #105，買 7 型改裝 [13,13,13]+首帆+4物資艙並配 27 型僚艦";
         ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");
-        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts,27,1,"大鷲載艦");
+        CampaignCaribbeanPart2.BuyShipsAtCurrentPort(ts,7,2,"R4:兩艘7型");
         Act(new EnterFacility(3));while(ts.Session.Pending.Kind==PendingKind.YesNo)Yes();
         Act(new SelectPierMenu(1));Act(new SelectDockMenu(0));Act(new OpenDockCrewAlloc());
         Act(new AdjustCrewAlloc(0,60));Act(new AdjustCrewAlloc(1,10));Act(new ConfirmCrewAlloc());
@@ -90,6 +90,35 @@
         // 檢視旗艦艙位（確認是否有空主帆艙）
         var flagShip = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
         Console.WriteLine($"  [7型旗艦] type={flagShip.ShipTypeId} req={ts.Rules.Ships.RequiredCrew(flagShip)} rooms={string.Join(',', flagShip.RoomTypes)} cabins={string.Join(',', ts.World.FlagshipCabinPersonIds.Take(16))}");
+
+        string wp = Environment.GetEnvironmentVariable("PRE")??"";
+        if(wp.StartsWith("w")){
+            ts.DrinkInTavern("R4:認識 F16");
+            foreach(var s in ts.Bot.PlayerShips) Console.WriteLine($"[R4] {s.ShipTypeId} {string.Join(',',s.RoomTypes)}");
+            ts.SendDiplomacyLetter(4,16,1,"R4:首趟宣戰 F16");
+            CampaignCaribbeanPart2.Arm(ts,wp);
+            ts.DepartManual(true,"R4:戰庫恩");
+            sail.FightCoen=true;
+            if(wp.Contains('z')){
+                sail.SailToPort(84,mode,35,"先T84");
+            } else {
+                sail.SailToPort(50,mode,35,"T50 庫恩");
+
+            if (!Held(ts,168)) ts.BuyGuildItem(168,"香油");
+            LogM("R4: T50 first return");}
+
+            foreach(int port in new [] {84,83,53,83,84,50}) {
+               if(port==ts.CurrentTown) continue;
+               if(ts.World.Forces[16].CapitalTownId==98 || ts.Day>85) break;
+               ts.DepartManual(true,"R4:戰庫恩");
+               sail.SailToPort(port,mode,35,"R4→"+port,maxRetreats:4);
+               LogM("R4: 追擊 T"+port);
+               if(port==50) break;
+            }
+            sail.FightCoen=false;
+            if(ts.World.Forces[16].CapitalTownId!=98) throw new InvalidOperationException("R4 停：T50偵察尚未清家");
+            ts.DepartManual(true,"R4:回T47"); sail.SailToPort(47,mode,35,"→T47");
+        }
 
         // 4. 麻六甲(T47) → 卡利亥特(T42)：送碗 E100、買 #171、廣場收塞維 P25 (E134)
         ts.Phase = "印度與大鷲像";
--- a/CampaignCaribbeanPart2.cs
+++ b/CampaignCaribbeanPart2.cs
@@ -363,6 +363,76 @@
     }
 
     /// <summary>僅用可見海戰畫面座標 (NavalBattle.Ships) 繞圈側舷砲沉幽靈船 (FleetId=62) 直到 E29 成立。</summary>
+    public static void Arm(TapeSession ts,string wp){
+        int guns=wp.Contains('4')?4:2;
+        foreach (int k in new[]{0,1,2}){
+            var ship=ts.Bot.PlayerShips.ElementAt(k);
+            int left=guns-ship.RoomTypes.Count(r=>r==8);
+            var slots=(k==0 ? new[]{10,17,9} : new[]{10,17,9,11}).AsEnumerable().Take(left).Select(i=>(i,8)).ToArray();
+            RemodelShipsRooms(ts,[k],slots,"砲戰");
+        }
+        if(wp.Contains('c')) TryEquipCulverinAtHavana(ts,3);
+        RecruitToTargetCrew(ts,220,"R4");
+        ts.SupplyAtPier("R4滿補");
+        MainCampaign.SeatOfficer(ts,14,4,"備艦長");
+        MainCampaign.SeatOfficer(ts,28,5,"備艦長");
+        AppointEscortCaptains(ts,[14,28],"R4:僚艦");
+        MainCampaign.SeatOfficer(ts,24,11,"砲擊");
+        MainCampaign.SeatOfficer(ts,22,10,"砲擊2");
+    }
+    public static void FightCoen(TapeSession ts, SailingEngine sail, bool hasCulverin = false)
+    {
+        int around = 0;
+        int lastCmd = -999;
+        double targetDist = hasCulverin ? 75.0 : 46.0;
+        for (int n = 0; n < 2800; n++)
+        {
+            ts.ClearDialogs();
+            if (ts.Session.Pending.Screen == ScreenId.BoardingView)
+            {
+                ts.Submit(new ContinueBoarding(), "庫恩白兵");
+                ts.ClearDialogs();
+                continue;
+            }
+            if (ts.Session.Pending.Screen == ScreenId.DuelView)
+            {
+                ts.Submit(new ContinueDuel(), "庫恩一騎討");
+                ts.ClearDialogs();
+                continue;
+            }
+            if (ts.Session.Pending.Screen != ScreenId.NavalBattleView || false)
+                break;
+
+            var nb = ts.Session.Screen.NavalBattle;
+            if (nb == null) break;
+            var lead = nb.Ships.FirstOrDefault(x => x.FleetId == ts.World.PlayerFleetId && x.MobileSlot == 0);
+            var ghost = nb.Ships.Where(x=>x.FleetId==20 && x.Durability>0).OrderBy(x=>x.MobileSlot%5==0?1:0).ThenBy(x=>x.Durability).FirstOrDefault();
+            if (lead == null || ghost == null) break;
+
+            if (n % 4 == 0)
+            {
+                int dx = (int)Math.Round(ghost.FineX - lead.FineX);
+                int dy = (int)Math.Round(ghost.FineY - lead.FineY);
+                double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
+                int bearing = ts.Rules.Sailing.Atan256(dx, dy);
+                if (around == 0) around = SailingEngine.SignedAngle(lead.Heading - bearing) < 0 ? -1 : 1;
+                int h = (bearing + around * (int)Math.Clamp(66 - 0.85 * (dist - targetDist), 16, 102)) & 255;
+                if (lastCmd == -999 || Math.Abs(SailingEngine.SignedAngle(h - lastCmd)) > 5)
+                {
+                    int wx = (int)Math.Round(30 * Math.Sin(h * Math.PI / 128.0));
+                    int wy = -(int)Math.Round(30 * Math.Cos(h * Math.PI / 128.0));
+                    ts.Submit(new SteerWheel(wx, wy), $"庫恩側舷繞射 h={h} d={dist:F0} slot={ghost.MobileSlot} targetHP={ghost.Durability}", sea: true);
+                    lastCmd = ts.Rules.Sailing.Atan256(wx, wy);
+                }
+                sail.TrimBattleSails(lead.Heading, allowDeadzone: false);
+                if (n % 100 == 0)
+                    Console.WriteLine($"    [庫恩戰] step={n} D{ts.Day}+{ts.RemTick} slot={ghost.MobileSlot} targetHP={ghost.Durability} leadHP={lead.Durability} dist={dist:F0}");
+            }
+            ts.SeaStep(1, "庫恩砲戰步");
+        }
+        ts.ClearDialogs();
+    }
+
     private static void FightGhostShip(TapeSession ts, SailingEngine sail, bool hasCulverin = false)
     {
         int around = 0;
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -424,6 +424,11 @@
     /// 航行到指定港口並靠港（或抵達海面座標 targetTownId == null）。
     /// 完全只看可見海面、靜態地圖、自身狀態，不讀敵艦內部命令或骰子。
     /// </summary>
+    public bool FightCoen;
+    void CoenStatus(string why){
+        var f = W.Fleets[20];
+        Console.WriteLine($"[R4] D{_ts.Day}+{_ts.RemTick} {why} T50={W.TownStatics[50].SeaEntryX}:{W.TownStatics[50].SeaEntryY} fleet20={f.PosX}:{f.PosY}/m{f.ActionOrderMode} g={W.Forces[16].TreasuryGold} raw={string.Join(',',f.ShipInstanceIds)} us={string.Join(',',_ts.Bot.PlayerShips.Select(x=>$"{x.ShipTypeId}/{x.Durability}/{x.SailorCount}"))}");
+    }
     public LegStats SailToPort(
         int targetTownId,
         SailMode mode,
@@ -473,6 +478,23 @@
         {
             _ts.ClearDialogs();
 
+            if(FightCoen && _ts.Session.Pending.Kind != PendingKind.YesNo){
+                if(_ts.Session.Pending.Screen==ScreenId.OceanSceneView && _ts.RemTick==0) CoenStatus("sea");
+                if(_ts.Session.Pending.Screen==ScreenId.OceanSceneView && W.BattleParticipantSlots.Skip(1).Any(s=>s.FleetId==20) && W.Fleets[20].ActionOrderMode!=6){
+                    _ts.Submit(new OpenBattleTargetSelect(),"R4雙劍",sea:true); _ts.ClearDialogs();
+                    if(_ts.Session.Screen.BattleHotspots?.Any(x=>x.TargetKind=="npc_fleet"&&x.TargetId==20)==true){
+                        CoenStatus("click");
+                        _ts.Submit(new SelectBattleTarget("npc_fleet",20),"R4選庫恩",sea:true); _ts.ClearDialogs();
+                        if(_ts.Session.Pending.Kind==PendingKind.YesNo){_ts.Answer(true,"宣戰");_ts.ClearDialogs();}
+                    } else if(_ts.Session.Pending.Screen==ScreenId.IntoBattleView){
+                        _ts.Submit(new CancelBattleTargetSelect(),"R4取消",sea:true); _ts.ClearDialogs();
+                    }
+                }
+                if(_ts.Session.Pending.Screen==ScreenId.NavalBattleView && _ts.Session.Screen.NavalBattle?.Ships.Any(x=>x.FleetId==20)==true){
+                    CoenStatus("fight");CampaignCaribbeanPart2.FightCoen(_ts,this,(Environment.GetEnvironmentVariable("PRE")??"").Contains('c'));
+                    CoenStatus("after");
+                }
+            }
             // 靠港詢問處理
             if (!acceptDock && (W.Towns[targetTownId].TownFlags & 2) != 0 && _ts.Session.Pending.Screen == ScreenId.OceanSceneView && _ts.Session.Pending.Kind != PendingKind.YesNo)
             {
--- a/CampaignSeaEastEnd.cs
+++ b/CampaignSeaEastEnd.cs
@@ -1124,6 +1124,7 @@
         bool all7 = Enumerable.Range(148, 7).All(id => Held(ts, id));
         bool e56 = ts.Session.EventRecordState(56).Completed;
         bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;
+        Console.WriteLine($"[FINISH] tick={ts.Tick} rs={ts.Driver.SignNow()} seven={all7} E54={ts.Session.EventRecordState(54).Completed} E56={e56} title={atTitle}");
         Console.WriteLine($"\n==========================================================");
         Console.WriteLine($"  ★★★ gem01 李華梅 A 版 全程標題完賽總結 ★★★");
         Console.WriteLine($"  完賽判定: all7={all7} E56={e56} AtTitle={atTitle}");
```

## 原始 stdout (JSON by PRE, gzip sha256 5895a2ba475b64b1de41948c0ef3abe30ee8732f15a7ead0ee3a653ed729c67c)
```base64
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
3sTFEAMBAA==
```
