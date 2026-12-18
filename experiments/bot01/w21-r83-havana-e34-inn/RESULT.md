# R83: unfinished before intervention
True title seed503003/f65 normal operations, exact R71 t18785/n13411392 at T61 after mandatory ghost hardware and same 24/23/26 captain assignments. Runtime 95.74s reported by driver. Stopped at our overly strict additional E297/E28 public record probe, before any extra inn visit, no E34 experiment result, no finish (1/7). Baseline proves actual native E34 later, so do not cite this observer guard as Core behavior. Follow-up must use native engine to judge arrival prerequisites and log both RecordState and PlayedEvents without assuming meaning; maintain actual fleet/port/action guards. Raw gzip encoded Base64, digest and exact attempted patch:
```
0b99c1e75027fcfbe6829a20f0828f5a11a8a2aa0e5e7edfded6fb7bb4939813  full.log
53a2774451224d74b530da4d1a5997430a61f36a3556dbd43f3b69695a1ab4cd  r83.patch
2026-12-18T05:09:57,071109336+00:00
2026-12-18T05:11:33,200215518+00:00
2
--- /workspace/scratch/b6df09ed1b5f/uw4-recovery-20261217-lean/bot01-w11r4-33/w21-r71-t50-capital-buff/CampaignCaribbeanPart2.cs	2026-12-18 00:42:56.900795940 +0800
+++ CampaignCaribbeanPart2.cs	2026-12-18 13:09:50.314444807 +0800
@@ -125,6 +125,11 @@
         // 5. 哈瓦那出港→離港半徑外→返靠哈瓦那觸發 E34（每次約 10% 機率）→ 砲沉幽靈船過 E29！
 
         var priorWest=ts.Phase; var wTick=ts.Tick;
+        uint rngBeforeNativeInn=ts.World.RngState;
+        if(ts.CurrentTown!=61 || ts.Tick!=18785 || ts.Ops!=13411392 ||
+           !ts.Session.EventRecordState(297).Completed || ts.Session.EventRecordState(28).Completed)
+           throw new InvalidOperationException("R83 exact pre-ghost hardware/story pole absent");
+        Console.WriteLine($"[R83] before legal inn cycles t={ts.Tick} n={ts.Ops} rng={rngBeforeNativeInn} rule={VideoTape.RuleSig(ts.Session)}");
         ts.Phase="推骰";
         int nwInns=int.Parse(Environment.GetEnvironmentVariable("R3WEST_E29")??"0");
         for(int runWest=0;runWest<nwInns;runWest++){
@@ -133,6 +138,7 @@
         }
         ts.Phase=priorWest; if(ts.Tick!=wTick)throw new Exception("inn changed time");
         LogM($"[R3WEST] Havana visits={nwInns} delta={ts.Tick-wTick}");
+        Console.WriteLine($"[R83] after legal inn cycles t={ts.Tick} n={ts.Ops} rng={ts.World.RngState} changed={ts.World.RngState!=rngBeforeNativeInn} gold={ts.Gold}");
         int dockTries = 0;
         while (!ts.Session.PlayedEvents.Contains(29) && dockTries < 90)
         {
```
