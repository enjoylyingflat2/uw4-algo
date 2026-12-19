# 李華梅 B｜綠角直接手航塞維亞：只準備、未執行

候選程式：`a78439f8936bc83dd9255f4dca452a262e4d73f5` 的 [candidate.diff](https://github.com/enjoylyingflat2/uw4-algo/blob/a78439f8936bc83dd9255f4dca452a262e4d73f5/worklog/bot02/reset/t32-t13-direct/candidate.diff)，SHA-256 `024d9334e505af9a292ae6505cc4bc6984284c111f95f1bc8a5122396d71319f`。**沒有新局、沒有新成績，沒有官驗帶**。只用現有 E113 53,612 刻（同標題、Li 3／503003／Core f65a9713691fa784f2ab7332ec59044dd190a08a／資料 8f495a4803c97ec0fa1136b9）。沒改 Core 或 main。

## 只測一件事

原先 T32→T30→T11→T13 改成 T32→T13。目標是真 T13 靠港，取得 E58/P17、從公會真正買下 #124（原有合法的委託→中斷→買回也可），水手不減、29/27 型與僚艦 #114 維持，滿補後恢復合法手動海面。**第一次離 T13 須 ≤7577 刻**；相對原 7769 省至少192刻＝4天。一到 T13 正常海面就結束短測，不會去 T15、更不是全局通關。沒有新增泊宿、補員、修理、海戰、救場或更改時間／亂數；航行器沒改。最終全局實效未知，不能拼接分段。

### 原局哪些是實測，哪些不是

[原日誌](https://github.com/enjoylyingflat2/uw4-algo/blob/46947ce06d1b2469d92e618459258cf6970e9115/worklog/bot02/reset/t47-e113-receipt/probe-stdout.log.gz.b64) 解壓 SHA-256 `efb7247786e92f9bdd1c1150d0e7916f33f57329f45f8aadd8922e596c35758d`，L69–77：

| 原局點位 | t | 可確認 |
|---|---:|---|
| T32 街道 |7038|n12647470，53,529,281 金，15 天是**出發前**的顯示；T30 到達 7526、航行 488，故隨後 T32 出港刻也是 7038 |
| T30／T11 街道 |7526／7721|兩段 488、195；T11 收 P7，買 #125，並未取得 #83 |
| T13 街道、買回 #124 |7769|E58、P17、#124 真；買後 n12649277、53,479,457 金、顯示可航行 30 天。原兩行確有接受後中斷、重新購買，不是預設有現貨 |
| T15 首入 |7990|該航段實耗 221，因此 T13 真離港為 7769；T15 首入 53,479,439 金，淨少18金，**不是單獨的碼頭收據** |

原 stdout **沒逐船印出 T13 離港的水糧，也沒有原碼頭 q54 的逐筆紀錄**。本短測不把 30 天或淨少18金冒充兩船裝載證據。f65 `PierRules.PortSupplyCalcAndSpread/SpreadSupply`、開局資料比例50、旗艦實錄 5 個 9 型艙＋標準27型 1 艙推得**全滿**型29=250水/250糧，型27=50水/50糧；API `InfoFlow.ShipView` 的逐船欄位就是同一正常船隻資訊資料。候選將於 T32 和 T13 各自主動核對真 q54/958 答是、兩船的實際水糧和最低人手、真正海面，T13 另取 q92、續航至少31天。不以艦隊加總代替：分給錯船也一律失敗。

### 終止和失敗解讀

- 以下才是成功：同一輸出有 `[T32-T13] actual T13 Ocean ...`，跟著 `[T32-T13 SHORT COMPLETE; STOP BEFORE T15]`。原全程驅動器會捕捉刻意的終止並記 `[R2 ERROR]`；這不是「完賽」，也不可單看程序 exit code 判成功。
- 其餘終止都不是成功。比較真同一端點時間，少 T11 的 P7/#125，P26、後續 P16 可代替部分對話角色，但尚無這條改線的全局證據。候選不碰 E113／W29 日期或操作數條件，不假設改線後仍可命中舊擷取點。
- 省192刻只是本地最低門檻；就算短測過，全程是否更快仍須獨立授權的完整局證明。無新前台或雲端程序在此跑測試；未開 GitHub Actions。

## 可重現的靜態預檢

在原 E113 15 個檔案（含 Sprint.csproj）清單 SHA `326ff6aa2bd69958c3f7960fa789ea7fc52268d422b3b5ebec4a6cd03ce6e53e` 的乾淨副本，以 `patch -p1 --fuzz=0 < candidate.diff` 就只替換 CampaignMed.cs、TapeSession.cs；其他檔含 SailingEngine.cs、所有下游分段不動。以既有原廠依賴和 SDK10.0.100 編建，不執行產物：

```sh
dotnet build Sprint.csproj -c Release -m:1 -p:GameRoot="$PINNED_GAME" -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers
```
當次實際結果：**0 errors／0 warnings，4.30 秒**。Sprint.dll SHA-256 `185dcbd92a665b255d58efe2bf812b1d70e16a8f05832b59f3511d491654b71b`（建置路徑也可能影響 .NET 產物雜湊）；CampaignMed.cs `150d583502b24d7f38271fbcb0e5b1901e7056f0f573e31626eed2dd3ed20f86`；TapeSession.cs `aca6cbb6770417f06bb3f654e9a3ce839acebc50a5be0a9967c7f30730620fa1`。f65 的 tracked Core 乾淨。**未跑遊戲、fixture 或 replay。** 兩個獨立審查與明確一次短測許可之前不得執行。

以下是實際獨立執行的純 C# 小程式；兩個方法自編建來源擷取，不引用遊戲或 Bot 程式，不從標題開局。結果 `PASS 16 isolated cases; no game/core DLL references`。只驗時間邊界、逐船滿載判斷，不證明航線／事件／最短時間。

```csharp
using System;
class Pure {
    internal static bool SeviTimeBudget(uint tick, int sailingTicks) => tick >= 7038 && tick <= 7577 && sailingTicks > 0 && (long)tick+sailingTicks <= 7577;
    internal static bool SeviFullStocks(int ratio,int rooms0,int rooms1,int w0,int f0,int w1,int f1)
        => ratio==50 && rooms0==5 && rooms1==1 && w0==250 && f0==250 && w1==50 && f1==50;
 static void Main(){
  int n=0;
  void Expect(bool actual,bool want){if(actual!=want)throw new Exception("case "+(n+1)); n++;}
  Expect(SeviTimeBudget(7038,539),true);
  Expect(SeviTimeBudget(7038,540),false);
  Expect(SeviTimeBudget(7037,1),false);
  Expect(SeviTimeBudget(7577,1),false);
  Expect(SeviTimeBudget(7576,1),true);
  Expect(SeviTimeBudget(7578,1),false);
  Expect(SeviTimeBudget(7038,0),false);
  Expect(SeviTimeBudget(7038,-1),false);
  Expect(SeviTimeBudget(uint.MaxValue,1),false);
  Expect(SeviFullStocks(50,5,1,250,250,50,50),true);
  Expect(SeviFullStocks(50,5,1,249,250,51,50),false);
  Expect(SeviFullStocks(50,5,1,250,249,50,51),false);
  Expect(SeviFullStocks(50,5,1,250,250,50,49),false);
  Expect(SeviFullStocks(50,5,1,50,50,250,250),false);
  Expect(SeviFullStocks(50,4,2,250,250,50,50),false);
  Expect(SeviFullStocks(49,5,1,250,250,50,50),false);
  Console.WriteLine("PASS "+n+" isolated cases; no game/core DLL references");
 }
}
```
