# R98: one bona fide two-line London transaction, full run slower

Patch c546d5537f7abfa13b1090da4504735c15cf6ce0. Exact R94 pinned f65a9713691fa784f2ab7332ec59044dd190a08a/data 8f495a4803c97ec0fa1136b9, true title seed503003, original politics/crew/layout and no extra trade, R98_LONDON_CART=1. Build 0 errors, 3 existing warnings, run exit0 --notape. Full log sha256 6fbde8c641e442fed0db0126f19e82dc603e4a9f58a07e0fbcb2670573edc778; merged pins cabb9ac5e5df5a8a419190db673b730c3dd2eb60f0d931f3337cb9236bcd3877.

Normal real #90/#91 quotes each quota23. Current peaceful London at t28813, with all active F4 document orders resolved and 84/10/19/19 crew and original convoy. Actual single cart 5 guns+2 cannons, cost10,550, one confirmation; inventory 5/2 and same political/fleet/safe-store guards passed at t28861 (+48 vs prior 2×48 to t28909). Only mergeable R94 same-port paid cargo pair found. Oslo armor was one line; T84 fin actually one receipt; staff, donation, replenishment not commercial cart settlements.

| Milestone | R94 | R98 | R98−R94 |
|---|---:|---:|---:|
| True guns/cannons ready | 28909 | 28861 | −48 |
| F4 dissolved | 30324 | 30222 | −102 |
| #148 | 31550 | 31380 | −170 |
| #151 | 37357 | 36784 | −573 |
| F16 dissolved | 43768 | 44640 | +872 |
| E263 | 43999 | 45004 | +1005 |
| E113 | 46003 | 47288 | +1285 |
| #152 | 47413 | 48699 | +1286 |
| Title | 51632 | 52984 | **+1352** |

R98 same run seven/E54/E56/Title true; 1,103d40t, 14,127,596 ops, signature `49907473a9c1bd82`, 135.8s. Exact R94 post-E113 optimization is guarded by original history and did not fire on this different late arrival; no attribution by ownership flags or blame to a single downstream mechanism without receipts. **Not adopted, no retry.**

```text
[R98] t=28813 gate=True quote quotas 23/23
[R98] true cart 5 guns + 2 cannon expense=10550 t=28813
[R98] verified native combined receipt t=28813->28861 paid=10550
[Seg3] D629+30 (t=30222 n=13430032) ★★★克利福德軍 F4 正式解散！！★★★ | T1 金=30,102,466 NS=2045(F5=982) F4(cap=98,rel=4) [T0:100/0 T1:96/0]
[Seg3] D653+36 (t=31380 n=13432680) ★★★第三證 #148 狩獵神烏爾的弓箭入手！(3/7，舊線 D1071+31，耗419刻)★★★ | T8 金=30,066,918 NS=2225(F5=1000) F4(cap=98,rel=4) [T0:100/0 T1:96/0]
[Seg4] D766+16 (t=36784 n=13928942) ★★★第五證 #151 雷格·貝達入手！(5/7，耗386刻)★★★ | T42 金=15,289,658 AF=1539 IN=1761 F12(cap=98,rel=4) 船=2 軍貨=0/0/0
[Seg5] D930+0 (t=44640 n=13939873) ★★★庫恩商會 F16 正式解散！！★★★ | T52 金=14,682,699 證=5/7 SEA=2101 EA=175 F16(cap=98,rel=4) [#63:T34/s5/n-3k #64:OFF]
[Seg5] D937+28 (t=45004 n=13940543) ★★★麻六甲 E263 完成（SEA 已滿且無敵艦干擾！）立即組艦獵鯊！★★★ | T47 金=14,682,609 證=5/7 SEA=2101 EA=175 F16(cap=98,rel=4) [#63:T34/s5/n-3k #64:OFF]
[Seg5] D985+8 (t=47288 n=13947321) ★麻六甲 E113 完成！啟程赴關島 V20 (#185) → 馬尼拉 E114 (#159) → 海搜第六證 #152！ | T47 金=14,602,288 證=5/7 SEA=2162 EA=175 F16(cap=98,rel=4) [#63:T34/s5/n-3k #64:OFF]
[Seg5] D1014+27 (t=48699 n=13950031) ★★★第六證 #152 庫德利之衣入手！(6/7，耗140刻)★★★ | T49 金=14,596,394 證=6/7 SEA=2222 EA=175 F16(cap=98,rel=4) [#63:T34/s5/n-3k #64:OFF]
[FINISH] tick=52984 rs=49907473a9c1bd82 seven=True E54=True E56=True title=True
```
