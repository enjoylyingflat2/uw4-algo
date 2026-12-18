# 先北上：里斯本直達阿姆斯特丹（B／未完賽）

f65、真正新遊戲 503003，未改 Core、以一般操作行駛。里斯本 E62/P7 t8237/n11782444 出發，404 刻後在阿姆斯特丹 t8641 落地，正常公會貨架實買 #128 付1470、零刻。當次公會沒有 #162；未接任務。預定停在 t8641/n11783372（180天1刻）/54,058,465 金，#21/#165 保留，E64 已發生，沒有先做地中海或取得 #149，無戰鬥或撤退。未做倫敦 E256/E257，不能算借出或整局達標。

```diff
--- a/Flag19Lisbon.cs
+++ b/Flag19Lisbon.cs
@@ -75,6 +75,7 @@
               t.Tick==t.LisbonChoiceTick+48&&t.Gold<=t.LisbonChoiceGold-1000&&t.Gold>=t.LisbonChoiceGold-1000-t.LisbonPierPaid,"real E62 ending/hire/cost/48-clock receipt not proven");
            Console.WriteLine($"[FLAG19-LISBON] actual T11 E62 and P7 t={t.Tick} n={t.Ops} travelInclHire={l.Ticks} hireGold={t.LisbonChoiceGold-t.Gold} extraPierQuote={t.LisbonPierPaid}");
            R54Probe.Snapshot(t,"Flag19 Lisbon real native E62 and P7");
+           if(Environment.GetEnvironmentVariable("FLAG19_LISBON_NORTH")=="1")Flag19Amsterdam.Run(t,sail,true);
            if(Environment.GetEnvironmentVariable("FLAG19_NATIVE_GENOA")=="1")Flag19Genoa.Run(t,sail);
            throw new R54Stop("FLAG19 Lisbon and E62 receipt only, did not start Alexandria");
         }finally{t.LimePathActive=false;}
--- a/Flag19Amsterdam.cs
+++ b/Flag19Amsterdam.cs
@@ -14,7 +14,7 @@
     {
         var p=t.Session.Pending;
         if(p.MsgId is not (54 or 958 or 951 or 957)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
-        bool correct=t.LimePathPhase==16&&t.CurrentTown==13||t.LimePathPhase==17&&t.CurrentTown==4;
+        bool correct=t.LimePathPhase==16&&t.CurrentTown==13||t.LimePathPhase==17&&t.CurrentTown==4||t.LimePathPhase==18&&t.CurrentTown==11;
         return correct&&(p.MsgId!=54||Price(p) is >0 and <=4000);
     }
     public static void Before(TapeSession t,TrialOp op)
@@ -33,11 +33,14 @@
         var cue=s.PendingCues.LastOrDefault(c=>c.Kind is Uw4.Core.Events.CueKind.Dialog or Uw4.Core.Events.CueKind.Popup or Uw4.Core.Events.CueKind.KeyWait or Uw4.Core.Events.CueKind.Choice);
         throw new R54Stop($"FLAG19 Amsterdam unexpected native cue {cue?.Event}/{cue?.Index}, line={line}, scene={p.Screen}");
     }
-    public static void Run(TapeSession t,SailingEngine sail)
+    public static void Run(TapeSession t,SailingEngine sail,bool directFromLisbon=false)
     {
         var s=t.Session;var w=t.World;
-        bool Caps()=>Held(t,21)&&Held(t,149)&&Held(t,165)&&!t.Rules.Requests.HasActive;
-        Need(t.Bot.AtSea&&t.Tick==10686&&t.Ops==12174691&&Caps()&&!Held(t,128)&&!s.EventRecordState(257).Completed,"not actual first certificate baseline");
+        bool Caps()=>Held(t,21)&&(directFromLisbon?!Held(t,149):Held(t,149))&&Held(t,165)&&!t.Rules.Requests.HasActive;
+        bool receipt=directFromLisbon
+           ? t.IsInTownIdle()&&t.CurrentTown==11&&t.Tick==8237&&t.Ops==11782444&&s.EventRecordState(64).Completed&&s.EventRecordState(62).Completed&&t.Rules.Deck.CompanionPool().Contains(7)
+           : t.Bot.AtSea&&t.Tick==10686&&t.Ops==12174691;
+        Need(receipt&&Caps()&&!Held(t,128)&&!s.EventRecordState(257).Completed,"not actual scoped starting receipt");
         t.Phase="倫敦借萊姆的北海前置";t.Goal="先走到阿姆斯特丹，實買瑪麗禮物 #128";
         void A(PlayerAction a,string why)=>Need(t.Submit(a,why).Ok&&Caps(),"native action rejected or held objects changed: "+why);
         bool Row(ScreenId id,int i)=>s.Pending.Screen==id&&s.Pending.MenuOptions?.Any(z=>z.Index==i&&z.Enabled)==true;
@@ -84,11 +87,14 @@
             Console.WriteLine($"[FLAG19-AMSTERDAM] T{town} actual purchase #{item} paid={before-t.Gold} t={t.Tick} n={t.Ops}");
             return true;
         }
+        if(directFromLisbon)Leg(2,18,32,"里斯本沿大西洋直接往阿姆斯特丹");
+        else{
         Leg(13,15,32,"地中海第一證海面正常返塞爾維亞");
         if(!Held(t,111))Buy(111,false);
         Leg(4,16,32,"塞爾維亞正常往南特，先不重做舊戰略投資");
         Console.WriteLine($"[FLAG19-AMSTERDAM] T4 observed player share={t.Rules.Town.GetPlayerShare(4)}; no share buys/contact/refit in bounded proof");
         Leg(2,17,25,"南特正常往阿姆斯特丹");
+        }
         Buy(128,true);
         if(!Held(t,162))Buy(162,false);
         Need(Caps()&&Held(t,128)&&!s.EventRecordState(257).Completed,"loan preparation not intact");
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -61,12 +61,12 @@
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
[R54] t=8641 n=11783372 campaign milestone {"reason":"Flag19 Amsterdam actual Mary gift #128 before London","town":2,"screen":"TownSceneView","gold":54058465,"ghost":0,"p14InMain":true,"p14Proxy":false,"proxy63":{"fid":63,"p":236,"force":26,"x":0,"y":0,"town":98,"atSea":false,"flags":1,"mode":11,"target":98,"route":201,"waypoint":0,"ships":[]},"main":{"fid":3,"p":3,"force":3,"x":20685,"y":4130,"town":2,"atSea":false,"flags":0,"mode":1,"target":98,"route":201,"waypoint":7,"ships":[{"id":9,"type":29,"hp":80,"max":80,"crew":84,"captain":3,"c":3,"guns":1,"Water":273,"Food":275},{"id":8,"type":27,"hp":30,"max":30,"crew":10,"captain":236,"c":0,"guns":0,"Water":41,"Food":41}]},"F12gold":149670,"F12":[{"fid":16,"p":47,"force":12,"x":24424,"y":10456,"town":75,"atSea":true,"flags":8,"mode":1,"target":36,"route":113,"waypoint":1,"ships":[{"id":136,"storage":"static_template","type":6,"hp":null},{"id":134,"storage":"static_template","type":4,"hp":null},{"id":104,"storage":"static_template","type":4,"hp":null}]},{"fid":27,"p":59,"force":12,"x":24424,"y":10456,"town":75,"atSea":false,"flags":0,"mode":1,"target":75,"route":201,"waypoint":7,"ships":[{"id":105,"storage":"static_template","type":5,"hp":null},{"id":168,"storage":"static_template","type":4,"hp":null},{"id":165,"storage":"static_template","type":1,"hp":null}]}],"africa":{"defeated":false,"capital":34,"master":26,"vassalOfPlayer":false,"africaFirst":false,"winner":12,"best":1092,"playerAF":511,"enemyAF":1092,"qualifying":false,"E49":false,"item183":false,"assets":[{"town":34,"share":72},{"town":35,"share":50},{"town":36,"share":55},{"town":37,"share":29},{"town":75,"share":29}]},"africaItems":[{"id":176,"held":false},{"id":183,"held":false},{"id":157,"held":false},{"id":150,"held":false}],"E119":false,"certs":[{"id":148,"held":false},{"id":149,"held":false},{"id":150,"held":false},{"id":151,"held":false},{"id":152,"held":false},{"id":153,"held":false},{"id":154,"held":false}],"E54":false,"E56":false,"title":false,"rules":"be7bfaf54caae1ec"}

```