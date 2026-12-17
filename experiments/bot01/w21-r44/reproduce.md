# R44 — combine the Surabaya hunt and market call

Research, no official tape. Seed 503003, f65. **53568 ticks (D1116+0)** vs R41 53691: −123 ticks (2d27). Seven, E54, E56 and first Title all true. No Core changes.

Rebuild [R41](../w21-r41/reproduce.md) from commit d1841331bc87e5812d4c8db06ac94204af9443ca then apply `git apply /path/to/r44.patch` in its generated Sprint directory before compiling. Keep all R41 settings (R3WIND_START=loan R3WEST_INN=0 R3WEST_CROSS=1 R3WEST_CARGO=1 R3WEST_E29=3 BASRA_REST=1 R5CAP=joint99 BOT02_MODE=x2 R5G=mix R6CASH=56000000); Release .NET 10, normal run r2 GAME OUT --notape. 5.25 s offline build, 105.449 s elapsed run.

Non-SPLIT lines through t46372 n13992415 identical to R41, F16 already out. At t47092 depart Malacca toward T84 instead of Aceh. 8th departure triggered E105 (R41: 7); win → dock 62 ticks; hand over #4 and buy one fin 48 ticks; return 207 ticks, retrieve #114. E263→E113 1989 vs 2168 ticks (−179); downstream gives 56 back. Ignore the inherited narrative saying the next trip will buy fins: actual cargo was already aboard. Not a claim of fixed savings across seeds.

```text
[gem01] commit=f65a9713691fa784f2ab7332ec59044dd190a08a data_fp=8f495a4803c97ec0fa1136b9
[Seg5] D966+4 (t=46372 n=13992372) ★★★麻六甲 E263 完成（SEA 已滿且無敵艦干擾！）立即組艦獵鯊！★★★ | T47 金=12,979,008 證=5/7 SEA=2249 EA=175 F16(cap=98,rel=4) [#63:OFF #64:OFF]
[R44] depart T47 t=47092 target=84
  [鯊魚 E105 觸發!!] 第 8 次出港 D992+6 開打！
[R44] won t=48044 tries=8 #4=True
[R44] dock T84 t=48106 #4=True eco=1637
[R44] fin t=48154 #4=False cargo=1
[R44] returned t=48361 cargo=1
[Seg5] D1007+25 (t=48361 n=13998493) ★已自麻六甲船塢領回 27 型大鷲像 #114！艦數=2 | T47 金=12,856,686 證=5/7 SEA=2289 EA=175 F16(cap=98,rel=4) [#63:OFF #64:OFF]
[Seg5] D1007+25 (t=48361 n=13998540) ★麻六甲 E113 完成！啟程赴關島 V20 (#185) → 馬尼拉 E114 (#159) → 海搜第六證 #152！ | T47 金=12,906,686 證=5/7 SEA=2345 EA=175 F16(cap=98,rel=4) [#63:OFF #64:OFF]
[Seg5] D1104+34 (t=53026 n=14188885) ★杭州 E108/E109 完成！出海搜第七證 #153！ | T54 金=7,266,754 證=6/7 SEA=2405 EA=958 F16(cap=98,rel=4) [#63:OFF #64:OFF]
    [航行 海搜東亞第七證 #153] D1105+0 pos=(33591,6616) wp=4/13(33640,6648) goal=(32372,7740) d=1658 h=76 sa=42 blk=0
[Seg5] D1108+39 (t=53223 n=14189262) ★★★第七證 #153 竹藝品的組合說明圖入手！(7/7 齊全！！耗197刻)★★★ | T54 金=7,266,254 證=7/7 SEA=2405 EA=1008 F16(cap=98,rel=4) [#63:OFF #64:OFF]
[FINISH] tick=53568 rs=8b9d41b3b4d5aec9 seven=True E54=True E56=True title=True
  ★★★ gem01 李華梅 A 版 全程標題完賽總結 ★★★
RESULT_JSON:{"seed":503003,"ok":true,"day":1116,"remTick":0,"tick":53568,"ops":14190317,"gold":7266254,"sec":105.05,"rs":"","err":null,"splits":{"seg1a_malacca":73,"seg1b_149":223,"seg2a_cayenne":274,"seg2b1_f19":376,"seg2b2_154":532,"seg3_148":658,"seg4_151":859,"seg5_end":1116},"flags":{"v4":true,"skipLon":true,"dualNow":true,"f64NoRem":false,"sell86":true,"singleIndia":true,"f16Factor":0.88,"f16Cap":440000}}

real	1m45.449s
user	1m45.300s
sys	0m5.484s
22ad229e8b78ab82bdd6b6ac58adaf1aa91feb6a2f1026b8af3b0887841502b8  full.log
289b40ed06713ee66d477ae42ce2f41a94f1137b7ba3636ff63e0399e050930b  r44.patch
```
