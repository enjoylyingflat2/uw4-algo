# 一場海戰可同時清掉多港尾股嗎？

**原碼結論：可以，不以擊沉整支艦隊為前提。** 下列是 f65 版普通海戰，不把海怪、逃走或 NPC 幫打算成同條規則。[來源：uw4-game f65](https://github.com/enjoylyingflat2/uw4-game/tree/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core)

1. `Flow/NavalBattleFlow.cs:637–685,719,776`：勝利結果 0，且 TargetOrRetreatFleetId 是玩家，才依玩家勝利結算。自己撤退、敵旗逃走、海怪走別段。`Rules/NavalBattleRules.Entry.cs:70` 預設目標玩家，`Flow/OceanFlow.cs:381,400,426` 友軍支援有時將目標設為該友軍。
2. `Rules/NavalBattleRules.Loot.cs:329–451`：依序查每個**當下**仍有首都、對我關係 2 的勢力；不是只查面前敵艦。所有活動港檢查勝利時我方座標相對港的 **MapX、MapY**（非海口），環繞 |dx|、|dy| 各 ≤3333。敵股槽 -2，低於1則移除；我原本就有持股才另得1。排序後同一敵槽可能被重扣，不把它列為穩定收益。角色 1、4 的 ×2 只加戰後勢力值，李華梅(3)無此加倍。
3. `Rules/RuleBook.cs:95–96`、`Rules/NpcFleetRules.AutoSiege.cs:404–427`：失港查解散；無港解散，餘一且國庫少於1000才會試賣船自救，失首都但非解散會遷都。海戰扣股不套用投資時的首都保底，1–2% 可一次清；3–4% 不保證，仍須 K8 或第二勝。若敵港回買至10%，一次 -2 通常不值得繞路。
4. `Rules/NpcFleetRules.AutoBattleEnd.cs:72–77`：NPC 自動戰（包括地方艦隊）只針對敗方、非無勢力、非逃走，以勝方艦隊位置算，仍可一次影響多港。

用 `data/town_statics.json` 對每群港取 x 交集 [max(MapX)-3333, min(MapX)+3333]，y 同理。以下測區不跨地圖邊線，列出的各港海口均落在相應交集。

| 目標港集合 | 共同 x | 共同 y |
| --- | --- | --- |
| F19 T65,66,64,67,68,70,61 | 8715..12581 | 5627..10757 |
| F16 T50,51,52,53,83,84,93 | 30875..34917 | 7483..13141 |
| F12 T34,36,75,37 | 21659..27205 | 9355..13093 |

範圍只保證候選港可被影響，不代表該局敵人只有這些據點，更不是每場會贏。

## 同線實測：三港同扣，但不要直接採用整局

沿用 [R3 WEST + R4](west-early.md)，503003，正常資源起局、不注入；此處為無帶試車，舵等價與官驗待核。只在目標兩港都剩1–2%且戰鬥主目標為自己時，替換既有退避迴圈的前115步：每兩步用一次舵輪對準敵主旗艦，遇白刃或決鬥走原來的畫面。**原始 log 的「海戰撤退」是函式共用的入場標頭，實際分支看 [R4 multicut] BEFORE、AFTER 和當下股數。**

| 選擇 | F19 退場 | #154 | 北海 T8 出發 | F12 退場 | T47 回程 | F16 退場 | 七證 E54 E56 回標題 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 原來撤退 |390+45|583+33|720+0|853+42|935+37|1048+34|1223+46|
| wfight 原信件＋短戰 |383+12|567+33|692+33|863+11|973+20|1087+2|1250+20|
| whold 先不寄兩封尾港信＋短戰 |386+14|555+31|690+37|832+16|912+19|1063+37|1239+29|

* wfight：t17109→17141，共32刻。T70 1% 在戰中 t17137 已先消失，不能歸功於勝利；接著 T65 72→70，T66 1→0。第一例省7日33刻清 F19，最後卻慢26日22刻。T34 之後回頭 T35，再到印度洋還有 T42→T77→T42 的折返；`SafeIndiaFirst()` 要求領先50，不是剛好第一，應考慮在 T42 本地補足。60,020刻，`00d59bdd604b71bf`，14,226,551 操作；引擎104.63s / CLI105.003s / 編譯4.869s。
* [whold 實測原始日誌](multiport.stdout.log)：先不向 T70、T66 投清尾信，T65 有兩封；t17671 開戰，位置 (9925,7677)，追 #38 主旗。t17700→17702 未跨一天，三港敵股 T65/T66/T70 **6/1/1 → 4/0/0**，回到海上 (9921,7597)。只花31刻，證實可同清兩港、並再扣另一港2%。但相對撤退，#154 提前28日2刻、回 T47 提前23日18刻，F16 退場反晚15日3刻，片尾慢15日31刻，**不採這整條路為最快**。59,501刻，`be4c517805ed6c64`，14,201,193 操作；引擎109.87s / CLI110.258s / 編譯5.434s。

### #154 前分段

`data/event_all_triggers_3.json`：E301 指向 V17，前置為 **第 126 號零基記錄＝E127（T65 總督府）**，不是 E126。`EventEngine.Trigger.cs:80–82,204–205` 直接讀 `_states[sequence]`，`records[126].event_number==127`；E128 要 #180、#187，設施3、區域6（`EventEngine.Trigger.cs:63–76`），並非指定伯南布哥。V2、V4、V7 是本線補給安排，不是這兩事件指定的門檻。whold 實測 T69→V2→V7→V4→V17 共 318+335+454+322=1429 刻；返程 V17→V4→V7→V2→T69 共660+820+453+307=2240刻；再搜 #154 用1495刻。去、回雙向 V2 鄰接航段目前各約 653、760 刻，有機會直航；V17→V4→V7 共1480刻，已接近31天續航上限，不能假設都能跳。

### 重現

按 [ui-sea.md](ui-sea.md) 還原基礎六檔到 repro，再用 [補充包](multiport.json.gz.b64) 補四支腳本：

```sh
python3 - <<'PY'
import pathlib,json,gzip,hashlib,base64
P=pathlib.Path
blob=base64.b64decode(P('multiport.json.gz.b64').read_bytes())
assert hashlib.sha256(blob).hexdigest()=='6301afe647abfeac36179eb8c0855202bc076c9559fa4cb8bfd5c98fa72cc628'
r=json.loads(gzip.decompress(blob))
P('repro/r3').mkdir(exist_ok=True)
for k in ('r3/wfight.py','r3/whold.py','fight.py','hold.py'):
    (P('repro')/k).write_text(r[k])
for k in ('wfight','whold'):
    assert hashlib.sha256(r[k]['stdout'].encode()).hexdigest()==r[k]['report']['run_sha256']
PY
cd repro
R4=early python3 r3/wfight.py "$GAME" wfight 56000000 --source "$SOURCE"
R4=early python3 r3/whold.py "$GAME" whold 56000000 --source "$SOURCE"
```
