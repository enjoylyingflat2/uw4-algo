# 先借萊姆已實測（B／未完賽）

f65 / true Title 503003。北海 700 和瑪麗送禮重現，碼頭 E256 後，進原生倫敦公會觸發 E257 持有分支。不接委託、不改遊戲，確實出現 i21「借給了萊姆的滴汁。」和 i22 一個月提醒；#21 不再持有、#165 保留、尚未持有 #149。日期槽實寫 182，E257 完成。t8741（182天5刻）/n11886107，較 R94 的 t12550 早 3,809 刻（79天17刻）；僅是借出提早，延期的地中海和航線尚未計入。原生街道預定停止，沒有離港、不算正式帶或整局新成績。R94 完整最快 t51632 仍未變。

```diff
--- a/Flag19London.cs
+++ b/Flag19London.cs
@@ -126,7 +126,9 @@
             }
             Need(t.IsInTownIdle()&&s.EventRecordState(eventId).Completed,$"E{eventId} did not complete at native street");
         }
-        Story(256,3);Need(Held(21)&&s.ExportEventProgress().Vars[0]==0,"unexpected prior loan/day stamp");
+        Story(256,3);
+        var pre=s.ExportEventProgress();
+        Need(Held(21)&&!s.EventRecordState(257).Completed&&pre?.Vars[0]==EventProgress.VarUnset,$"unexpected prior loan/day stamp {pre?.Vars[0]}, held={Held(21)}");
         Story(257,5);
         Need(actualLoanLine&&!Held(21)&&s.ExportEventProgress().Vars[0]==arrived/48&&Stable(),"actual E257 loan line/day/debit not all proved");
         R54Probe.Snapshot(t,"Flag19 native London E257 first loan without #149");
[R54] t=8741 n=11886107 campaign milestone {"reason":"Flag19 native London E257 first loan without #149","town":0,"screen":"TownSceneView","gold":47904322,"ghost":0,"p14InMain":true,"p14Proxy":false,"proxy63":{"fid":63,"p":236,"force":26,"x":0,"y":0,"town":98,"atSea":false,"flags":1,"mode":11,"target":98,"route":201,"waypoint":0,"ships":[]},"main":{"fid":3,"p":3,"force":3,"x":20138,"y":4279,"town":0,"atSea":false,"flags":0,"mode":1,"target":98,"route":201,"waypoint":7,"ships":[{"id":9,"type":29,"hp":80,"max":80,"crew":84,"captain":3,"c":3,"guns":1,"Water":332,"Food":332},{"id":8,"type":27,"hp":30,"max":30,"crew":10,"captain":236,"c":0,"guns":0,"Water":48,"Food":48}]},"F12gold":149518,"F12":[{"fid":16,"p":47,"force":12,"x":24552,"y":10715,"town":75,"atSea":true,"flags":8,"mode":1,"target":36,"route":113,"waypoint":0,"ships":[{"id":136,"storage":"static_template","type":6,"hp":null},{"id":134,"storage":"static_template","type":4,"hp":null},{"id":104,"storage":"static_template","type":4,"hp":null}]},{"fid":27,"p":59,"force":12,"x":24424,"y":10456,"town":75,"atSea":false,"flags":0,"mode":1,"target":75,"route":201,"waypoint":7,"ships":[{"id":105,"storage":"static_template","type":5,"hp":null},{"id":168,"storage":"static_template","type":4,"hp":null},{"id":165,"storage":"static_template","type":1,"hp":null}]}],"africa":{"defeated":false,"capital":34,"master":26,"vassalOfPlayer":false,"africaFirst":false,"winner":12,"best":1093,"playerAF":511,"enemyAF":1093,"qualifying":false,"E49":false,"item183":false,"assets":[{"town":34,"share":72},{"town":35,"share":50},{"town":36,"share":55},{"town":37,"share":29},{"town":75,"share":29}]},"africaItems":[{"id":176,"held":false},{"id":183,"held":false},{"id":157,"held":false},{"id":150,"held":false}],"E119":false,"certs":[{"id":148,"held":false},{"id":149,"held":false},{"id":150,"held":false},{"id":151,"held":false},{"id":152,"held":false},{"id":153,"held":false},{"id":154,"held":false}],"E54":false,"E56":false,"title":false,"rules":"eda470a1f076c51a"}
[FLAG19-LONDON] FIRST LOAN t=8741 n=11886107 dayStamp=182 vsR94=3809

```