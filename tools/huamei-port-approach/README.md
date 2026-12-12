# 靠港候選小試（李華梅 A）
Approach.cs 是選點器，Program.cs 是離線測試。指定同版本編譯的 GameBin（Uw4.Bot/Core/Data.dll 同目錄）及遊戲資料根 GameRoot，.NET 10。
```sh
for name in anchor return july; do gzip -dc "$name.tape.gz" > "$name.tape"; done
dotnet build approach.csproj -c Release -p:GameBin="$GameBin"
probe() { dotnet bin/Release/net10.0/approach.dll "$GameRoot" "$@"; }
probe anchor.tape 19 a.tape auto
probe anchor.tape 20 b.tape auto
probe return.tape 22 c.tape auto
probe return.tape 22 d.tape bend
probe july.tape 19 e.tape auto
probe july.tape 19 f.tape direct
```
輸出檔必須不存在。每個輸入都是完整標題畫面起、種子503003的合法海上前綴，非改寫存檔；不互相拼接。auto 指由程式選手航航點，不是遊戲自動航行。direct 直達，bend 強制繞。只用起點當下風向、目的港位置與船位，60 px 內切下一點，實際由既有 SeaNavigator 轉帆、航行及避岸；它不保證中間點在水上。未進 TownSceneView、目的港不符、餘糧不足或彈出未支援畫面，不計抵港。這是對照試驗，不是 E93 過關。

|前綴|真港|相對風|選法|刻|人|水/糧|餘日|
|---|---|---:|---|---:|---:|---|---:|
|return 41688|伊斯坦堡|72|直達（自選）|111|114|273/272|23|
|同上|伊斯坦堡|72|硬繞|121|114|262/262|22|
|july 43687（跨月前）|雅典|150|兩折（自選）|95|114|184/185|16|
|同上|雅典|150|直達|116|114|183/185|16|

第一組起點 #11697 含一步轉帆，並重啟導航器，故與途中不重啟導航器的舊記錄不同；只比較同前綴。第二組是另一艘隊裝備狀態，勿跨組比較。早先 anchor 41334 風106且相對132時進雅典自選116、原直246，去克里特相對234時自選直54、繞63。僅三港小樣本，非全域保證。
