# 綠角 → 塞爾維亞短測 v2：完成預檢，沒有執行

**v1 `a78439f` 已 HOLD，不可執行。** 共用流程原本可能在額外海戰詢問或其他不明原生選單按下選項，且不能只從委託文字判定 #124 的種類。v2 加了短測專用的送出前檢查，沒有重寫航行器、遊戲本體、共用選單流程或下游分段。公開的 [v2 diff](https://github.com/enjoylyingflat2/uw4-algo/blob/6c2d77e937f52fb2ae386916f58d89cd19e4977b/worklog/bot02/reset/t32-t13-direct/candidate-v2.diff) 已原樣讀回，SHA-256 `870939eaf5ae92cd753560c4eeeb273373502f91e9bfe69091b2fb2d48744a64`；應再等兩份獨立的精確原檔審查和一次明確短測授權。未開遊戲、未跑 fixtures／replay、未建帶、沒有新成績。

## 送出前白名單，所有其他選擇直接停

- 開關只有 `UW4_SHORT_T32_T13=1`，未設定的原 E113 路線不變。精確原起點 T32 街道 t7038/n12647470，對照採用版原始日誌；在 T32 按原碼頭／手航流程，需正常 q54/958 和同樣兩船滿補。一次原生出港流程，無救場。
- 真海上只准原手航動作、已辨認的發現對話和原生停靠問句，**靠 T13 的答是必須是原版「在／停靠……」的完整目標港問句、q70–76（含 q75）**；其他有原生同構問句的港／村只能拒絕。支援海戰、補給村停靠、叛變、戰鬥、單挑、陸戰、未知事件選擇或其他詢問都不處理。出發後不可超過 t7577；時間從 T13 靠港同意起不再增加。
- E58 是正常靠港事件（招 P17），可能在 Core 最後寫入 T13 之前就播放。只認 Native E58 的不帶選項演出提示（Dialog/Popup/KeyWait），沒有 E58 選擇的預設第一項。到街道再檢查 T13/E58/P17。
- #124 可原生有現貨也可重演原先合法的公會委託。允許 q2863 前必須在公會已從**原生詳情窗所對應的同一槽**確認 T13 發的 kind7 #124，且畫面的總管問句真的提到該寶物，並非只看同樣文字的 q2864。q2854 只允許取消剛接的 kind7/T13/#124。q1260 需真的選過寶物第124號的資訊視窗，沒有尚在進行的委託，成交需 q1261/1271、費用實扣且道具持有。未知款項和問句不答。
- 到港與離港只准原幫手既有的真補給流程。q54/958 必須真在該港碼頭且是第一次補給；先確認該問才可答正版 q951/957 餘量重新分配；q961/962 顯示進入不足／調比例分支，當即停，不新增補給層。如果已入碼頭前真的滿（兩船實測水糧），可沒有問句；不是偽造收據。T13 q92 及具名 q93「離開塞爾維亞。」同時存在，兩船水糧 250/250、50/50、原人手及 #114，之後實到第一個手動 Ocean 畫面且 ≤7577，才記錄短測成功；立刻終止，不去 T15。前版 [原日誌和兩船推論](PREFLIGHT.md) 不等於原局的逐船觀察證據。

## 靜態驗證

- 原 Core `f65a9713691fa784f2ab7332ec59044dd190a08a`，資料 `8f495a4803c97ec0fa1136b9`。原 E113 15 檔清單 SHA `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e`。
- `patch -p1 --dry-run --fuzz=0` 對原 E113 成功，僅 `CampaignMed.cs`、`TapeSession.cs`。再建 0 warnings、0 errors（4.67 秒），SDK 10.0.100，同一預先編妥的原 Core 依賴。同一次 Sprint.dll SHA `19d40bfb53b1c5040ffed6b5c6ab422b36a5b37004b9cd11b5d2192f34c63506`，候選 15 檔清單 SHA `8701a5d6c148c2553c6b0b905f64a6da6e7d42b91aa87bd93db21f447a063625`：
```
2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0  CampaignAfricaIndia.cs
09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20  CampaignCaribbean.cs
fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f  CampaignCaribbeanPart2.cs
4b75639da886f84be60a36762d2a1bfcfef1241172bafe4e7a1916518ffa1dbb  CampaignMed.cs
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
2cde4070bf205b236f3e272fecd2af1d169e4025222decdb01029584b238039a  TapeSession.cs
```
- 下方是實際隔離測試單檔，從候選程式取出全同 predicates；無遊戲或 Core 參考。結果 `PASS 87 isolated predicate cases; no game/Core references`。整個原生流程和航速依然未實測。
```csharp
using System;
class Pure {
    private enum SeviStage { Depart32, Voyage, Dock13, E58, Buy124, Depart13 }

    internal static bool SeviTimeBudget(uint tick, int sailingTicks)
        => tick >= 7038 && tick <= 7577 && sailingTicks > 0 && (long)tick+sailingTicks <= 7577;

    internal static bool SeviFullStocks(int ratio,int r0,int r1,int w0,int f0,int w1,int f1)
        => ratio==50 && r0==5 && r1==1 && w0==250 && f0==250 && w1==50 && f1==50;

    // Local state supplied only from exact current native screen and preceding accepted prompt/action.
    private static bool SeviYesNo(SeviStage stage, int msg, bool yes, bool namedT13, bool normalDock,
        bool pier, bool primarySupplySeen, bool commission124, bool active124, bool shelf124)
        => stage switch {
            SeviStage.Voyage => yes ? msg is >=70 and <=76 && normalDock && namedT13 : msg is >=70 and <=76 && normalDock && !namedT13,
            SeviStage.Depart32 or SeviStage.Dock13 or SeviStage.Depart13 => yes && pier &&
                ((msg is 54 or 958 && !primarySupplySeen) || (msg is 951 or 957 && primarySupplySeen)),
            SeviStage.Buy124 => yes && (msg==2863 && commission124 || msg==2854 && active124 || msg==1260 && shelf124),
            _ => false
        };

 static void Main() {
 int n=0;
 void E(bool actual,bool want) { if(actual!=want) throw new Exception("case "+(n+1)); n++; }
 E(SeviTimeBudget(7038,539),true); E(SeviTimeBudget(7038,540),false);
 E(SeviTimeBudget(7037,1),false); E(SeviTimeBudget(7577,1),false);
 E(SeviTimeBudget(7576,1),true); E(SeviTimeBudget(7578,1),false); E(SeviTimeBudget(7038,0),false);
 E(SeviTimeBudget(7038,-1),false); E(SeviTimeBudget(uint.MaxValue,1),false);
 E(SeviFullStocks(50,5,1,250,250,50,50),true); E(SeviFullStocks(50,5,1,249,250,51,50),false);
 E(SeviFullStocks(50,5,1,250,249,50,51),false); E(SeviFullStocks(50,5,1,250,250,50,49),false);
 E(SeviFullStocks(50,5,1,50,50,250,250),false); E(SeviFullStocks(50,4,2,250,250,50,50),false);
 E(SeviFullStocks(49,5,1,250,250,50,50),false);
 bool Q(SeviStage s,int id,bool yes=true,bool named=false,bool dock=false,bool port=false,bool seen=false,
    bool offer=false,bool active=false,bool shelf=false) => SeviYesNo(s,id,yes,named,dock,port,seen,offer,active,shelf);
 for(int id=70;id<=76;id++){
    E(Q(SeviStage.Voyage,id,named:true,dock:true),true);
    E(Q(SeviStage.Voyage,id,dock:true),false);
    E(Q(SeviStage.Voyage,id,yes:false,dock:true),true);
    E(Q(SeviStage.Voyage,id,yes:false,named:true,dock:true),false);
 }
 E(Q(SeviStage.Voyage,75,named:true),false);
 E(Q(SeviStage.Voyage,1523,yes:false,dock:true),false);
 E(Q(SeviStage.Voyage,99,yes:true,dock:true),false);
 E(Q(SeviStage.Voyage,54,port:true),false);
 foreach(var s in new[]{ SeviStage.Depart32, SeviStage.Dock13, SeviStage.Depart13 }){
    E(Q(s,54,port:true),true); E(Q(s,958,port:true),true); E(Q(s,54),false);
    E(Q(s,54,port:true,seen:true),false); E(Q(s,951,port:true,seen:true),true);
    E(Q(s,957,port:true,seen:true),true); E(Q(s,951,port:true),false);
    E(Q(s,961,port:true),false); E(Q(s,962,yes:false,port:true),false); E(Q(s,947,port:true),false);
 }
 E(Q(SeviStage.Buy124,2863,offer:true),true); E(Q(SeviStage.Buy124,2863),false);
 E(Q(SeviStage.Buy124,2864,offer:true),false);
 E(Q(SeviStage.Buy124,2854,active:true),true); E(Q(SeviStage.Buy124,2854),false);
 E(Q(SeviStage.Buy124,1260,shelf:true),true); E(Q(SeviStage.Buy124,1260),false);
 E(Q(SeviStage.Buy124,1260,yes:false,shelf:true),false); E(Q(SeviStage.E58,54,port:true),false);
 Console.WriteLine($"PASS {n} isolated predicate cases; no game/Core references");
 }
}
```
