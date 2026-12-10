# Wooding: pre-Atlantic public Lisbon Hannibal book audit

Core `b9f3ae7` (byte-verified live input); independent early Mediterranean branch with 5 actual proofs plus E223. Reproduce with first-clear pre-Atlantic flags and `--med-65-bypass --lisbon-hannibal-book-audit`. No fourth or later Caribbean action in this run. The opt-in stops at actual Lisbon.

- Lisbon guild at t98963 visibly listed #83/#111/#125. Bought #111 for 10,000, **0 ticks**. Charlie (#21) equipped it in accessory slot 2 with **0 ticks**.
- As navigator Charlie displayed base/effective 167/167 and the book mismatch marker. Existing flagship room 29 was already type 19; moving him there via deck UI showed base/effective **167/191**, mismatch false, still t98963 with no refit. Five true proofs were all conserved. There was no planning option in this actual Lisbon tavern; no bribe was attempted. The plan threshold is 200, not 191. An observed later staffing value of 177 on another replay motivates carrying the book, not assuming it yields a bribe here.
- Log SHA-256: `8fb499a8600b3ef0ca9e46211213dee03c4e142fc68529b827ff558c079aace2`.

Exact isolated audit patch follows. Do not use it as the continuing runner: this audit intentionally changes the assignment only to verify the cabin-scoped bonus and then exits. A continuation should buy/equip only en route and keep the navigator active until a legal planning stop.

```diff
--- a/checks/core-wooding-live-journey/Program.cs
+++ b/checks/core-wooding-live-journey/Program.cs
@@ -1407,6 +1407,87 @@
         WestHop(12,"休達",new[]{(19384,6040)});
         WestHop(11,"里斯本",new[]{(18952,5912),(18952,5800),(19016,5752)});
         Status("Lisbon before repairs");
+        if(args.Contains("--lisbon-hannibal-book-audit"))
+        {
+            var t0=w.WorldTick;var g0=gold.TreasuryGold;
+            Need(fleet.CurrentTownId==11 && s.Pending.Screen==ScreenId.TownSceneView && Five(),"actual same-world outbound Lisbon with five");
+            Do(new EnterFacility(5));
+            Console.WriteLine($"LISBON111 guild t{w.WorldTick}: {s.Pending.Screen}; home {w.Items[111].HomeTownId}; "+string.Join("|",(s.Pending.MenuOptions??[]).Select(q=>$"{q.Index}/{q.Text}/{q.Enabled}")));
+            Need(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(q=>q.Index==0&&q.Enabled)==true,"visible Lisbon guild buy");
+            Do(new SelectGuildMenu(0));
+            Console.WriteLine($"LISBON111 actual goods t{w.WorldTick}: "+string.Join(",",s.Pending.ItemIds??[]));
+            Need(s.Pending.ItemIds?.Contains(111)==true,"#111 in actual sale list, not presumed from data");
+            Do(new SelectItemSlot(111));Do(new ConfirmItemInfo());
+            Console.WriteLine($"LISBON111 public quote {s.Pending.MsgId}: {s.Pending.Text}");Yes();
+            Need(Have(111),"public purchase complete");
+            if(s.Pending.ItemIds is not null)Do(new CancelItemSelect());
+            if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
+            Console.WriteLine($"LISBON111 bought cost {g0-gold.TreasuryGold}; t{t0}->{w.WorldTick}");
+            Need(s.Pending.Screen==ScreenId.TownSceneView,"legal return from guild");
+            Do(new OpenDeck());
+            if(s.Screen.Panel is DeckPanel {Personnel:true})Do(new DeckOp(DeckOpKind.ToggleMode));
+            Do(new DeckOp(DeckOpKind.Roster));
+            Need(s.Screen.Panel is PersonStatusPanel {Roster:not null},"public roster list");
+            var rr=((PersonStatusPanel)s.Screen.Panel!).Roster!;
+            var idx=Enumerable.Range(0,rr.People.Count).Single(i=>rr.People[i].PersonId==21);
+            Do(new PanelOp(PanelOpKind.Select,idx));
+            var before=(PersonStatusPanel)s.Screen.Panel!;
+            Need(before.PersonId==21&&before.CanEquip,"Charlie public equipment page");
+            int itemSlot=Enumerable.Range(2,3).FirstOrDefault(i=>before.ItemNames[i] is null,-1);
+            Need(itemSlot>=0,"free accessory slot, don't remove current equipment");
+            Do(new PanelOp(PanelOpKind.EquipSlot,itemSlot));
+            Need(s.Screen.Panel is EquipListPanel eq&&eq.Items.Any(i=>i.ItemId==111),"public #111 equippable by Charlie");
+            Do(new PanelOp(PanelOpKind.Pick,111));Do(new PanelOp(PanelOpKind.Close));Yes();
+            var after=(PersonStatusPanel)s.Screen.Panel!;
+            Console.WriteLine($"LISBON111 actual equipped Charlie t{t0}->{w.WorldTick} slot {itemSlot} items {string.Join(",",after.Items)}, scheme base {before.BaseAbilities[8]}->{after.BaseAbilities[8]} effective {before.Abilities[8]}->{after.Abilities[8]}, mismatch {after.IsItemMismatch(itemSlot)}, five {Five()}");
+            Need(after.PersonId==21&&after.Items.Contains(111)&&Five(),"genuinely equipped and five remain");
+            Do(new PanelOp(PanelOpKind.Close));
+            if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+            var ff=w.Ships[fleet.ShipInstanceIds[0]];
+            int staffRoom=Array.IndexOf(ff.RoomTypes.ToArray(),(byte)19);
+            Console.WriteLine($"LISBON111 actual room19 {staffRoom}; ship {ff.Name}; empty public-refit candidates "+string.Join("|",Enumerable.Range(0,ff.RoomTypes.Length).Where(i=>ff.RoomTypes[i] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[i]==236).Select(i=>$"{i}:{ff.RoomTypes[i]}")));
+            if(staffRoom<0){
+                int edit=Enumerable.Range(0,ff.RoomTypes.Length).Where(i=>ff.RoomTypes[i] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[i]==236).OrderByDescending(i=>ff.RoomTypes[i]==17).FirstOrDefault(-1);
+                if(edit<0)Environment.Exit(0);
+                Do(new EnterFacility(2));if(s.Pending.Screen!=ScreenId.ShipyardMenu)Environment.Exit(0);
+                Do(new SelectShipyardMenu(3));var er=s.Screen.ShipSelect?.Rows.SingleOrDefault(q=>q.Enabled&&q.Name==ff.Name);
+                if(er is null)Environment.Exit(0);
+                Do(new SelectShipSlot(er.Index));
+                for(int n=0;n<9&&s.Screen.Remodel is {} mr&&mr.Rooms[edit]!=19;n++)Do(new RemodelAction(edit));
+                var qq=s.Screen.Remodel; if(qq is null||qq.Rooms[edit]!=19||qq.Days>2){Environment.Exit(0);return;}
+                Console.WriteLine($"LISBON111 role-check-only public refit cost {qq.Cost} days {qq.Days}");
+                Do(new ConfirmRemodel());if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1467)Yes();
+                if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+                if(s.Pending.Screen==ScreenId.ShipSelectView)Do(new SelectShipSlot(-1));
+                if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+                staffRoom=Array.IndexOf(ff.RoomTypes.ToArray(),(byte)19);
+            }
+            if(staffRoom>=0&&s.Pending.Screen==ScreenId.TownSceneView){
+                Do(new OpenDeck());if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
+                int from=Array.IndexOf(w.FlagshipCabinPersonIds.ToArray(),(byte)21);
+                if(from>=0&&from!=staffRoom&&w.FlagshipCabinPersonIds[staffRoom]==236){
+                    Do(new DeckOp(DeckOpKind.Slot,from));if(s.Screen.Panel is DeckPanel dp&&dp.HeldPersonId==21)Do(new DeckOp(DeckOpKind.Slot,staffRoom));
+                }
+                if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+                Console.WriteLine($"LISBON111 actual staff person {w.FlagshipCabinPersonIds[staffRoom]} at t{w.WorldTick}");
+                if(w.FlagshipCabinPersonIds[staffRoom]==21&&s.Pending.Screen==ScreenId.TownSceneView){
+                    Do(new OpenDeck());
+                    if(s.Screen.Panel is DeckPanel {Personnel:true})Do(new DeckOp(DeckOpKind.ToggleMode));
+                    Do(new DeckOp(DeckOpKind.Roster));
+                    if(s.Screen.Panel is PersonStatusPanel {Roster:{} sr}){
+                        Do(new PanelOp(PanelOpKind.Select,Enumerable.Range(0,sr.People.Count).Single(i=>sr.People[i].PersonId==21)));
+                        var verified=(PersonStatusPanel)s.Screen.Panel!;
+                        Console.WriteLine($"LISBON111 public staff status: person {verified.PersonId}, room {staffRoom}, base/effective {verified.BaseAbilities[8]}/{verified.Abilities[8]}, item mismatch {verified.IsItemMismatch(itemSlot)} t{t0}->{w.WorldTick}");
+                        Do(new PanelOp(PanelOpKind.Close));
+                    }
+                    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+                    Do(new EnterFacility(4));
+                    if(s.Pending.Screen==ScreenId.TavernMenu&&s.Pending.MenuOptions?.Any(q=>q.Index==3&&q.Enabled)==true)Do(new SelectTavernMenu(3));
+                    Console.WriteLine($"LISBON111 public plan screen {s.Pending.Screen}: "+string.Join("|",(s.Pending.MenuOptions??[]).Select(q=>$"{q.Index}/{q.Text}/{q.Enabled}")));
+                }
+            }
+            Environment.Exit(0); // This standalone experiment never leaves Lisbon.
+        }
         Do(new EnterFacility(2));
         while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
         if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));

```
