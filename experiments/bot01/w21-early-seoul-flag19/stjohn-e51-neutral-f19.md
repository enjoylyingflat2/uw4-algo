# 聖約翰原生 E51 完成，埃斯康特保持中立

f65／true Title 華梅503003。建置 0 errors，scope23 正常輸入，沒有降低耐久、船員、補給或 384 遭遇護欄。

在聖約翰 t10514（第 219 天 2 刻）讀完 E51，選實際選項 0「讓我們看看情況吧。」n11890283 回街上。F18=1 結盟；F19=0 中立、首都仍 T65，P72 船隊 #40 已實際啟動（nav=0, 9304,7832）。兩船保持 80/30，補滿花 172 金、0 刻。

第 227 天 0 刻 t10896，直航 T65 的第二場暴風雨在約 (9686,7628) 扣副艦 3 點，旗艦 80 不變；護欄立即停（exit2）。無海戰或撤退，未抵 T65、未驗 E127；外交不是這輪的卡點。下一條有意義的選擇是先證明本來就必要的哈瓦那靠港和 E63/P21，結合避風；不把純紙面航程或選項計入通關時間。

```
[HULL-TRANSITION] Submit/SelectDepartMenu { Index = 0 } | t=10080 n=11889307 screen=DepartMenu/Menu fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 -> t=10080 n=11889308 screen=OceanSceneView/Action fleetStatus=27 #9 mid=0 live=80 fixed=80 xy=1807104,1201280; #8 mid=1 live=30 fixed=30 xy=1807104,1201280 | ok=True
[HULL-TRANSITION] YesNo/ | t=10514 n=11890248 screen=YesNoDialog/YesNo fleetStatus=4 #9 mid=0 live=80 fixed=80 xy=1620173,1014338; #8 mid=1 live=30 fixed=30 xy=1627445,1017767 -> t=10514 n=11890249 screen=EventBackView/EventDialog fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 | ok=True
[FLAG19-T63-E51] COMPLETE t=10514 n=11890283 rel18=1 rel19=0 F19capital=65, fleet40 p=72 x=9304 y=7832 nav=0
[FLAG19-STJOHN] intact normal T63 street t=10514 n=11890283 travel=434 status=27 F19capital=65
[HULL-TRANSITION] Submit/SelectDepartMenu { Index = 0 } | t=10514 n=11890287 screen=DepartMenu/Menu fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 -> t=10514 n=11890288 screen=OceanSceneView/Action fleetStatus=27 #9 mid=0 live=80 fixed=80 xy=1620096,1014272; #8 mid=1 live=30 fixed=30 xy=1620096,1014272 | ok=True
[R54-STOP] t=10896 n=11890904 T63 FLAG19 first live hull loss (observer only)
[HULL-TRACE] Submit/SteerWheel { Dx = -6, Dy = 1 } | t=10895 n=11890902 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1240845,976205; #8 mid=1 live=30 fixed=30 xy=1247839,974990 -> t=10895 n=11890903 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1240845,976205; #8 mid=1 live=30 fixed=30 xy=1247839,974990 | ok=True
[HULL-TRACE] SeaStep/SailStep { Ticks = 1, Heading = , BattleFrames = , FramePhase =  } | t=10895 n=11890903 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1240845,976205; #8 mid=1 live=30 fixed=30 xy=1247839,974990 -> t=10896 n=11890904 screen=OceanSceneView/Action fleetStatus=2 #9 mid=0 live=80 fixed=80 xy=1239928,976342; #8 mid=1 live=27 fixed=30 xy=1247305,975346 | ok=True
[FLAG19-LONDON-T32] native full refill T63 t=10514 n=11890285 #9=350/350 #8=50/50 cost=172
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -45,7 +45,7 @@
         if(t.LimePathPhase is 5 or 6) Flag19Lisbon.Before(t,op);
         if(t.LimePathPhase is 7 or 8 or 9 or 10 or 11) Flag19Genoa.Before(t,op);
         if(t.LimePathPhase is 12 or 13)Flag19Ceuta.Before(t,op);
-        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23)Flag19Amsterdam.Before(t,op);
+        if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23){if(!Flag19StJohn.Validate(t,op))Flag19Amsterdam.Before(t,op);}
         int wanted=t.LimePathPhase switch {3=>21,14=>149,_=>51};
         if(op.Action is OpenExplore){
             Need(t.LimePathPhase is 1 or 3 or 14&&t.Rules.SeaSearch.FindTreasure()==wanted&&(w.Items[wanted].Flags&3)==1,
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -557,7 +557,8 @@
                     if (dPort <= dockR + 12 && txt.Contains(portName))
                     {
                         _ts.Answer(acceptDock, acceptDock ? $"靠港 {portName}" : $"路過不靠 {portName}");
-                        _ts.ClearDialogs();
+                        if(acceptDock&&targetTownId==63&&Flag19StJohn.Scope(_ts)) Flag19StJohn.Run(_ts);
+                        else _ts.ClearDialogs();
                         if (acceptDock)
                         {
                             // 若進港劇情（如里斯本 E62、杭州 E43）附帶彈出碼頭補給確認 q54，自動回答並回街道
--- /dev/null
+++ b/Flag19StJohn.cs
@@ -0,0 +1,52 @@
+using Uw4.Bot.Video;
+using Uw4.Core.Dialogue;
+using Uw4.Core.Events;
+using Uw4.Core.Flow;
+using Uw4.Core.Rules;
+namespace Gem01Runner;
+internal static class Flag19StJohn
+{
+    private static readonly Dictionary<int,int> Expected=new(){[2]=53, [3]=3, [7]=86, [9]=13, [12]=3, [16]=86, [18]=13, [25]=30, [27]=3, [28]=53, [32]=53, [37]=53, [39]=53, [42]=53, [43]=3, [44]=53, [45]=3, [46]=53, [47]=3, [48]=53, [49]=53, [50]=53, [51]=3, [52]=53, [53]=3, [54]=53, [55]=53, [56]=53, [57]=3, [58]=53, [59]=53, [60]=3, [61]=53, [65]=3, [66]=53, [67]=3, [68]=53, [69]=3, [74]=3, [75]=53, [76]=53};
+    private static readonly string[] Choices=["讓我們看看情況吧。","請適可而止吧！"];
+    static void Need(bool good,string why){if(!good)throw new R54Stop("FLAG19-T63 E51 "+why);}
+    public static bool Scope(TapeSession t)=>t.LimePathActive&&t.LimePathPhase==23&&t.CurrentTown==63&&!t.Bot.AtSea&&t.Tick==10514;
+    private static bool Safe(TapeSession t)=>Scope(t)&&t.World.Forces[19].CapitalTownId!=98&&SchemeRules.State(t.World,3,19)!=2&&
+        (t.World.EventFlags[0]&(1u<<19))!=0&&t.World.PlayerFleetStatus==SeaHazardRules.Normal;
+    public static bool Validate(TapeSession t,TrialOp op) {
+        if(!Safe(t))return false;
+        var s=t.Session;var p=s.Pending;
+        var c=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.Choice or CueKind.Popup or CueKind.KeyWait);
+        if(c is not {Event:51})return false;
+        if(c.Kind==CueKind.Choice)
+            return c.Index==62&&p.Screen==ScreenId.EventChoiceMenu&&op.Action is ChooseMenuItem {Index:0}&&
+                p.MenuOptions is {Count:2} menu&&menu.Select(x=>x.Text).SequenceEqual(Choices)&&
+                menu.Select(x=>x.Index).SequenceEqual(new[]{0,1})&&menu.All(x=>x.Enabled);
+        var l=s.Screen.DialogQueue.FirstOrDefault();
+        return c.Kind==CueKind.Dialog&&p.Screen==ScreenId.EventBackView&&p.Kind==PendingKind.EventDialog&&
+            op.Action is AdvanceDialog&&l is {Kind:DialogKind.Say,MsgId:null}&&c.DialogSeq==l.Seq&&
+            Expected.TryGetValue(c.Index,out int sp)&&l.SpeakerPersonId==sp;
+    }
+    public static void Run(TapeSession t){
+        Need(Safe(t)&&t.Ops==11890249,"wrong authentic starting harbor checkpoint");
+        var s=t.Session;var w=t.World;int last=-1;bool chose=false;
+        int cap=w.Forces[19].CapitalTownId;long cash=t.Gold;
+        for(int i=0;i<75&&!s.EventRecordState(51).Completed;i++){
+            var c=s.PendingCues.LastOrDefault(x=>x.Kind is CueKind.Dialog or CueKind.Choice or CueKind.Popup or CueKind.KeyWait);
+            Need(c is {Event:51}&&c.Index>last,$"unexpected/regressive cue {c} screen={s.Pending.Screen}/{s.Pending.Kind}");
+            last=c!.Index;
+            if(c.Kind==CueKind.Choice){
+                Console.WriteLine("[FLAG19-T63-E51] native i62 menu "+string.Join("|",s.Pending.MenuOptions?.Select(x=>$"{x.Index}:{x.Text}")??[]));
+                Need(t.Submit(new ChooseMenuItem(0),"原生 E51：讓我們看看情況吧。").Ok&&Safe(t),"native choice no longer safe");
+                chose=true;
+            }else{
+                var l=s.Screen.DialogQueue.FirstOrDefault();
+                Console.WriteLine($"[FLAG19-T63-E51] native i{last} speaker={l?.SpeakerPersonId} {l?.ShownText}");
+                Need(t.Submit(new AdvanceDialog(),"閱讀原生 E51 對白").Ok&&Safe(t),"native E51 dialogue no longer safe");
+            }
+        }
+        Need(chose&&Safe(t)&&s.EventRecordState(51).Completed&&t.IsInTownIdle()&&t.Gold==cash&&
+             cap==w.Forces[19].CapitalTownId&&SchemeRules.State(w,3,18)==1,"no exact E51 completion/option receipt");
+        var f=w.Fleets[40];
+        Console.WriteLine($"[FLAG19-T63-E51] COMPLETE t={t.Tick} n={t.Ops} rel18={SchemeRules.State(w,3,18)} rel19={SchemeRules.State(w,3,19)} F19capital={cap}, fleet40 p={f.CommanderPersonId} x={f.PosX} y={f.PosY} nav={f.NavigationFlags}");
+    }
+}

```
