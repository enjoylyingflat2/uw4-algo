# 李華梅 A｜Bot02 實驗總表

只新增，不刪除先前結果。除特別註明，種子 503003、Core e63c7e7。遊戲日按 48 刻；「官驗」僅指釘版重播終點一致，不等於完賽。不同錄帶的證、金錢不能併算。最新工作另見 [Astra 交接](brain_handoff.md)。

| 日期（台灣） | 遊戲時間 | 試了什麼 | 實測結果 | 決定、原因 | 證據 |
|---|---|---|---|---|---|
| 12/13–14 | 開局～第 1224 天 | 東亞先拿第一證再往西 | 第472天13刻取得東亞證；後續第1224天仍 1/7 | 停整線。第一證可驗，後段慢，不是 2,000 天可行證據 | [東亞證提交](https://github.com/enjoylyingflat2/uw4-algo/commit/bd57e1195fa69353c3c48a6ced4f5e366d44413f) |
| 12/14 | 開局～第426天 | 提早走西線，先找地中海前置與財源 | 第426天已送花，仍沒有鍋的座標。地中海 1,000 不等於勢力第一 | 停微調，改先驗能不能讓對手真正退場 | [策略說明](strategy.md)、[早期西線](../../../worklog/bot02/503003-early-seville-e58/README.md) |
| 12/14 | 開局～第150天候選門 | 東南亞先清 F16；另測普通海戰能否當成通用清家手段 | 沒有第150天 E112 的證據；委拉克路斯另有三個首失船停的負例，非最終戰果 | 不靠「打贏一場」推論解散；改驗正常削股與尾港 | [策略說明](strategy.md)、[三場戰鬥負例](../../../worklog/bot02/503003-veracruz-battle-veto/README.md) |
| 12/14 | 第818～850天 | 先補北海外港，停戰穿越封鎖後立刻重宣 | 過得去、布利斯特買得到股；第850天英艦卻接到攻南特命令 | 停這版。停戰有用，但不能太早復戰 | [停戰對照](https://github.com/enjoylyingflat2/uw4-algo/tree/2f0e459d7c4b5db892b074dcf9e142cca5302de7/worklog/bot02/503003-north-truce-window) |
| 12/15 | 第836～924天 | 延六晚重宣，清掉布利斯特後用信清倫敦 | 第850天不派艦；第863天倫敦仍14%，原門未過。第870天外港清乾淨，第882天英軍真解散，第924天 2/7 | 留存單港清尾方法；不照此末端追新大陸，當時敵已封三港 | [官驗與重建](https://github.com/enjoylyingflat2/uw4-algo/tree/8b28a5a9f913c3136dc2908769f9a1e453e3c1df/worklog/bot02/503003-north-neutral-rollover) |
| 12/15 | 第575～605天 | 回較早加勒比局面，先清外港，最後一港才用信 | 第575天敵持24%、7%、5%；第一個進港航法沒趕上，改帆後第604天清掉外港，第605天 F19 無海戰解散 | 採用較早清家；避免後來三港各100%還得重新開股 | [加勒比早清](https://github.com/enjoylyingflat2/uw4-algo/tree/3aab2301916154006d9e2f73dcca19dd38dd887e/worklog/bot02/503003-caribbean-single-port) |
| 12/15 | 第605～699天 | 先取線索和三件普通寶物、再用持股與月結補勢力 | 第688天 E127，第699天勢力2,027並觸發 E298，仍1/7 | 續驗幽靈船；兩個劇情門分開計 | [兩個劇情門](https://github.com/enjoylyingflat2/uw4-algo/tree/ed8fe3844ea4e470e646e28adeb8831c7140ab81/worklog/bot02/503003-caribbean-two-gates) |
| 12/15 | 第715～731天 | 六次返港未中；改較短的正常航線，再比較是否操舵 | 第717天真遇。無舵版脫離，操舵版第729天擊沉，五船存活；第731天拿小刀。玩家實收65,000＋24,000，另台詞5,000給F1 | 採實勝線，預算只計真款；小刀不是證 | [脫離對照](https://github.com/enjoylyingflat2/uw4-algo/tree/426908623b7ce248a99a36d940584eacca5da45d/worklog/bot02/503003-caribbean-ghost)、[勝利取物](https://github.com/enjoylyingflat2/uw4-algo/tree/2f079ae37a23229b532b43747a47463370680a52/worklog/bot02/503003-caribbean-180) |
| 12/15 | 第742～890天 | 一支地方艦隊跑商，主隊繞南美取喀勞刀鞘及新大陸證 | 前四完整月淨匯190,920，首個不足月另虧5,274；第890天新大陸證，同局2/7 | 保留合圖航程與可用財源，不以單月預支 | [單隊新大陸證](https://github.com/enjoylyingflat2/uw4-algo/tree/2f99005ff3b3154b66bdbbea150c9327c78c55c5/worklog/bot02/503003-caribbean-proof) |
| 12/15 | 第924～1071天 | 在同一局重走北海停戰、開港和尾信 | 停戰過月避免派艦，仍遭一艘過境攻港，補一次；第1033天解散，第1071天同局3/7 | 採用單港清尾，留攻港反例；不移植另一局北海證 | [英軍退場](https://github.com/enjoylyingflat2/uw4-algo/tree/0a7bda7453530b65b6fc31567f8a2b7b24bccadb/worklog/bot02/503003-north-single-port)、[第三證](https://github.com/enjoylyingflat2/uw4-algo/tree/d5cf23d096d3db3d4045c55625b78ec3d9f17fef/worklog/bot02/503003-north-third-proof) |
| 12/15 | 第1108～1246天 | 北海裝12箱，西非投資過千 | 第1215天997，盧安達遭攻掉點；回聖多美補投，第1246天交貨得77,000及上半石板，仍3/7 | 續非洲；雙隊版改提早集中投資、不繞盧安達 | [西非交貨](https://github.com/enjoylyingflat2/uw4-algo/tree/f8a5ab350b4f53676c5cbfb410d3f3783418129a/worklog/bot02/503003-africa-saint-george) |
| 12/15 | 第1287～1479天 | 中立進莫三比克再開股；缺款取紅海寶物 | 紅海寶物實賣180,400；第1461天 F12 解散，第1479天官驗4/7 | 保留中立開圖與清家證據；改善時間和現金後再驗是否必繞 | [莫三比克](https://github.com/enjoylyingflat2/uw4-algo/tree/4089009997ca9764cba9950e57d17b045ea621c1/worklog/bot02/503003-africa-cape-sofala)、[非洲第四證](https://github.com/enjoylyingflat2/uw4-algo/tree/b488fef47029d8bef221ea5ae0aca76b2cd4e590/worklog/bot02/503003-africa-sofala-map) |
| 12/15 | 第1501～1630天 | 順路貿易加投資爭印度洋第一 | 第1614天首位，第1620天合出#158地圖，尚未取證；第1630天才真得印度證，同局5/7。已送碗，不用回京城 | 保留取證順序；月匯和回購不能用一個平均數替代 | [印度第五證](https://github.com/enjoylyingflat2/uw4-algo/tree/6f03543681c3283a65735b4b1bf8c49627994615/worklog/bot02/503003-india-fifth-proof) |
| 12/15 | 第1650～1738天 | 保中立開圖、集中寄信及賣寶籌款 | 第1738天現金246,416，F16六港535股；現價簡乘643,970，尚未計補空或回購 | 否決原線衝2,000天；樂觀估接下來月匯與削股仍不足且未含後續航程 | [東南亞停損](https://github.com/enjoylyingflat2/uw4-algo/tree/a6da84961896f3463b63da7187f39a5a79ad161a/worklog/bot02/503003-sea-aceh) |
| 12/15 | 第742～886天（新分歧） | 提早成立第二地方艦隊，調整南繞航點 | 成軍後最低1,117，賣回裝備後68,357；三完整月兩隊302,815，第二隊105,083。第886天真2/7，僅早165刻且當時少55,916 | 先續測；有收入不等於當下比舊線富，等同進度比較 | [雙隊新大陸](https://github.com/enjoylyingflat2/uw4-algo/tree/39099ae0699ec2ad6ffd3681838c84e8fd33bfb9/worklog/bot02/503003-dual-caribbean) |
| 12/15 | 第953～1072天 | 去程先開布利斯特，提早還萊姆、照原停戰後清尾 | 還款和雙售早18天14刻、多96,605；第1000天現金530,224；第1072天官驗3/7，晚21刻但多103,628 | 續；資金門已過，時間要從非洲追回 | [雙隊北海](https://github.com/enjoylyingflat2/uw4-algo/tree/b21dda6420d3a140ab071b752efe58aaada66c87/worklog/bot02/503003-dual-london) |
| 12/15 | 第1099～1187天 | 裝齊12箱，提早到綠角，只在聖喬治與聖多美集中投資 | 第1185天1,012；第1187天交貨及上半石板，比舊早59天12刻、多217,530 | 採用；不用繞盧安達等兩次月結 | [雙隊交貨](https://github.com/enjoylyingflat2/uw4-algo/tree/e8bdd7f2a7768606e48b76dd8361fa1ea1d4c373/worklog/bot02/503003-dual-cargo) |
| 12/15 | 第1220～1385天 | 正常開港；索法拉尾港只用信清，不花125,112買空股 | 第1372天未散；第1379天真解散，第1385天官驗4/7，較單隊早93天40刻、多65,450；現金292,459，#71未取 | 繼續，不為軟門盲花現金。另驗第1400天是否達400k | [兩港中段](https://github.com/enjoylyingflat2/uw4-algo/tree/2d865b42a0f365ef1867238290a346ac43cb3d09/worklog/bot02/503003-dual-mozambique)、[雙隊非洲第四證](https://github.com/enjoylyingflat2/uw4-algo/tree/fac94718dbbae6cbea93eb6b4b94191c70572dc9/worklog/bot02/503003-dual-sofala) |
| 12/15 | 第1400～1424天 | 用真現金檢查非洲出場，再取紅海寶物 | 第1400天409,478，未計#71，通過400k門；第1424天到卡利亥特實賣180,400，補給後620,244 | 續。未入帳的寶物沒有拿來墊第1400天門檻 | [後續錄帶](https://github.com/enjoylyingflat2/uw4-algo/tree/97c903d3cca84b38ae4f881e0973001aa46a9cda/worklog/bot02/503003-dual-india) |
| 12/15 | 第1461～1507天 | 跳過敵艦追來的 T76，先壓卡利亥特與 T40／41，再到 T38 | 第1483天達千，第1501天首次第一；第1507天拿#184、現金389,333，65,679筆官驗一致。比單隊同道具早85天6刻 | 採續走 T42 合圖，不將#184算成證 | [雙隊印度前置](https://github.com/enjoylyingflat2/uw4-algo/tree/97c903d3cca84b38ae4f881e0973001aa46a9cda/worklog/bot02/503003-dual-india) |
| 12/15 | 第1517～1530天 | 停戰返卡利亥特，保第一名合圖並海搜 | 第1530天16刻同局5/7，現金460,190，66,871筆官驗一致。較單隊早99天45刻、多412,139 | 續。東南亞有錢先投西側兩港，不照舊線只寄信；仍未過F16與鯊魚 | [雙隊第五證](https://github.com/enjoylyingflat2/uw4-algo/tree/8fb6d8403710fe5ea1eb64ad770ba1b204cc692e/worklog/bot02/503003-dual-veda) |

## 為什麼換

- **從前段各地分頭試，換到較早清加勒比：** 早拿一證不代表能順利收完；第 1224 天仍一證是明確反例。北海停戰對照證實，可利用中立過封鎖、先清外港切斷回購，再以信清最後一港。加勒比由第 575 天弱股切入，避開後段三港獨占的局面。
- **從單隊換雙隊：** 第 1738 天實盤有五證，卻沒有錢和時間清 F16。雙隊前三月的高收入也不能直接外推：第二證時反而少錢；直到第 953 天同進度才真有增益。非洲主要省在早到港、一次月結過門，以及不花錢填索法拉空股，不是只靠加一支隊。
- **目前尚無完賽證據。** 其餘路線判斷要繼續用同局遊戲天數、現金和實際取得的證比較，不能把兩局合成一份成績。
