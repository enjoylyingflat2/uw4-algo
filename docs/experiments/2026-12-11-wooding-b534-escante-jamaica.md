# Wooding: clear Jamaica after #18 is gone

Actual runtime `42d3b840f3c9de567bf6098d437596cac9909a08`; official `1ce5fa7bfc56617c89e32791fdd52a30a3f59792` equivalent runtime, docs-only delta. Single real rich game, full replay hash `5f4cf38770af52fd5f4980c2ba3014c31dbbb785583cc6fa515bf65cf7357215`.

- True #18 extinct t121498. Earlier independent neutral attempts from Santo and Veracruz left #65 fully held by #19. Starting the declaration at full Veracruz twice led to #23 before a Jamaica berth. The east alternate's separate log explicitly recorded **Wooding scripted E29**, commander54, not normal declaration; diplomacy still neutral at that contact. Neither is a win.
- Instead use actual Havana arrival t122691, send public Guild #19 letter t122739 due123171; true Jamaica t123225 already war2, no battle while sailing, neutral letter interval overlapped travel. #64 actual shares ours44/#19 56. Three legal market transactions t123273/123321/123369 reduced foe56→36→16→0, ours100. Five true proofs + #187 intact. #19 owns other ports and remains alive. E29 not used on this branch.
- Next verify a real capital/outer opening while guards sample enemy fleets. No #198/E88 yet. Reproduce by adding `--owner-b534-neutral-veracruz --owner-b534-havana-escante` to the true #18 dissolution run.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -5805,6 +5805,7 @@
     bool gone=w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
     var holdings=w.Towns.Select((_,k)=>k).Where(k=>EnemyShare(k,18)>0).Select(k=>$"{k}:{EnemyShare(k,18)}").ToArray();
     Console.WriteLine($"FIVE AFTER41 final18 t{w.WorldTick}, pending {pending}, gone {gone}, capital {w.Forces[18].CapitalTownId}, holdings "+string.Join("|",holdings)+$" #19 neutral {gold.DiplomaticStates[19]==0}");
+    if(gone&&args.Contains("--owner-b534-neutral-veracruz")){FiveNeutralVeracruz();break;}
     if(!pending||gone||holdings.Any(x=>!x.StartsWith("61:")))break;
     Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
     Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
@@ -5813,6 +5814,119 @@
   }
 }
 
+void FiveNeutralVeracruz()
+{
+  bool Gone()=>w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
+  bool Valid()=>Gone()&&ReadyForE88()&&gold.DiplomaticStates[19]==0;
+  bool Berth(int k)=>fleet.CurrentTownId==k&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+  int Total(int k)=>w.Towns[k].ForceShares.Where(z=>z.ForceId!=26).Sum(z=>(int)z.SharePercent);
+  void Read(string label)=>Console.WriteLine($"FIVE NEUTRAL VERA {label} t{w.WorldTick}, {s.Pending.Screen}, dock {fleet.CurrentTownId}/{fleet.NavigationFlags}, #18 gone {Gone()}, #19 war {gold.DiplomaticStates[19]}, main {fleet.PosX}/{fleet.PosY}; "+string.Join("|",new[]{64,65,66,67,68,70}.Select(k=>$"{k}:{Total(k)}/{EnemyShare(k,19)}/{EnemyShare(k,w.PlayerForceId)}")));
+  if(!Valid()||!Berth(62))return;
+  Read("start");
+  var rumor=false;
+  if(Total(65)==100&&(w.Towns[65].TownFlags&3)==3&&EnemyShare(65,19)>0)rumor=FiveSantoRumor(62,65,8,19);
+  Read("remains neutral after rumor attempt "+rumor);
+  if(!Valid()||!Berth(62))return;
+  earlyE88SafeSail=true;
+  try{
+    Hop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)},maneuver:true,maxTicks:2500);
+    if(Valid()&&Berth(61)&&args.Contains("--owner-b534-havana-escante")){FiveEscanteJamaica(61);return;}
+    if(Valid()&&Berth(61))Hop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)},maneuver:true,maxTicks:2200);
+  }catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+  finally{earlyE88SafeSail=false;}
+  Read("arrive");
+  if(!Valid()||!Berth(65))return;
+  for(int n=0;n<14&&Valid()&&Berth(65)&&Total(65)>=100;n++){
+    if(!w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==19&&k.TargetTownId==65))break;
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
+  Read("settled");
+  if(Valid()&&Berth(65)&&EnemyShare(64,w.PlayerForceId)>0&&args.Contains("--owner-b534-escante-letter")){FiveEscanteJamaica();return;}
+  if(Valid()&&Berth(65)&&Total(65)>=100&&args.Contains("--owner-b534-vera-local")){
+    for(int j=0;j<2&&Valid()&&Berth(65)&&Total(65)>=100;j++)if(!FiveSantoRumor(65,65,8,19))break;
+    for(int j=0;j<14&&Valid()&&Berth(65)&&Total(65)>=100;j++){
+      if(!w.SchemeSlots.Any(k=>k.Kind==8&&k.ForceA==w.PlayerForceId&&k.ForceB==19&&k.TargetTownId==65))break;
+      Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+      Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+      if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+      if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+      Read("local plan check");
+    }
+  }
+  if(!Valid()||!Berth(65)||Total(65)>=100)return;
+  Do(new EnterFacility(7));
+  if(s.Pending.Screen==ScreenId.PalaceMenu&&s.Pending.MenuOptions?.Any(k=>k.Index==0&&k.Enabled)==true){
+    Do(new ChooseMenuItem(0));
+    if(s.Pending.Kind==PendingKind.Amount)Do(new CommercialInvest(s.Pending.MaxAmount));
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+  }
+  if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
+  Read("actual neutral contract");
+}
+
+void FiveEscanteJamaica(int source=65)
+{
+  bool Gone()=>w.Forces[18].CapitalTownId==98&&!w.Towns.Select((_,k)=>k).Any(k=>EnemyShare(k,18)>0)&&!w.Fleets.Any(f=>f.CommanderPersonId<w.Persons.Length&&w.Persons[f.CommanderPersonId].ForceId==18&&(f.NavigationFlags&1)==0);
+  bool At(int p)=>fleet.CurrentTownId==p&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView;
+  bool Scope()=>Gone()&&ReadyForE88()&&EnemyShare(64,w.PlayerForceId)>0;
+  void Sample(string label)=>Console.WriteLine($"FIVE ESCANTE {label} t{w.WorldTick}, war{gold.DiplomaticStates[19]}, dock {fleet.CurrentTownId}/{fleet.NavigationFlags}/{s.Pending.Screen}, #64 {EnemyShare(64,w.PlayerForceId)}/{EnemyShare(64,19)}, cap{w.Forces[19].CapitalTownId}, #18 gone {Gone()}, five{ReadyForE88()}; "+string.Join("|",w.Fleets.Select((f,k)=>(f,k)).Where(z=>(z.f.NavigationFlags&1)==0&&z.f.CommanderPersonId<w.Persons.Length&&w.Persons[z.f.CommanderPersonId].ForceId==19).Select(z=>$"{z.k}@{z.f.PosX}/{z.f.PosY}/{z.f.NavigationFlags}/m{z.f.ActionOrderMode}->{z.f.ActionTargetTownId}")));
+  if(!Scope()||!At(source)||gold.DiplomaticStates[19]!=0)return;
+  var flag=w.Ships[fleet.ShipInstanceIds[0]];int dp=Array.IndexOf(flag.RoomTypes.ToArray(),(byte)6);
+  if(dp<0)return;
+  if(w.FlagshipCabinPersonIds[dp]==236){
+    Do(new OpenDeck());if(s.Screen.Panel is DeckPanel {Personnel:false})Do(new DeckOp(DeckOpKind.ToggleMode));
+    Do(new DeckOp(DeckOpKind.Slot,dp));
+    if(s.Screen.Panel is not RecommendPanel c)return;
+    int selected=Enumerable.Range(0,c.Candidates.Count).Where(k=>c.Candidates[k].PersonId!=w.ProtagonistId).OrderByDescending(k=>c.Candidates[k].Value).FirstOrDefault(-1);
+    if(selected<0)return;
+    Do(new PanelOp(PanelOpKind.Pick,selected));
+    if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
+  }
+  if(!At(source))return;
+  Do(new EnterFacility(5));
+  if(s.Pending.Screen!=ScreenId.GuildMenu||s.Pending.MenuOptions?.Any(k=>k.Index==2&&k.Enabled)!=true)return;
+  Do(new SelectGuildMenu(2));
+  if(s.Pending.Screen!=ScreenId.LetterMenu||s.Pending.MenuOptions?.Any(k=>k.Index==4&&k.Enabled)!=true)return;
+  Do(new ChooseMenuItem(4));
+  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel opts||!opts.Ids.Contains(19))return;
+  Do(new ChooseMenuItem(Array.IndexOf(opts.Ids.ToArray(),19)));
+  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("埃斯康特")!=true)return;
+  Yes();
+  if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
+  if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
+  if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+  var due=w.SchemeSlots.Where(k=>k.Kind==4&&k.ForceA==w.PlayerForceId&&k.ForceB==19).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
+  Sample($"actual letter due {due}");
+  if(due==0||!Scope()||!At(source)||gold.DiplomaticStates[19]!=0)return;
+  var before=s.PlayedEvents.ToHashSet();int scans=s.EventScans.Count;
+  earlyE88SafeSail=true;
+  bool ring=args.Contains("--owner-b534-jamaica-east-ring");
+  try{Hop(64,"牙買加",source==61
+    ?new[]{(10840,7400),(10848,7360),(10520,7360),(10512,7640),(10888,7896),(11336,8072),(11464,8040),(11480,8024)}:ring
+    ?new[]{(9320,7816),(9464,7752),(10040,7544),(10168,7528),(10696,7624),(10984,7640),(11280,7856),(11648,7856),(11648,8056),(11512,8056),(11480,8024)}
+    :new[]{(9320,7816),(9464,7752),(10040,7544),(10168,7528),(10696,7624),(11432,8104),(11480,8024)},maneuver:true,maxTicks:1900);}
+  catch(InvalidOperationException ex)when(ex.Message.Contains("no arrival")||ex.Message.Contains("cannot continue")){Console.WriteLine(ex.Message);}
+  finally{earlyE88SafeSail=false;}
+  Sample("actual Jamaica approach");
+  if(!At(64)||!Scope()){
+    Console.WriteLine($"FIVE ESCANTE approach contact t{w.WorldTick}, position {fleet.PosX}/{fleet.PosY}, underfire {w.UnderFireTownId}, roster "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>$"{k.FleetId}/{k.Durability}/{k.SailorCount}")??[])+
+      "; added events "+string.Join("/",s.PlayedEvents.Where(k=>!before.Contains(k)))+"; scans "+string.Join("|",s.EventScans.Skip(scans).TakeLast(8).Select(k=>$"{k.Kind}:{k.W2}/{k.W3}"))+"; dialogue "+string.Join("|",s.DialogLog.TakeLast(8).Select(k=>k.Text)));
+    return;
+  }
+  for(int n=0;n<14&&Scope()&&At(64)&&gold.DiplomaticStates[19]==0&&w.WorldTick<=due+48;n++){
+    Do(new EnterFacility(8));if(s.Pending.Screen!=ScreenId.InnMenu)return;
+    Do(new SelectInnMenu(0));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==1387)Yes();
+    if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
+    if(s.Pending.Screen==ScreenId.InnMenu)Do(new SelectInnMenu(2));
+  }
+  if(!Scope()||!At(64)||gold.DiplomaticStates[19]!=2)return;
+  var answer=SqueezeEnemyAtPort(64,19,5);
+  Sample($"actual market #64 {answer}");
+}
+
 void FiveAfter41Santo()
 {
     bool Scope()=>ReadyForE88()&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&(w.Fleets[41].NavigationFlags&1)!=0;
@@ -7835,9 +7949,9 @@
     Need(w.WorldTick==t&&gold.TreasuryGold==money&&gold.DiplomaticStates[18]==2&&gold.DiplomaticStates[19]==0&&EnemyShare(62,w.PlayerForceId)==100,"reversible Santo peek no purchase/departure");
 }
 
-bool FiveSantoRumor(int source=63,int target=62,int kind=8)
+bool FiveSantoRumor(int source=63,int target=62,int kind=8,int foe=18)
 {
-  if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||gold.DiplomaticStates[18]!=2||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
+  if(fleet.CurrentTownId!=source||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView||(foe==18?gold.DiplomaticStates[18]!=2:gold.DiplomaticStates[foe]!=0)||gold.DiplomaticStates[19]!=0||!ReadyForE88())return false;
   var ship=w.Ships[fleet.ShipInstanceIds[0]];int room=Array.IndexOf(ship.RoomTypes.ToArray(),(byte)19);
   if(room<0){
     int edit=Enumerable.Range(0,ship.RoomTypes.Length).Where(k=>ship.RoomTypes[k] is 14 or 15 or 16 or 17 or 20&&w.FlagshipCabinPersonIds[k]==236).OrderByDescending(k=>ship.RoomTypes[k]==17).ThenByDescending(k=>ship.RoomTypes[k]).FirstOrDefault(-1);
@@ -7875,9 +7989,9 @@
     var cal=Uw4.Core.Time.Calendar.At(w.WorldTick);
     var here=w.Towns[source];
     long threshold=(here.EconomyDev+here.MilitaryDev+source*7+47*(w.WorldTick/(48*365)+cal.MonthIndex+cal.DayInMonth))%600;
-    var leader=w.Forces[18].LeaderPersonId;
+    var leader=w.Forces[foe].LeaderPersonId;
     int mark=leader<w.Persons.Length?w.Persons[leader].TalkMark:-1;
-    Console.WriteLine($"FIVE SANTO rumor gate t{w.WorldTick}, threshold {threshold}, strategist {cab.GetRoleStat(2,8,0)}, E/M {here.EconomyDev}/{here.MilitaryDev}, #18 leader {leader} talk {mark}");
+    Console.WriteLine($"FIVE SANTO rumor gate t{w.WorldTick}, threshold {threshold}, strategist {cab.GetRoleStat(2,8,0)}, E/M {here.EconomyDev}/{here.MilitaryDev}, #{foe} leader {leader} talk {mark}");
     if(mark<1)return false;
     Do(new EnterFacility(4));
     if(s.Pending.Screen!=ScreenId.TavernMenu)return false;
@@ -7896,14 +8010,14 @@
   Do(new SelectTavernMenu(3));
   if(s.Pending.Screen!=ScreenId.PlanMenu||s.Pending.MenuOptions?.Any(k=>k.Index==kind&&k.Enabled)!=true)return false;
   Do(new ChooseMenuItem(kind));
-  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel rival||!rival.Ids.Contains(18))return false;
-  Do(new ChooseMenuItem(Array.IndexOf(rival.Ids.ToArray(),18)));
+  if(s.Pending.Screen!=ScreenId.SelectForceView||s.Screen.Panel is not SelectListPanel rival||!rival.Ids.Contains(foe))return false;
+  Do(new ChooseMenuItem(Array.IndexOf(rival.Ids.ToArray(),foe)));
   if(s.Pending.Screen!=ScreenId.SelectTownView||s.Screen.Panel is not SelectListPanel towns||!towns.Ids.Contains(target))return false;
   Do(new ChooseMenuItem(Array.IndexOf(towns.Ids.ToArray(),target)));
-  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains("瑪爾德納德")!=true)return false;
+  if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.Text?.Contains(foe==18?"瑪爾德納德":"埃斯康特")!=true)return false;
   Yes();
-  var due=w.SchemeSlots.Where(k=>k.Kind==kind&&k.ForceA==w.PlayerForceId&&k.ForceB==18&&k.TargetTownId==target).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
-  Console.WriteLine($"FIVE SANTO rumor public #18/#{target} kind {kind} t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
+  var due=w.SchemeSlots.Where(k=>k.Kind==kind&&k.ForceA==w.PlayerForceId&&k.ForceB==foe&&k.TargetTownId==target).Select(k=>k.ExpireTick).DefaultIfEmpty().Min();
+  Console.WriteLine($"FIVE SANTO rumor public #{foe}/#{target} kind {kind} t{w.WorldTick} due {due}, screen {s.Pending.Screen}");
   if(s.Pending.Screen==ScreenId.PlanMenu){int leave=s.Pending.MenuOptions?.FirstOrDefault(k=>k.Enabled&&k.Text.Contains("取消"))?.Index??-1;if(leave>=0)Do(new ChooseMenuItem(leave));}
   if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
   return due>0;

```
