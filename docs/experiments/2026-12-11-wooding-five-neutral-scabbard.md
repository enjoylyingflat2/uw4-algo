# Wooding — five true proofs plus early New World scabbard

- Core `8af70637182edd07a910a5ea59325732401331ad`: five runtime files changed from `a517ef5534915aca950805b555971e378abab9f0`; fetched and Git blob verified separately, then rebuilt Data/Core/Bot/runner. No Core edits. Single fresh rich-money run (one initial treasury adjustment only); no lookahead or copied state. Replay log SHA-256 `3e2c9db02a8087fb9401e48cb780b83b649f43d65658c0b06d4901b216f67f15`.
- Five proofs #192/#193/#194/#196/#197 confirmed. Veracruz E97 t103693; E181 t103693, Porto Velho E183 t104202, Saint John E185 t104602, Veracruz E187 and actual E121/#187 t108153 (day 2253.1875). Both rivals 0/0; E88 false. Source/chart correction for first failed leg: bypass Puerto Rico on its west side rather than direct through the 86 blocked pixels. Real #67→#63 took 400 ticks; W1002/F1006 at berth.
- Same milestone on older rich replay: t132202, so this route reaches #187 24049 ticks / 501.02 game days earlier. It is still the scabbard, not #198, and is not a new finish. The subsequent Santo→Havana leg lasted 2329 ticks and crew display fell 232→56; reassess readiness before the hostile phase. Next: declare only #18 at a true Havana berth, clear owned St John with live commerce after war becomes active, seek real local vacancies for the other ports, keep #19 neutral.

`--owner-pair-africa-med --owner-pair-med-ready --owner-pair-med-battle --owner-pair-med-direct-tunis --owner-pair-med-north --north-map --north-proof --north-after-three --owner-pair-north-denmark --owner-pair-north-bristol --owner-five-bristol-atlantic --owner-five-havana-cayenne --owner-five-cayenne-openreturn --owner-five-neutral-scabbard` via the existing east→Africa replay runner. Patch applies after the Cayenne→E97 replay.

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -2726,6 +2726,38 @@
             Need(gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&!s.PlayedEvents.Contains(88),"kept New World neutral");
             Console.WriteLine($"EARLY E97 at t{w.WorldTick}, delta from standard t121994 = {(long)w.WorldTick-121994} ticks; five and E223 {Five()}/{s.PlayedEvents.Contains(223)}");
         }
+        if(args.Contains("--owner-five-neutral-scabbard")){
+          bool TruePeace(int id)=>fleet.CurrentTownId==id&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView&&gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==0&&Five();
+          void Riddle(int evt,string? exact){
+            Do(new EnterFacility(4));
+            if(s.Pending.Screen==ScreenId.EventChoiceMenu&&exact!=null){
+              var answer=s.Pending.MenuOptions!.Single(z=>z.Enabled&&z.Text==exact);
+              Do(new ChooseMenuItem(answer.Index));
+            }
+            if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+            Need(s.PlayedEvents.Contains(evt),$"genuine peaceful E{evt}");
+            Console.WriteLine($"FIVE NW real riddle E{evt}, t{w.WorldTick}, harbor {fleet.CurrentTownId}, answer {exact}");
+          }
+          if(!TruePeace(65))return;
+          Riddle(181,null);
+          Hop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)},maneuver:true,maxTicks:2450);
+          if(!TruePeace(67))return;
+          Riddle(183,"山上小屋的屋簷");
+          Hop(63,"聖約翰",new[]{(11128,8936),(12448,8008),(12448,7896),(12600,7880),(12648,7912),(12664,7928)},maneuver:true,maxTicks:2450);
+          if(!TruePeace(63))return;
+          Riddle(185,"平穩和協調");
+          WestHop(62,"聖多明尼加",new[]{(12648,7912),(12488,7928),(12344,8040),(12296,7992),(12296,7976)});
+          if(!TruePeace(62))return;
+          WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
+          if(!TruePeace(61))return;
+          WestHop(65,"委拉克路斯",new[]{(10840,7400),(9464,7752),(9320,7816),(9304,7832)});
+          if(!TruePeace(65))return;
+          Riddle(187,"朋友");Need(Have(173),"actual riddle key #173");
+          Do(new EnterFacility(11));
+          Console.WriteLine($"FIVE NW true scabbard t{w.WorldTick}, E121 {s.PlayedEvents.Contains(121)}, #187 {Have(187)}, E88 {s.PlayedEvents.Contains(88)}, five {Five()}, neutral {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+          Need(s.PlayedEvents.Contains(121)&&Have(187)&&Five(),"five proofs and actual New World scabbard");
+          return;
+        }
         if(args.Contains("--veracruz-only"))return;
         TavernStory(181);
         WestHop(67,"波多韋羅",new[]{(9320,7816),(10248,7544),(10472,7672),(11096,8936),(11112,8952)}); TavernStory(183);
```
