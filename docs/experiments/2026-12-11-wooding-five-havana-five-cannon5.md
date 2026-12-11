# Wooding: equip five rapid-fire cannon ships at Havana in the current run

Executed Core `8af70637182edd07a910a5ea59325732401331ad`; official `7e14abc5a2fa21e9f72fdf5ca214249500d91509` differs only in audit docs. Single rich game, five true proofs and #187 retained. Log SHA256 `97db6fcccc8d3bb03e6113a428d96f55c907e280ac70dc1cad680a0de49ec112`.

At true Havana, t115249 after repair M1504. Real public military investments hit month changes; MilitaryDev rose to 1880, then 7006 at t116785. Nonexclusive market conversion uses 20 units per band per point; estimate against current band rather than applying the opening development rate to the whole interval. When rival buys up from 2% to 6%, actual commerce restores the floor within one action instead of leaving. Military prep accounts for 543335 net change including city revenues and upkeep, not just quoted investments.

Five real yard quotes and accepts t117073 (day2439.02): flagship 122500, 2 days incl armor; 4 escorts each 121500, 1 day. Mounted cannon5 in all five live slots; flagship now 80 hull condition vs70 before armor. Escort crew20/28/19/30: **not battle-ready**. #19 neutral; no fight and no #18 removal. Next is measured crew/provisioning and separation of one hostile fleet rather than confronting overlapping groups.

Run after Havana floor replay with `--owner-five-havana-arm-init`.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -7938,9 +7938,63 @@
       }
       Console.WriteLine($"FIVE HAVANA first genuine commerce {SqueezeEnemyAtPort(61,18,5)}");
       Report("Havana after market");
+      if(args.Contains("--owner-five-havana-arm-init"))FiveHavanaArm();
     }
 }
 
+void FiveHavanaArm(){
+  if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+  if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=61||(fleet.NavigationFlags&8)!=0||EnemyShare(61,w.PlayerForceId)<95||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return;
+  Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+  if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+  var town=w.Towns[61];uint start=w.WorldTick, cash=gold.TreasuryGold;
+  Console.WriteLine($"FIVE HAVANA arm start t{start}, M{town.MilitaryDev}, pool {town.MilitaryInvestAccum}, ships "+string.Join("|",fleet.ShipInstanceIds.Where(x=>x!=208).Select(x=>$"{x}:{w.Ships[x].Durability}/{w.Ships[x].SailorCount}")));
+  for(int n=0;n<64&&town.MilitaryDev<7000&&gold.DiplomaticStates[19]==0&&EnemyShare(61,w.PlayerForceId)>=74&&s.Pending.Screen==ScreenId.TownSceneView;n++){
+    if(EnemyShare(61,w.PlayerForceId)<95&&EnemyShare(61,18)>EnemyMarketFloor(61,18)){
+      Console.WriteLine($"FIVE HAVANA upkeep at berth {SqueezeEnemyAtPort(61,18,2)}");
+      if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
+      if(s.Pending.Screen!=ScreenId.TownSceneView||EnemyShare(61,w.PlayerForceId)<92)return;
+    }
+    int estimate=0, step=town.ForceShares[0].SharePercent==100?10:20;
+    for(int dev=town.MilitaryDev;dev<7000;){int band=dev/1000+1;int k=Math.Min(7000,band*1000)-dev;estimate+=k*band*step;dev+=k;}
+    if(town.MilitaryInvestAccum>=estimate){
+      Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+      Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+    }else{
+      Do(new EnterFacility(7));
+      if(s.Pending.Screen!=ScreenId.PalaceMenu||s.Pending.MenuOptions?.Any(k=>k.Enabled&&k.Index==1)!=true)return;
+      Do(new ChooseMenuItem(1));if(s.Pending.Kind!=PendingKind.Amount||s.Pending.Step<=0)return;
+      var quote=s.Pending.MaxAmount/s.Pending.Step*s.Pending.Step;
+      var amount=Math.Min(quote,(Math.Max(1,estimate-town.MilitaryInvestAccum)+s.Pending.Step-1)/s.Pending.Step*s.Pending.Step);
+      Do(new CommercialInvest(checked((int)amount)));
+      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+    }
+    Console.WriteLine($"FIVE HAVANA arm t{w.WorldTick}, M{town.MilitaryDev}, pool {town.MilitaryInvestAccum}, spent {(long)cash-gold.TreasuryGold}, wars {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, shares #18 {EnemyShare(61,18)}/{EnemyShare(62,18)}/{EnemyShare(63,18)}/{EnemyShare(64,18)}");
+  }
+  if(town.MilitaryDev<7000||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[19]!=0)return;
+  var ids=fleet.ShipInstanceIds.Where(x=>x!=208).ToArray();
+  Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+  if(s.Pending.Screen!=ScreenId.ShipyardMenu)return;
+  Do(new SelectShipyardMenu(3));
+  for(int k=0;k<ids.Length;k++){
+    Do(new SelectShipSlot(k));if(s.Screen.Remodel is null)return;
+    Do(new OpenCannonSelect());
+    if(s.Screen.Remodel?.Cannons.Any(c=>c.CannonId==5)!=true)return;
+    Do(new SelectCannon(5));
+    if(k==0)Do(new RemodelAction(98));
+    var quote=s.Screen.Remodel;if(quote is null||quote.Rooms.Count(q=>q==9)<(k==0?8:4))return;
+    Console.WriteLine($"FIVE HAVANA actual cannon5 quote slot{k} {quote.Cost}/{quote.Days}");
+    Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+  }
+  if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
+  if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+  Console.WriteLine($"FIVE HAVANA armed t{w.WorldTick}, screen {s.Pending.Screen}, guns "+string.Join("|",ids.Select(k=>$"{k}:{w.Ships[k].CannonId}/{w.Ships[k].Durability}/{w.Ships[k].SailorCount}"))+$", five {ReadyForE88()}, war {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+}
+
 bool E88Retreat41()
 {
    uint start=w.WorldTick;int seen=s.EventScans.Count;

```
