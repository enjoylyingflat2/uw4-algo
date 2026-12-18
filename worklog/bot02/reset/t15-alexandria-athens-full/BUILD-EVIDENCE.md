# Full Mediterranean continuation: isolated compile-only
Reference source from the adopted E113 stage differs byte for byte in exactly CampaignMed.cs, CampaignRound2.cs and CampaignSeaEastEnd.cs. The #149-proved short source is byte-identical through the positive predicate (all route/helper calls through first proof), and the staging tree's own Program and generic helpers are byte-identical. E263 T47 term stays, the entire E263 native predicate suffix beginning with #168 and all subsequent code including [FINISH] stayed byte-identical. Reviewed via an independent second patch against the same clean baseline and byte manifest. Only a unit assembly with pure methods was executed, with no Core/runtime/game reference.

## Absolute-clock census of all 15 source/project manifest entries
```text
CampaignMed.cs:280: NeedMed(ts.Tick==7990 && ts.Ops==12649689 && ts.Gold==53477479 && NativeStreets(15)
CampaignMed.cs:476: => actualTick==46461 || proofFromSameRound;
CampaignSeaEastEnd.cs:905: LogM($"[MED E263] same-run proof={medClockProof} proof-t={medFirstProof.Tick} proof-n={medFirstProof.Ops} old=46461 t={ts.Tick} n={ts.Ops} releasedHistoryOnly={ts.Tick!=46461 && medClockProof} T={ts.CurrentTown} #4={Held(ts,4)} proofs={string.Join(',',new[]{149,154,148,150,151}.Select(i=>Held(ts,i)))} T84shop={ts.Rules.Town.IsFacilityOpen(84,1)}");
SailingEngine.cs:469: const uint W29Boundary = 52560;
SailingEngine.cs:472: bool w29Pinned = w29Leg && startTick == 52289 && _ts.Ops == 14186280
TapeSession.cs:601: Tick == 48637 && Ops == 13999169 && IsInTownIdle() && E113OriginalFleet();
```
In addition to the short T15 historical entrance guard, the W26 E263 t46461 term is the sole old absolute late hard stop found. The older E113 tick/ops predicate and W29 V22/season checks retain native fallback, no changes. New source inequalities at 9072/10524 are the tested short route requirements, retained deliberately, not absolute-equal historical anchors. 59 pure vectors cover the original window, session/world identity, #149, clock allowing old equality, and independently putting each of 15 conjuncts false. The independent native requirements are unchanged in real C#; the synthetic tests do not emulate f65.

## Narrow evidence of continuation vs exact proved short / adopted full
```diff
--- 8f632f8/CampaignMed.cs
+++ full/CampaignMed.cs
@@ -9,7 +9,28 @@
 
 public static class CampaignMed
 {
-    public static void ExecuteSeg1B(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
+    // Created only after the original native short endpoint succeeds, kept by this live Round2 call.
+    public sealed class FirstProofReceipt
+    {
+        private readonly TapeSession _origin;
+        private readonly int _epoch;
+        internal uint Tick { get; }
+        internal int Ops { get; }
+
+        internal FirstProofReceipt(TapeSession origin)
+        {
+            _origin=origin;
+            _epoch=origin.Session.WorldEpoch;
+            Tick=origin.Tick;
+            Ops=origin.Ops;
+        }
+
+        internal bool AppliesTo(TapeSession session)
+            => MedVerifiedHandoff(ReferenceEquals(session,_origin),session.Session.WorldEpoch==_epoch,
+                Held(session,149),Tick,Ops,session.Tick,session.Ops);
+    }
+
+    public static FirstProofReceipt ExecuteSeg1B(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
     {
         void LogM(string tag)
         {
@@ -349,9 +370,10 @@
         sail.SailToSearchItem(149,mode,25,"海搜第一證 #149");
         ObserveMed("sea #149 terminal",before149);
         bool positive=MedFirstProof(ts.Tick,Held(ts,149),OriginalPair() && Ocean());
-        Console.WriteLine($"[MED TERMINAL] positive={positive} #149={Held(ts,149)} t={ts.Tick} n={ts.Ops} goal=10524 base=10716");
-        throw new InvalidOperationException(positive ? "[MED COMPLETE SHORT] #149 native gate passed; intentional short stop" :
-            "[MED STOP] first #149 native gate absent or beyond threshold; intentional short stop");
+        Console.WriteLine($"[MED FIRST-PROOF] positive={positive} #149={Held(ts,149)} t={ts.Tick} n={ts.Ops} goal=10524 base=10716");
+        NeedMed(positive,"first #149 native gate absent or beyond threshold; no continuation");
+        Console.WriteLine($"[MED CONTINUE] t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} E91={Complete(91)} E122={Complete(122)} #149={Held(ts,149)} #156={Held(ts,156)} originalFleet={OriginalPair()} screen={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind}; continuing original seg2a");
+        return new FirstProofReceipt(ts);
     }
 
     public static void BuyAllEmptySharesCheapest(TapeSession ts, int townId, long reserveGold)
@@ -446,6 +468,12 @@
         bool discovered,bool before91,bool after91,int new91,bool before182,bool after182,bool held175)
         => investigated && new267==1 && nativeStreet && gate11 && sign==11 && ruin==8 && discovered
            && !before91 && after91 && new91==1 && !before182 && after182 && held175;
+    private static bool MedVerifiedHandoff(bool sameSession,bool sameEpoch,bool stillHeld149,
+        uint firstTick,int firstOps,uint currentTick,int currentOps)
+        => sameSession && sameEpoch && stillHeld149 && firstTick<=10524 && firstOps>0
+           && currentTick>=firstTick && currentOps>=firstOps;
+    internal static bool MedE263ClockAllowed(uint actualTick,bool proofFromSameRound)
+        => actualTick==46461 || proofFromSameRound;
     // MED-PURE-END
 
     private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
--- E113/CampaignRound2.cs
+++ full/CampaignRound2.cs
@@ -43,5 +43,5 @@
             Mark("seg1a_malacca");
 
-            CampaignMed.ExecuteSeg1B(ts, sail, mode, opt);
+            var medFirstProof = CampaignMed.ExecuteSeg1B(ts, sail, mode, opt);
             Mark("seg1b_149");
 
@@ -61,5 +61,5 @@
             Mark("seg4_151");
 
-            ok = CampaignSeaEastEnd.ExecuteSeg5(ts, sail, mode, opt);
+            ok = CampaignSeaEastEnd.ExecuteSeg5(ts, sail, mode, opt, medFirstProof);
             Mark("seg5_end");
 
--- E113/CampaignSeaEastEnd.cs
+++ full/CampaignSeaEastEnd.cs
@@ -12,5 +12,5 @@
     private static readonly int[] NeutralSeaPorts = { 47, 80, 81, 82, 48, 49 };
 
-    public static bool ExecuteSeg5(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt)
+    public static bool ExecuteSeg5(TapeSession ts, SailingEngine sail, SailMode mode, R2Options opt, CampaignMed.FirstProofReceipt? medFirstProof = null)
     {
         void LogM(string tag)
@@ -901,5 +901,8 @@
             LogM("★★★麻六甲 E263 完成（SEA 已滿且無敵艦干擾！）立即組艦獵鯊！★★★");
             LogM($"[W26] original E263 hook t={ts.Tick} n={ts.Ops} E112={ts.Session.EventRecordState(112).Completed} E263={ts.Session.EventRecordState(263).Completed} F16cap={ts.World.Forces[16].CapitalTownId} #168={Held(ts,168)} T84Known={(ts.World.Towns[84].TownFlags&2)!=0} T84own={Pct(ts.World,84,3)} T84eco={ts.World.Towns[84].EconomyDev}");
-            if(ts.CurrentTown!=47||ts.Tick!=46461||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed
+            bool medClockProof=medFirstProof?.AppliesTo(ts)==true;
+            if (medFirstProof is not null)
+                LogM($"[MED E263] same-run proof={medClockProof} proof-t={medFirstProof.Tick} proof-n={medFirstProof.Ops} old=46461 t={ts.Tick} n={ts.Ops} releasedHistoryOnly={ts.Tick!=46461 && medClockProof} T={ts.CurrentTown} #4={Held(ts,4)} proofs={string.Join(',',new[]{149,154,148,150,151}.Select(i=>Held(ts,i)))} T84shop={ts.Rules.Town.IsFacilityOpen(84,1)}");
+            if(ts.CurrentTown!=47||!CampaignMed.MedE263ClockAllowed(ts.Tick,medClockProof)||!Held(ts,168)||!ts.Session.EventRecordState(112).Completed
                ||!ts.Session.EventRecordState(263).Completed||ts.World.Forces[16].CapitalTownId!=98
                ||new[]{149,154,148,150,151}.Any(i=>!Held(ts,i))||Held(ts,4)
```

Raw hashes below; only the absolute workspace prefix was replaced in portable excerpts.

## sources.sha256
Raw SHA256: `c04c5796cc4c3592a60a41ad451ac12bbe951e6324eb5f43ce0ba0fa19302cc1`

```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
216dffcb83f006585c30a95ab6c66f11c0c6d11c56a92aa2ef6be52e7bfda45c  CampaignMed.cs
039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652  CampaignNorthLime.cs
df4a5ce174bf12e6462e620c039c7ccbd1ab8fbce2300da7fd95591d3b931e40  CampaignNorthProof.cs
4cd3d470d3ebeb378c7c6f3e3eeb6986a1686e2140d3ba468383510be8247e78  CampaignRound2.cs
c84ee5d008568e27443a03ddbde1e1bfb9c61b5ef359bcb89d29f787c3a2006c  CampaignSeaEastEnd.cs
d58525691b808ab0aa57464c1195dd42b9def2806294c49bffd9b8b70e1b4ebd  MainCampaign.cs
30cc6f1aa4f3c333d1763ad8a6c795c87cb5cfbe4e96f8c499c11385812f0221  Program.cs
b247a75e62cbfa4a0b663d5e4e17a5eef55ceac2568b44aa1b09757937a4963b  R2Options.cs
6624f18d343970126df9927d0091b5e34e61fe5672f6683881fafa76cfcda8b7  R6Open.cs
47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2  SailingEngine.cs
a8c93139ff7d4ae3cffd74fdac587dbb73e109567868f7cdb1e50ae78bace66e  Sprint.csproj
2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047  TapeSession.cs
```

## build-report.json
Raw SHA256: `51a12b496893b9de018c4eef46cdc402ea375721e6f0eb2deeeb579c2baa6553`

```text
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T16:26:46.211749+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "ffd0dc69bf52d6c3f242d8f07e098e946cf521c93d163e6086c65cae2464c101",
  "native_game_launched": false,
  "rendered_sha": "c04c5796cc4c3592a60a41ad451ac12bbe951e6324eb5f43ce0ba0fa19302cc1",
  "sdk": "10.0.100",
  "compiler.log": {
    "cmd": [
      "dotnet",
      "build",
      "Sprint.csproj",
      "-p:GameRoot=<CLOUD-WORKSPACE>/verified-package/uw4-game",
      "-c",
      "Release",
      "-p:NuGetAudit=false",
      "-p:UseSharedCompilation=false",
      "--disable-build-servers"
    ],
    "start": "2026-12-18T16:26:46.391811+00:00",
    "elapsed_s": 4.895684,
    "exit": 0,
    "sha256": "4e7a7f1824b45bc248f2599da929dc5d98145c8a59bb54b39f86669bc9de20ff"
  },
  "SprintAssembly_sha256": "59dfe4a1f8fb4c1cac75446bd2d6040d47dacb3e3e326b5af5b2b10c5f858fea",
  "unit_source_sha256": "51e55ccbc506f22d8db991bc6aa6f6f485e5c0d30731627828e79a1efa963a92",
  "unit-compiler.log": {
    "cmd": [
      "dotnet",
      "build",
      "PublicMedTests.csproj",
      "-c",
      "Release",
      "-p:NuGetAudit=false",
      "-p:UseSharedCompilation=false",
      "--disable-build-servers"
    ],
    "start": "2026-12-18T16:26:51.289168+00:00",
    "elapsed_s": 3.467279,
    "exit": 0,
    "sha256": "063e6607b2870f876c40bba751b17411e56e63935096cc526bcba2614cbe4fda"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/med-t15-full-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll"
    ],
    "start": "2026-12-18T16:26:54.756621+00:00",
    "elapsed_s": 0.049646,
    "exit": 0,
    "sha256": "6aaec46816363623a6eb331b52ff88d13de15e196da2aca8b7de82add44caa67"
  },
  "end": "2026-12-18T16:26:54.807235+00:00",
  "wall_s": 8.595512
}
```

## compiler.log
Raw SHA256: `4e7a7f1824b45bc248f2599da929dc5d98145c8a59bb54b39f86669bc9de20ff`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-full-build/stage/Sprint.csproj (in 110 ms).
  Sprint -> <CLOUD-WORKSPACE>/med-t15-full-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.65
```

## unit-compiler.log
Raw SHA256: `063e6607b2870f876c40bba751b17411e56e63935096cc526bcba2614cbe4fda`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-full-build/public-unit-only/PublicMedTests.csproj (in 67 ms).
  PublicMedTests -> <CLOUD-WORKSPACE>/med-t15-full-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.26
```

## public-unit.log
Raw SHA256: `6aaec46816363623a6eb331b52ff88d13de15e196da2aca8b7de82add44caa67`

```text
PASS native E269 exact boundary
PASS native E269 one tick late
PASS missing audited materials / wrong port
PASS timer already stamped
PASS native E106 same departure day
PASS native E106 wrong day
PASS E106 unset
PASS E106 not played
PASS E106 mixed or duplicate
PASS valid E93 elapsed day 30 including late tick
PASS E93 expires at day 31
PASS E93 predicate cannot accept rewritten stamp
PASS E93 played but unsuccessful flag33 missing
PASS E93 played but native gate closed
PASS E93 state flag cannot replace observed played
PASS E93 rejects negative elapsed time
PASS native first proof exact boundary
PASS native first proof one tick late
PASS actual #149 held is required
PASS no replacement/vanished escort fleet
PASS original full resupply remains legal
PASS old native midnight report remains legal
PASS normal battle frame account not by itself rescue
PASS mutiny / crew-gone are abnormal
PASS defeat title and end screen are abnormal
PASS zero-crew and native paid recruit are abnormal
PASS unwanted rest is abnormal and declined recruit is not
PASS one normal gate11 return: native ruin8/new E91/real #182 and #175; no q297/302 required
PASS native investigate and one E267 required
PASS must be T22 normal street and real unlocked gate11
PASS ruin id does not equal facility number; T22 sign must be 11
PASS native ruin8 discovery needed
PASS same-call E91: no prior completion, must complete and play exactly once
PASS native new #182 must coexist with original #175
PASS true on-time native #149 continuation with same-session/same-world full proof
PASS wrong TapeSession never contributes to E263 historical exception
PASS same session after world replacement not reusable
PASS absent real proof at E263 is never reusable
PASS failed threshold or no prior original operations never qualifies
PASS rewound clock or operation count cannot pass same-run audit
PASS historical t46461 still passes the independent time-only term without a proof
PASS different time is rejected without real same-run proof
PASS prior verified proof allows only E263 difference in historical time
PASS both old and shifted time preserve the complete independent native conjunction
PASS any missing T47 fails both old and shifted native gate
PASS any missing #168 fails both old and shifted native gate
PASS any missing E112 fails both old and shifted native gate
PASS any missing E263 fails both old and shifted native gate
PASS any missing F16 cap98 fails both old and shifted native gate
PASS any missing #149 fails both old and shifted native gate
PASS any missing #154 fails both old and shifted native gate
PASS any missing #148 fails both old and shifted native gate
PASS any missing #150 fails both old and shifted native gate
PASS any missing #151 fails both old and shifted native gate
PASS any missing not #4 fails both old and shifted native gate
PASS any missing T84 known fails both old and shifted native gate
PASS any missing T84 own fails both old and shifted native gate
PASS any missing T84 shop fails both old and shifted native gate
PASS any missing T84 economy fails both old and shifted native gate
PASS 59/59 pure public state and receipt polarity checks; not game execution
```
