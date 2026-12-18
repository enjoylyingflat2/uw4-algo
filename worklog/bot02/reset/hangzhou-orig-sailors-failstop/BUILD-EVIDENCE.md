# Build-only proof and patch delta

The previous HOLD was f90001cfb1c35164370a85fdd29c248f0d884755. This compilation used a path-independent source manifest and an isolated synthetic panel harness. No UW4 executable, world, fixture or title flow ran during this stage. Local absolute file path prefixes in this report are replaced by <CLOUD-WORKSPACE> for sharing. Raw SHA256 is noted below.

## Program comparison against f900 build

Only MainCampaign.cs and HangzhouSailorProbe.cs differed. Program.cs and all other campaign/helpers stayed byte-identical. The legacy no-probe sequence Open/70/Confirm/current prompt/DockConfirm is byte-identical. The extracted pure predicates and 23/23 test cases did not change.

```diff
--- f900/HangzhouSailorProbe.cs
+++ current/HangzhouSailorProbe.cs
@@ -55,6 +55,6 @@
     }
 
-    // Called on the one original native panel, before the one allocation input. False leaves original 70 handling to caller.
-    public bool TryKeep(TapeSession ts)
+    // Called immediately after the one legitimate Open, before clearing or answering any native prompt.
+    public void KeepOrStop(TapeSession ts)
     {
         var v = ts.Session.Screen.CrewAlloc;
@@ -72,10 +72,7 @@
             && row.ReqCrew == ts.Rules.Ships.RequiredCrew(_flag);
         Console.WriteLine($"[HZ] allocation pre native={native} original={prefix} T{ts.CurrentTown} t={ts.Tick} n={ts.Ops} g={ts.Gold} pending={ts.Session.Pending.Screen}/{ts.Session.Pending.Kind}/q{ts.Session.Pending.MsgId} rows={v?.Rows.Count} id={row?.ShipId}/{id} slot={row?.Slot} init={row?.InitialCount} cur={row?.Count} req={row?.ReqCrew} cap={row?.Capacity} total={v?.Total} target={v?.Target} unassigned={v?.Unassigned} hull={_flag?.Durability} gear={_gear}");
-        if (!KeepOriginalCrew(prefix,native,v?.Rows.Count??0,row?.ShipId??-1,row?.Slot??-1,row?.ReqCrew??0,
-            row?.Capacity??0,row?.InitialCount??0,row?.Count??0,v?.Total??0,v?.Target??0,v?.Unassigned??-1,_flag?.SailorCount??0))
-        {
-            Console.WriteLine("[HZ] original 70 fallback; no candidate action");
-            return false;
-        }
+        Need(KeepOriginalCrew(prefix,native,v?.Rows.Count??0,row?.ShipId??-1,row?.Slot??-1,row?.ReqCrew??0,
+            row?.Capacity??0,row?.InitialCount??0,row?.Count??0,v?.Total??0,v?.Target??0,v?.Unassigned??-1,_flag?.SailorCount??0),
+            "native original 114 pool/shape not proved; no Adjust, no Confirm, no Yes or fallback");
 
         // Same player actions as baseline except the count; no generic ClearDialogs before verifying the expected prompt.
@@ -112,5 +109,4 @@
         _crewDelta = _flag.SailorCount - 70;
         Console.WriteLine($"[HZ] APPLIED at original dock confirmation t={ts.Tick} n={ts.Ops} g={ts.Gold} crew={_flag.SailorCount} deltaVs70={_crewDelta}");
-        return true;
     }
 
--- f900/MainCampaign.cs
+++ current/MainCampaign.cs
@@ -44,9 +44,13 @@
 foreach(int slot in Enumerable.Range(0,32).Where(i=>i<t.Bot.PlayerShips.Last().RoomTypes.Length && t.Bot.PlayerShips.Last().RoomTypes[i]==10).Take(3)) {for(int k=0;k<3;k++)Act(new RemodelAction(slot));} Act(new ConfirmRemodel());Yes();Act(new SelectShipSlot(-1));
 Act(new SelectShipyardMenu(4));Act(new SelectDockMenu(2));Act(new DockReorderOp("fleet_to_reserve",0));Act(new DockReorderOp("reserve_to_fleet",2));Act(new DockReorderOp("reserve_to_fleet",0));Act(new DockReorderOp("reserve_to_fleet",1));Act(new ConfirmDockReorder());if(t.Session.Pending.Kind==PendingKind.YesNo)Yes();
-Act(new SelectDockMenu(6));Act(new SelectShipyardMenu(1));for(int j=0;j<2;j++){Act(new SelectShipSlot(0));Yes();}if(t.Session.Pending.Screen==ScreenId.ShipSelectView)Act(new SelectShipSlot(-1));Act(new SelectShipyardMenu(4));Act(new SelectDockMenu(0));Act(new OpenDockCrewAlloc());
-if (hangzhouProbe?.TryKeep(ts) != true)
+Act(new SelectDockMenu(6));Act(new SelectShipyardMenu(1));for(int j=0;j<2;j++){Act(new SelectShipSlot(0));Yes();}if(t.Session.Pending.Screen==ScreenId.ShipSelectView)Act(new SelectShipSlot(-1));Act(new SelectShipyardMenu(4));Act(new SelectDockMenu(0));if (hangzhouProbe is null)
 {
-    Act(new AdjustCrewAlloc(0,70));Act(new ConfirmCrewAlloc());if(t.Session.Pending.Kind==PendingKind.YesNo)Yes();
-    Act(new ConfirmDockShipSwap());
+Act(new OpenDockCrewAlloc());Act(new AdjustCrewAlloc(0,70));Act(new ConfirmCrewAlloc());if(t.Session.Pending.Kind==PendingKind.YesNo)Yes();
+Act(new ConfirmDockShipSwap());
+}
+else
+{
+    ts.Submit(new OpenDockCrewAlloc(), "OpenDockCrewAlloc { }");
+    hangzhouProbe.KeepOrStop(ts);
 }
 Act(new SelectDockMenu(6));Act(new SelectShipyardMenu(5));
```

## sources.sha256

Raw SHA256: `ed1f288dbf609a843383e74397d7376b66c2a283273e27ab1f28a1df7ce069fe`

```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
e6728feb28a614ab68718dc1e12e1f9c8b47096736e52ff044e4e20f121223b2  CampaignMed.cs
039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652  CampaignNorthLime.cs
df4a5ce174bf12e6462e620c039c7ccbd1ab8fbce2300da7fd95591d3b931e40  CampaignNorthProof.cs
f0ca93b3d0b7672e29fa35cc6710b0f0b17ba1f870e85f2d85e0c8d32610118f  CampaignRound2.cs
22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17  CampaignSeaEastEnd.cs
59533ac5bb01b6eb746a6fda131825a6728d257319ed423bf9a66146462946d1  HangzhouSailorProbe.cs
8e9d9ef3c518e1c2cd9dd689275b567e0a9999d97238124d213cce02825f3ebb  MainCampaign.cs
798e5e3d5ea0f0b0518ade151e2b28334474889139582ccfe79fc33258cd74d6  Program.cs
b247a75e62cbfa4a0b663d5e4e17a5eef55ceac2568b44aa1b09757937a4963b  R2Options.cs
6624f18d343970126df9927d0091b5e34e61fe5672f6683881fafa76cfcda8b7  R6Open.cs
47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2  SailingEngine.cs
a8c93139ff7d4ae3cffd74fdac587dbb73e109567868f7cdb1e50ae78bace66e  Sprint.csproj
2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047  TapeSession.cs
```

## build-report.json

Raw SHA256: `bb81176e112dbc7827b9c77852e1560bbebe2b363f9d84c4acdab40139d35252`

```text
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T09:43:07.337302+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "1dc80d002ea42a9f4570b8e0d10c7a14352a022590cd057bc603fced1cff98a4",
  "native_game_launched": false,
  "rendered_sha": "ed1f288dbf609a843383e74397d7376b66c2a283273e27ab1f28a1df7ce069fe",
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
    "start": "2026-12-18T09:43:07.523726+00:00",
    "elapsed_s": 4.804628,
    "exit": 0,
    "sha256": "634277e78da0dc2c9ff05d7b0070fc235a3340feb6972a41b4ff7502d0f2dc35"
  },
  "SprintAssembly_sha256": "1757cf6218e4657f6c0ef23fde5da9aeb18b2de723ee9fd754413b7b53600c98",
  "unit_source_sha256": "547d1a4e8285848d6c74548cdd400d4a4ff8e28c44ab8477b97a41aafb51d158",
  "unit-compiler.log": {
    "cmd": [
      "dotnet",
      "build",
      "PublicHzTests.csproj",
      "-c",
      "Release",
      "-p:NuGetAudit=false",
      "-p:UseSharedCompilation=false",
      "--disable-build-servers"
    ],
    "start": "2026-12-18T09:43:12.329462+00:00",
    "elapsed_s": 3.468419,
    "exit": 0,
    "sha256": "faab20e604eb147e6f7c582f41af7f7f6950d290e29c8f2cb52d42eeefadec36"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/hangzhou-keep-failstop-build/public-unit-only/bin/Release/net10.0/PublicHzTests.dll"
    ],
    "start": "2026-12-18T09:43:15.798241+00:00",
    "elapsed_s": 0.032502,
    "exit": 0,
    "sha256": "d156168e277a06193687b1d94b94e3033b3dd0cbe6389f237e32b20c0a11951a"
  },
  "end": "2026-12-18T09:43:15.831476+00:00",
  "wall_s": 8.494195
}
```

## compiler.log

Raw SHA256: `634277e78da0dc2c9ff05d7b0070fc235a3340feb6972a41b4ff7502d0f2dc35`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/hangzhou-keep-failstop-build/stage/Sprint.csproj (in 72 ms).
  Sprint -> <CLOUD-WORKSPACE>/hangzhou-keep-failstop-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.58
```

## unit-compiler.log

Raw SHA256: `faab20e604eb147e6f7c582f41af7f7f6950d290e29c8f2cb52d42eeefadec36`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/hangzhou-keep-failstop-build/public-unit-only/PublicHzTests.csproj (in 71 ms).
  PublicHzTests -> <CLOUD-WORKSPACE>/hangzhou-keep-failstop-build/public-unit-only/bin/Release/net10.0/PublicHzTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.28
```

## public-unit.log

Raw SHA256: `d156168e277a06193687b1d94b94e3033b3dd0cbe6389f237e32b20c0a11951a`

```text
PASS native single #9, required74, exact untouched original pool, cap boundary
PASS native single #9, larger cap remains legal
PASS wrong Title or cash-clock prefix -> no change
PASS native q77-q82/YesNo, not CrewAlloc -> no change
PASS two active slots -> no change
PASS wrong hull identity -> no change
PASS wrong slot -> no change
PASS different required crew -> no change
PASS capacity113 -> no change
PASS not native initial114 -> no change
PASS already adjusted current count -> no change
PASS inconsistent total -> no change
PASS larger or contaminated pool -> no change
PASS nonzero unassigned despite 114 -> no change
PASS nonmatching actual onboard count -> no change
PASS after Confirm direct native DockSwap, 114, same ledger
PASS after Confirm native q77-q82, or any other YesNo -> stop before answering
PASS after Confirm hidden q76 receipt already ignored or extra narration -> stop
PASS after Confirm wrong hull -> stop
PASS after Confirm changed rooms/cannon/stores/hull -> stop
PASS after Confirm no actual retention -> stop
PASS after Confirm consumes clock -> stop
PASS after Confirm changes money -> stop
PASS 23/23 pure public panel/approval shapes; no game, no native runtime
```
