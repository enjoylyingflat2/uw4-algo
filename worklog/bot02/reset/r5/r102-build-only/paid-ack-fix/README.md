# R102｜原生扣款後單一確認補正（建置與純測，仍 HOLD）

**未啟動 Sprint、遊戲或重播；沒有新日數。** [前版 7fc1d497](https://github.com/enjoylyingflat2/uw4-algo/tree/7fc1d497c74ebb9db4d50473fc916c28da1b6089/worklog/bot02/reset/r5/r102-build-only) 保留但不准跑。雙審發現它會在第一封已扣款但日期未推進時，把普通原生暫停誤當未知劇情，直接停止。

- 釘版 [PlanFlow](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Flow/SchemeFlows.cs#L194-L215) 先紀錄具名 Yes、同一參謀的 q1129–1137 和 1000 金扣款；[時間派送](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Core/Time/PendingEventDispatcher.cs#L19-L29) 得等玩家正常讀完才推日。這條 q1129–1137 本身不複誦城名，來源靠剛才具名 q1121–1128 的 Yes 與公開逐句序號精確綁定，不能用另一輪或只看到一句套台詞。
- 只有同一次 T52、前＋48刻、實已 −1000、`SelectTownView` 底頁及前景、等待中、無另個詢問或劇情、剛有兩條連續原生記錄（具名 Yes 和同參謀、同原生樣板的唯一前置回執）時，才可發**一次**正常 `AdvanceDialog`。送完須是真 `TavernMenu`、＋48／−1000、該回執不變且沒有其他訊息。不過就留 `STOP`，不能再按、退款或回頭修。一般 Notes 和舊選單不變。
- 原截止 `T51 E112/cap98 ≤ 46211`、兩封、時鐘起錨、無 opt-in 的採用線、E263 前停止與原路護欄不改。日誌報具名通知數、成／敗配對和未配對數；沒成敗收據就是 `unknown`。一律不歸因新舊哪一封，不從該通告猜股數。
- 採用 E113 15 原檔上雙生成 17 檔完全相同，雙次 .NET 10.0.100 編譯皆 **0警告／0錯誤**（5.51／4.27秒）且兩 DLL 逐字相同：`d1e585dc5481da5a412077f8c236de6b59e2f6add010285374b5997feebe19b4`。獨立純 C# gate 程式跑 **47/47**，不連任何 Uw4 DLL；測試中的數字不是遊戲紀錄。這只能解除編譯／靜態阻礙，是否現場真的看到約款、付兩封、結算達標還不知道。

## 保全及重建（不開遊戲）

從修正子資料夾本身執行，`$E113_SOURCE` 是原採用15檔，`$FRESH_BUILD` 是尚不存在目錄，`$CORE_DIR` 是已備妥相符 Core 依賴的釘版：
```sh
python3 render.py "$E113_SOURCE" "$FRESH_BUILD"
dotnet build "$FRESH_BUILD/Sprint.csproj" -m:1 -c Release -p:GameRoot="$CORE_DIR" \
  -p:NuGetAudit=false -p:UseSharedCompilation=false -p:DebugType=None -p:DebugSymbols=false \
  -p:Deterministic=true "-p:PathMap=$FRESH_BUILD=/_/r102" --disable-build-servers
```

純 gate 測試：把 `R102PaidAck.cs`、`guard-checks.cs`、`Guard.csproj` **三檔**複製到另一空資料夾，再 `dotnet build Guard.csproj -c Release`，只執行該資料夾的 `Guard.dll`。不得執行 `Sprint.dll`。 `fix.patch` 對比未修的控制器，兩版的原始三檔 hooks 完全相同。執行下一個實驗仍須獨立過審及授權。
