# 提前借出後：倫敦直至綠角滿補（未完賽）

f65 真正 Title 503003，重現 t8741/n11886107 E257，正常補給實付 40；使用手動出港及一般操帆操作。581刻到綠角 t9322/n11887557（194天10刻），未戰鬥、未撤退。抵達水糧 #9=249/249、#8=38/38，正常補滿 #9=350/350、#8=50/50 實付452、零刻。綠角街道實際 t9322/n11887560、金47903830。#165/旗標19仍在，#21 已借出、#149 未取。未離港駛往新大陸，尚不是 E127 或整局成績。

```diff
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -55,18 +55,19 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
+        if(t.LimePathPhase==20&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- a/Flag19London.cs
+++ b/Flag19London.cs
@@ -133,6 +133,7 @@
         Need(actualLoanLine&&!Held(21)&&s.ExportEventProgress().Vars[0]==arrived/48&&Stable(),"actual E257 loan line/day/debit not all proved");
         R54Probe.Snapshot(t,"Flag19 native London E257 first loan without #149");
         Console.WriteLine($"[FLAG19-LONDON] FIRST LOAN t={t.Tick} n={t.Ops} dayStamp={s.ExportEventProgress().Vars[0]} vsR94={12550-(int)t.Tick}");
+        if(Environment.GetEnvironmentVariable("FLAG19_LONDON_T32")=="1")Flag19T32.Run(t,sail);
         throw new R54Stop("FLAG19 London native loan completed; not departed for Atlantic");
     }
 }
--- /dev/null
+++ b/Flag19T32.cs
@@ -0,0 +1,60 @@
+using Uw4.Core.Dialogue;
+using Uw4.Core.Flow;
+using Uw4.Core.Rules;
+namespace Gem01Runner;
+internal static class Flag19T32
+{
+    static void Need(bool b,string why){if(!b)throw new R54Stop("FLAG19 from London to T32: "+why);}
+    static int Fee(TapeSession t){
+        var a=t.World.Ships[9]; var b=t.World.Ships[8];
+        return t.Rules.Pier.WaterPrice(t.CurrentTown)*Math.Max(0,400-a.Water-b.Water)
+            +t.Rules.Pier.FoodPrice(t.CurrentTown)*Math.Max(0,400-a.Food-b.Food);
+    }
+    public static bool SupplyQuote(TapeSession t){
+        var p=t.Session.Pending;
+        if(t.CurrentTown is not(0 or 32)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
+        int fee=Fee(t);string digits=new((p.Text??"").Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(char.IsAsciiDigit).ToArray());
+        return (p.MsgId==54&&fee>0&&int.TryParse(digits,out int cost)&&cost==fee)||(p.MsgId==958&&fee==0);
+    }
+    public static void Run(TapeSession t,SailingEngine sail){
+        var s=t.Session;var w=t.World;var a=w.Ships[9];var b=w.Ships[8];
+        bool Held(int id)=>(w.Items[id].Flags&4)!=0;
+        bool ActualLoan()=>s.EventRecordState(64).Completed&&(w.EventFlags[0]&(1u<<19))!=0&&s.EventRecordState(257).Completed&&s.ExportEventProgress()?.Vars[0]==182&&
+            !Held(21)&&Held(165)&&!Held(149)&&!t.Rules.Requests.HasActive&&ShipyardRules.FigureheadOf(b)==114&&w.SupplyWaterRatio==50;
+        Need(t.IsInTownIdle()&&t.CurrentTown==0&&t.Tick==8741&&t.Ops==11886107&&ActualLoan(),"not native verified London baseline");
+        t.Phase="倫敦南下綠角";t.Goal="驗第一段真正航行與逐艦滿補，不直接賭大西洋";
+        t.LimePathActive=true;t.LimePathPhase=20;t.LimePathDeadline=(t.Tick/48+32)*48-1;
+        void A(PlayerAction p,string why)=>Need(t.Submit(p,why).Ok&&ActualLoan(),why);
+        bool Row(ScreenId k,int i)=>s.Pending.Screen==k&&s.Pending.MenuOptions?.Any(r=>r.Index==i&&r.Enabled)==true;
+        void Notes(){
+            for(int n=0;n<15&&s.Screen.DialogQueue.FirstOrDefault() is {} l;n++){
+                if(l.Kind==DialogKind.YesNo)return;
+                Need(l.Kind==DialogKind.Say&&l.MsgId is 92 or 94 or 95 or 959,$"unexpected pier note {l}");
+                if(s.Screen.AwaitsAdvance)A(new AdvanceDialog(),l.ShownText);else Need(t.Dismiss(l.ShownText).Ok,"native close");
+            }
+        }
+        void Refill(){
+            Need(t.IsInTownIdle()&&t.Rules.Town.IsFacilityOpen(t.CurrentTown,3),"no public pier");
+            uint now=t.Tick;long cash=t.Gold;int fee=Fee(t);
+            A(new EnterFacility(3),"正常進碼頭核對滿補報價");Notes();
+            if(s.Pending.Kind==PendingKind.YesNo){Need(SupplyQuote(t),"refill price not proven");Need(t.Answer(true,"付正常補給費").Ok,"native refill failed");Notes();}
+            Need(Row(ScreenId.PierMenu,3)&&a.Water==350&&a.Food==350&&b.Water==50&&b.Food==50&&t.Tick==now&&cash-t.Gold==fee&&ActualLoan(),
+                $"native refill receipt mismatch #{t.CurrentTown}, W/F={a.Water}/{a.Food},{b.Water}/{b.Food}, debit={cash-t.Gold}/{fee}");
+            Console.WriteLine($"[FLAG19-LONDON-T32] native full refill T{t.CurrentTown} t={t.Tick} n={t.Ops} #9=350/350 #8=50/50 cost={fee}");
+        }
+        try{
+            Flag19ToLime.Guard(t);Refill();
+            Need(Row(ScreenId.PierMenu,0),"port depart not visible");A(new SelectPierMenu(0),"倫敦正常離港");Notes();
+            Need(Row(ScreenId.DepartMenu,0),"manual departure not visible");A(new SelectDepartMenu(0),"倫敦正常手動出海");
+            Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"no native London departure");
+            var trip=sail.SailToPort(32,SailMode.LookaheadSides,32,"倫敦→綠角",maxRetreats:1);
+            Flag19ToLime.Guard(t);
+            Need(t.IsInTownIdle()&&t.CurrentTown==32&&ActualLoan(),"did not reach true Cape Verde street");
+            Console.WriteLine($"[FLAG19-LONDON-T32] native Cape Verde t={t.Tick} n={t.Ops} travel={trip.Ticks} before refill #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
+            Refill();A(new SelectPierMenu(3),"綠角補給完回街，不離港");
+            Need(t.IsInTownIdle()&&t.CurrentTown==32&&ActualLoan(),"not native Cape Verde street");
+            R54Probe.Snapshot(t,"Flag19 loan to Cape Verde reached and filled, no Atlantic departure");
+            throw new R54Stop("FLAG19 London→T32 and full refill actual; not yet crossing");
+        }finally{t.LimePathActive=false;}
+    }
+}
[FLAG19-LONDON-T32] native full refill T0 t=8741 n=11886109 #9=350/350 #8=50/50 cost=40
[FLAG19-LONDON-T32] native Cape Verde t=9322 n=11887557 travel=581 before refill #9=249/249 #8=38/38
[FLAG19-LONDON-T32] native full refill T32 t=9322 n=11887559 #9=350/350 #8=50/50 cost=452
[R54-STOP] t=9322 n=11887560 T32 FLAG19 London→T32 and full refill actual; not yet crossing

```