# 牙買加避風窗實測：未靠港

f65／true Title 華梅 503003。卡恩內 t10080 n11889308 正常出港，兩艘完整 80/30。4024px 可航中心線，實際到第 223 天 0 刻 t10704 n11890393、位置約 (11545,8021)，還沒看到牙買加靠港確認；午夜暴風雨先扣 2/1 點，按原護欄停下，exit2。不算到港、無 E127 或新完賽。現有完整最快仍為 1,075 天 32 刻。

Astra 6.2 交叉查核後段：E34 只在 SeaAreaId 19 的港答應靠港時判定（哈瓦那與 T62–64；委拉克路斯的 SeaAreaId20 不會）；要已完成 E298 且未完成 E29，0x64 是 0–999 中 0–100 通過，與船員無關。四艘船是戰鬥配置要求，不是事件條件。舊線在哈瓦那 t18305 完成 E298、t18785 出現 E34；新線還沒走到。若能在哈瓦那完成船隊準備，才有機會把停靠與必要劇情合併。

```
[HULL-TRANSITION] Submit/SelectDepartMenu { Index = 0 } | t=10080 n=11889307 screen=DepartMenu/Menu fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 -> t=10080 n=11889308 screen=OceanSceneView/Action fleetStatus=27 #9 mid=0 live=80 fixed=80 xy=1807104,1201280; #8 mid=1 live=30 fixed=30 xy=1807104,1201280 | ok=True
[FLAG19-E127] screen water distance=4024, 29 nodes via (14118, 9385)→(14120, 9144)→(14120, 8904)→(14120, 8664)→(14120, 8424)→(14120, 8184)→(14008, 7992)→(13784, 7912)→(13544, 7912)→(13304, 7912)→(13064, 7912)→(12872, 7912)→(12856, 7912)→(12840, 7912)→(12824, 7912)→(12584, 7912)→(12536, 7912)→(12392, 7992)→(12376, 7992)→(12360, 7992)→(12344, 7992)→(12120, 8008)→(12072, 8056)→(12056, 8056)→(12040, 8056)→(11816, 8024)→(11592, 7992)→(11512, 8040)→(11486, 8022); no voyage claim
[R54-STOP] t=10704 n=11890393 T71 FLAG19 first live hull loss (observer only)
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10701 n=11890390 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1479722,1025644; #8 mid=1 live=30 fixed=30 xy=1484809,1023197 -> t=10702 n=11890391 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1479103,1026015; #8 mid=1 live=30 fixed=30 xy=1483928,1023283 | ok=True
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10702 n=11890391 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1479103,1026015; #8 mid=1 live=30 fixed=30 xy=1483928,1023283 -> t=10703 n=11890392 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1478484,1026386; #8 mid=1 live=30 fixed=30 xy=1483268,1023537 | ok=True
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10703 n=11890392 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1478484,1026386; #8 mid=1 live=30 fixed=30 xy=1483268,1023537 -> t=10704 n=11890393 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=78 fixed=80 xy=1477865,1026757; #8 mid=1 live=29 fixed=30 xy=1482725,1023844 | ok=True
--- a/Flag19T32.cs
+++ b/Flag19T32.cs
@@ -12,7 +12,7 @@
     }
     public static bool SupplyQuote(TapeSession t){
         var p=t.Session.Pending;
-        if(t.CurrentTown is not(0 or 32 or 71)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
+        if(t.CurrentTown is not(0 or 32 or 71 or 64)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
         int fee=Fee(t);string digits=new((p.Text??"").Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(char.IsAsciiDigit).ToArray());
         return (p.MsgId==54&&fee>0&&int.TryParse(digits,out int cost)&&cost==fee)||(p.MsgId==958&&fee==0);
     }
@@ -71,15 +71,31 @@
                 R54Probe.Snapshot(t,"Flag19 first native Cayenne after early loan; no E127");
                 if(Environment.GetEnvironmentVariable("FLAG19_T71_E127")=="1"){
                     Need(t.Tick==10080&&t.Ops==11889303,"wrong Cayenne terminal");
-                    t.LimePathPhase=22;t.LimePathDeadline=(t.Tick/48+32)*48-1;
-                    t.Phase="埃斯康特仍在的 E127";t.Goal="卡恩內補滿後直達委拉克路斯，先驗總督府原生劇情";
+                    t.LimePathPhase=23;t.LimePathDeadline=10703;
+                    t.Phase="埃斯康特仍在的 E127";t.Goal="午夜前正常靠牙買加，再試委拉克路斯總督府";
                     Refill();
                     Need(Row(ScreenId.PierMenu,0),"Cayenne native departure not offered");A(new SelectPierMenu(0),"從卡恩內正常出港");Notes();
-                    Need(Row(ScreenId.DepartMenu,0),"Cayenne manual mode not offered");A(new SelectDepartMenu(0),"卡恩內手動航往委拉克路斯");
+                    Need(Row(ScreenId.DepartMenu,0),"Cayenne manual mode not offered");A(new SelectDepartMenu(0),"卡恩內手動航往牙買加");
                     Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual Cayenne departure");
-                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"卡恩內→委拉克路斯",maxRetreats:1);
+                    int cap19=w.Forces[19].CapitalTownId;
+                    int t71Start=(int)t.Tick;
+                    var hop=sail.SailToPort(64,SailMode.LookaheadSides,13,"卡恩內→牙買加",maxRetreats:1);
+                    Flag19ToLime.Guard(t);
+                    Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==64&&t.Tick<10704&&
+                         w.PlayerFleetStatus==SeaHazardRules.Normal&&w.Forces[19].CapitalTownId==cap19&&cap19!=98,
+                         "Jamaica didn't produce intact pre-midnight native harbor or F19 changed");
+                    Console.WriteLine($"[FLAG19-JAMAICA] intact normal T64 street t={t.Tick} n={t.Ops} travel={hop.Ticks} status={w.PlayerFleetStatus} F19capital={cap19}");
+                    R54Probe.Snapshot(t,"Flag19 actual pre-midnight Jamaica reset, not E127");
+                    t.LimePathPhase=22;t.LimePathDeadline=(t.Tick/48+32)*48-1;
+                    Refill();
+                    Need(Row(ScreenId.PierMenu,0),"Jamaica native departure not offered");A(new SelectPierMenu(0),"牙買加正常出港");Notes();
+                    Need(Row(ScreenId.DepartMenu,0),"Jamaica manual mode not offered");A(new SelectDepartMenu(0),"牙買加手動航往委拉克路斯");
+                    Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual Jamaica departure");
+                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"牙買加→委拉克路斯",maxRetreats:1);
+                    Console.WriteLine($"[FLAG19-JAMAICA] total T71→T65 elapsed={(int)t.Tick-t71Start} vs direct old 905; prior dock not E127");
                     Flag19ToLime.Guard(t);Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==65,"not true Veracruz arrival");
                     Console.WriteLine($"[FLAG19-E127] native T65 street t={t.Tick} n={t.Ops} travel={leg.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
+                    t.LimePathPhase=24; // Governor dialogue is scoped and validated in Flag19E127.Run itself.
                     Flag19E127.Run(t);
                 }
                 throw new R54Stop("FLAG19 Cape Verde to Cayenne crossed and arrived; no tavern or E127");
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -55,19 +55,19 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
-        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==22&&t.CurrentTown==71)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
+        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==23&&t.CurrentTown==71||t.LimePathPhase==22&&t.CurrentTown==64)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,23=>64,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- a/TapeSession.cs
+++ b/TapeSession.cs
@@ -160,7 +160,7 @@
         R65Bruges.Before(this,op);
         uint r65Before=Tick;
         var r68Marker=R68West.Before(this,op);
-        bool traceHull=LimePathActive&&LimePathPhase==22;
+        bool traceHull=LimePathActive&&LimePathPhase is 22 or 23;
         var pre=traceHull?HullTrace():default;
         var r = Driver.Execute(op);
         if(traceHull)
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -494,7 +494,7 @@
             path=a.Concat(b.Skip(1)).ToList();northGate=a.Count-1;
             Console.WriteLine($"[FLAG19-NORTHMED] swept path actual=({startX},{startY}) mandatory={a[^1]} nPoints={path.Count} t={_ts.Tick}");
         }
-        bool veracruzTight=targetTownId==65&&_ts.LimePathActive&&_ts.LimePathPhase==22;
+        bool veracruzTight=_ts.LimePathActive&&(targetTownId==65&&_ts.LimePathPhase==22||targetTownId==64&&_ts.LimePathPhase==23);
         if(veracruzTight){
             if(path.Count<2)throw new R54Stop("FLAG19 E127 no native water path");
             path[0]=(startX,startY);
```
