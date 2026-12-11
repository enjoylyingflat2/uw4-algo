# 伍丁新大陸：把宣戰送件與航程重疊，美利達真清股

承接[中立美利達證據](https://github.com/enjoylyingflat2/uw4-algo/commit/e0fecda43528ffa7e3dc782b9b20733895696380)。本次官方 `b997053530dcf8944bb8fbad6c872a781efe5ce9`，執行 `a517ef5534915aca950805b555971e378abab9f0`，差異僅審計文件。Log SHA256 `a96bb1c7ca5459e5449b7cc46d8251759fad991e357e7d5d57689315650fc199`。

- t36735–36783 在委拉克路斯公會真寄目標 #19，送達時間 t37263；由四門 #5 艦隊在仍中立時出航，t36928 真泊美利達，t36976 簽1%。
- t37312 真轉為 #18 中立／#19 交戰。五次商投 t37552 把美利達 #19 從83% 真降為0，期間沒有新海戰。#19 首都仍在，不是解散。
- 牙買加 #64 仍無空股、我方0。先前中立直航載入海戰，原因未證明；不再重複同路。下一步找能合法開空股的港防、戰時計謀或戰果，保留真實持股。

原命令附加 `--early-nw-neutral-letter19`。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1225,6 +1225,49 @@
                           Do(new SelectShipSlot(-1));Do(new SelectShipyardMenu(5));
                           Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
                           Console.WriteLine($"EARLY NW neutral65 ready t{w.WorldTick}, neutral{Neutral()}, #187 {Have(187)}, {s.Pending.Screen}, ships "+string.Join("|",fleet.ShipInstanceIds.Where(q=>q<100).Select(q=>$"{w.Ships[q].CannonId}/{w.Ships[q].Durability}/{w.Ships[q].Water}/{w.Ships[q].Food}")));
+                          uint etaNeutral=0;
+                          if(args.Contains("--early-nw-neutral-letter19")&&s.Pending.Screen==ScreenId.PierMenu&&Neutral()){
+                          Do(new SelectPierMenu(3));if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+                          int diplomacyRoom=Array.IndexOf(w.Ships[fleet.ShipInstanceIds[0]].RoomTypes.ToArray(),(byte)6);
+                          if(diplomacyRoom<0)return;
+                          if(w.FlagshipCabinPersonIds[diplomacyRoom]==236){
+                            Do(new OpenDeck());Do(new DeckOp(DeckOpKind.Slot,diplomacyRoom));
+                            if(s.Screen.Panel is RecommendPanel recDip){
+                              var cv=recDip.Candidates.Select((z,i)=>(z,i)).Where(x=>x.z.Value>=100&&x.z.PersonId!=w.ProtagonistId&&!w.FlagshipCabinPersonIds.Any(v=>v==x.z.PersonId)).OrderByDescending(x=>x.z.Value).ToArray();
+                              Console.WriteLine("EARLY NW live unassigned diplomats "+string.Join("|",cv.Select(x=>$"{x.z.PersonId}/{x.z.Value}")));
+                              if(cv.Length!=0)Do(new PanelOp(PanelOpKind.Pick,cv[0].i));
+                            }
+                            if(s.Pending.Screen is ScreenId.DeckPersonnelView or ScreenId.DeckView)Do(new DeckOp(DeckOpKind.Leave));
+                          }
+                          Console.WriteLine($"EARLY NW proper officer {w.FlagshipCabinPersonIds[diplomacyRoom]}; known19 {w.Persons[54].TalkMark}, known18 {w.Persons[53].TalkMark}");
+                          if(w.FlagshipCabinPersonIds[diplomacyRoom]==236||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                          if(w.Persons[54].TalkMark<1){
+                             Do(new EnterFacility(4));
+                             if(s.Pending.Screen==ScreenId.TavernMenu){
+                               var tell=s.Pending.MenuOptions?.FirstOrDefault(x=>x.Enabled&&(x.Text.Contains("打聽")||x.Text.Contains("傳聞")||x.Text.Contains("情報")));
+                               if(tell!=null){Do(new SelectTavernMenu(tell.Index));if(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId!=99);}
+                               if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
+                             }
+                          }
+                          if(s.Pending.Screen!=ScreenId.TownSceneView)return;
+                          uint sentFrom=w.WorldTick;Do(new EnterFacility(5));
+                          if(s.Pending.Screen==ScreenId.GuildMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==2&&x.Enabled)==true)Do(new SelectGuildMenu(2));
+                          if(s.Pending.Screen==ScreenId.LetterMenu&&s.Pending.MenuOptions?.Any(x=>x.Index==4&&x.Enabled)==true){
+                            Do(new ChooseMenuItem(4));
+                            if(s.Pending.Screen==ScreenId.SelectForceView&&s.Screen.Panel is SelectListPanel roster){
+                              Console.WriteLine("EARLY NW live war recipients "+string.Join("/",roster.Ids));
+                              int at=Array.IndexOf(roster.Ids.ToArray(),19);
+                              if(at<0)return;
+                              Do(new ChooseMenuItem(at));if(s.Pending.Kind==PendingKind.YesNo)Yes();
+                            }
+                          }
+                          if(s.Pending.Screen==ScreenId.LetterMenu)Do(new ChooseMenuItem(6));
+                          if(s.Pending.Screen==ScreenId.GuildMenu)Do(new SelectGuildMenu(5));
+                          etaNeutral=w.SchemeSlots.Where(x=>x.Kind==4&&x.ForceA==w.PlayerForceId&&x.ForceB==19).Select(x=>x.ExpireTick).DefaultIfEmpty().Min();
+                          Console.WriteLine($"EARLY NW live #19 letter sentFrom {sentFrom}, t{w.WorldTick}, due {etaNeutral}, relation {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+                          if(etaNeutral==0||s.Pending.Screen!=ScreenId.TownSceneView)return;
+                          Do(new EnterFacility(3));while(s.Pending.Kind==PendingKind.YesNo)Answer(s.Pending.MsgId==54);
+                          }
                           if(args.Contains("--early-nw-neutral-heavy-merida")&&s.Pending.Screen==ScreenId.PierMenu&&Neutral()){
                             Hop(66,"美利達",new[]{(9320,7816),(9464,7752),(10088,7592),(10072,7608)},maneuver:true,fromPier:true,maxTicks:1550);
                             Console.WriteLine($"EARLY NW neutral heavy new Merida actual {fleet.CurrentTownId==66&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView} t{w.WorldTick}, neutral{Neutral()}, {s.Pending.Screen}, xyz{fleet.PosX}/{fleet.PosY}, loaded "+string.Join("|",s.Screen.NavalBattle?.Ships.Where(x=>x.Side!=0).Select(x=>$"{x.FleetId}/{w.Fleets[x.FleetId].CommanderPersonId}")??[]));
@@ -1238,6 +1281,17 @@
                                 if(s.Pending.Screen==ScreenId.PalaceMenu)Do(new ChooseMenuItem(7));
                               }
                               Console.WriteLine($"EARLY NW heavy Merida public own {EnemyShare(66,w.PlayerForceId)}, known free at entry {buy}, t{w.WorldTick}, relations{gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}");
+                              if(etaNeutral!=0&&EnemyShare(66,w.PlayerForceId)>0&&s.Pending.Screen==ScreenId.TownSceneView){
+                                for(int night=0;night<18&&Neutral()&&w.WorldTick<=etaNeutral+72;night++)OneNight65();
+                                Console.WriteLine($"EARLY NW heavy Merida post-letter t{w.WorldTick}, eta {etaNeutral}, two wars {gold.DiplomaticStates[18]}/{gold.DiplomaticStates[19]}, screen {s.Pending.Screen}");
+                                if(gold.DiplomaticStates[18]==0&&gold.DiplomaticStates[19]==2&&s.Pending.Screen==ScreenId.TownSceneView){
+                                  var squeeze66=SqueezeEnemyAtPort(66,19,5);
+                                  Console.WriteLine($"EARLY NW heavy Merida war market {squeeze66}, t{w.WorldTick}, player#64 {EnemyShare(64,w.PlayerForceId)}, vacant#64 {100-w.Towns[64].ForceShares.Sum(q=>q.SharePercent)}");
+                                }
+                                return;
+                              }
+
+
                             }
 
                           }

```
