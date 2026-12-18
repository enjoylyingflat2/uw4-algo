# 倫敦 E123 已實播，瑪麗收禮對白實測（未完賽）

f65 true Title 503003，重現 T0 t8741/n11783815。按原始順序完成柏格斯統酒館 E123（i16→i17→i20…i42），正常進入酒館。先按兩輪瑪麗 q64、再對 P215 的 q991 應答。**實際感謝是 P215／q992「真的！？太開心了！謝謝，我一定會好好珍惜！」**，不是先前推定 q1166。第二輪在這一則明確已看見的普通說話停下（t8741/n11783855），沒有做勢力刷取、E256 或 E257。下一輪只允許這個收禮動作後的 P215/q992 並核對 Mark2、#128 真消耗、扣款與零刻，仍不可視為 E257 完成。

```diff
--- a/Flag19London.cs
+++ b/Flag19London.cs
@@ -36,7 +36,44 @@
             }
         }
         Need(t.Rules.Town.IsFacilityOpen(0,4)&&Mark() is 0 or 1,"no native London Mary");
-        A(new EnterFacility(4),"倫敦正常進酒館");Notes();
+        bool beforeE123=s.EventRecordState(123).Completed;int markBefore=Mark();
+        A(new EnterFacility(4),"倫敦正常進酒館");
+        if(!beforeE123&&s.Pending.Screen==ScreenId.EventBackView){
+            (int Index,string Text)[] expected=[
+                (16,"……。"),
+                (17,"你是……。"),
+                (20,"又見面了。有何指教？"),
+                (21,"FA提督，你的目標是什麼？稱霸世界嗎？"),
+                (22,"問這個做什麼？"),
+                (24,"如果你想把全部海域佔為己有，獨佔海上交易線所能獲得的利益……。"),
+                (25,"我也必須為保衛祖國的商業活動而戰。"),
+                (26,"我的目標……。沒有必要對你說吧。"),
+                (27,"……。"),
+                (28,"我只想說和你想的稍微不同。"),
+                (29,"我是不是你的敵人……那要完全看你。"),
+                (33,"我不知道你是何種人物……不過至少現在我不覺得你會成為我的敵人。"),
+                (35,"目前我沒有感受到你將會成為我的敵人。"),
+                (37,"這小子吃了一驚。他是來查清你底細的，沒想到反受考驗。"),
+                (38,"考驗？唉呀，怎麼想是你的自由，只不過我不想製造敵人。"),
+                (39,"……我明白了，這樣我就不多說了。"),
+                (40,"今天我先回去。不小心惹你生氣就太倒楣了。"),
+                (41,"嗯，什麼意思？"),
+                (42,"我說得太多了，對不起。"),
+            ];
+            int last=15;
+            for(int steps=0;steps<28&&s.Pending.Screen==ScreenId.EventBackView;steps++){
+                var l=s.Screen.DialogQueue.FirstOrDefault();
+                Need(l is {Kind:DialogKind.Say,MsgId:null},$"E123 unexpected structured line {l}, last={last}");
+                var match=expected.FirstOrDefault(x=>x.Index>last&&(l!.Text==x.Text||x.Index==21&&l.Text.EndsWith("提督，你的目標是什麼？稱霸世界嗎？",StringComparison.Ordinal)));
+                Need(match.Index>last&&(last!=15||match.Index==16&&l!.SpeakerPersonId==1)&&
+                     (last!=16||match.Index==17&&l!.SpeakerPersonId==3),"E123 native ordered repeat dialogue mismatch: "+l);
+                Console.WriteLine($"[FLAG19-LONDON] original E123 line {match.Index} {l}");
+                last=match.Index;A(new AdvanceDialog(),"正常閱讀柏格斯統 E123");
+            }
+            Need(last>=39&&s.EventRecordState(123).Completed&&Mark()==markBefore,"E123 exact completion/Mark not proven");
+            if(t.IsInTownIdle())A(new EnterFacility(4),"E123 結束後正常回酒館");
+        }
+        Notes();
         for(int i=0;i<2&&Mark()<2;i++){
             int before=Mark();long gold=t.Gold;bool rich=t.Rules.Tavern.IsRich(0);
             Need(Held(128)&&Row(ScreenId.TavernMenu,0),"normal Mary drink unavailable");
[R54] t=8741 n=11783855 campaign milestone {"reason":"prefix hard gate","town":0,"screen":"TavernMenu","gold":54058267,"ghost":0,"p14InMain":true,"p14Proxy":false,"proxy63":{"fid":63,"p":236,"force":26,"x":0,"y":0,"town":98,"atSea":false,"flags":1,"mode":11,"target":98,"route":201,"waypoint":0,"ships":[]},"main":{"fid":3,"p":3,"force":3,"x":20138,"y":4279,"town":0,"atSea":false,"flags":0,"mode":1,"target":98,"route":201,"waypoint":7,"ships":[{"id":9,"type":29,"hp":80,"max":80,"crew":84,"captain":3,"c":3,"guns":1,"Water":332,"Food":332},{"id":8,"type":27,"hp":30,"max":30,"crew":10,"captain":236,"c":0,"guns":0,"Water":48,"Food":48}]},"F12gold":149518,"F12":[{"fid":16,"p":47,"force":12,"x":24552,"y":10715,"town":75,"atSea":true,"flags":8,"mode":1,"target":36,"route":113,"waypoint":0,"ships":[{"id":136,"storage":"static_template","type":6,"hp":null},{"id":134,"storage":"static_template","type":4,"hp":null},{"id":104,"storage":"static_template","type":4,"hp":null}]},{"fid":27,"p":59,"force":12,"x":24424,"y":10456,"town":75,"atSea":false,"flags":0,"mode":1,"target":75,"route":201,"waypoint":7,"ships":[{"id":105,"storage":"static_template","type":5,"hp":null},{"id":168,"storage":"static_template","type":4,"hp":null},{"id":165,"storage":"static_template","type":1,"hp":null}]}],"africa":{"defeated":false,"capital":34,"master":26,"vassalOfPlayer":false,"africaFirst":false,"winner":12,"best":1093,"playerAF":511,"enemyAF":1093,"qualifying":false,"E49":false,"item183":false,"assets":[{"town":34,"share":72},{"town":35,"share":50},{"town":36,"share":55},{"town":37,"share":29},{"town":75,"share":29}]},"africaItems":[{"id":176,"held":false},{"id":183,"held":false},{"id":157,"held":false},{"id":150,"held":false}],"E119":false,"certs":[{"id":148,"held":false},{"id":149,"held":false},{"id":150,"held":false},{"id":151,"held":false},{"id":152,"held":false},{"id":153,"held":false},{"id":154,"held":false}],"E54":false,"E56":false,"title":false,"rules":"50d6ac9cd3fbd7d8"}
[R54-STOP] t=8741 n=11783855 T0 FLAG19 London unexpected ordinary line DialogLine { Seq = 5930147, Kind = Say, Layout = 0, SpeakerPersonId = 215, MsgId = 992, Text = 真的！？太開心了！謝謝，我一定會好好珍惜！, Answer = , DisplayText = , ShownText = 真的！？太開心了！謝謝，我一定會好好珍惜！ }

```