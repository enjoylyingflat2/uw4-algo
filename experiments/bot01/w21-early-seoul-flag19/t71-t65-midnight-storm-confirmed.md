# T71→T65 海上耐久：第一筆損傷實測

f65 / true Title / 華梅 503003，資料指紋 8f495a4803c97ec0fa1136b9；由 ed5e6479 的 ALGO 版本只加入 scope22 前後唯讀偵測。沒有改 Core、狀態或規則，沒有調鬆護欄。建置 0 errors，測試按設計停止，exit 2。

出港時兩艘 live 與 fixed 都是 80/30。第 223 天 0 刻 t10704，一個實際 SailStep 跨午夜，暴風雨狀態 2 不變；live 80/30→79/27，同一步的 fixed 仍為 80/30。第一次變動在海上、不是靠港，不是海戰。對照 `RuleBook.cs:89`、`WorldClock.cs:86`、`SeaHazardRules.cs:209`，原生午夜暴風雨按艦扣行動船耐久，後續靠港才同步。此為首次損傷的驗證；前一跑靠港累計減 5/5，不宣稱此測試查了後續各日。E127 未觸發，無新完賽成績。

下一步找沿途正常停靠，或在安全水域使用半帆/錨；後者降低單夜損傷但不保證零，無法靠目前船位最後一刻硬轉就當有效。比較抵達 T65 的額外耗時。

```
2
[HULL-TRANSITION] Submit/SelectDepartMenu { Index = 0 } | t=10080 n=11889307 screen=DepartMenu/Menu fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 -> t=10080 n=11889308 screen=OceanSceneView/Action fleetStatus=27 #9 mid=0 live=80 fixed=80 xy=1807104,1201280; #8 mid=1 live=30 fixed=30 xy=1807104,1201280 | ok=True
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10702 n=11890385 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1413073,993172; #8 mid=1 live=30 fixed=30 xy=1421413,996064 -> t=10703 n=11890386 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1412037,992913; #8 mid=1 live=30 fixed=30 xy=1420370,995633 | ok=True
[HULL-TRACE] Submit/SteerWheel { Dx = -31, Dy = -7 } | t=10703 n=11890386 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1412037,992913; #8 mid=1 live=30 fixed=30 xy=1420370,995633 -> t=10703 n=11890387 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1412037,992913; #8 mid=1 live=30 fixed=30 xy=1420370,995633 | ok=True
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10703 n=11890387 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1412037,992913; #8 mid=1 live=30 fixed=30 xy=1420370,995633 -> t=10704 n=11890388 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=79 fixed=80 xy=1411001,992654; #8 mid=1 live=27 fixed=30 xy=1419327,995232 | ok=True
--- a/TapeSession.cs
+++ b/TapeSession.cs
@@ -122,6 +122,28 @@
     internal long LisbonChoiceGold { get; set; }
     internal long LisbonPierPaid { get; set; }
 
+    private readonly Queue<string> _hullTraceTail = new();
+    private (int Live9, int Live8, string Details) HullTrace()
+    {
+        var w = World;
+        var f = Bot.PlayerFleet;
+        int idx9 = Array.IndexOf(f.ShipInstanceIds,(byte)9);
+        int idx8 = Array.IndexOf(f.ShipInstanceIds,(byte)8);
+        (int Hp, string Detail) One(int idx, int sid)
+        {
+            int mid = idx >= 0 ? f.MobileShipIds[idx] : -1;
+            if (mid >= 0 && mid < w.MobileShips.Length)
+            {
+                var m = w.MobileShips[mid];
+                if (m.ShipSlot == sid)
+                    return (m.Durability, $"#{sid} mid={mid} live={m.Durability} fixed={w.Ships[sid].Durability} xy={m.FinePosX},{m.FinePosY}");
+            }
+            return (-1,$"#{sid} mid={mid} fixed={w.Ships[sid].Durability}");
+        }
+        var a=One(idx9,9); var b=One(idx8,8);
+        return (a.Hp,b.Hp,$"t={Tick} n={Ops} screen={Session.Pending.Screen}/{Session.Pending.Kind} fleetStatus={w.PlayerFleetStatus} {a.Detail}; {b.Detail}");
+    }
+
     public TapeRecord Exec(TrialOp op, bool? signOverride = null)
     {
         if(KaribibObservationActive)Flag19Karibib.Before(this,op);
@@ -138,7 +160,23 @@
         R65Bruges.Before(this,op);
         uint r65Before=Tick;
         var r68Marker=R68West.Before(this,op);
+        bool traceHull=LimePathActive&&LimePathPhase==22;
+        var pre=traceHull?HullTrace():default;
         var r = Driver.Execute(op);
+        if(traceHull)
+        {
+            var post=HullTrace();
+            var row=$"{op.Kind}/{op.Action} | {pre.Details} -> {post.Details} | ok={r.Ok}";
+            _hullTraceTail.Enqueue(row);
+            if(_hullTraceTail.Count>12) _hullTraceTail.Dequeue();
+            if((pre.Live9<0&&post.Live9>=0)||(pre.Live9>=0&&post.Live9<0))
+                Console.WriteLine("[HULL-TRANSITION] "+row);
+            if(post.Live9 is >=0 and <80||post.Live8 is >=0 and <30)
+            {
+                foreach(var line in _hullTraceTail) Console.WriteLine("[HULL-TRACE] "+line);
+                throw new R54Stop("FLAG19 first live hull loss (observer only)");
+            }
+        }
         if(KaribibObservationActive)Flag19Karibib.Safe(this);
         if(AtlanticObservationActive)Flag19Atlantic.Guard(this);
         if(LimePathActive)Flag19ToLime.Guard(this);
```
