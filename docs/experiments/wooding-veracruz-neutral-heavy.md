# 伍丁新大陸：宣戰前真裝四門連射砲 #5

官方 Core `994131551648c7ef85c079b37fc32eaae5bcdbe6`（執行 `a517ef5534915aca950805b555971e378abab9f0`，差異只 CORE_TRIAGE.md）。Log SHA256 `18087822df0b959b06aa7bb440e809ee450dbdc9f569f7f952da931c3fb380ae`。

- 既有北先東岸路同局 t34479 E121/#187；不寄戰書，兩軍仍中立。委拉克路斯 25%／75% 保持不變，t35055→35871 公開軍投 451,968；t36543 月結武裝 7,007。
- t36735 四艘都真裝 #5，船況 70/60/60/60，水食 400/400、其餘各250/250，兩軍仍中立。證明能在西側戰前整備，不是 #198；下一步是在中立時移到美利達，不重試原戰爭時點封鎖。
- 另案中立馬拉開波同月真達武裝7,022，但沒有船廠：設施旗標411未含 bit2。不能代替本港整備。

以舊北先 #187 走法為底，在 `--early-nw-riddle-west-coast` 之外加 `--early-nw-neutral-heavy65`，這個步驟不要加原先戰後再整備旗標。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1179,6 +1179,54 @@
                         Do(new EnterFacility(11));
                         Console.WriteLine($"EARLY NW actual t{w.WorldTick}, E121 {s.PlayedEvents.Contains(121)}, E187 {s.PlayedEvents.Contains(187)}, #173/#187 {Have(173)}/{Have(187)}, NW {gold.SeaAreaInfluence[6]}, E29/E30 {s.PlayedEvents.Contains(29)}/{s.PlayedEvents.Contains(30)}, two factions {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
                         Need(Have(187)&&s.PlayedEvents.Contains(121)&&Have(192),"real #187 plus previous North true proof in the same world");
+
+                        if(args.Contains("--early-nw-neutral-heavy65")){
+                          Need(fleet.CurrentTownId==65&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0,"true neutral Veracruz after material");
+                          bool Neutral()=>gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0;
+                          void OneNight65(){
+                            Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+                            Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId!=99)Yes();
+                            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+                            if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+                          }
+                          for(int day=0;day<15&&w.WorldTick<35040&&s.Pending.Screen==ScreenId.TownSceneView&&Neutral();day++)OneNight65();
+                          if(w.WorldTick<35040||s.Pending.Screen!=ScreenId.TownSceneView||!Neutral())return;
+                          var port65=w.Towns[65];
+                          long PoolTo7000(int m){
+                            long needed=0;
+                            while(m<7000){int to=Math.Min(7000,1000*(m/1000+1));needed+=(long)(to-m)*(m/1000+1)*20;m=to;}
+                            return needed;
+                          }
+                          uint t65=w.WorldTick,money65=gold.TreasuryGold;
+                          Do(new EnterFacility(7));
+                          for(int action=0;action<20&&s.Pending.Screen==ScreenId.PalaceMenu&&w.WorldTick+48<=36528&&Neutral();action++){
+                            long remaining=PoolTo7000(port65.MilitaryDev)-port65.MilitaryInvestAccum;
+                            if(remaining<=0)break;
+                            Do(new ChooseMenuItem(1));if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step<=0)return;
+                            int n=(int)Math.Min((long)s.Pending.MaxAmount/s.Pending.Step,(remaining+s.Pending.Step-1)/s.Pending.Step)*s.Pending.Step;
+                            if(n<=0)return;
+                            Do(new CommercialInvest(n));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+                          }
+                          if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+                          Console.WriteLine($"EARLY NW neutral65 invested {t65}->{w.WorldTick}, paid {money65-gold.TreasuryGold}, M{port65.MilitaryDev}, pool{port65.MilitaryInvestAccum}/{PoolTo7000(port65.MilitaryDev)}, shares {EnemyShare(65,w.PlayerForceId)}/{EnemyShare(65,19)}, neutral{Neutral()}");
+                          if(port65.MilitaryInvestAccum<PoolTo7000(port65.MilitaryDev))return;
+                          for(int day=0;day<31&&w.WorldTick<36576&&port65.MilitaryDev<7000&&Neutral()&&s.Pending.Screen==ScreenId.TownSceneView;day++)OneNight65();
+                          Console.WriteLine($"EARLY NW neutral65 settled t{w.WorldTick}, M{port65.MilitaryDev}, tState{s.Pending.Screen}, neutral{Neutral()}");
+                          if(port65.MilitaryDev<7000||!Neutral()||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                          Do(new EnterFacility(2));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)Yes();
+                          if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
+                          Do(new SelectShipyardMenu(3));
+                          for(int q=0;q<4;q++){
+                            Do(new SelectShipSlot(q));Do(new OpenCannonSelect());
+                            if(s.Screen.Remodel?.Cannons.Any(x=>x.CannonId==5)!=true)return;
+                            Do(new SelectCannon(5));Do(new ConfirmRemodel());
+                            while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 99 or 1467)Answer(s.Pending.MsgId==1467);
+                          }
+                          Do(new SelectShipSlot(-1));Do(new SelectShipyardMenu(5));
+                          Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+                          Console.WriteLine($"EARLY NW neutral65 ready t{w.WorldTick}, neutral{Neutral()}, #187 {Have(187)}, {s.Pending.Screen}, ships "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].CannonId}/{w.Ships[q].Durability}/{w.Ships[q].Water}/{w.Ships[q].Food}")));
+                          return;
+                        }
                         if(args.Contains("--early-nw-local19-check")&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0){
                           E88EarlyMarket();
                           if(EnemyShare(65,w.PlayerForceId)<=0||EnemyShare(65,19)<=EnemyMarketFloor(65,19))return;

```
