# 提前借出後：綠角橫渡大西洋，抵卡恩內（未完賽）

f65真 Title503003；已驗倫敦借出 t8741、綠角滿補 t9322，正常手動航行再耗758刻，在卡恩內 T71 實際原生靠港 t10080/n11889303（第210天整）。倫敦到卡恩內合計1339刻。沒有戰鬥或撤退。剩餘 #9 水糧215/215、#8 34/34，金47903830，#165持有、旗標19在、#21仍借出、無#149。按計畫停在街道，未進酒館／聯絡或接觸埃斯康特、未到委拉克路斯、未觸發 E127。完整最快 R94 不變。

後續只測埃斯康特仍存在時，在真實委拉克路斯總督府能否正常觸發 E127。哈瓦那不是 E127 前置，但仍不能忽略後續幽靈船與證物。

```diff
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21)Flag19Amsterdam.Before(t,op);
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
@@ -55,19 +55,19 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
-        if(t.LimePathPhase==20&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
+        if(t.LimePathPhase is 20 or 21&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11&&Flag19Genoa.PierYes(t))return;
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,_=>29};
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21&&Flag19Amsterdam.PierYes(t))return;
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
-        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
+        Need(t.LimePathPhase is 2 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21&&t.Bot.AtSea&&p.MsgId==dock&&p.PromptKindMatchesT29()&&
              p.Text?.Contains(st.Name,StringComparison.Ordinal)==true&&p.Speaker?.PersonId==nav&&
              PassMap.PixelDistance(t.Bot.PlayerFleet.PosX,t.Bot.PlayerFleet.PosY,st.MapX+off,st.MapY+off)<=off+16,"unexpected positive prompt; only verified native search or selected berth");
         foreach(var r in w.Towns[berth].ForceShares)
--- a/Flag19T32.cs
+++ b/Flag19T32.cs
@@ -54,6 +54,23 @@
             Refill();A(new SelectPierMenu(3),"綠角補給完回街，不離港");
             Need(t.IsInTownIdle()&&t.CurrentTown==32&&ActualLoan(),"not native Cape Verde street");
             R54Probe.Snapshot(t,"Flag19 loan to Cape Verde reached and filled, no Atlantic departure");
+            if(Environment.GetEnvironmentVariable("FLAG19_CAPE_T71")=="1"){
+                Need(t.Tick==9322&&t.Ops==11887560&&a.Water==350&&a.Food==350&&b.Water==50&&b.Food==50,"Cape Verde exact receipt not proven");
+                t.LimePathPhase=21;t.LimePathDeadline=(t.Tick/48+32)*48-1;
+                t.Phase="綠角橫越大西洋";t.Goal="只驗真正到卡恩內及逐艦抵達補給";
+                Refill();
+                Need(Row(ScreenId.PierMenu,0),"Cape Verde normal departure not offered");
+                A(new SelectPierMenu(0),"綠角正常出港");Notes();
+                Need(Row(ScreenId.DepartMenu,0),"Cape Verde hand-operated sailing unavailable");
+                A(new SelectDepartMenu(0),"綠角正常手動出海");
+                Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"no real Cape Verde departure");
+                var trans=sail.SailToPort(71,SailMode.LookaheadSides,32,"綠角→卡恩內",maxRetreats:1);
+                Flag19ToLime.Guard(t);
+                Need(t.IsInTownIdle()&&t.CurrentTown==71&&ActualLoan(),"not actual Cayenne street");
+                Console.WriteLine($"[FLAG19-CAPE-T71] native T71 street t={t.Tick} n={t.Ops} travel={trans.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
+                R54Probe.Snapshot(t,"Flag19 first native Cayenne after early loan; no E127");
+                throw new R54Stop("FLAG19 Cape Verde to Cayenne crossed and arrived; no tavern or E127");
+            }
             throw new R54Stop("FLAG19 London→T32 and full refill actual; not yet crossing");
         }finally{t.LimePathActive=false;}
     }
[FLAG19-CAPE-T71] native T71 street t=10080 n=11889303 travel=758 #9=215/215 #8=34/34
[R54] t=10080 n=11889303 campaign milestone {"reason":"Flag19 first native Cayenne after early loan; no E127","town":71,"screen":"TownSceneView","gold":47903830,"ghost":0,"p14InMain":true,"p14Proxy":false,"proxy63":{"fid":63,"p":236,"force":26,"x":0,"y":0,"town":98,"atSea":false,"flags":1,"mode":11,"target":98,"route":201,"waypoint":0,"ships":[]},"main":{"fid":3,"p":3,"force":3,"x":14118,"y":9385,"town":71,"atSea":false,"flags":0,"mode":1,"target":98,"route":201,"waypoint":7,"ships":[{"id":9,"type":29,"hp":80,"max":80,"crew":84,"captain":3,"c":3,"guns":1,"Water":215,"Food":215},{"id":8,"type":27,"hp":30,"max":30,"crew":10,"captain":236,"c":0,"guns":0,"Water":34,"Food":34}]},"F12gold":167969,"F12":[{"fid":16,"p":47,"force":12,"x":24338,"y":12210,"town":36,"atSea":true,"flags":8,"mode":1,"target":34,"route":53,"waypoint":1,"ships":[{"id":136,"storage":"static_template","type":6,"hp":null},{"id":134,"storage":"static_template","type":4,"hp":null},{"id":104,"storage":"static_template","type":4,"hp":null}]},{"fid":27,"p":59,"force":12,"x":24552,"y":11640,"town":36,"atSea":false,"flags":0,"mode":1,"target":75,"route":201,"waypoint":7,"ships":[{"id":105,"storage":"static_template","type":5,"hp":null},{"id":168,"storage":"static_template","type":4,"hp":null},{"id":165,"storage":"static_template","type":1,"hp":null}]}],"africa":{"defeated":false,"capital":34,"master":26,"vassalOfPlayer":false,"africaFirst":false,"winner":12,"best":1104,"playerAF":511,"enemyAF":1104,"qualifying":false,"E49":false,"item183":false,"assets":[{"town":34,"share":72},{"town":35,"share":50},{"town":36,"share":58},{"town":37,"share":30},{"town":75,"share":32}]},"africaItems":[{"id":176,"held":false},{"id":183,"held":false},{"id":157,"held":false},{"id":150,"held":false}],"E119":false,"certs":[{"id":148,"held":false},{"id":149,"held":false},{"id":150,"held":false},{"id":151,"held":false},{"id":152,"held":false},{"id":153,"held":false},{"id":154,"held":false}],"E54":false,"E56":false,"title":false,"rules":"6e3568e5821a553d"}

```