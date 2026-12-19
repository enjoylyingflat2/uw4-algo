# 聖約翰：暴風雨前安全停靠，觸發 E51

f65／true Title 華梅 503003，資料指紋 8f495a4803c97ec0fa1136b9，0 errors。改用 T63，從卡恩內 434 刻抵達 t10514（第219天+2 刻），比 t10704 損傷點早190刻。那時是雨（4）、兩艘 80/30 正常。接受靠港後實際 current town=63、海況回到 Normal 27、船籍維持 80/30。沒有戰鬥、撤退、狀態寫入或放寬護欄。

接受停靠觸發原生 E51（進城 group5 / SeaAreaId19）；第一句 i2 瑪爾德納德「哼，煩人的傢伙又來了。」n11890249。遇原護欄留待檢查，exit2。還沒讀完 E51、出港或通過 E127。

源碼查到 E51 選項 i62 有「讓我們看看情況吧。」與「請適可而止吧！」。前者 i70 對 F18 結盟，i71 F18 +20、i72 F19友好 -5；後者 i77 設與 F18 開戰，不是對 F19。這是靜態解碼，還沒實測選項後的實際外交或 #40。下一輪只接讀真正的 E51，保留中立/可入港的 F19、原生兩艘耐久和威脅護欄，再測委拉克路斯。
```
[HULL-TRANSITION] Submit/SelectDepartMenu { Index = 0 } | t=10080 n=11889307 screen=DepartMenu/Menu fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 -> t=10080 n=11889308 screen=OceanSceneView/Action fleetStatus=27 #9 mid=0 live=80 fixed=80 xy=1807104,1201280; #8 mid=1 live=30 fixed=30 xy=1807104,1201280 | ok=True
[FLAG19-E127] screen water distance=2775, 17 nodes via (14118, 9385)→(14120, 9144)→(14120, 8904)→(14120, 8664)→(14120, 8424)→(14120, 8184)→(13976, 7992)→(13752, 7976)→(13512, 7976)→(13272, 7976)→(13032, 7976)→(13000, 7976)→(12984, 7976)→(12968, 7976)→(12760, 7992)→(12696, 7928)→(12670, 7930); no voyage claim
[LIME-PATH] native T63 prompt t=10514 n=11890248 AF=511
[HULL-TRANSITION] YesNo/ | t=10514 n=11890248 screen=YesNoDialog/YesNo fleetStatus=4 #9 mid=0 live=80 fixed=80 xy=1620173,1014338; #8 mid=1 live=30 fixed=30 xy=1627445,1017767 -> t=10514 n=11890249 screen=EventBackView/EventDialog fleetStatus=27 #9 mid=21 fixed=80; #8 mid=21 fixed=30 | ok=True
[R54-STOP] t=10514 n=11890249 T63 FLAG19 Amsterdam unexpected native cue 51/2, line=DialogLine { Seq = 6011966, Kind = Say, Layout = 0, SpeakerPersonId = 53, MsgId = , Text = 哼，煩人的傢伙又來了。, Answer = , DisplayText = , ShownText = 哼，煩人的傢伙又來了。 }, scene=EventBackView
--- a/Flag19T32.cs
+++ b/Flag19T32.cs
@@ -12,7 +12,7 @@
     }
     public static bool SupplyQuote(TapeSession t){
         var p=t.Session.Pending;
-        if(t.CurrentTown is not(0 or 32 or 71 or 64)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
+        if(t.CurrentTown is not(0 or 32 or 71 or 63)||t.Bot.AtSea||t.World.CurrentFacilityId!=3)return false;
         int fee=Fee(t);string digits=new((p.Text??"").Select(c=>c is >= '０' and <= '９'?(char)(c-'０'+'0'):c).Where(char.IsAsciiDigit).ToArray());
         return (p.MsgId==54&&fee>0&&int.TryParse(digits,out int cost)&&cost==fee)||(p.MsgId==958&&fee==0);
     }
@@ -72,27 +72,27 @@
                 if(Environment.GetEnvironmentVariable("FLAG19_T71_E127")=="1"){
                     Need(t.Tick==10080&&t.Ops==11889303,"wrong Cayenne terminal");
                     t.LimePathPhase=23;t.LimePathDeadline=10703;
-                    t.Phase="埃斯康特仍在的 E127";t.Goal="午夜前正常靠牙買加，再試委拉克路斯總督府";
+                    t.Phase="埃斯康特仍在的 E127";t.Goal="午夜前正常靠聖約翰，再試委拉克路斯總督府";
                     Refill();
                     Need(Row(ScreenId.PierMenu,0),"Cayenne native departure not offered");A(new SelectPierMenu(0),"從卡恩內正常出港");Notes();
-                    Need(Row(ScreenId.DepartMenu,0),"Cayenne manual mode not offered");A(new SelectDepartMenu(0),"卡恩內手動航往牙買加");
+                    Need(Row(ScreenId.DepartMenu,0),"Cayenne manual mode not offered");A(new SelectDepartMenu(0),"卡恩內手動航往聖約翰");
                     Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual Cayenne departure");
                     int cap19=w.Forces[19].CapitalTownId;
                     int t71Start=(int)t.Tick;
-                    var hop=sail.SailToPort(64,SailMode.LookaheadSides,13,"卡恩內→牙買加",maxRetreats:1);
+                    var hop=sail.SailToPort(63,SailMode.LookaheadSides,13,"卡恩內→聖約翰",maxRetreats:1);
                     Flag19ToLime.Guard(t);
-                    Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==64&&t.Tick<10704&&
+                    Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==63&&t.Tick<10704&&
                          w.PlayerFleetStatus==SeaHazardRules.Normal&&w.Forces[19].CapitalTownId==cap19&&cap19!=98,
-                         "Jamaica didn't produce intact pre-midnight native harbor or F19 changed");
-                    Console.WriteLine($"[FLAG19-JAMAICA] intact normal T64 street t={t.Tick} n={t.Ops} travel={hop.Ticks} status={w.PlayerFleetStatus} F19capital={cap19}");
-                    R54Probe.Snapshot(t,"Flag19 actual pre-midnight Jamaica reset, not E127");
+                         "St John didn't produce intact pre-midnight native harbor or F19 changed");
+                    Console.WriteLine($"[FLAG19-STJOHN] intact normal T63 street t={t.Tick} n={t.Ops} travel={hop.Ticks} status={w.PlayerFleetStatus} F19capital={cap19}");
+                    R54Probe.Snapshot(t,"Flag19 actual pre-midnight St John reset, not E127");
                     t.LimePathPhase=22;t.LimePathDeadline=(t.Tick/48+32)*48-1;
                     Refill();
-                    Need(Row(ScreenId.PierMenu,0),"Jamaica native departure not offered");A(new SelectPierMenu(0),"牙買加正常出港");Notes();
-                    Need(Row(ScreenId.DepartMenu,0),"Jamaica manual mode not offered");A(new SelectDepartMenu(0),"牙買加手動航往委拉克路斯");
-                    Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual Jamaica departure");
-                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"牙買加→委拉克路斯",maxRetreats:1);
-                    Console.WriteLine($"[FLAG19-JAMAICA] total T71→T65 elapsed={(int)t.Tick-t71Start} vs direct old 905; prior dock not E127");
+                    Need(Row(ScreenId.PierMenu,0),"St John native departure not offered");A(new SelectPierMenu(0),"聖約翰正常出港");Notes();
+                    Need(Row(ScreenId.DepartMenu,0),"St John manual mode not offered");A(new SelectDepartMenu(0),"聖約翰手動航往委拉克路斯");
+                    Need(t.Bot.AtSea&&s.Pending.Screen==ScreenId.OceanSceneView,"not actual St John departure");
+                    var leg=sail.SailToPort(65,SailMode.LookaheadSides,32,"聖約翰→委拉克路斯",maxRetreats:1);
+                    Console.WriteLine($"[FLAG19-STJOHN] total T71→T65 elapsed={(int)t.Tick-t71Start} vs direct old 905; prior dock not E127");
                     Flag19ToLime.Guard(t);Need(ActualLoan()&&t.IsInTownIdle()&&t.CurrentTown==65,"not true Veracruz arrival");
                     Console.WriteLine($"[FLAG19-E127] native T65 street t={t.Tick} n={t.Ops} travel={leg.Ticks} #9={a.Water}/{a.Food} #8={b.Water}/{b.Food}");
                     t.LimePathPhase=24; // Governor dialogue is scoped and validated in Flag19E127.Run itself.
--- a/Flag19ToLime.cs
+++ b/Flag19ToLime.cs
@@ -55,7 +55,7 @@
         }
         if(op.Kind!=TrialOpKind.YesNo||!op.Yes)return;
         var p=s.Pending;
-        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==23&&t.CurrentTown==71||t.LimePathPhase==22&&t.CurrentTown==64)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
+        if((t.LimePathPhase is 20 or 21||t.LimePathPhase==23&&t.CurrentTown==71||t.LimePathPhase==22&&t.CurrentTown==63)&&p.MsgId is 54 or 958 or 951 or 957){Need(Flag19T32.SupplyQuote(t),"unexpected T0/T32 actual supply quote");return;}
         int supplyTown=t.LimePathPhase switch {3=>29,14=>22,_=>32};
         if(p.MsgId is 54 or 958&&t.CurrentTown==supplyTown&&!t.Bot.AtSea&&w.CurrentFacilityId==3)return;
         if(t.LimePathPhase is 5 or 6&&Flag19Lisbon.PierYes(t))return;
@@ -63,7 +63,7 @@
         if(t.LimePathPhase is 1 or 3 or 14&&t.LimeSearchStarted&&p.MsgId==t.Rules.SeaSearch.QuestionMsg()&&t.Rules.SeaSearch.FindTreasure()==wanted)return;
         if(t.LimePathPhase is 12 or 13&&Flag19Ceuta.PierYes(t))return;
         if(t.LimePathPhase is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23&&Flag19Amsterdam.PierYes(t))return;
-        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,23=>64,_=>29};
+        int berth=t.LimePathPhase switch {4=>32,5=>30,6=>11,7=>13,8=>15,9=>25,10=>19,11=>22,12=>12,13=>22,15=>13,16=>4,17=>2,18=>2,19=>0,20=>32,21=>71,22=>65,23=>63,_=>29};
         int nav=t.Rules.Crew.ResolveRoleSpeaker(1);
         var st=w.TownStatics[berth];int off=st.IsMajorPort?24:16;
         int dock=t.Data.Texts.SailingLines.DockQuestion(w.GetPerson(nav).PersonalityId);
--- a/SailingEngine.cs
+++ b/SailingEngine.cs
@@ -494,7 +494,7 @@
             path=a.Concat(b.Skip(1)).ToList();northGate=a.Count-1;
             Console.WriteLine($"[FLAG19-NORTHMED] swept path actual=({startX},{startY}) mandatory={a[^1]} nPoints={path.Count} t={_ts.Tick}");
         }
-        bool veracruzTight=_ts.LimePathActive&&(targetTownId==65&&_ts.LimePathPhase==22||targetTownId==64&&_ts.LimePathPhase==23);
+        bool veracruzTight=_ts.LimePathActive&&(targetTownId==65&&_ts.LimePathPhase==22||targetTownId==63&&_ts.LimePathPhase==23);
         if(veracruzTight){
             if(path.Count<2)throw new R54Stop("FLAG19 E127 no native water path");
             path[0]=(startX,startY);
{'event_number': 51, 'script_segment': 50, 'record_group': 5, 'record_words': [3342336, 3254850310, 33685504, 0, 2555942, 196645], 'trigger_param': 19, 'sub_cond_type': 1, 'facility_code': 0, 'date_cond_mode': 0, 'required_events': [], 'forbidden_events': [], 'date_condition': None, 'sea_navigation_status': None, 'coordinate_bounding_box': None, 'character_fleet_conditions': None, 'condition_words': [{'pool_index': 38, 'word': 2719153920}, {'pool_index': 39, 'word': 2719219456}, {'pool_index': 37, 'word': 2685534208}, {'pool_index': 3, 'word': 2685599744}], 'condition_counts': {'c0': 2, 'c1': 2, 'c2': 0, 'c3': 0, 'c4': 0, 'c5': 0, 'c6': 0}, 'or_clauses': [], 'mark_completed_after_run': True, 'lock_after_run': True}
0 audio None None None None
1 audio None None None None
2 say None None e51_2 53
3 say None None e51_3 3
4 condition 268435459 None None None
5 skip_ahead None 7 None None
6 skip_ahead None 9 None None
7 say None None e51_7 86
8 skip_ahead None 11 None None
9 say None None e51_9 13
10 skip_ahead None 11 None None
11 audio None None None None
12 say None None e51_12 3
13 condition 268435459 None None None
14 skip_ahead None 16 None None
15 skip_ahead None 18 None None
16 say None None e51_16 86
17 skip_ahead None 20 None None
18 say None None e51_18 13
19 skip_ahead None 20 None None
20 change_world 1614089218 None None None
21 condition 805371422 None None None
22 skip_ahead None 24 None None
23 skip_ahead None 25 None None
24 skip_ahead None 27 None None
25 say None None e51_25 30
26 skip_ahead None 27 None None
27 say None None e51_27 3
28 say None None e51_28 53
29 condition 2684616704 None None None
30 skip_ahead None 32 None None
31 skip_ahead None 34 None None
32 say None None e51_32 53
33 skip_ahead None 42 None None
34 condition 2684485632 None None None
35 skip_ahead None 37 None None
36 skip_ahead None 39 None None
37 say None None e51_37 53
38 skip_ahead None 41 None None
39 say None None e51_39 53
40 skip_ahead None 41 None None
41 skip_ahead None 42 None None
42 say None None e51_42 53
43 say None None e51_43 3
44 say None None e51_44 53
45 say None None e51_45 3
46 say None None e51_46 53
47 say None None e51_47 3
48 say None None e51_48 53
49 say None None e51_49 53
50 say None None e51_50 53
51 say None None e51_51 3
52 say None None e51_52 53
53 say None None e51_53 3
54 say None None e51_54 53
55 say None None e51_55 53
56 say None None e51_56 53
57 say None None e51_57 3
58 say None None e51_58 53
59 say None None e51_59 53
60 say None None e51_60 3
61 say None None e51_61 53
62 choice None None None None
63 skip_ahead None 65 None None
64 skip_ahead None 74 None None
65 say None None e51_65 3
66 say None None e51_66 53
67 say None None e51_67 3
68 say None None e51_68 53
69 say None None e51_69 3
70 change_world 2466452019 None None None
71 change_world 2483229204 None None None
72 change_world 2483229691 None None None
73 skip_ahead None 80 None None
74 say None None e51_74 3
75 say None None e51_75 53
76 say None None e51_76 53
77 change_world 2466452032 None None None
78 change_world 2483229420 None None None
79 skip_ahead None 80 None None
80 screen_transition_a None None None None
81 audio None None None None
82 screen_transition_a None None None None
83 change_world 1614089218 None None None
84 change_world 1614154753 None None None
85 change_world 2252865536 None None None
86 end_event None None None None

```
