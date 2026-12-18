# Isolated compiler-only results
Two independent no-fuzz renders agree byte for byte. The one altered source is CampaignMed.cs. Program, CampaignRound2, TapeSession, SailingEngine, shared helpers, project settings and pinned Core are byte-identical. No UW4 session or title, world, replay, gameplay or external constructor was executed. The only managed test app was assembled without UW4 references to validate 27 pure public state and receipt predicates.

Plain board/receipt booleans are synthetic, not native results. CampaignRound2's unchanged catch/exit code is the intended way to stop the candidate at or before #149. Only the native [MED TERMINAL] line can classify a reached short endpoint as a positive, not generic RESULT_JSON/exit 2. The original navigation and port helpers were neither replaced nor given new action hooks; outer checks observe at each return only.

Cloud workspace absolute path prefixes are the only changes in presented transcripts; raw SHA256 is listed per artifact.

## sources.sha256
Raw SHA256: `0ef2d1f24b7102ee682ce4e47bba7ea4038f0d8a115cc3c3fe77641b525048c2`

```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
932e2cf4a2e6c6908f31a10cc37445449545bfee1d882bd2f3193ffc746f7ad1  CampaignMed.cs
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
Raw SHA256: `949a28d95bea249ede43b344dc944cabd35548c42b924676cf129c2cb7492627`

```text
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T16:05:26.116069+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "c9e484a759279d1e2e849b39a5dcfc2780e83498898555cbfb9015296c98134a",
  "native_game_launched": false,
  "rendered_sha": "0ef2d1f24b7102ee682ce4e47bba7ea4038f0d8a115cc3c3fe77641b525048c2",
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
    "start": "2026-12-18T16:05:26.349069+00:00",
    "elapsed_s": 5.085779,
    "exit": 0,
    "sha256": "a226b44c980f044883c8b0cdf6464181ab1223050beb5111b7b85354a5124403"
  },
  "SprintAssembly_sha256": "a4e9bd50074e1c4a0442b9b13bdccc367e8b5714c808b1feb6b587cf602de780",
  "unit_source_sha256": "c081d54ef1c7d0b12d8daa427e476326c1def9765af8e278f51c375eea1272c9",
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
    "start": "2026-12-18T16:05:31.436739+00:00",
    "elapsed_s": 3.320602,
    "exit": 0,
    "sha256": "8339b8420780c9d97f14c6d22be48ea229a26f687241304ba5ff7164e925b669"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/med-t15-order-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll"
    ],
    "start": "2026-12-18T16:05:34.757503+00:00",
    "elapsed_s": 0.032506,
    "exit": 0,
    "sha256": "d85437f2e9361c511dd1396a0a909b821d7d8771cd5f42406657ad9775c1023f"
  },
  "end": "2026-12-18T16:05:34.790845+00:00",
  "wall_s": 8.67481
}
```

## compiler.log
Raw SHA256: `a226b44c980f044883c8b0cdf6464181ab1223050beb5111b7b85354a5124403`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-order-build/stage/Sprint.csproj (in 73 ms).
  Sprint -> <CLOUD-WORKSPACE>/med-t15-order-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.86
```

## unit-compiler.log
Raw SHA256: `8339b8420780c9d97f14c6d22be48ea229a26f687241304ba5ff7164e925b669`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/med-t15-order-build/public-unit-only/PublicMedTests.csproj (in 67 ms).
  PublicMedTests -> <CLOUD-WORKSPACE>/med-t15-order-build/public-unit-only/bin/Release/net10.0/PublicMedTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.10
```

## public-unit.log
Raw SHA256: `d85437f2e9361c511dd1396a0a909b821d7d8771cd5f42406657ad9775c1023f`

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
PASS 27/27 pure public state and receipt polarity checks; not game execution
```
