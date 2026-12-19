# 第 223 天哈瓦那：查理已入隊，船廠買不到新船

f65／true Title503003，資料指紋 8f495a4803c97ec0fa1136b9。E63 i46 顯示 q367 前已確認 P21 在隊員清單；正常閱讀後 t10729/n11890678 確認 E63 完成、P21 持續在隊、T61 原生街上、F19 中立存續、兩船滿耐久 80/30。零額外遊戲刻。

實際用造船廠 → 買船 → 原裝船體，n11890681 船店店主 P125 說 q255「這個城市沒有可以製造的船！」。沒有花錢或加船；測試停止 exit2。這證明**此時**不能直接在哈瓦那造船，不是說港口永遠不能造。Core 選擇條件為「七海域相容 + 年數×30 + (經濟+武裝/2)/5 達標」；新大陸最低船型 3 門檻 500（源碼/規格核對，未量當局開發值）。舊線在 T65 買船經驗不能當作新線 T65 已有供應。

Astra 6.2 的後段查核：E299 需 E29，開哈瓦那遺跡設施；E296 持 #172 才續跑，消耗原生 48 刻，應驗遺跡 19 發現而非 E296 completion bit。帶著 #172 在戰後第一次回哈瓦那做 E299→E296→街上 E102 可合併，不需另往返。#172 在 T65 公會能否早買仍未實測。E127、幽靈船、#180 皆未通過。

```
[FLAG19-T63-E51] COMPLETE t=10514 n=11890283 rel18=1 rel19=0 F19capital=65, fleet40 p=72 x=9304 y=7832 nav=0
[FLAG19-HAVANA] verified q367, before advance P21=True
[FLAG19-HAVANA] native E63/P21 COMPLETE t=10729 n=11890678 T61, yard table [], no purchase
[R54-STOP] t=10729 n=11890681 T61 FLAG19-HAVANA unknown yard line DialogLine { Seq = 6012035, Kind = Say, Layout = 0, SpeakerPersonId = 125, MsgId = 255, Text = 這個城市沒有可以製造的船！, Answer = , DisplayText = , ShownText = 這個城市沒有可以製造的船！ }
--- a/Flag19Havana.cs
+++ b/Flag19Havana.cs
@@ -13,6 +13,11 @@
         if(!Scope(t)||op.Action is not AdvanceDialog)return false;
         var s=t.Session;var c=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.KeyWait or CueKind.Popup or CueKind.Choice);
         var l=s.Screen.DialogQueue.FirstOrDefault();
+        if(c is {Event:63,Index:46}&&s.Pending.Kind==PendingKind.EventDialog&&s.Pending.Screen==ScreenId.EventBackView&&
+            l is {Kind:DialogKind.Say,MsgId:367,SpeakerPersonId:null}&&c.DialogSeq==l.Seq&&l.ShownText=="查理‧約翰‧洛雪弗成為伙伴！"){
+            Console.WriteLine($"[FLAG19-HAVANA] verified q367, before advance P21={t.Rules.Deck.CompanionPool().Contains(21)}");
+            return true;
+        }
         return c is {Event:63,Kind:CueKind.Dialog}&&s.Pending.Kind==PendingKind.EventDialog&&l is {Kind:DialogKind.Say,MsgId:null}&&
             c.DialogSeq==l.Seq&&Expected.TryGetValue(c.Index,out int sp)&&l.SpeakerPersonId==sp;
     }
@@ -31,5 +36,34 @@
         var ships=string.Join(",",t.Rules.Shipyard.StandardShipChoices(61).Select(x=>x.ShipTypeId));
         Console.WriteLine($"[FLAG19-HAVANA] native E63/P21 COMPLETE t={t.Tick} n={t.Ops} T61, yard table [{ships}], no purchase");
         R54Probe.Snapshot(t,"Flag19 first intact Havana and native E63/P21; no E127");
+        InspectYard(t);
+        throw new R54Stop("FLAG19-HAVANA E63/P21 and native yard stock observed; no purchase");
+    }
+    static void InspectYard(TapeSession t){
+        var s=t.Session; var w=t.World; var tick=t.Tick; var cash=t.Gold;
+        if(!t.Rules.Town.IsFacilityOpen(61,2))throw new R54Stop("FLAG19-HAVANA no open shipyard");
+        bool Row(ScreenId screen,int i)=>s.Pending.Screen==screen&&s.Pending.MenuOptions?.Any(v=>v.Index==i&&v.Enabled)==true;
+        void Act(PlayerAction p,string why){
+            if(!t.Submit(p,why).Ok||!Scope(t)||t.Tick!=tick||t.Gold!=cash)throw new R54Stop("FLAG19-HAVANA unexpected yard receipt");
+            for(int j=0;j<4&&s.Screen.DialogQueue.FirstOrDefault() is {} line;j++){
+                if(line.Kind==DialogKind.YesNo)break;
+                if(line.Kind!=DialogKind.Say||line.MsgId is not (1489 or 941 or 942 or 943 or 944 or 945 or 946 or 948 or 949 or 950))
+                    throw new R54Stop($"FLAG19-HAVANA unknown yard line {line}");
+                if(s.Screen.AwaitsAdvance)t.Submit(new AdvanceDialog(),"閱讀原生造船廠提示");
+                else t.Dismiss("閱讀原生造船廠提示");
+            }
+        }
+        Act(new EnterFacility(2),"開啟哈瓦那原生造船廠");
+        if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==947)
+            t.Answer(false,"不購買修理；只查看船體");
+        if(!Row(ScreenId.ShipyardMenu,0))throw new R54Stop($"FLAG19-HAVANA native buy menu closed; screen {s.Pending.Screen}/{s.Pending.Kind}, msg {s.Pending.MsgId}");
+        Act(new SelectShipyardMenu(0),"只看買船選單");
+        if(!Row(ScreenId.ShipyardBuyMenu,0))throw new R54Stop("FLAG19-HAVANA native stock submenu unavailable");
+        Act(new SelectShipyardBuyMenu(0),"只看原裝船體清單，不購買");
+        var list=s.Pending.ShipChoices;
+        if(s.Pending.Screen!=ScreenId.ShipSelectView||list is null||list.Count==0||!Scope(t)||t.Tick!=tick||t.Gold!=cash)
+            throw new R54Stop($"FLAG19-HAVANA no native ship stock receipt; screen {s.Pending.Screen}/{s.Pending.Kind}, msg {s.Pending.MsgId}");
+        Console.WriteLine($"[FLAG19-HAVANA] NATIVE YARD t={t.Tick} n={t.Ops} eco={w.Towns[61].EconomyDev} mil={w.Towns[61].MilitaryDev} nw={w.Forces[3].SeaAreaInfluence[6]} cash={cash} stock="+
+            string.Join(";",list.Select(x=>$"type{x.ShipTypeId}/{x.Price}/{x.Enabled}")));
     }
 }
[(3, '中型雙桅三角帆船', 500), (4, '大型三桅方帆寬身船', 600), (6, '大型西班牙方形帆船', 900), (10, '英國雙桅三角帆船', 1600), (11, '中型大桅橫方形帆船', 1600), (12, '中型大桅方形帆船', 1600)]

```
