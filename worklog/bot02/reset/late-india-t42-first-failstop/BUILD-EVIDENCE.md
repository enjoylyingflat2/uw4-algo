# 兩項止損更正：isolated compile-only

前件 exact e2f15ef38dbd83894eaaefa6df174a9d195d7032；對前件三行小 diff SHA256 `6aedd135fbab6d781f4fde37342e2c144cc0f1531836f55ebd37f6470a115a6d`。對採用 E113 完整 patch SHA256 `123dede7101e436ae12a554788ca409fb7b3cb5e39aa315e2f647d6c02f74c92`。只動 CampaignAfricaIndia SHA256 `ae05eca842c57b8bb84c70e3820b4ea3094404f9a90c486a4a17ade601a1c75f`；原15檔 SHA manifest `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`。兩次用 exact patch dry render，相同新 manifest。建置腳本各驗 T42/T38 均是 40,425−96、以及讀取/分類各一完整 q1522–1529 條件，沒有調整其它 gate。Core f65 clean、原資料 fingerprint 8f495a、原 PASS5/6651兩日志均讀驗。 

原生遊戲 **未啟動**。本次唯一執行的托管程式是純 public predicates 55/55，未載 Core或遊戲程式。其 Program SHA256 `660aaeb9ac35754dd9b99b04bcf40f0500f4752872fd993e122409937e4fb997`，測試 DLL `1b0617b297406a933f7b193fd514d6a82a6188399f1117cd1065d7855c8001fc`，總牆鐘8.644706s。腳本即 `python3 build-only.py "$EXACT_E113_STAGE" "$PINNED_CORE" "$NEW_OUTPUT"`。原 build-report SHA256 `1134ff75d2b9953dbfc994289514a91a7b913ad83573c5041f94e4aac9727ca4`，下原文僅替換工作目錄前綴。

## 來源 manifest SHA256 644d60f12381ec5c888c6b4baf0c1e250f479ad9e070d33c3a8b12e160870a1d
```text
ae05eca842c57b8bb84c70e3820b4ea3094404f9a90c486a4a17ade601a1c75f  CampaignAfricaIndia.cs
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
2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047  TapeSession.cs
```

## 隔離建置與純測
```json
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T18:31:30.458229+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "123dede7101e436ae12a554788ca409fb7b3cb5e39aa315e2f647d6c02f74c92",
  "native_game_launched": false,
  "rendered_sha": "644d60f12381ec5c888c6b4baf0c1e250f479ad9e070d33c3a8b12e160870a1d",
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
    "start": "2026-12-18T18:31:30.721488+00:00",
    "elapsed_s": 4.923499,
    "exit": 0,
    "sha256": "61439c41ba81e48efcb559e5163b3082f98ef44c98eb22a3fe0a5600b803eb59"
  },
  "SprintAssembly_sha256": "e625b6407dbf0bdfb3bfb830c09e3aefac5f22ea109b725d38f76bb6606e2e93",
  "unit_source_sha256": "660aaeb9ac35754dd9b99b04bcf40f0500f4752872fd993e122409937e4fb997",
  "unit-compiler.log": {
    "cmd": [
      "dotnet",
      "build",
      "PublicLateIndiaTests.csproj",
      "-c",
      "Release",
      "-p:NuGetAudit=false",
      "-p:UseSharedCompilation=false",
      "--disable-build-servers"
    ],
    "start": "2026-12-18T18:31:35.646101+00:00",
    "elapsed_s": 3.418071,
    "exit": 0,
    "sha256": "6772334d82ce9d2ffefbd25999fb653e0e5b192e891b9a5ebe9f07d188d55ee6"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/late-india-t42-first-failstop-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll"
    ],
    "start": "2026-12-18T18:31:39.064741+00:00",
    "elapsed_s": 0.03698,
    "exit": 0,
    "sha256": "34f7a2d3add8091e61f0a62c6b27da2a431eda13165b9e481e72e5ba2874ebbf"
  },
  "end": "2026-12-18T18:31:39.102908+00:00",
  "wall_s": 8.644706
}
```

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-first-failstop-build/stage/Sprint.csproj (in 74 ms).
  Sprint -> <CLOUD-WORKSPACE>/late-india-t42-first-failstop-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.68
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-first-failstop-build/public-unit-only/PublicLateIndiaTests.csproj (in 63 ms).
  PublicLateIndiaTests -> <CLOUD-WORKSPACE>/late-india-t42-first-failstop-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.23
```

```text
01 PASS exact T37 anchor
02 PASS one tick drift
03 PASS one input drift
04 PASS different seed
05 PASS wrong scene
06 PASS missing fourth proof
07 PASS old Indian map
08 PASS ordinary supply
09 PASS native bailout marked
10 PASS under-crewed marked
11 PASS rejected ordinary repair not a payment
12 PASS paid repair marked
13 PASS unplanned support marked
14 PASS native recruit quote paid
15 PASS native recruit quote rejected
16 PASS native recruited receipt
17 PASS native continuation quote shows moved path
18 PASS unplanned inn
19 PASS the one native inn
20 PASS multi-inn not exception
21 PASS native full departure
22 PASS departure advanced
23 PASS not Ocean
24 PASS no q92
25 PASS duplicate q93
26 PASS native battle before departing
27 PASS water short
28 PASS food short
29 PASS unproved full target
30 PASS one true night
31 PASS extra night
32 PASS no confirmed lodging
33 PASS no native sleep narration
34 PASS inn unexpected departure
35 PASS inn battle
36 PASS proof bound inclusive
37 PASS proof late by one tick
38 PASS proof missing
39 PASS not normal open ocean
40 PASS proof diverted
41 PASS terminal bound inclusive
42 PASS terminal late by one tick
43 PASS terminal not first T47 street
44 PASS terminal changed fleet
45 PASS terminal past Southeast Asia start
46 PASS every native quest modal 1522
47 PASS every native quest modal 1523
48 PASS every native quest modal 1524
49 PASS every native quest modal 1525
50 PASS every native quest modal 1526
51 PASS every native quest modal 1527
52 PASS every native quest modal 1528
53 PASS every native quest modal 1529
54 PASS lower adjacent non-quest modal
55 PASS upper adjacent non-quest modal
Pure public guard checks: 55/55
```
