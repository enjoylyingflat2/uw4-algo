# Actual Balearic convergence telemetry on alternate lane — unfinished
Native unchanged Title 503003/f65, first #149 still held at t10686. FLAG19_NATIVE_AMSTERDAM=1 and FLAG19_NORTH_MED_LANE=1. Actual-origin anchoring plus full strict edge screening succeeded after correcting theoretical cell center mismatch. A real route via (20700,5470) moved without terrain conflict through the first convergence. No combat, retreat, load or altered Core/guard.
```text
[FLAG19-NORTHMED] swept path actual=({startX},{startY}) mandatory={a[^1]} nPoints={path.Count} t={_ts.Tick}");
+        }
         int wpIdx = path.Count > 1 ? 1 : 0;
 
         // 開局船預設可能是半帆，先關閉
@@ -655,6 +672,7 @@
             if (stuckTicks >= 6 || noProgTicks >= 32)
             {
                 if(westLisbon)throw new R54Stop($"FLAG19 Lisbon explicit west route missed its waypoint {path[wpIdx]} from ({fxNow},{fyNow}); no blind replan");
+                if(northMed)throw new R54Stop($"FLAG19 North Med explicit route unproductive at {path[wpIdx]} from ({fxNow},{fyNow}); no blind replan");
                 path = FindWindOptimalPath(fxNow, fyNow, goalX, goalY, useLookahead);
                 wpIdx = path.Count > 1 ? 1 : 0;
                 stuckTicks = 0;
@@ -668,7 +686,7 @@
                 double dWp = PassMap.PixelDistance(fxNow, fyNow, path[wpIdx].X, path[wpIdx].Y);
                 bool narrowWp = Map.LevelAtPixel(path[wpIdx].X, path[wpIdx].Y) < 2;
                 double thresh = narrowWp ? 14 : 34;
-                if (westLisbon?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
+                if (westLisbon||northMed&&wpIdx==northGate?dWp<17&&LineClearStrict(fxNow,fyNow,path[wpIdx+1].X,path[wpIdx+1].Y):dWp < thresh || (!narrowWp && dWp < 80 && LineClearOpenWater(fxNow, fyNow, path[wpIdx + 1].X, path[wpIdx + 1].Y)))
                 {
                     wpIdx++;
                     bestWpDist = double.MaxValue;
@@ -693,6 +711,16 @@
             int curH = ocean.Heading;
             int curRudder = ocean.Rudder ?? curH;
             int desiredH = Sail.DirectionTo(fxNow, fyNow, targetPt.X, targetPt.Y);
+            if(northMed&&_ts.Tick%6==0){
+                for(int i=0;i<W.Fleets.Length;i++){
+                    var e=W.Fleets[i];
+                    if(i==W.PlayerFleetId||(e.NavigationFlags&1)!=0||e.CommanderPersonId>=236||e.ShipInstanceIds[0]==208||
+                        _ts.Rules.NavalBattle.ClassifyEncounter(e)==NavalBattleRules.EncounterKind.None)continue;
+                    int contactDx=PassMap.WrapDx(e.PosX-fxNow),contactDy=e.PosY-fyNow;
+                    int d=Math.Max(Math.Abs(contactDx),Math.Abs(contactDy));
+                    if(d<=900)Console.WriteLine($"[FLAG19-NORTHMED] contact t={_ts.Tick} fleet={i}/p{e.CommanderPersonId} actualCommanderFaction={W.GetPerson(e.CommanderPersonId).ForceId} mode={e.ActionOrderMode} target={e.ActionTargetTownId} npc={e.PosX},{e.PosY} own={fxNow},{fyNow} delta={contactDx},{contactDy} d={d} next={targetPt}");
+                }
+            }
 
             var ship = W.Ships[fleet.ShipInstanceIds[0]];
             var power = _ts.Rules.Ships.SailPower(ship);
[FLAG19-NORTHMED] swept path actual=(22202,6486) mandatory=(20700, 5470) nPoints=21 t=10686
[FLAG19-NORTHMED] contact t=10968 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19826,5936 own=20703,5475 delta=-877,461 d=877 next=(20456, 5464)
[FLAG19-NORTHMED] contact t=10974 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19846,5933 own=20655,5447 delta=-809,486 d=809 next=(20456, 5464)
[FLAG19-NORTHMED] contact t=10980 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19867,5929 own=20598,5432 delta=-731,497 d=731 next=(20456, 5464)
[FLAG19-NORTHMED] contact t=10986 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19885,5926 own=20544,5425 delta=-659,501 d=659 next=(20456, 5464)
[FLAG19-NORTHMED] contact t=10992 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19903,5923 own=20503,5436 delta=-600,487 d=600 next=(20232, 5528)
[FLAG19-NORTHMED] contact t=10998 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19925,5919 own=20450,5434 delta=-525,485 d=525 next=(20232, 5528)
[FLAG19-NORTHMED] contact t=11004 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19943,5915 own=20400,5436 delta=-457,479 d=479 next=(20232, 5528)
[FLAG19-NORTHMED] contact t=11010 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19961,5912 own=20360,5452 delta=-399,460 d=460 next=(20232, 5528)
[FLAG19-NORTHMED] contact t=11016 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=19982,5909 own=20323,5473 delta=-341,436 d=436 next=(20232, 5528)
[FLAG19-NORTHMED] contact t=11022 fleet=54/p82 actualCommanderFaction=26 mode=8 target=14 npc=20002,5905 own=20288,5493 delta=-286,412 d=412 next=(20072, 5688)
[R54-STOP] t=11026 n=12175385 T22 FLAG19 T29 actual hostile fleet#54 within 384 at 377
```
The guard stop is before Seville and any Amsterdam or London result, not a loss of the first certificate. Actual commander P82 effective faction26 classification hostile, mode8 to T14. Observed target motion east ~3.2 px/t, north ~0.55 px/t. Vessel safety threshold remains 384. At t11022 both tracks converged only because intended route began southward toward y5688; a later cross or hold-north-before-turn geometry now has testable evidence, but not proof of success. Do not rerun either rejected path without a specific new geometry. R94 remains full best 1075d32, no complete official tape.
