# Media gate11 build-only proof
Source differs solely in CampaignMed.cs. Compared to trial 56b48dde: all code before the E267 observation byte-identical; the original single native gate11 and selection callback byte-identical; original E91/#182/175/164 test, E122, sailing to #149, deadline and terminal byte-identical; all other C# and projects byte-identical. The only additional standalone test predicates are for the native one-visit return receipt, anchored to read-only visible travel, story and inventory. No UW4 engine or title was executed. An isolated synthetic test program was compiled with no references to UW4.

## Exact source-only comparison against the first attempted patch
```diff
--- 56b48dde/CampaignMed.cs
+++ gate11/CampaignMed.cs
@@ -318,7 +318,8 @@
             "first native E93 unsuccessful/expired; no retry or re-entry");
 
         bool firstInvestigate=false;
-        int before267=Played(267);
+        int before267=Played(267), before91=Played(91), beforeGate11Dialogs=ts.Session.DialogLog.Count;
+        bool e91AtEntry=Complete(91), had182=Held(ts,182), ruinAtEntry=ts.Rules.Ruins.IsDiscovered(22);
         ObserveCall("T22 original E267 investigate",()=>ts.VisitFacilityForEvent(11,"伊斯坦堡城門 E267",opts=>
         {
             var allowed=opts.Where(o=>o.Enabled && o.Text.Trim()=="調查").ToArray();
@@ -327,10 +328,15 @@
             Console.WriteLine($"[MED E267] n={ts.Ops} t={ts.Tick} native 調查 option={allowed[0].Index}");
             return allowed[0].Index;
         }));
-        NeedMed(firstInvestigate && Played(267)>before267 && ts.Rules.Town.IsFacilityOpen(22,9),
-            "native E267/ruin opening not proved");
-        ObserveCall("T22 original ruins / E91",()=>ts.VisitFacilityForEvent(9,"伊斯坦堡遺跡 8"));
-        ObserveCall("T22 original E91 street dialogs",()=>ts.ClearDialogs());
+        int new267=Played(267)-before267, new91=Played(91)-before91;
+        int sign=RuinFacilityRules.FacilityOf(22), ruin=RuinFacilityRules.RuinOf(22);
+        bool backStreet=NativeStreets(22), gateNow=ts.Rules.Town.IsFacilityOpen(22,11);
+        bool discovered=ts.Rules.Ruins.IsDiscovered(22), done91=Complete(91);
+        foreach(var line in ts.Session.DialogLog.Skip(beforeGate11Dialogs).Where(d=>d.MsgId is 297 or 298 or 302))
+            Console.WriteLine($"[MED GATE11 NATIVE] t-now={ts.Tick} n-now={ts.Ops} seq={line.Seq} q{line.MsgId} {line.ShownText.Replace('\n',' ')}");
+        Console.WriteLine($"[MED GATE11] t={ts.Tick} n={ts.Ops} native-street={backStreet} gate11={gateNow} sign={sign} ruin={ruin} investigation={firstInvestigate} new267={new267} discovered={ruinAtEntry}->{discovered} E91={e91AtEntry}->{done91} new91={new91} #182={had182}->{Held(ts,182)} #175={Held(ts,175)}");
+        NeedMed(MedGate11Receipt(firstInvestigate,new267,backStreet,gateNow,sign,ruin,discovered,e91AtEntry,done91,new91,had182,Held(ts,182),Held(ts,175)),
+            "first actual gate11 did not prove native return through E267/ruin8/new E91/#182; no second input");
         NeedMed(Complete(91) && Held(ts,182) && Held(ts,175) && Held(ts,164) && !Held(ts,156),
             "both original native half-maps/#164 or real E91 missing before E122");
         Console.WriteLine($"[MED E91] t={ts.Tick} n={ts.Ops} #182={Held(ts,182)} #175={Held(ts,175)}");
@@ -436,6 +442,10 @@
            && (long)(tick/48)-firstStamp is >=0 and <31;
     private static bool MedFirstProof(uint tick,bool held149,bool originalPair)
         => tick<=10524 && held149 && originalPair;
+    private static bool MedGate11Receipt(bool investigated,int new267,bool nativeStreet,bool gate11,int sign,int ruin,
+        bool discovered,bool before91,bool after91,int new91,bool before182,bool after182,bool held175)
+        => investigated && new267==1 && nativeStreet && gate11 && sign==11 && ruin==8 && discovered
+           && !before91 && after91 && new91==1 && !before182 && after182 && held175;
     // MED-PURE-END
 
     private static int Pct(World w, int town, int f) => w.Towns[town].ForceShares.Where(z => z.ForceId == f).Sum(z => (int)z.SharePercent);
```

Only the absolute workspace prefix is masked in portable compiler transcripts, raw digest stated per artifact.

## sources.sha256
Raw SHA256: `27885ea180746a253b2a8ccfb148fc155e9bef4e9ad946994b659a8b80549f08`

```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
e63704aa553afb337eb5e13ea1bb5daf3044cec1bca2da91c81a851953e90dde  CampaignMed.cs
039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652  CampaignNorthLime.cs
df4a5ce174bf12e6462e620c039c7ccbd1ab8fbce2300da7fd95591d3b931e40  CampaignNorthProof.cs
f0ca93b3d0b7672e29fa35cc6710b0f0b17ba1f870e85f2d85e0c8d32610118f  CampaignRound2.cs
22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17  CampaignSeaEastEnd.cs
d58525691b808ab0aa57464c1195dd42b9def2806294c49bffd9b8b70e1b4ebd  MainCampaign.cs
30cc6f1aa4f3c333d1763ad8a6c795c87cb5cfbe4e96f8c499c11385812f0221  Program.cs
b247a75e62cbfa4a0b663d5e4e17a5eef55ceac2568b44aa1b09757937a4963b  R2Options.cs
6624f18d343970126df9927d0091b5e34e61fe5672f6683881fafa76cfcda8b7  R6Open.cs
47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2  SailingEngine.cs
a8c93139ff7d4ae3cffd74fdac587dbb73e109567868f7cdb1e50ae78bace66e  Sprint.csproj
2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047  TapeSession.cs
```

## build-report.json
Raw SHA256: `dc43a78cb9f72ed446325819d95b8a2010d104f955fd2c31d5135bb20ee6f874`

```text
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T16:16:47.260442+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "6d416dbb92ff3842765781b2d3f2e6bfaf110b67fc5fd0210911e94b463baa2f",
  "native_game_launched": false,
  "rendered_sha": "27885ea180746a253b2a8ccfb148fc155e9bef4e9ad946994b659a8b80549f08",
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
    "start": "2026-12-18T16:16:47.458282+00:00",
    "elapsed_s": 4.879559,
    "exit": 0,
    "sha256": "ab771a5e8eebae6e75aa98860015646efc7137f58c658df789e3ae7773ed5a9b"
  },
  "SprintAssembly_sha256": "febf33d30f300a2e3431c085db27b05c963471018945dddfc5f234ceeb8c9b28",
  "unit_source_sha256": "3a04041d225ac6b726c3a6c12aec792b8a6db7d354238f87f049ee7609987049",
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
    "start": "2026-12-18T16:16:52.340816+00:00",
    "elapsed_s": 3.288378,
    "exit": 0,
    "sha256": "dfe73ffb473f37f9dfeb4023724f44b75c1c9765cc1fbe4bcf3d61156ecbc9c9"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/med-t15-gate11-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll"
    ],
    "start": "2026-12-18T16:16:55.629754+00:00",
    "elapsed_s": 0.034401,
    "exit": 0,
    "sha256": "7175b67a9f68f21243da989658779d624c008bf71a08cf5a671a4fe798938046"
  },
  "end": "2026-12-18T16:16:55.664875+00:00",
  "wall_s": 8.404458
}
```

## compiler.log
Raw SHA256: `ab771a5e8eebae6e75aa98860015646efc7137f58c658df789e3ae7773ed5a9b`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-gate11-build/stage/Sprint.csproj (in 70 ms).
  Sprint -> <CLOUD-WORKSPACE>/med-t15-gate11-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.63
```

## unit-compiler.log
Raw SHA256: `dfe73ffb473f37f9dfeb4023724f44b75c1c9765cc1fbe4bcf3d61156ecbc9c9`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-gate11-build/public-unit-only/PublicMedTests.csproj (in 65 ms).
  PublicMedTests -> <CLOUD-WORKSPACE>/med-t15-gate11-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.10
```

## public-unit.log
Raw SHA256: `7175b67a9f68f21243da989658779d624c008bf71a08cf5a671a4fe798938046`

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
PASS 34/34 pure public state and receipt polarity checks; not game execution
```
