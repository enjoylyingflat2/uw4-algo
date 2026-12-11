# 伍丁富錢同局：東亞、東南亞、非洲三真證

以 [同局至 Calicut](https://github.com/enjoylyingflat2/uw4-algo/commit/70aeecbff75ec3f0c58f946c10661745414fd478) 的 Program.cs 為基底接下方補丁。2026-12-11 09:59 台灣實跑；當時官方 Core 465b88d9c898f3f0f8aceed0f94902c87556f6b2，執行 Core a517ef5534915aca950805b555971e378abab9f0，差異只有 CORE_TRIAGE.md。log SHA256 7776db6bf3c6a11c4817c8cbf15ba45de84b5b241c169c95748d19886aeb9ec6。

- t29216 取 #196 時已持 #197；經印度洋往非洲，索法拉真取得 #166、探索遺跡。
- t58502 海戰 W2=0/W3=59；t59456 E221/E257 合成 #157。另一場近岸艦戰以正常操舵撤退；t59510 回到海面，五船存活。
- 卡里比布補給修繕 t60584、聖多美 t61318、聖喬治 t61500、希拉雷奧湟 t61890；實搜 FoundItem194 t61936（1290 天 16 刻），三件真證同時持有。不是正常錢開局或全通關。這段繞行與海戰耗時可再與西非先線比較，不能拼接。
- 下一個目標：地中海 #193 並招募印度洋劇情需要的 #37。

參數：
```
--cash-rich --neon-light --neon-east --owner-east-jakarta-preflight --owner-east-jakarta-ready --owner-east-giadin --owner-east-fix-hull --owner-east-live-saeki --owner-east-skip-military --proof197 --owner-east-brunei-recovery --owner-east-seoul-first --india-prep-before-E222 --owner-east-sea-second --owner-pair-brunei-growth --malacca-map --fund-2k --aceh-first-growth --aceh-second-cycle --spice-harbors --get-first-proof --owner-pair-sea-hunt --owner-pair-preexplore24 --owner-pair-west --owner-pair-africa --combine-east-africa --fund-africa --fund-africa-mask --west-saint-george --fund-africa-proof --owner-pair-africa-pier-direct --owner-pair-africa-escape --owner-pair-africa-offshore
```

補丁（Program.cs）：
```diff
--- a/Program.cs
+++ b/Program.cs
@@ -634,6 +634,10 @@
                       KeepPair(44,"錫蘭",new[]{(30856,9352),(29160,9352),(28856,9384),(28856,9256)});
                       KeepPair(42,"卡利亥特",new[]{(28456,9144),(28440,8853)});
                       Console.WriteLine($"OWNER TRUE PAIR actual India t{w.WorldTick}, #184 {Have(184)} E223 {s.PlayedEvents.Contains(223)} Sheir recruited {w.Persons[37].ForceId==w.PlayerForceId} no #195 {!Have(195)}");
+                      if(args.Contains("--owner-pair-africa")&&Have(184)&&s.PlayedEvents.Contains(223)&&s.Pending.Screen==ScreenId.TownSceneView){
+                        Console.WriteLine($"OWNER TRUE PAIR entering African loop from this actual Calicut, t{w.WorldTick}, current fleet "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].ShipTypeId}/{w.Ships[q].SailorCount}/{w.Ships[q].Durability}")));
+                        WestAfterProof();
+                      }
                     }
 
                     return;
@@ -988,11 +992,93 @@
                 Need(s.PlayedEvents.Contains(124),"current Africa 2000 E124");
                 Do(new EnterFacility(9));Need(Have(183),"Sofala E221 #183");
                 if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
-                Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(false);
-                if(s.Pending.Screen==ScreenId.PierMenu)Do(new SelectPierMenu(3));
+                Do(new EnterFacility(3));
+                bool continuePier=args.Contains("--owner-pair-africa-pier-direct");
+                while(s.Pending.Kind==PendingKind.YesNo)Answer(continuePier&&s.Pending.MsgId==54);
+                if(s.Pending.Screen==ScreenId.PierMenu&&!continuePier)Do(new SelectPierMenu(3));
                 Need(Have(157)&&s.PlayedEvents.Contains(257),"Africa chart #157");
-                Console.WriteLine($"AFRICA MAP t{w.WorldTick}, E221 {s.PlayedEvents.Contains(221)}, E257 {s.PlayedEvents.Contains(257)}, #157 {Have(157)}.");
-                WestHop(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)});
+                Console.WriteLine($"AFRICA MAP t{w.WorldTick}, E221 {s.PlayedEvents.Contains(221)}, E257 {s.PlayedEvents.Contains(257)}, #157 {Have(157)}; pending {s.Pending.Screen}/{s.Pending.Kind} at {fleet.CurrentTownId}/{fleet.NavigationFlags}, live W/F "+string.Join("|", fleet.ShipInstanceIds.Where(x=>x<100).Select(x=>$"{w.Ships[x].Durability}/{w.Ships[x].Water}/{w.Ships[x].Food}")));
+                if(continuePier&&s.Pending.Screen is ScreenId.PierMenu or ScreenId.TownSceneView){
+                    Hop(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)},maneuver:true,fromPier:s.Pending.Screen==ScreenId.PierMenu,maxTicks:4200);
+                    Console.WriteLine($"AFRICA MAP direct continuation actual t{w.WorldTick}, evt {s.Pending.Screen}, berth{fleet.CurrentTownId}/{fleet.NavigationFlags}, coord{fleet.PosX}/{fleet.PosY}");
+                }else if(!continuePier&&(!args.Contains("--owner-pair-africa-report")||s.Pending.Screen==ScreenId.TownSceneView))WestHop(35,"開普敦",new[]{(23768,13112),(23048,13816),(22168,13912),(22088,13832)});
+                if((args.Contains("--owner-pair-africa-report")||continuePier)&&(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=35)){
+                  Console.WriteLine($"AFRICA MAP exact changed situation t{w.WorldTick}, screen{s.Pending.Screen}/{s.Pending.Kind}, port {fleet.CurrentTownId}/{fleet.NavigationFlags}, pos {fleet.PosX}/{fleet.PosY}, underfire {w.UnderFireTownId} target {w.TargetOrRetreatFleetId}, hull "+string.Join("|",s.Screen.NavalBattle?.Ships.Select(x=>$"{x.Side}/{x.FleetId}/{w.Fleets[x.FleetId].CommanderPersonId}/{x.Durability}/{x.SailorCount}/{x.FineX:F1}/{x.FineY:F1}")??[]));
+                  if(args.Contains("--owner-pair-africa-escape")&&s.Screen.NavalBattle is {} actual59&&w.UnderFireTownId==98&&w.TargetOrRetreatFleetId==w.PlayerFleetId&&actual59.Ships.Count(q=>q.Side==2)==1&&actual59.Ships.All(q=>q.Side is 0 or 2)&&actual59.Ships.Single(q=>q.Side==2).FleetId==27&&w.Fleets[27].CommanderPersonId==59){
+                    var wetChart=s.Screen.Ocean?.Chart;
+                    if(wetChart==null)return;
+                    bool Pass(int x,int y){
+                      int c=wetChart.CellClass(x/16,y/16),rx=x%16,ry=y%16;if(c==0)return true;if(c==2)return false;
+                      return (rx>=5||wetChart.CellClass(x/16-1,y/16)!=2)&&(rx<11||wetChart.CellClass(x/16+1,y/16)!=2)&&(ry>=5||wetChart.CellClass(x/16,y/16-1)!=2)&&(ry<11||wetChart.CellClass(x/16,y/16+1)!=2);
+                    }
+                    int scanStart=s.EventScans.Count;
+                    for(int k=0;k<180&&s.Pending.Screen==ScreenId.NavalBattleView;k++){
+                      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
+                      var bs=s.Screen.NavalBattle;
+                      var me=bs?.Ships.FirstOrDefault(q=>q.Side==0&&q.MobileSlot%5==0);
+                      var enemy=bs?.Ships.SingleOrDefault(q=>q.Side==2&&q.FleetId==27&&q.Durability>0);
+                      if(me is not {Durability:>=18,SailorCount:>=60}||enemy==null)break;
+                      double Gap(double x,double y)=>Math.Sqrt(Math.Pow(enemy.FineX-x,2)+Math.Pow(enemy.FineY-y,2));
+                      double g=Gap(me.FineX,me.FineY);
+                      if(g<40)break;
+                      var headings=Enumerable.Range(0,32).Select(c=>8*c).Select(hh=>{
+                        double sign=Math.Sin(hh*Math.PI/128),cos=Math.Cos(hh*Math.PI/128);
+                        return (hh,score:Gap(me.FineX+48*sign,me.FineY-48*cos),open:Enumerable.Range(1,14).All(f=>Pass((int)(me.FineX+4*f*sign),(int)(me.FineY-4*f*cos))));
+                      }).Where(q=>q.open&&q.score>=g+(k==0?18:3)).OrderByDescending(q=>q.score-Math.Abs(Signed(q.hh-me.Heading))*0.25).ToArray();
+                      if(headings.Length==0)break;
+                      int hd=headings[0].hh;
+                      if(k%24==0)Console.WriteLine($"AFRICA post-map real retreat k{k} t{w.WorldTick} at {me.FineX:F1}/{me.FineY:F1}, enemy {enemy.FineX:F1}/{enemy.FineY:F1}, gap {g:F1}, h{hd}, HP{me.Durability}/{me.SailorCount}");
+                      if(s.Screen.Ocean is {} oo){
+                        if(oo.HalfSail)Do(new ToggleHalfSail(false));
+                        int targetAngle=Math.Clamp(Signed(oo.WindAngle-hd)/2,-40,40)/4*4,currentAngle=Signed(oo.SailAngle);
+                        if(currentAngle!=targetAngle)Do(new TurnSail(currentAngle>targetAngle?-4:4));
+                      }
+                      Do(new SailStep(1,Heading:hd,BattleFrames:1));
+                    }
+                    for(int prompt=0;prompt<160;prompt++){
+                      if(s.Pending.Kind==PendingKind.CrewAlloc){Do(new ConfirmCrewAlloc());continue;}
+                      if(s.Pending.Kind==PendingKind.EventDialog){Do(new AdvanceDialog());continue;}
+                      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99){Answer(false);continue;}
+                      break;
+                    }
+                    bool actualExit=s.EventScans.Skip(scanStart).Any(x=>x.Kind==2&&x.W2==2&&x.W3==59);
+                    Console.WriteLine($"AFRICA post-map real exit {actualExit} t{w.WorldTick}, actual {s.Pending.Screen}, x/y {fleet.PosX}/{fleet.PosY}, #157 {Have(157)}, #196/{197}: {Have(196)}/{Have(197)}, individually "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].Durability}/{w.Ships[q].SailorCount}/{w.Ships[q].Water}/{w.Ships[q].Food}")));
+                    if(actualExit&&args.Contains("--owner-pair-africa-offshore")&&s.Pending.Screen==ScreenId.OceanSceneView&&Math.Abs(fleet.PosX-23709)<32&&Math.Abs(fleet.PosY-12832)<32){
+                      var storesNow=fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>w.Ships[q]).ToArray();
+                      if(storesNow.Length<3||storesNow.Any(q=>Math.Min(q.Water,q.Food)<155))return;
+                      Hop(73,"聖多美",new[]{(23744,13568),(23104,14128),(22512,14344),(22088,14320),(21416,14320),(21416,13112),(21536,12584),(21592,12560),(21536,12584),(21160,11960),(20880,11048),(20880,10288),(20864,10032),(20744,9976)},maneuver:true,atSea:true,radius:6,maxTicks:4750,karibib:true);
+                      bool berth73=fleet.CurrentTownId==73&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+                      Console.WriteLine($"AFRICA same run offshore true berth {berth73}, t{w.WorldTick}, pos {fleet.PosX}/{fleet.PosY}, {s.Pending.Screen}, #157 {Have(157)}, W/F "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].Water}/{w.Ships[q].Food}")));
+                      if(!berth73)return;
+                      WestHop(29,"聖喬治",new[]{(20440,9304)});
+                      WestHop(72,"希拉雷奧湟",new[]{(19864,9560),(19016,9560),(18488,9160),(18488,8968)});
+                      Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+                      if(s.Pending.Screen!=ScreenId.PierMenu)return;
+                      Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));
+                      for(int n=0;n<1300&&s.Pending.Screen==ScreenId.OceanSceneView;n++){
+                        var ox=s.Screen.Ocean;if(ox==null||Math.Min(ox.Water,ox.Food)<30)return;
+                        int ax=ox.FleetX-18408,ay=ox.FleetY-8872;
+                        if(ax*ax+ay*ay<=28*28){
+                          Do(new OpenExplore());Need(!Have(194)&&s.AnswerYesNo(true).Accepted,"real third proof search consent");
+                          int seen=-1;
+                          for(int k=0;k<150&&s.Pending.Kind==PendingKind.EventDialog;k++){if(s.Screen.FoundItem is {} item)seen=item.ItemId;Need(s.Submit(new AdvanceDialog()).Accepted,"actual third proof discovery dialogue");}
+                          Console.WriteLine($"AFRICA paired run actual third t{w.WorldTick}, found {seen}, #194/#196/#197 {Have(194)}/{Have(196)}/{Have(197)}");
+                          Need(seen==194&&Have(194)&&Have(196)&&Have(197),"same world SEA/East Africa three proofs");return;
+                        }
+                        bool north=ox.FleetX<18420||ox.FleetY<8945;
+                        int hw=(int)Math.Round(Math.Atan2(18408-ox.FleetX,-((north?8896:8975)-ox.FleetY))*128/Math.PI)&255;
+                        bool tt=Math.Abs(Signed(hw-ox.Heading))>=12;
+                        if(ox.HalfSail!=tt)Do(new ToggleHalfSail(tt));
+                        int aw=tt?64:Math.Clamp(Signed(ox.WindAngle-hw)/2,-40,40)/4*4,cur=Signed(ox.SailAngle);
+                        if(aw!=cur)Do(new TurnSail(cur>aw?-4:4));
+                        Do(new SailStep(1,Heading:hw));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or >=70 and <=76)Answer(false);
+                      }
+                    }
+
+                  }
+
+                  return;
+                }
                 if(args.Contains("--combine-east-africa"))
                     Hop(33,"盧安達",new[]{(21960,13832),(21424,12640),(21592,12560),(21160,11960),(21344,11080),(21448,11064)},maneuver:true,radius:3,maxTicks:7200);
                 else WestHop(33,"盧安達",new[]{(21960,13832),(21160,11960),(21448,11064)});

```
