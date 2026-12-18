# 先北上：實測倫敦靠港，未借出（B／未完賽）

f65、真正新遊戲 503003，連續正常操作。由阿姆斯特丹 t8641 航行 100 刻，進 T0 倫敦正常街道 t8741/n11783815（182 天 5 刻）、北海勢力 0，#21 萊姆和 #128 仍持有，沒有先拿 #149。沒有戰鬥或撤退。不是 E257 成功或新完賽。

首進酒館即出現 EventBackView 的原生對白。t8741/n11783816、SpeakerPersonId=1、MsgId=null、原文與顯示皆為「……。」。探針不猜來源、不代按，退出2。還未送禮、請酒或進公會。待查這段對白掛在哪個事件或原生酒館流程，不放寬其他事件或自動回答。

```diff
--- a/Flag19Amsterdam.cs
+++ b/Flag19Amsterdam.cs
@@ -14,7 +14,7 @@
     {
         var p=t.Session.Pending;
         if(p.MsgId is not (54 or 958 or 951 or 957)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
-        bool correct=t.LimePathPhase==16&&t.CurrentTown==13||t.LimePathPhase==17&&t.CurrentTown==4||t.LimePathPhase==18&&t.CurrentTown==11;
+        bool correct=t.LimePathPhase==16&&t.CurrentTown==13||t.LimePathPhase==17&&t.CurrentTown==4||t.LimePathPhase==18&&t.CurrentTown==11||t.LimePathPhase==19&&t.CurrentTown==2;
         return correct&&(p.MsgId!=54||Price(p) is >0 and <=4000);
     }
     public static void Before(TapeSession t,TrialOp op)
@@ -99,6 +99,7 @@
         if(!Held(t,162))Buy(162,false);
         Need(Caps()&&Held(t,128)&&!s.EventRecordState(257).Completed,"loan preparation not intact");
         R54Probe.Snapshot(t,"Flag19 Amsterdam actual Mary gift #128 before London");
+        if(directFromLisbon&&Environment.GetEnvironmentVariable("FLAG19_LONDON_LOAN")=="1")Flag19London.Run(t,sail);
         throw new R54Stop("FLAG19 Amsterdam #128 native held, did not start London");
     }
 }
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -61,12 +61,12 @@
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- /dev/null
+++ b/Flag19London.cs
@@ -0,0 +1,98 @@
+using Uw4.Core.Dialogue;
+using Uw4.Core.Events;
+using Uw4.Core.Flow;
+namespace Gem01Runner;
+internal static class Flag19London
+{
+    static void Need(bool ok,string detail){if(!ok)throw new R54Stop("FLAG19 London "+detail);}
+    public static void Run(TapeSession t,SailingEngine sail)
+    {
+        var s=t.Session;var w=t.World;
+        bool Held(int id)=>(w.Items[id].Flags&4)!=0;
+        Need(t.IsInTownIdle()&&t.CurrentTown==2&&t.Tick==8641&&t.Ops==11783372&&Held(21)&&Held(128)&&Held(165)&&!Held(149)&&s.EventRecordState(64).Completed&&!s.EventRecordState(256).Completed&&!s.EventRecordState(257).Completed,"wrong Amsterdam receipt");
+        t.Phase="北海原生倫敦借出";t.Goal="正常航行、送瑪麗禮物、親見 E257 借出萊姆";
+        t.LimePathPhase=19;t.LimePathActive=true;t.LimePathDeadline=t.Tick+18*48;
+        try{
+            Flag19ToLime.Guard(t);t.DepartManual(true,"阿姆斯特丹正常開往倫敦");
+            var trip=sail.SailToPort(0,SailMode.LookaheadSides,17,"阿姆斯特丹→倫敦",maxRetreats:1);
+            Flag19ToLime.Guard(t);
+            Need(t.IsInTownIdle()&&t.CurrentTown==0&&Held(21)&&Held(128)&&Held(165),"not actual London street");
+            Console.WriteLine($"[FLAG19-LONDON] native T0 t={t.Tick} n={t.Ops} trip={trip.Ticks} North={w.Forces[3].SeaAreaInfluence[0]}");
+        }finally{t.LimePathActive=false;}
+        uint arrived=t.Tick; long startGold=t.Gold;
+        bool Stable()=>t.Tick==arrived&&t.CurrentTown==0&&Held(165)&&!Held(149)&&!t.Rules.Requests.HasActive;
+        bool Row(ScreenId id,int i)=>s.Pending.Screen==id&&s.Pending.MenuOptions?.Any(z=>z.Index==i&&z.Enabled)==true;
+        int Mark()=>w.GetPerson(215).TalkMark;
+        int Influence()=>w.Forces[3].SeaAreaInfluence[0];
+        void A(PlayerAction x,string label)=>Need(t.Submit(x,label).Ok&&Stable(),"native input rejected or invariant failed: "+label);
+        void Yes(bool y,string label)=>Need(t.Answer(y,label).Ok&&Stable(),"native reply invariant failed: "+label);
+        bool Note(int q)=>q is >=55 and <=63 or 65 or 66 or 67 or >=972 and <=975 or 977 or 979 or >=981 and <=990 or >=1012 and <=1041 or 1067 or 1068 or 1138 or 1166 or >=1196 and <=1202;
+        void Notes(){
+            for(int i=0;i<24&&s.Screen.DialogQueue.FirstOrDefault() is {} l;i++){
+                if(l.Kind==DialogKind.YesNo)return;
+                Need(s.Pending.Kind!=PendingKind.EventDialog&&l.Kind==DialogKind.Say&&l.MsgId is int q&&Note(q),$"unexpected ordinary line {l}");
+                if(s.Screen.AwaitsAdvance)A(new AdvanceDialog(),l.ShownText);
+                else Need(t.Dismiss(l.ShownText).Ok&&Stable(),"close ordinary note");
+            }
+        }
+        Need(t.Rules.Town.IsFacilityOpen(0,4)&&Mark() is 0 or 1,"no native London Mary");
+        A(new EnterFacility(4),"倫敦正常進酒館");Notes();
+        for(int i=0;i<2&&Mark()<2;i++){
+            int before=Mark();long gold=t.Gold;bool rich=t.Rules.Tavern.IsRich(0);
+            Need(Held(128)&&Row(ScreenId.TavernMenu,0),"normal Mary drink unavailable");
+            A(new SelectTavernMenu(0),"向瑪麗喝一杯");Notes();
+            Need(s.Pending is {Kind:PendingKind.YesNo,MsgId:64} d&&d.Speaker?.PersonId==215,$"wrong Mary q64: {s.Pending.Text}");
+            Yes(true,"答應瑪麗再一杯");Notes();
+            if(before==1){
+                Need(s.Pending is {Kind:PendingKind.YesNo,MsgId:991} g&&g.Speaker?.PersonId==215&&Held(128),"wrong Mary #128 prompt");
+                Yes(true,"送瑪麗彩虹色玻璃珠");Notes();
+            }
+            Need(Mark()==before+1&&Held(128)==(before==0)&&t.Gold==gold-(rich?30:15),"Mary gift/debit not native receipt");
+        }
+        Need(Mark()==2&&!Held(128),"Mary Mark2 missing");
+        int cost=w.Towns[0].EconomyDev/25+100,start=Influence(),tries=0;
+        while(Influence()<700){
+            long gold=t.Gold;int before=Influence();
+            Need(++tries<=60000&&startGold-gold+cost<=25000000&&Row(ScreenId.TavernMenu,1),"finite London influence budget or menu");
+            A(new SelectTavernMenu(1),"正常請倫敦全場喝酒");Notes();
+            var p=s.Pending; string digits=new((p.Text??"").Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(char.IsAsciiDigit).ToArray());
+            Need(p is {Kind:PendingKind.YesNo,MsgId:>=1004 and <=1011}&&int.TryParse(digits,out int quote)&&quote==cost,$"unexpected exact London quote: {p.MsgId} {p.Text}");
+            Yes(true,"付倫敦實際請酒報價");Notes();
+            Need(Influence()-before is 0 or 1&&gold-t.Gold==cost,"native London paid receipt mismatch");
+            if(tries%5000==0)Console.WriteLine($"[FLAG19-LONDON] paid rounds {tries}, NS {Influence()}");
+        }
+        Console.WriteLine($"[FLAG19-LONDON] native Mary Mark2, influence {start}→{Influence()}, paid rounds={tries}, spend={startGold-t.Gold}, t={t.Tick}");
+        Need(Row(ScreenId.TavernMenu,4),"no native tavern exit");A(new SelectTavernMenu(4),"正常離開酒館");Notes();
+        bool actualLoanLine=false;
+        void Story(int eventId,int facility){
+            Need(t.IsInTownIdle()&&t.Rules.Town.IsFacilityOpen(0,facility),"native London facility unavailable");
+            A(new EnterFacility(facility),$"正常進倫敦設施觸發 E{eventId}");
+            for(int i=0;i<72&&!t.IsInTownIdle();i++){
+                var p=s.Pending;var line=s.Screen.DialogQueue.FirstOrDefault();
+                if(p.Kind==PendingKind.EventDialog){
+                    var cue=s.PendingCues.LastOrDefault(c=>c.Kind is CueKind.Dialog or CueKind.KeyWait or CueKind.Popup or CueKind.Choice);
+                    bool allowedIndex=cue!=null&&(eventId==256?cue.Index==0:cue.Index is >=0 and <=2 or >=13 and <=19 or 21 or 22);
+                    Need(cue?.Event==eventId&&allowedIndex&&
+                         (cue.Kind==CueKind.Dialog&&line!=null&&cue.DialogSeq==line.Seq ||
+                          eventId==257&&cue.Index is 14 or 19&&
+                          (cue.Kind==CueKind.Popup&&line!=null&&cue.DialogSeq==line.Seq||cue.Kind==CueKind.KeyWait&&line==null)),
+                         $"unexpected E{eventId} cue={cue} line={line}");
+                    Console.WriteLine($"[FLAG19-LONDON] native E{cue!.Event} i{cue.Index} {cue.Kind} {line}");
+                    if(eventId==257&&cue.Index==21&&line?.ShownText=="借給了萊姆的滴汁。")actualLoanLine=true;
+                    A(new AdvanceDialog(),$"正常推進 E{eventId}/{cue.Index}");continue;
+                }
+                if(facility==3&&p is {Kind:PendingKind.YesNo,MsgId:54 or 958 or 951 or 957 or 962}){Yes(false,"不補給，不改路線");continue;}
+                if(facility==3&&Row(ScreenId.PierMenu,3)){A(new SelectPierMenu(3),"正常回倫敦街道");continue;}
+                if(facility==5&&p.Screen==ScreenId.GuildMenu){Notes();Need(Row(ScreenId.GuildMenu,5),"no native London guild exit");A(new SelectGuildMenu(5),"不接委託，離開公會");continue;}
+                throw new R54Stop($"FLAG19 London unhandled E{eventId} terminal {p.Screen}/{p.Kind} {line}");
+            }
+            Need(t.IsInTownIdle()&&s.EventRecordState(eventId).Completed,$"E{eventId} did not complete at native street");
+        }
+        Story(256,3);Need(Held(21)&&s.ExportEventProgress().Vars[0]==0,"unexpected prior loan/day stamp");
+        Story(257,5);
+        Need(actualLoanLine&&!Held(21)&&s.ExportEventProgress().Vars[0]==arrived/48&&Stable(),"actual E257 loan line/day/debit not all proved");
+        R54Probe.Snapshot(t,"Flag19 native London E257 first loan without #149");
+        Console.WriteLine($"[FLAG19-LONDON] FIRST LOAN t={t.Tick} n={t.Ops} dayStamp={s.ExportEventProgress().Vars[0]} vsR94={12550-(int)t.Tick}");
+        throw new R54Stop("FLAG19 London native loan completed; not departed for Atlantic");
+    }
+}

```