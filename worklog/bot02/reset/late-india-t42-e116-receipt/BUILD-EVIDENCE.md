# E116 同局收據｜構建證據

- 釘原採用 E113 15檔 manifest `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`；原370a1abd 異動檔 SHA `ae05eca842c57b8bb84c70e3820b4ea3094404f9a90c486a4a17ade601a1c75f`。新版二次 exact patch 含同一唯一修改檔 `CampaignAfricaIndia.cs` SHA `878af1378378fc72394e6c940425a9a1ddfdc13b5ab1bb444787340612217c3d`。完整 diff `7b6c86ab1ce1cfcc530ed93d9f63cca4969dc2c1844ce3cc6bc053a9e4ef4165`，對370a單點 diff `3b83bf7a5cfbf8974fd2b40ef07c073052ad587a31e2784f74781be51df030a3`。
- 生成時 assertion 把 T42 舊 gate 前、`Depart(42,…)` 後到原純 helpers、以及純段後逐字比較同；另核兩處 40329 和 q1522–1529 兩處同。其他14檔由雙渲染自原 manifest核完全不改，可重現：`python3 build-only.py "$E113_STAGE" "$PINNED_CORE" "$NEW_BUILD"`。釘 dirty guard 與既有 f65 data fingerprint / PASS5 / 6651/6651 讀驗全過。 
- SDK10.0.100，0錯0警，共9.756702s，71/71 純公開測試，沒有行動、Title、Core 或遊戲程序。本輪唯一托管執行是隔離的 `PublicLateIndiaTests.dll`（不連遊戲），源 SHA `c4ddf2e796519c10122dde5da6992cbd924a72dae816114ceed52cb58c18596a`，DLL `f44cec97e95ad7a54ee4c5f6d7b7c4f79d926696ec335c476298b78239113041`。原始報告 JSON SHA `1efbcc243b1c1ef70c60f48ec68a180c7e801295d7e8abdf206d5c7ab6dd8e34`；下列文字僅調整工作目錄前綴。

## 15 源 manifest
```text
878af1378378fc72394e6c940425a9a1ddfdc13b5ab1bb444787340612217c3d  CampaignAfricaIndia.cs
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

## 隔離編譯及公開條件測
```json
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T19:02:29.649135+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "7b6c86ab1ce1cfcc530ed93d9f63cca4969dc2c1844ce3cc6bc053a9e4ef4165",
  "native_game_launched": false,
  "rendered_sha": "3feb7b4cdb341427ababf0b834a56c31d5a495a4ea2c74d45d858bd72d09dd3c",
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
    "start": "2026-12-18T19:02:29.925434+00:00",
    "elapsed_s": 5.594075,
    "exit": 0,
    "sha256": "cad800a5752bd8d6c0e742d86a1a5b1b214c7ae1c854c6c3e346e9daa3ea1325"
  },
  "SprintAssembly_sha256": "25483ada1a6fac0056d59b5dbb2f9a15a8d04bbdec8df02550d2dfef35dc4802",
  "unit_source_sha256": "c4ddf2e796519c10122dde5da6992cbd924a72dae816114ceed52cb58c18596a",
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
    "start": "2026-12-18T19:02:35.522450+00:00",
    "elapsed_s": 3.846612,
    "exit": 0,
    "sha256": "f19aed469541e3fc1bb45964f48a93c5bb039bebf739b104b6a70abeb5bd373a"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/late-india-t42-e116-receipt-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll"
    ],
    "start": "2026-12-18T19:02:39.369380+00:00",
    "elapsed_s": 0.035684,
    "exit": 0,
    "sha256": "5513765b0a569afa1598890fb46df36d8fa2ae761a1e2ea334537a8ac8564dd3"
  },
  "end": "2026-12-18T19:02:39.405812+00:00",
  "wall_s": 9.756702
}
```

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-e116-receipt-build/stage/Sprint.csproj (in 87 ms).
  Sprint -> <CLOUD-WORKSPACE>/late-india-t42-e116-receipt-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.32
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-e116-receipt-build/public-unit-only/PublicLateIndiaTests.csproj (in 94 ms).
  PublicLateIndiaTests -> <CLOUD-WORKSPACE>/late-india-t42-e116-receipt-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.62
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
56 PASS E116 fully native within same Reach
57 PASS E116 untouched permits original single facility
58 PASS E116 real prequalified skip still permits one original facility
59 PASS E116 alleged Reach acquisition with no action
60 PASS E116 foreign epoch complete
61 PASS E116 foreign epoch pristine
62 PASS E116 initial completion is not a new receipt
63 PASS E116 preheld leaf is not a receipt
64 PASS E116 earlier playback is not original Reach
65 PASS E116 duplicated playback rejected
66 PASS E116 completed with no leaf
67 PASS E116 leaf with incomplete event
68 PASS E116 leaf and completion with no new play
69 PASS E116 receipt only leaf flag
70 PASS E116 event appeared without completion and leaf
71 PASS E116 only completion without new play
Pure public guard checks: 71/71
```
