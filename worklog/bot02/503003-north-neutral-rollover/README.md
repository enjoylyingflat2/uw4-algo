# 李華梅 A｜延後再宣，讓月初分派落在中立期（未完賽）

種子 503003，核心 e63c7e7437531c3182a439eb2e4a905b3454ca9c，資料指紋 8f495a4803c97ec0fa1136b9。只有地中海 #149，仍是 1/7。北海 #174 是部件，不是證物；F4 尚未解散，未達 E124。此處是同一標題起始帶的分支測試，**不是正式交件，也不是遺失的 41736 操作版本**。

## 起點與結果

取[停戰窗口](../503003-north-truce-window/README.md)所附 n41723 帶的前 41381 行（標頭＋n1…41380，D836+30 真 #384）。原案立刻再宣，到 D850 時 #24 已被派往南特。此處改成正常住宿 6 晚再宣。布利斯特最後靠岸的航向依實際位置調整，非原航段逐刻相同；不得把兩帶差異全歸因於延後再宣。

* D842+30 仍中立，倫敦我88／英12、布利斯特英90。公會再宣，D843+30 文書到期刻 41022。南線進港：最後從 (19584,4307) 向東略偏北，直到 (19624,4304) 出現靠岸提示才選是。D847+4 補給後契1，D848+4 我1／英92，空7，不符合原先只補至多5的條件，沒有補股。兩封倫敦壞話到期刻 41284、41332。
* D850+4 月結中立，四隊全模式1，南特我100，T2、T3、T5皆混滿，英軍僅持倫敦與布利斯特。D855+4（t41044，n41737）真恢復交戰，倫敦我88／英12，布利斯特我1／英96空3，北海我1557／英658，現金124724。這裡解決了本月首派南特的問題，並不保證下月。
* D855 後的短測單列，**不是 n41737 官驗的一部分**。軍20兩次保席，D857–859 三封倫敦壞話，軍20再三次；單價1042。D860→861 倫敦英16→14；D861→862 英仍14，我84→82，#24 由在港轉出港，商軍池 6048/6316→12096/12632。不能拿信件到期數直接當淨減股。
* D863+4（t41428，n41819）倫敦我82／英14空4，布利斯特我97／英3，南特我100，無第三英港，北海我1854／英344，餘17524。三封到期刻 41668、41716、41716 尚未入帳。**否決原門**：倫敦英14 > 12；其餘布利斯特英≤5、無第三港、餘≥6000 均達。不能用將來的結算回填 D863。

## 另一個檢查：等兩艘都已靠港再收尾

從上述 n41819 原端續。D865+4 已見 #25 抵港；D866、867 各有一艘離港後，布利斯特英股 3→7→11。D869+4 #24 已靠，#46 泊倫敦，#8、#25 往倫敦，此時倫敦英10；軍投11（11462 金）。D870+4（t41764）布利斯特我100／英0，倫敦我82／英8，餘6056 金，英軍只剩倫敦一港。三封已結算。**此為另一個檢查通過，不改前項 D863 失敗，且仍無法證明永久不反攻。**

## 重現

在空工作目錄執行（Python 3，勿用 -O；會寫出四個檔，請避開同名舊檔）：

```sh
algo=/absolute/path/to/uw4-algo
game=/absolute/path/to/uw4-game
dir="$algo/worklog/bot02/503003-north-neutral-rollover"
python3 "$dir/rebuild.py"
out="$PWD"
(cd "$game" && dotnet run --project src/Uw4.Bot -c Release -- video-tape --replay "$out/rollover.jsonl")
```

腳本依序重建已推前帶 proof.jsonl，再還原 rollover.jsonl（n41737）、limit.jsonl（n41819）與 single-port.jsonl（n41872），逐檔驗 SHA-256。三個 gzip 均含末行 end，**不要額外補 end**。各自以表列的上一帶 n 為前綴，保留 n+1 行再接解壓增量。四個檔均是完整標題帶；無需也不可拼入其他世界狀態。

| 檔案 | 保留至 | 增量（含 end） | 完整帶 SHA-256 |
|---|---:|---|---|
| rollover.jsonl | n41380 | rollover.delta.jsonl.gz（7845 bytes） | efd93ad95c828113f791e6c42ceb35da1ab6d4b923306f1c0f4bbb8b1d2520dd |
| limit.jsonl | n41737 | limit.delta.jsonl.gz（2049 bytes） | 6bba647dc0d3e3e13c40b961f123dd6a664f4eb00b5172111a9352acc040599a |
| single-port.jsonl | n41819 | single-port.delta.jsonl.gz（1390 bytes） | cda4434e085fc0321c324b05d8f7c766f4c1968cdc352e30e57cfde7bb786ee5 |

* single-port 增量 gzip SHA-256：`eb6aeec52fdab9aa33cd9b68f1cc730223a9b1c08d7e2b8a9c3e2d28e6557137`，終點 rs `963cf8dd3bb77755`。
* rollover 增量 gzip SHA-256：`4e070155e5a601ae8b11c1cc4dc0a1f1c74d771a06bf3b85e599b22539d26e9a`，終點 rs `aa6fe67d612749cb`。
* limit 增量 gzip SHA-256：`985329a352cdf1fa235487d54ba811eac578ddb2699b8c471273bd9f6a844a0a`，終點 rs `04806a281dc10017`。
* 官驗：無頭自重播：41737/41737 筆一致、終點簽章相同（231.1 秒）
* limit 與 single-port 只做同前綴實跑，非另一次官方 CLI 驗證。

### 從操作重算

不是只解壓增量：亦可用 .NET 10 及同版遊戲從 proof.jsonl 逐步重送輸入。將本目錄的 Program.cs 單獨放在 `$algo/tools/bot02-rollover`，使用共用範例專案檔，不修改遊戲。本例預設兩個倉庫同層，遊戲資料夾名稱 uw4-game。命令如下：

```sh
p="$algo/tools/bot02-rollover"
mkdir -p "$p"
cp "$algo/tools/video-tape-example/Gen.csproj" "$dir/Program.cs" "$p/"
dotnet run --project "$p/Gen.csproj" -c Release -- "$game" "$out/proof.jsonl" "$out/regenerated.jsonl"
cmp "$out/regenerated.jsonl" "$out/rollover.jsonl"
```

附的 C# 測試器只至 D855 或 D863；D870 用 Python 還原操作帶。若要重做 D863 短測，在同一命令最後多加 `--through-863`，改輸出名稱並與 limit.jsonl 比對。前綴相同處檢查刻數與規則簽章，分歧後僅取原帶指令當模板、實際日程和簽章由釘版重新執行。程式遇意外會輸出 STOP，請以完整雜湊與官方 CLI 為準。