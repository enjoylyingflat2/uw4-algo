# 晚印度 T42→T38 exact 建置證據（沒有 native 遊戲）

- 釘原 [E113 53,612](../t47-e113-receipt/RESULT.md) 15 檔 manifest SHA256 `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`。只有 CampaignAfricaIndia 改，rendered SHA `6020458e502f81140a50bdd642f84c70f83339f1e5300901ecd6a6b49205fb85`。exact patch SHA256 `0ea28c4d7b614d7d208c9f8b9507997bf52559219a173ace50193fd69716017c`；本機生成兩次，以 `patch --fuzz=0` 接同底，十五檔 manifest 兩次相同，另以 cmp 核 Tapes/Navigation 未變。
- 用 [build-only.py](build-only.py) 雲端 `python3 build-only.py "$EXACT_E113_STAGE" "$PINNED_GAME" "$NEW_BUILD"`，SDK10.0.100，Core f65 乾淨、data fingerprint 8f495a、原5 fixtures和6651/6651樣帶舊驗證讀回。本輪只是托管程式編譯 **0錯0警**、獨立 public predicates 45/45（純布林／整數／公開對話號測試，不啟動遊戲、也不代表 native runtime 局部實測）。構建 + 純測總牆鐘 8.825255s。候選 exact DLL `259b22349cc29e336fa5f94889d92951767f4f0c6abe025e4a79d955b9836261`。
- Core Native: [E116/117 trigger](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L118-L119), [E274–276](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/data/event_all_triggers_3.json#L276-L278), [Influence 排名細則](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Events/EventConditions.Fleet.cs#L282-L306), [原生旅館一晚及 q1387/q1388](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Rules/InnGuildRules.cs#L53-L74)。策略與獨立審另看 [PREFLIGHT](PREFLIGHT.md) 及 [diff](late-india-t42-first.cs.diff)。
- 原始構建 JSON SHA256 `cec5a8ae146ac68d8e15e47e3e7b120a073ce157168bfe686507575bee4bf876`；以下公共段只換絕對 workspace 路徑為 `<CLOUD-WORKSPACE>`，原檔雜湊保留。45項純測由 exact 候選原檔抽出 helper 和此樹文本，組成源 SHA `cfa93509297632eb7212d0a281efd2baf3fa8377a3a275aced7ed3adeabdd164`，獨立測試 DLL SHA `e0b93eac294b109f3c86c70f6dac2c0b0358a1b8775e32c14bbad9ce2f25c23b`。

## 15 個來源 manifest：9bc668e5195c7e6d39ac75034abcc83a1553d0bcbd935c6ac6f12c2ef8bc52b5
```text
6020458e502f81140a50bdd642f84c70f83339f1e5300901ecd6a6b49205fb85  CampaignAfricaIndia.cs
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

## 建置記錄
```json
{
  "mode": "compile and pure helper tests only",
  "start": "2026-12-18T18:06:42.294763+00:00",
  "core": "f65a9713691fa784f2ab7332ec59044dd190a08a",
  "data_fp": "8f495a4803c97ec0fa1136b9",
  "baseline": "326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e",
  "diff": "0ea28c4d7b614d7d208c9f8b9507997bf52559219a173ace50193fd69716017c",
  "native_game_launched": false,
  "rendered_sha": "9bc668e5195c7e6d39ac75034abcc83a1553d0bcbd935c6ac6f12c2ef8bc52b5",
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
    "start": "2026-12-18T18:06:42.520289+00:00",
    "elapsed_s": 5.397064,
    "exit": 0,
    "sha256": "e8707b6290a061f52d3ae5f370148690fc1bc7b4334f2957f0a5f9773f013577"
  },
  "SprintAssembly_sha256": "259b22349cc29e336fa5f94889d92951767f4f0c6abe025e4a79d955b9836261",
  "unit_source_sha256": "cfa93509297632eb7212d0a281efd2baf3fa8377a3a275aced7ed3adeabdd164",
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
    "start": "2026-12-18T18:06:47.919817+00:00",
    "elapsed_s": 3.162565,
    "exit": 0,
    "sha256": "1562735e087f044675d300b33b423de84e921fc758e9e8e3460c01fb1bd2117f"
  },
  "public-unit.log": {
    "cmd": [
      "dotnet",
      "<CLOUD-WORKSPACE>/late-india-t42-first-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll"
    ],
    "start": "2026-12-18T18:06:51.082542+00:00",
    "elapsed_s": 0.036559,
    "exit": 0,
    "sha256": "31812a4841826eb5d4b01cee79089e80971c4d07f81a4f53763e0a7694d0643a"
  },
  "end": "2026-12-18T18:06:51.119995+00:00",
  "wall_s": 8.825255
}
```

```text
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-first-build/stage/Sprint.csproj (in 78 ms).
  Sprint -> <CLOUD-WORKSPACE>/late-india-t42-first-build/stage/bin/Release/net10.0/Sprint.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.13
  Determining projects to restore...
  Restored <CLOUD-WORKSPACE>/late-india-t42-first-build/public-unit-only/PublicLateIndiaTests.csproj (in 81 ms).
  PublicLateIndiaTests -> <CLOUD-WORKSPACE>/late-india-t42-first-build/public-unit-only/bin/Release/net10.0/PublicLateIndiaTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.97
```

## 純測原始輸出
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
Pure public guard checks: 45/45
```
