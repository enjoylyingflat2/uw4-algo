# 北側下錨避船：實跑未通過（B／未完賽）

f65 / true Title 503003，同一個原始開局。#149 仍於 t10686（第222天30刻）實拿。建置 0 錯誤、3 既有警告；本次 --notape，不是正式重播或新完賽。

- 實際下錨時己方 (20482,5418)，逐刻正常海面操作，船位不漂。P82／fleet 54 t10999 為 (19928,5918)；t11035 為 (20044,5898)。
- t11041 為 (20056,5880)，t11045 為 (20056,5864)。對方提早由向東轉為向北，沒有到達可安全向西南穿越的條件。停止時實距（切比雪夫）446，已越過本探針的448規劃緩衝，原384硬界未放寬。t11045/n12175316 退出2，未進入海戰、未抵塞維亞或倫敦。不要再沿用東行直線外推。
- R94 仍最快 t51632（1075天32刻），未有完整正式帶。距嚴格 <1000 還差3633刻。R94 初借 t12550，哈瓦那首抵到E127實耗4093刻。若其餘路線持平，新線必須滿足 (新借出刻−12550)+實測橫渡時間差+新首抵哈瓦那至E127實耗≤460；另外扣除只是後移的幽靈船、#180及清股等工作。沒實測省下橫渡，借出晚於 t13010，單靠此捷徑就不夠。不要用區段成功替代整局成績。

## 可重現的 ALGO 差異（基於既有 north-actual）
```diff
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -475,16 +475,19 @@
             Console.WriteLine($"[FLAG19-LISBON-WEST] verified actual origin {startX},{startY} and centerline {string.Join("→",path)}");
         }
         bool northMed=targetTownId==13&&_ts.LimePathActive&&_ts.LimePathPhase==15&&Environment.GetEnvironmentVariable("FLAG19_NORTH_MED_LANE")=="1";
-        int northGate=0;
+        int northGate=0,shelfHold=-1; bool shelfCleared=false;
         if(northMed){
             var a=FindWindOptimalPath(startX,startY,20700,5470,useLookahead);
-            var b=FindWindOptimalPath(20700,5470,goalX,goalY,useLookahead);
+            List<(int X,int Y)> shelf=[(20700,5470),(20696,5464),(20472,5416),(20248,5416),(20248,5440),(20136,5448),(20112,5496),(20072,5608),(20056,5704),(19912,5848),(19736,5928)];
+            var b=FindWindOptimalPath(19736,5928,goalX,goalY,useLookahead);
             if(a.Count<2||b.Count<2||a[^1]!=(20700,5470))
                 throw new R54Stop("FLAG19 North Med no admissible path to requested endpoints");
             // FindWindOptimalPath normally returns the center of the initial grid tile.
             // Re-anchor to real points and verify every modified edge before a single movement.
             a[0]=(startX,startY);
-            b[0]=(20700,5470);
+            b[0]=(19736,5928);
+            b=shelf.Concat(b.Skip(1)).ToList();
+            shelfHold=a.Count+1;
             foreach(var q in a.Zip(a.Skip(1)).Concat(b.Zip(b.Skip(1))))
                 if(!LineClearStrict(q.First.X,q.First.Y,q.Second.X,q.Second.Y))
                     throw new R54Stop($"FLAG19 North Med exact edge not coast screened: {q.First}→{q.Second}; no movement");
@@ -648,6 +651,37 @@
             var fleet = _ts.Bot.PlayerFleet;
             var flag = W.MobileShips[fleet.MobileShipIds[0]];
             int fxNow = fleet.PosX, fyNow = fleet.PosY;
+            if(northMed&&!shelfCleared&&wpIdx==shelfHold&&
+                PassMap.PixelDistance(fxNow,fyNow,path[wpIdx].X,path[wpIdx].Y)<17){
+                var contact=W.Fleets[54];
+                bool Live() => contact.CommanderPersonId==82 && (contact.NavigationFlags&1)==0 &&
+                    contact.ActionOrderMode==8 && contact.ActionTargetTownId==14 &&
+                    _ts.Rules.NavalBattle.ClassifyEncounter(contact)!=NavalBattleRules.EncounterKind.None;
+                bool cleared=false; int priorX=contact.PosX,priorY=contact.PosY;
+                _ts.Submit(new ToggleAnchor(true),"西地中海北側下錨觀察實際航跡",sea:true);
+                if(!Sail.IsAnchored)throw new R54Stop("FLAG19 shelf native anchor not confirmed");
+                var since=_ts.Tick;
+                for(int waited=0;waited<150;waited++){
+                    if(!Live() || Math.Max(Math.Abs(PassMap.WrapDx(contact.PosX-fxNow)),Math.Abs(contact.PosY-fyNow))<448)
+                        throw new R54Stop($"FLAG19 shelf contact changed or crossed planning cushion t={_ts.Tick} own={fxNow},{fyNow} npc={contact.PosX},{contact.PosY}");
+                    if(waited>0&&waited%6==0){
+                        Console.WriteLine($"[FLAG19-SHELF] live t={_ts.Tick} own={fxNow},{fyNow} npc={contact.PosX},{contact.PosY}");
+                        if(contact.PosX<=priorX || contact.PosY>priorY+6)
+                            throw new R54Stop("FLAG19 shelf contact not reliably eastbound");
+                        if(contact.PosX>=20592){cleared=true;break;}
+                        priorX=contact.PosX;priorY=contact.PosY;
+                    }
+                    _ts.SeaStep(1,"北側原地等候，逐刻檢核");
+                    if(_ts.Session.Pending.Screen!=ScreenId.OceanSceneView ||
+                       fleet.PosX!=fxNow || fleet.PosY!=fyNow)
+                        throw new R54Stop("FLAG19 shelf anchor did not remain at original open-water point");
+                }
+                if(!cleared)throw new R54Stop($"FLAG19 shelf no observed eastern clearance after {_ts.Tick-since} ticks");
+                _ts.Submit(new ToggleAnchor(false),"西地中海確認分離後起錨",sea:true);
+                if(Sail.IsAnchored)throw new R54Stop("FLAG19 shelf native lift not confirmed");
+                shelfCleared=true;stuckTicks=0;noProgTicks=0;noGoalProgTicks=0; bestWpDist=double.MaxValue;
+                Console.WriteLine($"[FLAG19-SHELF] pass observed t={_ts.Tick}, wait={_ts.Tick-since}, npc={contact.PosX},{contact.PosY}");
+            }
             double curGoalDist = PassMap.PixelDistance(fxNow, fyNow, cx, cy);
             if (curGoalDist < bestGoalDist - 8) { bestGoalDist = curGoalDist; noGoalProgTicks = 0; }
             else noGoalProgTicks++;
@@ -686,7 +720,7 @@
                 double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
                 bool narrowWp = Map.LevelAtPixel(path[wpIdx].X, path[wpIdx].Y) < 2;
                 double thresh = narrowWp ? 14 : 34;
-                if (westLisbon||northMed&&wpIdx==northGate?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
+                if (westLisbon||northMed&&wpIdx>=northGate?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
                 {
                     wpIdx++;
                     bestWpDist = double.MaxValue;

```