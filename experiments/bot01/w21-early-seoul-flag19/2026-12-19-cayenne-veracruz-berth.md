# 卡恩內 → 委拉克路斯實際靠港（未完賽）

f65、真正 Title503003。首跑 t10080 在合法滿補確認沒有掛上第22段的防護，停在卡恩內。修正僅套用該港現有真實報價核對，不放寬航行防護。重跑在卡恩內實付302，滿補 #9 350/350、#8 50/50。依實際出港座標驗 6296px/39水路點，正常航行905刻，真實委拉克路斯靠港 t10985（228天41刻）/n11890805，未戰鬥或撤退。最後一艘船接受靠港前掛原有全耐久防護，港內街道截到 #9 HP75/80，#8 HP25/30，水手84/10不變，水糧 #9 254/198、#8 35/32；在第一次港內操作前由原防護停下。原因待對照原生靠港邏輯，不能假定是戰鬥或接受損船。尚未進總督府、未驗 E127，完整最快不變。

```diff
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -55,19 +55,19 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
-        if(t.LimePathPhase is 20 or 21&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
+        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==22&&t.CurrentTown==71)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- a/Flag19T32.cs
+++ b/Flag19T32.cs
@@ -12,7 +12,7 @@
     }
     public static bool SupplyQuote(TapeSession t){
         var p=t.Session.Pending;
-        if(t.CurrentTown is not(0 or 32)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
+        if(t.CurrentTown is not(0 or 32 or 71)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
         int fee=Fee(t);string digits=new((p.Text??"").Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(char.IsAsciiDigit).ToArray());
         return (p.MsgId==54&&fee>0&&int.TryParse(digits,out int cost)&&cost==fee)||(p.MsgId==958&&fee==0);
     }
@@ -69,6 +69,19 @@
                 Need(t.IsInTownIdle()&&t.CurrentTown==71&&ActualLoan(),"not actual Cayenne street");
                 Console.WriteLine($"[FLAG19-CAPE-T71] native T71 street t={t.Tick} n={t.Ops} travel={trans.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
                 R54Probe.Snapshot(t,"Flag19 first native Cayenne after early loan; no E127");
+                if(Environment.GetEnvironmentVariable("FLAG19_T71_E127")=="1"){
+                    Need(t.Tick==10080&&t.Ops==11889303,"wrong Cayenne terminal");
+                    t.LimePathPhase=22;t.LimePathDeadline=(t.Tick/48+32)*48-1;
+                    t.Phase="埃斯康特仍在的 E127";t.Goal="卡恩內補滿後直達委拉克路斯，先驗總督府原生劇情";
+                    Refill();
+                    Need(Row(ScreenId.PierMenu,0),"Cayenne native departure not offered");A(new SelectPierMenu(0),"從卡恩內正常出港");Notes();
+                    Need(Row(ScreenId.DepartMenu,0),"Cayenne manual mode not offered");A(new SelectDepartMenu(0),"卡恩內手動航往委拉克路斯");
+                    Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual Cayenne departure");
+                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"卡恩內→委拉克路斯",maxRetreats:1);
+                    Flag19ToLime.Guard(t);Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==65,"not true Veracruz arrival");
+                    Console.WriteLine($"[FLAG19-E127] native T65 street t={t.Tick} n={t.Ops} travel={leg.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
+                    Flag19E127.Run(t);
+                }
                 throw new R54Stop("FLAG19 Cape Verde to Cayenne crossed and arrived; no tavern or E127");
             }
             throw new R54Stop("FLAG19 London→T32 and full refill actual; not yet crossing");
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -494,6 +494,19 @@
             path=a.Concat(b.Skip(1)).ToList();northGate=a.Count-1;
             Console.WriteLine($"[FLAG19-NORTHMED] swept path actual=({startX},{startY}) mandatory={a[^1]} nPoints={path.Count} t={_ts.Tick}");
         }
+        bool veracruzTight=targetTownId==65&&_ts.LimePathActive&&_ts.LimePathPhase==22;
+        if(veracruzTight){
+            if(path.Count<2)throw new R54Stop("FLAG19 E127 no native water path");
+            path[0]=(startX,startY);
+            double d=0;
+            foreach(var pair in path.Zip(path.Skip(1))){
+                var p=pair.First;var q=pair.Second;
+                if(Map.LevelAtPixel(p.X,p.Y)==0||Map.LevelAtPixel(q.X,q.Y)==0||!LineClearStrict(p.X,p.Y,q.X,q.Y))
+                    throw new R54Stop($"FLAG19 E127 water edge not screened {p} → {q}");
+                d+=PassMap.PixelDistance(p.X,p.Y,q.X,q.Y);
+            }
+            Console.WriteLine($"[FLAG19-E127] screen water distance={d:F0}, {path.Count} nodes via {string.Join("→",path)}; no voyage claim");
+        }
         int wpIdx = path.Count > 1 ? 1 : 0;
 
         // 開局船預設可能是半帆，先關閉
@@ -706,7 +719,7 @@
             if (stuckTicks >= 6 || noProgTicks >= 32)
             {
                 if(westLisbon)throw new R54Stop($"FLAG19 Lisbon explicit west route missed its waypoint {path[wpIdx]} from ({fxNow},{fyNow}); no blind replan");
-                if(northMed)throw new R54Stop($"FLAG19 North Med explicit route unproductive at {path[wpIdx]} from ({fxNow},{fyNow}); no blind replan");
+                if(northMed||veracruzTight)throw new R54Stop($"FLAG19 North Med explicit route unproductive at {path[wpIdx]} from ({fxNow},{fyNow}); no blind replan");
                 path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, useLookahead);
                 wpIdx = path.Count > 1 ? 1 : 0;
                 stuckTicks = 0;
@@ -720,7 +733,7 @@
                 double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
                 bool narrowWp = Map.LevelAtPixel(path[wpIdx].X, path[wpIdx].Y) < 2;
                 double thresh = narrowWp ? 14 : 34;
-                if (westLisbon||northMed&&wpIdx>=northGate?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
+                if (westLisbon||veracruzTight||northMed&&wpIdx>=northGate?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
                 {
                     wpIdx++;
                     bestWpDist = double.MaxValue;
--- /dev/null
+++ b/Flag19E127.cs
@@ -0,0 +1,36 @@
+using Uw4.Core.Dialogue;
+using Uw4.Core.Events;
+using Uw4.Core.Flow;
+using Uw4.Core.Rules;
+namespace Gem01Runner;
+internal static class Flag19E127
+{
+    static void Need(bool ok,string why){if(!ok)throw new R54Stop("FLAG19 E127 "+why);}
+    public static void Run(TapeSession t){
+        var s=t.Session;var w=t.World;
+        uint tick=t.Tick; var capital=w.Forces[19].CapitalTownId;uint treasury=w.Forces[19].TreasuryGold;
+        bool Alive()=>w.Forces[19].CapitalTownId==capital&&capital!=98&&w.Forces[19].TreasuryGold==treasury&&
+            SchemeRules.State(w,3,19)!=2&&(w.EventFlags[0]&(1u<<19))!=0&&t.Tick==tick;
+        var shares=string.Join(",",w.Towns[65].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}"));
+        Need(t.IsInTownIdle()&&t.CurrentTown==65&&Alive()&&t.Rules.Town.IsFacilityOpen(65,7)&&
+           !s.EventRecordState(127).Completed&&(w.Items[165].Flags&4)!=0&&
+           (w.Items[149].Flags&4)==0,"no real eligible native T65 governor/living owner");
+        Console.WriteLine($"[FLAG19-E127] before native Governor t={t.Tick} n={t.Ops}, F19capital={capital} treasury={treasury} T65shares={shares}");
+        Need(t.Submit(new EnterFacility(7),"用原生入口進委拉克路斯總督府").Ok&&Alive(),"native governor input/state changed");
+        int last=-1;bool seenKey=false;
+        for(int i=0;i<18&&!s.EventRecordState(127).Completed;i++){
+            var l=s.Screen.DialogQueue.FirstOrDefault();
+            var cue=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.KeyWait or CueKind.Choice or CueKind.Popup);
+            Need(s.Pending.Kind==PendingKind.EventDialog&&cue is {Event:127,Kind:CueKind.Dialog,Index:>=0 and <=6}&&
+                cue.Index>last&&l is {Kind:DialogKind.Say}&&cue.DialogSeq==l.Seq,$"unknown E127 native cue {cue}, line {l}, stage {s.Pending.Screen}/{s.Pending.Kind}");
+            last=cue!.Index;seenKey|=last==4&&l!.ShownText=="埃斯康特尋找的寶物的鑰匙，聽說最近被人拿到新大陸的西岸去了。";
+            Console.WriteLine($"[FLAG19-E127] native i{last}: {l!.ShownText}");
+            Need(t.Submit(new AdvanceDialog(),"正常閱讀總督 E127 對白").Ok&&Alive(),"native E127 dialogue/state");
+        }
+        Need(seenKey&&s.EventRecordState(127).Completed&&Alive()&&
+             shares==string.Join(",",w.Towns[65].ForceShares.Select(z=>$"{z.ForceId}:{z.SharePercent}")),"native living-F19 E127 receipt not complete, or shares changed");
+        Console.WriteLine($"[FLAG19-E127] LIVING-F19 PASS t={t.Tick} n={t.Ops}, F19 capital={capital} treasury={treasury}, T65shares={shares}");
+        R54Probe.Snapshot(t,"Flag19 actual living F19 native E127, not #154");
+        throw new R54Stop("FLAG19 native E127 completed while F19 alive and unchanged; no later routes");
+    }
+}

```