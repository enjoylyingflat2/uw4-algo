# T83 觀測器 isolated build-only 證據

原 E113 採用 src manifest326ff6aa…核實，唯一異動 `TapeSession.cs` SHA256 `3d17a98bd0b6e26ce162a2a06a58afafe55be1e54ee0dd7bcd85d142748e87a2`，exact diff `0a399fc155c3df8c73123c0a56380e9e910e1cf3c1fb1bd84443930f1d7522cf`。兩次同源相同 manifest；proof 固定只有原 `Driver.Execute(op)`，post observer 沒有 Submit/Answer/ OpenRouteMap/RNG/行動模式；只在 opt-in 已終止時 veto 非必要的 unwind。採用前綴摘要數據三件只用已有 stdout，`verify-prefix.py` 當前 self-check 實得三錨 digest 都命中，沒有為建立這些證據啟引擎或重播。 

用 `python3 build-only.py "$E113_ORIGINAL_STAGE" "$PINNED_CORE" "$NEW_BUILD"`；腳本釘 f65 clean、8f495a 指紋、現成原 fixture PASS5 與 6651/6651，編譯 only；唯一執行是從本候選摘取的純 C# predicates（沒有遊戲 assembly 引用）。60項含 opt-in/off，exact anchors/peer/delta，具名 q100/358，q95/96反例、q102/q103、逐 Seq 跨兩筆被證或不成立、其它港 / truncated 或 noisy / silence、兩截止與清理 veto；0錯0警。原構建JSON SHA256 `77d60fdb1df4f7c55fbad1de20d7d088d29c5bec48a059da5d99c4c743f8c4c7`，共享以下僅更正工作區前綴。

## 完整 manifest 6ecdcfda1092c4fd296e50b157567ea3fbd747e0d72fd62cea91b4ba77386473
```text
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
e6728feb28a614ab68718dc1e12e1f9c8b47096736e52ff044e4e20f121223b2  CampaignMed.cs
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
3d17a98bd0b6e26ce162a2a06a58afafe55be1e54ee0dd7bcd85d142748e87a2  TapeSession.cs
```

## 真實建置
```json
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T20:38:03.915527+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "0a399fc155c3df8c73123c0a56380e9e910e1cf3c1fb1bd84443930f1d7522cf",
  "native_game_launched": false,
  "rendered_sha": "6ecdcfda1092c4fd296e50b157567ea3fbd747e0d72fd62cea91b4ba77386473",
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
    "start": "2026-12-18T20:38:04.064105+00:00",
    "elapsed_s": 4.858587,
    "exit": 0,
    "sha256": "8b2cd25a9389d849676c35926909ac4cbc1d1a850ec558da2e923d92a1c12818"
  },
  "SprintAssembly_sha256": "8968d3d42ca2ac2a6d70f9aefe7d129fcff2b05990b6164429283fcb8a456079",
  "unit_source_sha256": "4008cdb7a95fc1dca03e0a9522d597ef07496211619c435120852ed395a93d72",
  "unit-compiler.log": {
    "cmd": [
      "dotnet",
      "build",
      "PublicT83Tests.csproj",
      "-c",
      "Release",
      "-p:NuGetAudit=false",
      "-p:UseSharedCompilation=false",
      "--disable-build-servers"
    ],
    "start": "2026-12-18T20:38:08.924073+00:00",
    "elapsed_s": 3.538543,
    "exit": 0,
    "sha256": "8110b4a49b6c35bf89dfb6762c02e406bd6ae86182e4bbbc6b2b31546855b625"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/t83-native-rebound-verified-build/public-unit-only/bin/Release/net10.0/PublicT83Tests.dll"
    ],
    "start": "2026-12-18T20:38:12.462781+00:00",
    "elapsed_s": 0.039598,
    "exit": 0,
    "sha256": "496eb6bd64d645902d97c45271851f164dc591bca14200ecf5a785e7f3938df7"
  },
  "end": "2026-12-18T20:38:12.503138+00:00",
  "wall_s": 8.587634
}
```

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/t83-native-rebound-verified-build/stage/Sprint.csproj (in 78 ms).
  Sprint -> <CLOUD-WORKSPACE>/t83-native-rebound-verified-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.65
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/t83-native-rebound-verified-build/public-unit-only/PublicT83Tests.csproj (in 70 ms).
  PublicT83Tests -> <CLOUD-WORKSPACE>/t83-native-rebound-verified-build/public-unit-only/bin/Release/net10.0/PublicT83Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.34
```

```text
01 PASS unset always off
02 PASS zero always off
03 PASS wildcard is not opt-in
04 PASS exact opt-in
05 PASS T50 anchor
06 PASS before same tick
07 PASS n leap fails
08 PASS t leap fails
09 PASS early clock at expected n fails
10 PASS wrong town fails
11 PASS T84 anchor
12 PASS T83 anchor
13 PASS normal zero-clock next op
14 PASS normal timed next op
15 PASS missing consecutive op
16 PASS wrong returned record
17 PASS new world epoch
18 PASS time reverses
19 PASS last allowed original frame
20 PASS beyond operations
21 PASS beyond tick
22 PASS bounded relevant native IDs
23 PASS foreign IDs and null excluded
24 PASS adjacent permitted only clean
25 PASS adjacent no changed chart
26 PASS adjacent no truncated previous
27 PASS adjacent no truncated current
28 PASS adjacent no movement
29 PASS adjacent no rejected action
30 PASS adjacent same world tick
31 PASS native q100 win
32 PASS native q358 surrender
33 PASS known small siege fragment
34 PASS positive win has correct town
35 PASS other attacking faction not inferred
36 PASS other town not inferred
37 PASS q95 not a win
38 PASS q96 not a win
39 PASS silence and +10 unknown
40 PASS more than one plausible Q source
41 PASS gapped sequence unknown
42 PASS truncated wins cannot attribute
43 PASS tied adjacent native success
44 PASS adjacent not allowed by default
45 PASS adjacent noisy previous
46 PASS adjacent confusing sequence
47 PASS q102 market no player loss
48 PASS q102 q103 market player loss
49 PASS q102 other town
50 PASS market q103 wrong faction
51 PASS market missing player loss report
52 PASS market signal does not explain ten
53 PASS no positive share no attribution
54 PASS disabled always allows normal original exec
55 PASS enabled but no terminal leaves original exec
56 PASS terminal prevents original finally dispatch
57 PASS last exact T53 anchor
58 PASS last op with early clock is drift
59 PASS last op with wrong port is drift
60 PASS earlier op may be normal ocean
Pure public guard checks: 60/60
```
