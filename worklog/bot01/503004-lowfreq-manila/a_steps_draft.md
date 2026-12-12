# 玩家操作表（非合規證明）

步號含對話與鏡頭。提示取自錄帶，片段和文字沿用錄製端，若與畫面不符以重播核對。航向 0 北、64 東、128 南、192 西；刻數是實際經過的遊戲時間。

## 正常

|步號|看到|怎麼做|停在|
|---|---|---|---|
|1|標題|ChooseMenuItem 〔Index=1〕|選角色，t0|
|2|選角色|ChooseMenuItem 〔Index=3〕|人物狀態，t0|
|3|人物狀態|ChooseMenuItem 〔Index=0〕|EventBackView，t0|
|4–48|EventBackView：閱讀劇情|按下一句 × 45|城鎮街道（末句：閱讀劇情），t0|
|49|城鎮街道|OpenDeck|DeckPersonnelView，t0|
|50|DeckPersonnelView|DeckOp 〔Kind=0，Arg=14〕|DeckPersonnelView，t0|
|51|DeckPersonnelView|DeckOp 〔Kind=0，Arg=15〕|DeckPersonnelView，t0|
|52|DeckPersonnelView|DeckOp 〔Kind=6，Arg=0〕|城鎮街道，t0|
|53|城鎮街道|EnterFacility 〔FacilityId=5〕|GuildMenu 對話 #42，t0|
|54|GuildMenu 對話 #42：閱讀訊息|讀完關閉對話|GuildMenu，t0|
|55|GuildMenu|SelectGuildMenu 〔Index=2〕|LetterMenu 對話 #43，t0|
|56–57|LetterMenu 對話 #43：閱讀訊息|讀完關閉對話 × 2|LetterMenu（末句：閱讀訊息），t0|
|58–59|LetterMenu|ChooseMenuItem 〔Index=0〕 → 關閉對話|SelectForceView，t0|
|60|SelectForceView|ChooseMenuItem 〔Index=0〕|是非選擇 對話 #1304，t0|
|61|是非選擇 對話 #1304：選是|選「是」|SelectForceView 對話 #47，t0|
|62|SelectForceView 對話 #47：閱讀劇情|按下一句|LetterMenu，t48|
|63|LetterMenu|ChooseMenuItem 〔Index=6〕|GuildMenu，t48|
|64|GuildMenu|SelectGuildMenu 〔Index=5〕|城鎮街道，t48|
|65|城鎮街道|OpenDeck|DeckPersonnelView，t48|
|66|DeckPersonnelView|DeckOp 〔Kind=0，Arg=15〕|DeckPersonnelView，t48|
|67|DeckPersonnelView|DeckOp 〔Kind=0，Arg=14〕|DeckPersonnelView，t48|
|68|DeckPersonnelView|DeckOp 〔Kind=6，Arg=0〕|城鎮街道，t48|
|69|城鎮街道|EnterFacility 〔FacilityId=1〕|TradeMenu 對話 #48，t48|
|70|TradeMenu 對話 #48：閱讀訊息|讀完關閉對話|TradeMenu，t48|
|71|TradeMenu|SelectTradeMenu 〔Index=0〕|交易，t48|
|72|交易|SelectShip 〔ShipSlot=0〕|交易，t48|
|73|交易|BuySpecialty 〔OfferRow=2〕|交易，t48|
|74|交易|SelectShip 〔ShipSlot=0〕|交易，t48|
|75|交易|BuySpecialty 〔OfferRow=2〕|交易，t48|
|76|交易|SelectShip 〔ShipSlot=0〕|交易，t48|
|77|交易|BuySpecialty 〔OfferRow=2〕|交易，t48|
|78|交易|SelectShip 〔ShipSlot=1〕|交易，t48|
|79|交易|BuySpecialty 〔OfferRow=2〕|交易，t48|
|80|交易|SelectShip 〔ShipSlot=1〕|交易，t48|
|81|交易|BuySpecialty 〔OfferRow=0〕|交易，t48|
|82|交易|SelectShip 〔ShipSlot=1〕|交易，t48|
|83|交易|BuySpecialty 〔OfferRow=0〕|交易，t48|
|84|交易|ConfirmTrade|是非選擇 對話 #15，t48|
|85|是非選擇 對話 #15：選是|選「是」|交易 對話 #50，t48|
|86|交易 對話 #50：閱讀劇情|按下一句|TradeMenu，t96|
|87|TradeMenu|SelectTradeMenu 〔Index=3〕|城鎮街道，t96|
|88|城鎮街道|EnterFacility 〔FacilityId=3〕|是非選擇 對話 #54，t96|
|89|是非選擇 對話 #54：選是|選「是」|碼頭，t96|
|90|碼頭|SelectPierMenu 〔Index=0〕|出港方式 對話 #52，t96|
|91|出港方式 對話 #52：閱讀訊息|讀完關閉對話|出港方式，t96|
|92|出港方式|SelectDepartMenu 〔Index=0〕|海上 對話 #53，t96|
|93|海上 對話 #53：閱讀訊息|讀完關閉對話|海上，t96|
|94|海上|全帆|海上，t96|
|95–109|海上|維持航向 × 15，共 15 刻|海上，t111|
|110|海上|點舵輪 2:38 方向 (599,378) 〔Dx=31，Dy=-6〕|海上，t111|
|111–230|海上|維持航向 × 120，共 120 刻|海上，t231|
|231|海上|點舵輪 2:54 方向 (599,383) 〔Dx=31，Dy=-1〕|海上，t231|
|232–246|海上|維持航向 × 15，共 15 刻|海上，t246|
|247|海上|點舵輪 4:50 方向 (586,409) 〔Dx=18，Dy=25〕|海上，t246|
|248–262|海上|維持航向 × 15，共 15 刻|海上，t261|
|263|海上|點舵輪 6:31 方向 (557,414) 〔Dx=-11，Dy=30〕|海上，t261|
|264–323|海上|維持航向 × 60，共 60 刻|海上，t321|
|324|海上|點舵輪 7:19 方向 (547,408) 〔Dx=-21，Dy=24〕|海上，t321|
|325–339|海上|維持航向 × 15，共 15 刻|海上，t336|
|340|海上|點舵輪 8:01 方向 (540,399) 〔Dx=-28，Dy=15〕|海上，t336|
|341–370|海上|維持航向 × 30，共 30 刻|海上，t366|
|371|海上|點舵輪 7:08 方向 (550,409) 〔Dx=-18，Dy=25〕|海上，t366|
|372–437|海上|維持航向 × 66，共 66 刻|海上 對話 #54，t432|
|438–441|海上 對話 #54：閱讀訊息|讀完關閉對話 × 4|海上（末句：閱讀訊息），t432|
|442–448|海上|維持航向 × 7，共 7 刻|是非選擇 對話 #72，t439|
|449|是非選擇 對話 #72：選是|選「是」|城鎮街道，t439|
|450|城鎮街道|EnterFacility 〔FacilityId=1〕|TradeMenu 對話 #59，t439|
|451|TradeMenu 對話 #59：閱讀訊息|讀完關閉對話|TradeMenu，t439|
|452|TradeMenu|SelectTradeMenu 〔Index=0〕|交易，t439|
|453|交易|SelectShip 〔ShipSlot=0〕|交易，t439|
|454|交易|SellAll|交易，t439|
|455|交易|SelectShip 〔ShipSlot=1〕|交易，t439|
|456|交易|SellAll|交易，t439|
|457|交易|SelectShip 〔ShipSlot=0〕|交易，t439|
|458|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|459|交易|SelectShip 〔ShipSlot=0〕|交易，t439|
|460|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|461|交易|SelectShip 〔ShipSlot=0〕|交易，t439|
|462|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|463|交易|SelectShip 〔ShipSlot=1〕|交易，t439|
|464|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|465|交易|SelectShip 〔ShipSlot=1〕|交易，t439|
|466|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|467|交易|SelectShip 〔ShipSlot=1〕|交易，t439|
|468|交易|BuySpecialty 〔OfferRow=1〕|交易，t439|
|469|交易|ConfirmTrade|是非選擇 對話 #15，t439|
|470|是非選擇 對話 #15：選是|選「是」|交易 對話 #61，t439|
|471|交易 對話 #61：閱讀劇情|按下一句|TradeMenu，t487|
|472|TradeMenu|SelectTradeMenu 〔Index=3〕|城鎮街道，t487|
|473|城鎮街道|EnterFacility 〔FacilityId=3〕|是非選擇 對話 #54，t487|
|474|是非選擇 對話 #54：選是|選「是」|碼頭，t487|
|475|碼頭|SelectPierMenu 〔Index=0〕|出港方式 對話 #63，t487|
|476|出港方式 對話 #63：閱讀訊息|讀完關閉對話|出港方式，t487|
|477|出港方式|SelectDepartMenu 〔Index=0〕|海上 對話 #64，t487|
|478|海上 對話 #64：閱讀訊息|讀完關閉對話|海上，t487|
|479|海上|按住右鍵半秒 〔SailDelta=4〕|海上，t487|
|480–494|海上|維持航向 × 15，共 15 刻|海上，t502|
|495|海上|放開調帆鍵，維持航向半秒 〔SailDelta=0〕|海上，t502|
|496–510|海上|維持航向 × 15，共 15 刻|海上，t517|
|511|海上|點舵輪 1:24 方向 (590,361) 〔Dx=22，Dy=-23〕|海上，t517|
|512–661|海上|維持航向 × 150，共 150 刻|海上，t667|
|662|海上|點舵輪 12:06 方向 (575,353) 〔Dx=7，Dy=-31〕|海上，t667|
|663–782|海上|維持航向 × 120，共 120 刻|海上，t787|
|783|海上|點舵輪 12:28 方向 (579,354) 〔Dx=11，Dy=-30〕|海上，t787|
|784–798|海上|維持航向 × 15，共 15 刻|海上，t802|
|799|海上|點舵輪 12:06 方向 (575,353) 〔Dx=7，Dy=-31〕|海上，t802|
|800–829|海上|維持航向 × 30，共 30 刻|海上，t832|
|830|海上|點舵輪 8:49 方向 (537,387) 〔Dx=-31，Dy=3〕|海上，t832|
|831–845|海上|維持航向 × 15，共 15 刻|海上，t847|
|846|海上|按住右鍵半秒 〔SailDelta=4〕|海上，t847|
|847–861|海上|維持航向 × 15，共 15 刻|海上，t862|
|862|海上|放開調帆鍵，維持航向半秒 〔SailDelta=0〕|海上，t862|
|863–877|海上|維持航向 × 15，共 15 刻|海上，t877|
|878|海上|點舵輪 7:41 方向 (544,403) 〔Dx=-24，Dy=19〕|海上，t877|
|879–907|海上|維持航向 × 29，共 29 刻|是非選擇 對話 #72，t906|
|908|是非選擇 對話 #72：選是|選「是」|城鎮街道，t906|
|909|城鎮街道|EnterFacility 〔FacilityId=1〕|TradeMenu 對話 #66，t906|
|910|TradeMenu 對話 #66：閱讀訊息|讀完關閉對話|TradeMenu，t906|
|911|TradeMenu|SelectTradeMenu 〔Index=0〕|交易，t906|
|912|交易|SelectShip 〔ShipSlot=0〕|交易，t906|
|913|交易|SellAll|交易，t906|
|914|交易|SelectShip 〔ShipSlot=1〕|交易，t906|
|915|交易|SellAll|交易，t906|
|916|交易|ConfirmTrade|是非選擇 對話 #15，t906|
|917|是非選擇 對話 #15：選是|選「是」|交易 對話 #68，t906|
|918|交易 對話 #68：閱讀劇情|按下一句|TradeMenu，t954|
|919|TradeMenu|SelectTradeMenu 〔Index=3〕|城鎮街道，t954|
|920|城鎮街道|OpenDeck|DeckPersonnelView，t954|
|921|DeckPersonnelView|DeckOp 〔Kind=0，Arg=14〕|DeckPersonnelView，t954|
|922|DeckPersonnelView|DeckOp 〔Kind=0，Arg=15〕|DeckPersonnelView，t954|
|923|DeckPersonnelView|DeckOp 〔Kind=6，Arg=0〕|城鎮街道，t954|
|924|城鎮街道|EnterFacility 〔FacilityId=5〕|GuildMenu 對話 #69，t954|
|925|GuildMenu 對話 #69：閱讀訊息|讀完關閉對話|GuildMenu，t954|
|926|GuildMenu|SelectGuildMenu 〔Index=2〕|LetterMenu 對話 #70，t954|
|927–928|LetterMenu 對話 #70：閱讀訊息|讀完關閉對話 × 2|LetterMenu（末句：閱讀訊息），t954|
|929–930|LetterMenu|ChooseMenuItem 〔Index=3〕 → 關閉對話|SelectForceView，t954|
|931|SelectForceView|ChooseMenuItem 〔Index=0〕|是非選擇 對話 #1304，t954|
|932|是非選擇 對話 #1304：選是|選「是」|SelectForceView 對話 #74，t954|
|933|SelectForceView 對話 #74：閱讀劇情|按下一句|LetterMenu，t1002|
|934|LetterMenu|ChooseMenuItem 〔Index=6〕|GuildMenu，t1002|
|935|GuildMenu|SelectGuildMenu 〔Index=5〕|城鎮街道，t1002|
|936|城鎮街道|OpenDeck|DeckPersonnelView，t1002|
|937|DeckPersonnelView|DeckOp 〔Kind=0，Arg=15〕|DeckPersonnelView，t1002|
|938|DeckPersonnelView|DeckOp 〔Kind=0，Arg=14〕|DeckPersonnelView，t1002|
|939|DeckPersonnelView|DeckOp 〔Kind=6，Arg=0〕|城鎮街道，t1002|
|940|城鎮街道|EnterFacility 〔FacilityId=3〕|是非選擇 對話 #54，t1002|
|941|是非選擇 對話 #54：選是|選「是」|碼頭，t1002|
|942|碼頭|SelectPierMenu 〔Index=0〕|出港方式 對話 #76，t1002|
|943|出港方式 對話 #76：閱讀訊息|讀完關閉對話|出港方式，t1002|
|944|出港方式|SelectDepartMenu 〔Index=0〕|海上 對話 #77，t1002|
|945|海上 對話 #77：閱讀訊息|讀完關閉對話|海上，t1002|
|946|海上|點舵輪 2:29 方向 (598,376) 〔Dx=30，Dy=-8〕|海上，t1002|
|947–1051|海上|維持航向 × 105，共 105 刻|海上，t1107|
|1052|海上|點舵輪 2:46 方向 (598,381) 〔Dx=30，Dy=-3〕|海上，t1107|
|1053–1067|海上|維持航向 × 15，共 15 刻|海上，t1122|
|1068|海上|點舵輪 4:16 方向 (592,403) 〔Dx=24，Dy=19〕|海上，t1122|
|1069–1083|海上|維持航向 × 15，共 15 刻|海上，t1137|
|1084|海上|點舵輪 4:33 方向 (590,407) 〔Dx=22，Dy=23〕|海上，t1137|
|1085–1099|海上|維持航向 × 15，共 15 刻|海上，t1152|
|1100|海上|點舵輪 6:11 方向 (561,415) 〔Dx=-7，Dy=31〕|海上，t1152|
|1101–1220|海上|維持航向 × 120，共 120 刻|海上，t1272|
|1221|海上|點舵輪 6:59 方向 (551,411) 〔Dx=-17，Dy=27〕|海上，t1272|
|1222–1251|海上|維持航向 × 30，共 30 刻|海上，t1302|
|1252|海上|點舵輪 6:31 方向 (557,414) 〔Dx=-11，Dy=30〕|海上，t1302|
|1253–1282|海上|維持航向 × 30，共 30 刻|海上，t1332|
|1283|海上|點舵輪 6:11 方向 (561,415) 〔Dx=-7，Dy=31〕|海上，t1332|
|1284–1295|海上|維持航向 × 12，共 12 刻|海上 對話 #78，t1344|
|1296–1299|海上 對話 #78：閱讀訊息|讀完關閉對話 × 4|海上（末句：閱讀訊息），t1344|
|1300–1314|海上|維持航向 × 15，共 15 刻|海上，t1359|
|1315|海上|點舵輪 6:34 方向 (558,409) 〔Dx=-10，Dy=25〕|海上，t1359|
|1316–1555|海上|維持航向 × 240，共 240 刻|海上，t1599|
|1556|海上|點舵輪 6:11 方向 (561,415) 〔Dx=-7，Dy=31〕|海上，t1599|
|1557–1586|海上|維持航向 × 30，共 30 刻|海上，t1629|
|1587|海上|點舵輪 5:09 方向 (579,405) 〔Dx=11，Dy=21〕|海上，t1629|
|1588–1632|海上|維持航向 × 45，共 45 刻|海上，t1674|
|1633|海上|點舵輪 2:23 方向 (597,375) 〔Dx=29，Dy=-9〕|海上，t1674|
|1634–1648|海上|維持航向 × 15，共 15 刻|海上，t1689|
|1649|海上|點舵輪 1:16 方向 (586,362) 〔Dx=18，Dy=-22〕|海上，t1689|
|1650–1690|海上|維持航向 × 41，共 41 刻|海上 對話 #82，t1730|
|1691–1692|海上 對話 #82：閱讀劇情|按下一句 × 2|海上（末句：閱讀劇情），t1730|
|1693–1715|海上|維持航向 × 23，共 23 刻|是非選擇 對話 #72，t1753|
|1716|是非選擇 對話 #72：選是|選「是」|EventBackView 對話 #85，t1753|
|1717–1724|EventBackView 對話 #85：閱讀劇情|按下一句 × 8|城鎮街道（末句：閱讀劇情），t1753|
|1725|城鎮街道|EnterFacility 〔FacilityId=0〕|EventBackView 對話 #93，t1753|
|1726–1754|EventBackView 對話 #93：閱讀劇情|按下一句 × 29|城鎮街道（末句：閱讀劇情），t1753|
|1755|城鎮街道|EnterFacility 〔FacilityId=0〕|EventBackView 對話 #122，t1753|
|1756–1802|EventBackView 對話 #122：閱讀劇情|按下一句 × 47|廣場 對話 #169（末句：閱讀劇情），t1753|
|1803|廣場 對話 #169：閱讀訊息|讀完關閉對話|廣場，t1753|
