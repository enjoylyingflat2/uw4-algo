# Isolated build-only proof (no game)
Source compared directly to adopted E113: changed MainCampaign.cs, CampaignRound2.cs, CampaignSeaEastEnd.cs; adds HangzhouSailorProbe.cs. Program.cs, TapeSession.cs, SailingEngine.cs, all other campaign helpers/csproj remain byte-identical. The actual E263 native-predicate suffix (starting #168 through facility and economy; accompanied by the original CurrentTown gate before the history check) and the complete baseline [FINISH] block are byte-identical. The new path was never invoked; the synthetic dynamic assembly contains only pure panel/boolean tests and no Core/DLL references.

Hard historical-clock static reads of the complete adopted rendered sources: CampaignSeaEastEnd.cs:903 t46461 causes the only absolute-time throw found; TapeSession.cs:601 t48637/n13999169 is original E113 eligibility (fallback); SailingEngine.cs:469/472 t52560 and t52289/n14186280 are original seasonal-replan eligibility (fallback), other equality checks are internal relative accounting including R6 opening actions/sea training/earlier west prefix. Program and core pinned and unchanged. The copied native short behavior before the first port is the previously audited actual action, not a serialized state. 

Only a cloud workspace absolute path string is redacted in these rendered transcript views; raw file hashes below. 

## sources.sha256
Raw SHA256: `2f0374490e90c4d205a7a038f8b63d0c9c6521f3477bd915f0f7a42ca93c118a`

```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
e6728feb28a614ab68718dc1e12e1f9c8b47096736e52ff044e4e20f121223b2  CampaignMed.cs
039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652  CampaignNorthLime.cs
df4a5ce174bf12e6462e620c039c7ccbd1ab8fbce2300da7fd95591d3b931e40  CampaignNorthProof.cs
06bd590928dc9d55710bf660885e2e428274f816a2c6d7c9054dd7ac33040204  CampaignRound2.cs
22ec7d06347ccb708a2b62e5f58a2e8b54ea0135b8f43bfe641a371928e178a9  CampaignSeaEastEnd.cs
9518f17ccf723fba48d28afe277c782364fe79fc561053b0fbfee5561919c10e  HangzhouSailorProbe.cs
7599c8c0a09c4245e659119a1f314b7b06344f8ecf68f72daa9fca4ad47decd9  MainCampaign.cs
30cc6f1aa4f3c333d1763ad8a6c795c87cb5cfbe4e96f8c499c11385812f0221  Program.cs
b247a75e62cbfa4a0b663d5e4e17a5eef55ceac2568b44aa1b09757937a4963b  R2Options.cs
6624f18d343970126df9927d0091b5e34e61fe5672f6683881fafa76cfcda8b7  R6Open.cs
47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2  SailingEngine.cs
a8c93139ff7d4ae3cffd74fdac587dbb73e109567868f7cdb1e50ae78bace66e  Sprint.csproj
2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047  TapeSession.cs
```

## build-report.json
Raw SHA256: `2cb76abd7e2ce586e53ee6ba0bea25b8b156be4ab7973f80522fc9274a25ffa5`

```text
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T09:52:12.672229+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "d54d01fda111bdd60cd5413b43337ffb2a91a5eb67afe32000dcf74fd8743f10",
  "native_game_launched": false,
  "rendered_sha": "2f0374490e90c4d205a7a038f8b63d0c9c6521f3477bd915f0f7a42ca93c118a",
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
    "start": "2026-12-18T09:52:12.916985+00:00",
    "elapsed_s": 5.065685,
    "exit": 0,
    "sha256": "32c8a6cdca0f22a05f17b3fd8125a4294ae7e4fe07ff352eb520d29f75f09947"
  },
  "SprintAssembly_sha256": "c27ced36e43cebe7209fc6b1234ecccbe15e13d81e836269e8ed9ab8f28f685b",
  "unit_source_sha256": "9c5371d88a4f11258861b8e5d97d105f7c81bc481fc6f8dce130527c681d5ba6",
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
    "start": "2026-12-18T09:52:17.987504+00:00",
    "elapsed_s": 3.400193,
    "exit": 0,
    "sha256": "79721779c4c8b66d7f3bd0a453b57f01066f68beefb4bf8940e46e3675ed146b"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/hangzhou-114-full-build/public-unit-only/bin/Release/net10.0/PublicHzTests.dll"
    ],
    "start": "2026-12-18T09:52:21.387862+00:00",
    "elapsed_s": 0.036569,
    "exit": 0,
    "sha256": "b3c841295b2df2bc63d3f5efa70cac1300ae852aa676d3ebdada7b4e2dba0f04"
  },
  "end": "2026-12-18T09:52:21.425192+00:00",
  "wall_s": 8.752987
}
```

## compiler.log
Raw SHA256: `32c8a6cdca0f22a05f17b3fd8125a4294ae7e4fe07ff352eb520d29f75f09947`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/hangzhou-114-full-build/stage/Sprint.csproj (in 84 ms).
  Sprint -> <CLOUD-WORKSPACE>/hangzhou-114-full-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.78
```

## unit-compiler.log
Raw SHA256: `79721779c4c8b66d7f3bd0a453b57f01066f68beefb4bf8940e46e3675ed146b`

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/hangzhou-114-full-build/public-unit-only/PublicHzTests.csproj (in 65 ms).
  PublicHzTests -> <CLOUD-WORKSPACE>/hangzhou-114-full-build/public-unit-only/bin/Release/net10.0/PublicHzTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.20
```

## public-unit.log
Raw SHA256: `b3c841295b2df2bc63d3f5efa70cac1300ae852aa676d3ebdada7b4e2dba0f04`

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
PASS same title session, actual 114 applied AND native first T47 independently proven
PASS unrelated TapeSession may not release E263 historical wall clock
PASS never applied or allocation failed before DockCommit may not release E263 timing
PASS allocation alone before certified native T47 is not enough
PASS 27/27 pure public panel/approval shapes; no game, no native runtime
```
