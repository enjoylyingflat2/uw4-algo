# Bot02 李華梅 A｜T61 真 E34，首輪脫離｜未完賽

主角 3，seed 503003，Core `e63c7e7437531c3182a439eb2e4a905b3454ca9c`，資料指紋 `8f495a4803c97ec0fa1136b9`。從 [E127、E298 雙門](../503003-caribbean-two-gates/) 的 D699+14 n34963 原端出發。**D717+14 進 E34，D720+36 脫離戰線**。本端仍只有地中海 #149，**1/7**；E29、E299、#180 和 E56 都未達成。不要混入先前另一條北海 2/7 錄帶。

## 實測時間線

- T61 將 #114 所在的船寄放原港，確認船仍在，沒有賣。正常買入 4 艘同型船各 13,400，無需過日。整隊 10 日 / 43,200，酒館 176、招募 6 日 / 5,304、補給 1,600。D715+14 n35133 金 209,730，5 艘合計 320 人，水糧各 1,000。
- 只改真出港、返靠幾何。首趟由 (10840,7412) 半帆回轉；t34336 船在 (10837,7403)，距港心 48.85，已在 40px 以外，並非原地取消問靠。首次重新出現 #72 就答是。n35246 t34430 共 96 刻；兩句劇情後 n35249 `070df009fd96b872`，E34 在已發生清單，NavalBattleView，實際參與槽 3/62/70/70，#62 對應船 206、類型 38。水糧各 936。另一條相同 n35133 起點的六次較長折返均未觸發，此帶不含那六次，單次成功不代表必出。
- 基準只正常推進遊戲時間，不轉舵。n35416 t34596 的流程識別 `dq1#2278` 不是實際文字編號，對話為 #2024「提督，我們脫離戰線！」。關閉後回 OceanSceneView（n35417，rs `23f1eaa1118599c0`，金 209,730），仍無 E29。進場與勝利必須分開記錄。

## 復原

在空白目錄執行，`ALGO` 指向本分支，`GAME` 指向釘版遊戲。先還原 proof.jsonl（按鍵範本）、f19.jsonl、east.jsonl；本段精確保留 east.jsonl 的標頭與 34,963 條操作，續加 n34964 起共 454 條操作及結尾。

```sh
D="$ALGO/worklog/bot02/503003-caribbean-ghost"
python3 "$D/rebuild.py"
TAPE="$PWD/ghost.jsonl"
(cd "$GAME" && dotnet run -c Release --project src/Uw4.Bot -- video-tape --replay "$TAPE")
```

官方 exit 0：`無頭自重播：35417/35417 筆一致、終點簽章相同（192.4 秒）`。

獨立生成：將本目錄 Program.cs 與 `$ALGO/tools/video-tape-example/Gen.csproj` 複製到 `$ALGO/tools/repro-ghost`；遊戲目錄 uw4-game 與演算法倉庫並列。生成器不讀 ghost.jsonl，僅用 east.jsonl 的操作前綴與 proof.jsonl 按鍵範本。原操作標籤保留，地名以實際畫面為準。全程不改世界、不走測試自航、不設定戰鬥幀或相位。兩條復原途徑均已實測，結果逐位元相同。

```sh
dotnet run -c Release --project "$ALGO/tools/repro-ghost/Gen.csproj" -- "$GAME" "$PWD/proof.jsonl" "$PWD/generated.jsonl" "$PWD/east.jsonl"
cmp generated.jsonl ghost.jsonl
```

| 資料 | SHA-256 |
|---|---|
| 標頭及 n34963 | `330632587158caf960753eaac857863c405874898dbd9da0d61d238927e70a92` |
| 追加原始列含 end | `9c2857b8a998d779fc60205ea902dc89bdf33785abb278dd100433133134ed14` |
| gzip 9352 bytes | `a5dd14d8a10bdf7b1a82268526be6eec7d75ee5e579b2ab048e74d280f15030f` |
| ghost.jsonl | `0c6206a1e48bbefbb20039a6b2b7c94aff27cce8f94c2bbb5edea042ca2d6e0f` |
