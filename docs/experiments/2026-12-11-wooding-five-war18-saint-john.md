# Wooding: Saint John wartime commerce with five true proofs

Core executed `8af70637182edd07a910a5ea59325732401331ad`, confirmed current official `081e7373870bf2552f8ffbcd1cb60290f0394c56` differs only in CORE_TRIAGE.md. Single fresh rich game, normal actions after initial funds. SHA256 `29ab82b120fcf5a33f3ddb284007dbd162e3a295db37e933f4f061f2ab9c13cc`.

- t108153 true #187/five. One real treated recruitment session at Veracruz allocated 60/43/43/43/43 at t108489 (seven game days including its own confirmations); recruited group pool 523. Havana t108774, true all-fleet repairs before the letter. #18 letter initiated t108822, taken t108870, actual due109398. #19 was and remained neutral.
- Farther northern route reached true Saint John t109453 at war2/0, water940/food939, five proofs and #187. No naval confrontation on this voyage. Four accepted transactions t109501 through t109645 (day 2284.27) reduced #18 share 71→51→31→11→0. Force #18 capital is still Havana #61, so this is not extinction. No E88 or #198.
- Earlier approaches: narrow old route and undercrewed boat intercepted t109136; another run traveled neutral and berthed t109042 but there is no Guild facility at Saint John. Changing both ends at once caused a separate failure before Havana; retain verified original pre-#187 and crew replenishment rather than mixing the results.
- Next: same-game #62 purchase if a genuine stake opens; if otherwise confined to an isolated harbor defense, detect actual #62 under fire and no opposing ships before attempting. Don't claim a fleet defeat or eliminate #18 solely from zero share in Saint John.

Apply to the five-proof scabbard replay and add `--owner-five-letter18 --owner-five-offshore18` (do not set local letter or new Santo-path flags).

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -2748,7 +2748,10 @@
           Riddle(185,"平穩和協調");
           WestHop(62,"聖多明尼加",new[]{(12648,7912),(12488,7928),(12344,8040),(12296,7992),(12296,7976)});
           if(!TruePeace(62))return;
-          WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
+          if(args.Contains("--owner-five-new-santo-path"))
+            Hop(61,"哈瓦那",new[]{(12280,7992),(12280,8024),(12056,8088),(11736,8024),(11688,7976),(11688,7896),(11800,7784),(11800,7720),(11704,7656),(11304,7448),(11016,7384),(10904,7384),(10888,7384),(10872,7400),(10856,7416)},maneuver:true,maxTicks:1900);
+          else
+            WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
           if(!TruePeace(61))return;
           WestHop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)});
           if(!TruePeace(65))return;
@@ -2756,6 +2759,35 @@
           Do(new EnterFacility(11));
           Console.WriteLine($"FIVE NW true scabbard t{w.WorldTick}, E121 {s.PlayedEvents.Contains(121)}, #187 {Have(187)}, E88 {s.PlayedEvents.Contains(88)}, five {Five()}, neutral {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
           Need(s.PlayedEvents.Contains(121)&&Have(187)&&Five(),"five proofs and actual New World scabbard");
+          if(args.Contains("--owner-five-letter18")&&TruePeace(65)){
+            if(args.Contains("--owner-five-offshore18")){
+              var ids=fleet.ShipInstanceIds.Where(k=>k!=208).ToArray();
+              if(ids.Length!=5)return;
+              var required=new[]{60,43,43,43,43};
+              Do(new EnterFacility(4));
+              if(s.Pending.Screen!=ScreenId.TavernMenu)return;
+              Do(new SelectTavernMenu(1));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+              for(int r=0;r<4&&s.Pending.Screen==ScreenId.TavernMenu&&ids.Sum(k=>w.Ships[k].SailorCount)<232;r++){
+                Do(new SelectTavernMenu(2));
+                for(int j=0;j<12&&s.Pending.Kind==PendingKind.YesNo;j++)Answer(s.Pending.MsgId!=99&&j<7);
+                if(s.Screen.CrewAlloc is not {} ca||ca.Rows.Count!=5)return;
+                int remaining=ca.Target;
+                var plan=required.Select(n=>{int v=Math.Min(n,remaining);remaining-=v;return v;}).ToArray();
+                foreach(var x in ca.StepsTo(plan))Do(x);
+                Do(new ConfirmCrewAlloc());while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);
+                Console.WriteLine($"FIVE 18 recruit t{w.WorldTick}, round {r+1}, pool {ca.Target}, allocated "+string.Join("/",ids.Select(k=>w.Ships[k].SailorCount)));
+              }
+              if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+              if(!TruePeace(65)||ids.Sum(k=>w.Ships[k].SailorCount)<232)return;
+            }
+            WestHop(61,"哈瓦那",new[]{(9320,7816),(9464,7752),(10824,7400),(10840,7400),(10856,7416)});
+            if(TruePeace(61)&&args.Contains("--owner-five-letter-local")){
+              earlyE88SafeSail=true;
+              try{Hop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12656,7920),(12664,7928)},maneuver:true,maxTicks:2200);}
+              finally{earlyE88SafeSail=false;}
+              if(TruePeace(63))E88EarlyDeclare18();
+            }else if(TruePeace(61))E88EarlyDeclare18();
+          }
           return;
         }
         if(args.Contains("--veracruz-only"))return;
@@ -5007,9 +5039,11 @@
 }
 void E88EarlyDeclare18()
 {
-    if(s.Pending.Screen!=ScreenId.TownSceneView||fleet.CurrentTownId!=63||gold.DiplomaticStates[18]!=0)return;
-    Hop(61,"哈瓦那",new[]{(12648,7912),(11448,7400),(10872,7400),(10840,7400),(10856,7416)},maneuver:true,maxTicks:3000);
-    Need(fleet.CurrentTownId==61&&(fleet.NavigationFlags&8)==0,"Havana neutral letter berth");
+    bool alreadyInHavana=args.Contains("--owner-five-letter18")&&fleet.CurrentTownId==61&&ReadyForE88()&&gold.DiplomaticStates[19]==0;
+    if(s.Pending.Screen!=ScreenId.TownSceneView||(!alreadyInHavana&&fleet.CurrentTownId!=63)||gold.DiplomaticStates[18]!=0)return;
+    bool alreadyInSaintJohn=args.Contains("--owner-five-letter-local")&&fleet.CurrentTownId==63&&(fleet.NavigationFlags&8)==0&&ReadyForE88()&&gold.DiplomaticStates[19]==0;
+    if(!alreadyInHavana&&!alreadyInSaintJohn)Hop(61,"哈瓦那",new[]{(12648,7912),(11448,7400),(10872,7400),(10840,7400),(10856,7416)},maneuver:true,maxTicks:3000);
+    Need((fleet.CurrentTownId==61||alreadyInSaintJohn)&&(fleet.NavigationFlags&8)==0,"neutral letter berth");
     int room=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
     if(room<0)return;
     if(w.FlagshipCabinPersonIds[room]==236){
@@ -5020,6 +5054,14 @@
       }
       if(s.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView)Do(new DeckOp(DeckOpKind.Leave));
     }
+    if(args.Contains("--owner-five-offshore18")){
+      var ids=fleet.ShipInstanceIds.Where(k=>k!=208).ToArray();
+      Console.WriteLine("FIVE 18 readiness t"+w.WorldTick+" "+string.Join("|",ids.Select(k=>$"{k}:{w.Ships[k].Durability}/{w.Ships[k].SailorCount}/{w.Ships[k].Water}/{w.Ships[k].Food}")));
+      if(ids.Length<5||ids.Sum(k=>w.Ships[k].SailorCount)<200)return;
+      Do(new EnterFacility(2));while(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId is 947 or 99)Answer(s.Pending.MsgId==947);
+      if(s.Pending.Screen==ScreenId.ShipyardMenu)Do(new SelectShipyardMenu(5));
+      if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+    }
     uint sent=w.WorldTick;
     Do(new EnterFacility(5));
     if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
@@ -5037,13 +5079,21 @@
     Console.WriteLine($"EARLY E88 letter #18 t{sent}->{w.WorldTick}, due {due}, war {gold.DiplomaticStates[18]}, other rival {gold.DiplomaticStates[19]}, screen {s.Pending.Screen}");
     if(due==0||s.Pending.Screen!=ScreenId.TownSceneView)return;
     neutralSaintJohnStage=true;earlyE88SafeSail=true;
-    try{Hop(63,"聖約翰",new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12664,7928)},maneuver:true,maxTicks:2200);}
+    try{
+      if(!alreadyInSaintJohn)
+        Hop(63,"聖約翰",args.Contains("--owner-five-offshore18")
+          ? new[]{(10864,7408),(10872,7400),(11080,7240),(11144,7160),(12568,7176),(12744,7848),(12696,7912),(12664,7928)}
+          : new[]{(10864,7408),(10872,7400),(11448,7400),(12648,7912),(12664,7928)},maneuver:true,maxTicks:2200);
+    }
     finally{neutralSaintJohnStage=false;earlyE88SafeSail=false;}
     Console.WriteLine($"EARLY E88 after letter sail t{w.WorldTick}: #18 war {gold.DiplomaticStates[18]}, #19 {gold.DiplomaticStates[19]}, screen {s.Pending.Screen}, berth {fleet.CurrentTownId}/{fleet.NavigationFlags}, ours at #63 {EnemyShare(63,w.PlayerForceId)}, foe {EnemyShare(63,18)}");
+    if(args.Contains("--owner-five-offshore18")){
+      Console.WriteLine($"FIVE 18 live at {fleet.PosX}/{fleet.PosY}; underfire {w.UnderFireTownId} actual "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(k=>k.Side is 2 or 3).Select(k=>$"{k.FleetId}:{k.Durability}/{k.SailorCount}")??[]));
+    }
     if(fleet.CurrentTownId!=63||(fleet.NavigationFlags&8)!=0||s.Pending.Screen!=ScreenId.TownSceneView)return;
     if(gold.DiplomaticStates[18]!=2){
        Do(new EnterFacility(8));
-       for(int j=0;j<4&&gold.DiplomaticStates[18]!=2&&s.Pending.Screen==ScreenId.InnMenu;j++){
+       for(int j=0;j<(alreadyInSaintJohn||args.Contains("--owner-five-offshore18")?14:4)&&gold.DiplomaticStates[18]!=2&&s.Pending.Screen==ScreenId.InnMenu;j++){
          Do(new SelectInnMenu(0));
          if(s.Pending.Kind==PendingKind.YesNo&&!s.Pending.Text!.Contains("停戰"))Answer(s.Pending.MsgId!=99);
          if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==99)Answer(false);
```
