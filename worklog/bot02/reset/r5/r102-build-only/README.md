# BOT02 R102｜T52 原生提前兩封壞話，僅編譯

**0 次遊戲／重播執行，不是新速度成績。** 以採用 E113 精確 15 檔為底；Core `f65a9713691fa784f2ab7332ec59044dd190a08a` 乾淨，資料指紋 `8f495a4803c97ec0fa1136b9`，原始正常標題種子 503003。採用者仍 **53,612 刻 D1116+44／七證 E54 E56 首 Title／未官驗**。

- 採用 [正常前綴](https://github.com/enjoylyingflat2/uw4-algo/blob/a06d12732a4760fd79b26e8d4b57f9ebee24b923/worklog/bot02/reset/r3/wind-after-loan.log#L303-L317) 確定原 T83、T53 不變；唯一試點是 T52 清完已返街 `t44548/n13990308`。基準同局 T51 E112 在 `t46403`；研究門 `≤46211` 包含這兩筆 +96，是至少192刻淨值門，不是預測。
- 只在 `BOT02_R102_T52=1` 走新路，其他值/未設維持 E113。只用既有參謀，不做 P3 移位、回復或人事救場；逐筆核艙室表、同船與水手不變。正常酒館3→Plan8→名稱及原生列ID F16/T50→顯示雅加達、庫恩商會、壞話的 q1121–1128；低成功匿名確認不按。每封真 q1129–1137 一次、精確 1000 金／+48刻才認列。第二封重新讀原生菜單；TavernFull、空列或非預期輸入就停，沒有補槽、休息、代答、讀私下槽或預測亂數。
- 原 T51 路徑、時間或 E112 條件不符就停，不加回航補股等替代操作；成功也只停真 T51 E112＋F16 cap98，不去 E263、不給片尾成績。原 T51 路線自身的正常作業仍由 E113 控制。trace 只記同一公開對話串 q398 對名與 q399/400；未見普通同局股表不報差分，不把同名既有信算作新信。原生到期窗 `44976–45168`／`45024–45216` 只是 t44548、t44596 發件的日結邊界，不入策略、不保證命中。
- 實際 SDK10.0.100 雙 source render 一致；隔離 .NET build **0 warning／0 error（6.33 秒）**，獨立靜態12項通過。DLL SHA-256 `f1c5f095c6bc441970f40958e01910d492a7c43f658b0598a8da6f565afd8d35`。沒有用 opt-in 啟動、不知現場菜單、是否接受兩封、結算或是否達標；目前等原生 guard review 與獨立的短局授權。

## 只重建，不執行

```sh
# E113_SOURCE 指採用 563aedde 的原始 15 檔 source（不需要 run artifacts）。
# CORE_DIR 指上述 Core，需已有該版 Uw4.Bot 依賴 DLL；FRESH_BUILD 指尚不存在的隔離目錄。
python3 render.py "$E113_SOURCE" "$FRESH_BUILD"
dotnet build "$FRESH_BUILD/Sprint.csproj" -m:1 -c Release \
  -p:GameRoot="$CORE_DIR" -p:NuGetAudit=false -p:UseSharedCompilation=false --disable-build-servers
```

`hooks.patch` 只列現有三檔的八個插入；`R102T52.cs` 是新增。全源 SHA 看 `build-evidence.json`。採用 [E113 原生結論](https://github.com/enjoylyingflat2/uw4-algo/blob/46947ce06d1b2469d92e618459258cf6970e9115/worklog/bot02/reset/t47-e113-receipt/RESULT.md) 和 [既有純建置雜湊](https://github.com/enjoylyingflat2/uw4-algo/commit/80599a785d11bd7d707d24ff61f03a1fd59e9e3) 不變。
