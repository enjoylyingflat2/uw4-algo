# 哈瓦那首訪避風實測（未完成 E63）

f65 / true Title503003。從已完成 E51 的聖約翰 t10514 起航，實際 215 刻到 t10729（第 223 天 25 刻）n11890647，航線中心線 1882px。接受原生 T61 靠港，Rain4→Normal27，兩船 80/30，埃斯康特仍中立，完整保留既有護欄。

E63 對話已走到 i46 原生 q367「查理‧約翰‧洛雪弗成為伙伴！」，n11890677。此動作的下一步確認尚未放行，因 q367 是非一般台詞，不能宣稱 E63 完成或已驗隊員狀態。未看船廠、沒買船、沒拿亞美利加證。原重播風暴點 t10896，這次靠港早 167 刻（不同航線未假定天氣相同）。

```
[LIME-PATH] native T61 prompt t=10729 n=11890647 AF=511
[FLAG19-HAVANA] native E63 i46: 查理‧約翰‧洛雪弗成為伙伴！
[R54-STOP] t=10729 n=11890677 T61 FLAG19 Amsterdam unexpected native cue 63/46, line=DialogLine { Seq = 6012034, Kind = Say, Layout = , SpeakerPersonId = , MsgId = 367, Text = 查理‧約翰‧洛雪弗成為伙伴！, Answer = , DisplayText = , ShownText = 查理‧約翰‧洛雪弗成為伙伴！ }, scene=EventBackView
--- a/Flag19T32.cs
+++ b/Flag19T32.cs
@@ -86,12 +86,13 @@
                          "St John didn't produce intact pre-midnight native harbor or F19 changed");
                     Console.WriteLine($"[FLAG19-STJOHN] intact normal T63 street t={t.Tick} n={t.Ops} travel={hop.Ticks} status={w.PlayerFleetStatus} F19capital={cap19}");
                     R54Probe.Snapshot(t,"Flag19 actual pre-midnight St John reset, not E127");
-                    t.LimePathPhase=22;t.LimePathDeadline=(t.Tick/48+32)*48-1;
+                    t.LimePathPhase=25;t.LimePathDeadline=10895;
                     Refill();
                     Need(Row(ScreenId.PierMenu,0),"St John native departure not offered");A(new SelectPierMenu(0),"聖約翰正常出港");Notes();
-                    Need(Row(ScreenId.DepartMenu,0),"St John manual mode not offered");A(new SelectDepartMenu(0),"聖約翰手動航往委拉克路斯");
+                    Need(Row(ScreenId.DepartMenu,0),"St John manual mode not offered");A(new SelectDepartMenu(0),"聖約翰手動航往哈瓦那");
                     Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual St John departure");
-                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"聖約翰→委拉克路斯",maxRetreats:1);
+                    var leg=sail.SailToPort(61,SailMode.LookaheadSides,8,"聖約翰→哈瓦那",maxRetreats:1);
+                    if(t.CurrentTown==61&&t.IsInTownIdle()&&s.EventRecordState(63).Completed)throw new R54Stop("FLAG19-HAVANA stage complete, no further inferred voyage");
                     Console.WriteLine($"[FLAG19-STJOHN] total T71→T65 elapsed={(int)t.Tick-t71Start} vs direct old 905; prior dock not E127");
                     Flag19ToLime.Guard(t);Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==65,"not true Veracruz arrival");
                     Console.WriteLine($"[FLAG19-E127] native T65 street t={t.Tick} n={t.Ops} travel={leg.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23){if(!Flag19StJohn.Validate(t,op))Flag19Amsterdam.Before(t,op);}
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23 or 25){if(!Flag19StJohn.Validate(t,op)&&!Flag19Havana.Validate(t,op))Flag19Amsterdam.Before(t,op);}
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -55,19 +55,19 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
-        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==23&&t.CurrentTown==71||t.LimePathPhase==22&&t.CurrentTown==63)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
+        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==23&&t.CurrentTown==71||(t.LimePathPhase is 22 or 25)&&t.CurrentTown==63)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,23=>63,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23 or 25&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,23=>63,25=>61,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23 or 25&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- a/TapeSession.cs
+++ b/TapeSession.cs
@@ -160,7 +160,7 @@
         R65Bruges.Before(this,op);
         uint r65Before=Tick;
         var r68Marker=R68West.Before(this,op);
-        bool traceHull=LimePathActive&&LimePathPhase is 22 or 23;
+        bool traceHull=LimePathActive&&LimePathPhase is 22 or 23 or 25;
         var pre=traceHull?HullTrace():default;
         var r = Driver.Execute(op);
         if(traceHull)
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -494,7 +494,7 @@
             path=a.Concat(b.Skip(1)).ToList();northGate=a.Count-1;
             Console.WriteLine($"[FLAG19-NORTHMED] swept path actual=({startX},{startY}) mandatory={a[^1]} nPoints={path.Count} t={_ts.Tick}");
         }
-        bool veracruzTight=_ts.LimePathActive&&(targetTownId==65&&_ts.LimePathPhase==22||targetTownId==63&&_ts.LimePathPhase==23);
+        bool veracruzTight=_ts.LimePathActive&&(targetTownId==65&&_ts.LimePathPhase==22||targetTownId==63&&_ts.LimePathPhase==23||targetTownId==61&&_ts.LimePathPhase==25);
         if(veracruzTight){
             if(path.Count<2)throw new R54Stop("FLAG19 E127 no native water path");
             path[0]=(startX,startY);
@@ -558,6 +558,7 @@
                     {
                         _ts.Answer(acceptDock, acceptDock ? $"靠港 {portName}" : $"路過不靠 {portName}");
                         if(acceptDock&&targetTownId==63&&Flag19StJohn.Scope(_ts)) Flag19StJohn.Run(_ts);
+                        else if(acceptDock&&targetTownId==61&&Flag19Havana.Scope(_ts)) Flag19Havana.Run(_ts);
                         else _ts.ClearDialogs();
                         if (acceptDock)
                         {
--- /dev/null
+++ b/Flag19Havana.cs
@@ -0,0 +1,35 @@
+using Uw4.Bot.Video;
+using Uw4.Core.Dialogue;
+using Uw4.Core.Events;
+using Uw4.Core.Flow;
+using Uw4.Core.Rules;
+namespace Gem01Runner;
+internal static class Flag19Havana
+{
+    static readonly Dictionary<int,int> Expected=new(){[1]=13, [7]=3, [8]=13, [10]=125, [11]=3, [12]=125, [13]=3, [14]=13, [15]=3, [16]=13, [17]=3, [18]=125, [19]=3, [20]=125, [27]=125, [30]=21, [31]=125, [32]=3, [33]=21, [34]=3, [35]=21, [36]=13, [37]=13, [38]=13, [39]=21, [40]=13, [41]=3, [42]=13, [43]=21};
+    public static bool Scope(TapeSession t)=>t.LimePathActive&&t.LimePathPhase==25&&t.CurrentTown==61&&!t.Bot.AtSea&&t.Tick<10896&&
+        SchemeRules.State(t.World,3,19)==0&&t.World.Forces[19].CapitalTownId==65&&t.Session.EventRecordState(51).Completed;
+    public static bool Validate(TapeSession t,TrialOp op){
+        if(!Scope(t)||op.Action is not AdvanceDialog)return false;
+        var s=t.Session;var c=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.KeyWait or CueKind.Popup or CueKind.Choice);
+        var l=s.Screen.DialogQueue.FirstOrDefault();
+        return c is {Event:63,Kind:CueKind.Dialog}&&s.Pending.Kind==PendingKind.EventDialog&&l is {Kind:DialogKind.Say,MsgId:null}&&
+            c.DialogSeq==l.Seq&&Expected.TryGetValue(c.Index,out int sp)&&l.SpeakerPersonId==sp;
+    }
+    public static void Run(TapeSession t){
+        var s=t.Session;int last=-1;uint tick=t.Tick;
+        for(int i=0;i<40&&!s.EventRecordState(63).Completed;i++){
+            var c=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.KeyWait or CueKind.Popup or CueKind.Choice);
+            if(c is not {Event:63}||c.Index<=last||!Scope(t)||t.Tick!=tick)
+                throw new R54Stop($"FLAG19-HAVANA unexpected native cue {c}");
+            last=c.Index;
+            Console.WriteLine($"[FLAG19-HAVANA] native E63 i{last}: {s.Screen.DialogQueue.FirstOrDefault()?.ShownText}");
+            if(!t.Submit(new AdvanceDialog(),"正常閱讀 E63 對白").Ok)throw new R54Stop("FLAG19-HAVANA unread E63");
+        }
+        if(!Scope(t)||!t.IsInTownIdle()||!s.EventRecordState(63).Completed||!t.Rules.Deck.CompanionPool().Contains(21)||t.Tick!=tick)
+            throw new R54Stop("FLAG19-HAVANA cannot confirm E63/P21 receipt");
+        var ships=string.Join(",",t.Rules.Shipyard.StandardShipChoices(61).Select(x=>x.ShipTypeId));
+        Console.WriteLine($"[FLAG19-HAVANA] native E63/P21 COMPLETE t={t.Tick} n={t.Ops} T61, yard table [{ships}], no purchase");
+        R54Probe.Snapshot(t,"Flag19 first intact Havana and native E63/P21; no E127");
+    }
+}

```
