# 伍丁富錢東先：第1913.25天，五真證同局

來自[四真證](https://github.com/enjoylyingflat2/uw4-algo/commit/d815aa1fce39143a1f3b209db3dceca6c18f0c0f) 同一局。Core 官方 `b997053530dcf8944bb8fbad6c872a781efe5ce9`，實跑 `a517ef5534915aca950805b555971e378abab9f0`；文件差異。真日誌 SHA256 `9e5ce1acc23bc8ae35f43c1cdc9b3068a4602a664a6ab3c23fc67fc9dd5b7e96`。

- t69190 取地中海 #193；t91836 真搜北海 #192。還持有 #194/#196/#197；金79,303,450。不是全通關，還缺新大陸 #198、印度洋 #195。
- 398 人的艦隊不能照抄早線單艦的長航。荷蘭到瑞典在哥本哈根補給；倫敦取 #174 後不必跑奧斯陸，從荷蘭與哥本哈根接劇情及投資。北海勢力達2000後返斯德哥爾摩、漢堡取件，合圖、真搜。
- 下一步從北海真五證現場往布里斯特、再渡洋；另線加勒比結果不併入此局。

加 `--owner-pair-med-north --north-map --north-proof --north-after-three --owner-pair-north-denmark` 及補丁。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -1232,7 +1232,7 @@
                          Do(new OpenExplore());Need(!Have(193)&&s.AnswerYesNo(true).Accepted,"public Mediterranean chart search begins without #193");
                          int medFound=-1;for(int z=0;z<150&&s.Pending.Kind==PendingKind.EventDialog;z++){if(s.Screen.FoundItem is {} card)medFound=card.ItemId;Need(s.Submit(new AdvanceDialog()).Accepted,"actual Mediterranean discovery dialog");}
                          Console.WriteLine($"WEST MED actual fourth truth t{w.WorldTick}, medFound{medFound}, proof #193/#194/#196/#197 {Have(193)}/{Have(194)}/{Have(196)}/{Have(197)}");
-                         Need(medFound==193&&Have(193)&&Have(194)&&Have(196)&&Have(197),"fourth true proof from the same world");return;
+                         Need(medFound==193&&Have(193)&&Have(194)&&Have(196)&&Have(197),"fourth true proof from the same world");if(args.Contains("--owner-pair-med-north"))NorthAfterThree();return;
                        }
                        var pt=pts[j];if(j+1<pts.Length&&Math.Abs(pt.Item1-oMed.FleetX)<8&&Math.Abs(pt.Item2-oMed.FleetY)<8)pt=pts[++j];
                        int mH=GetH(pt.Item1-oMed.FleetX,pt.Item2-oMed.FleetY);bool turn=Math.Abs(Signed(mH-oMed.Heading))>=12;
@@ -1369,13 +1369,23 @@
     if(args.Contains("--north-map"))NorthFromLondon();
     void NorthAfterThree()
     {
-        if(!earlyNorth){
+        bool fromTunisFour=args.Contains("--owner-pair-med-north")&&Have(193)&&Have(194)&&Have(196)&&Have(197);
+        if(fromTunisFour){
+          Need(s.Screen.Ocean!=null,"true fourth proof still at sea before returning to Tunis");
+          Hop(28,"突尼斯",new[]{(21252,6200),(21288,6162),(21264,5880),(21144,5880)},maneuver:true,atSea:true,maxTicks:1500);
+          Need(fleet.CurrentTownId==28&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"actual Tunis after 4th proof");
+          WestHop(27,"阿爾及爾",new[]{(21160,5784),(20456,5800),(20328,5896)});
+          Need(fleet.CurrentTownId==27&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"actual Algiers westbound");
+          WestHop(12,"休達",new[]{(20312,5880),(19592,5952),(19384,6040)});
+          Need(fleet.CurrentTownId==12&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"actual Ceuta from Mediterranean");
+        }
+        if(!earlyNorth&&!fromTunisFour){
         Need(Have(194)&&Have(196)&&Have(197)&&s.Screen.Ocean!=null,"same ocean world from three genuine proofs");
         Hop(32,"綠角",new[]{(18136,8856),(18056,8376)},maneuver:true,atSea:true,maxTicks:5000);
         WestHop(31,"拉斯帕馬斯",new[]{(18056,7824),(17792,7560),(18056,7288),(17792,7024),(18056,6824),(18152,6824)});
         WestHop(13,"塞爾維亞",new[]{(19304,5976)});
         }
-        WestHop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
+        if(!fromTunisFour)WestHop(12,"休達",new[]{(19248,6016),(19336,6016),(19384,6040)});
         WestHop(11,"里斯本",new[]{(18952,5912),(18952,5800),(19016,5752)});
         WestHop(4,"南特",new[]{(18888,5768),(18888,5144),(19864,4936)});NorthFund(4);
         RollGrowth(4,24,true,0,1250);
@@ -1406,7 +1416,12 @@
     Need(s.PlayedEvents.Contains(170),"open E170");
     Guild(171);
     WestHop(2,"阿姆斯特丹",new[]{(20936,3992),(20712,3992),(20712,4088),(20680,4120)}); Guild(173);
-WestHop(7,"斯德哥爾摩",new[]{(20696,4104),(20920,3608),(21192,3544),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21496,3912),(21704,3912),(21944,3656),(22072,3432)}); Guild(175);
+if(args.Contains("--owner-pair-north-denmark")&&Have(193)){
+      WestHop(9,"哥本哈根",new[]{(20696,4104),(20920,3608),(21192,3544),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21416,3864),(21400,3880)});
+      Need(fleet.CurrentTownId==9&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"real Denmark resupply between Amsterdam and Stockholm");
+      WestHop(7,"斯德哥爾摩",new[]{(21416,3896),(21704,3912),(21944,3656),(22072,3432)});
+    }else WestHop(7,"斯德哥爾摩",new[]{(20696,4104),(20920,3608),(21192,3544),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21496,3912),(21704,3912),(21944,3656),(22072,3432)});
+    Guild(175);
 WestHop(0,"倫敦",new[]{(21832,3800),(21592,3944),(21416,3848),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20168,4264),(20152,4280),(20136,4280)}); Guild(177);
 WestHop(5,"漢堡",new[]{(20472,3992),(20936,3992),(21016,4056)}); Guild(179); Need(Have(162),"north map received");
 WestHop(0,"倫敦",new[]{(20936,3992),(20472,3992),(20136,4280)}); Do(new EnterFacility(11));Need(Have(174),"London material after #162"); Log("London #174 after north map #162");
@@ -1430,8 +1445,15 @@
             if(s.Pending.Screen==ScreenId.TradeMenu)Do(new SelectTradeMenu(3));
             Console.WriteLine($"NORTH GROWTH {town} t{tick}->{w.WorldTick} spent {outlay}, North {gold.SeaAreaInfluence[0]}");
         }
+        if(args.Contains("--owner-pair-north-denmark")&&Have(193)){
+          WestHop(3,"布魯日",new[]{(20216,4280),(20248,4312)});FundGrowth(3,28);
+          WestHop(2,"阿姆斯特丹",new[]{(20472,3992),(20712,3992),(20712,4088),(20680,4120)});FundGrowth(2,28);
+          WestHop(9,"哥本哈根",new[]{(20696,4104),(20920,3608),(21192,3544),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21416,3864),(21400,3880)});
+          Need(fleet.CurrentTownId==9&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"real Copenhagen instead of unsupported direct London to Oslo");FundGrowth(9,28);
+        }else{
         WestHop(8,"奧斯陸",new[]{(20152,4280),(20168,4264),(21176,3432),(21176,3416)}); FundGrowth(8,10);
         WestHop(9,"哥本哈根",new[]{(21176,3432),(21368,3752),(21400,3784),(21400,3800),(21416,3816),(21416,3832),(21416,3864),(21400,3880)}); FundGrowth(9,10);
+        }
         if(earlyNorth){
             Do(new EnterFacility(4));if(s.Pending.Screen==ScreenId.TavernMenu)Do(new SelectTavernMenu(4));
             Console.WriteLine($"WEST FIRST Copenhagen real E253 {s.PlayedEvents.Contains(253)} t{w.WorldTick}, screen {s.Pending.Screen}");
@@ -1455,7 +1477,11 @@
           Do(new EnterFacility(10));Need(s.PlayedEvents.Contains(218),"Stockholm E218 actual");
           if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
         }
-        WestHop(5,"漢堡",new[]{(21832,3800),(21592,3944),(21416,3848),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20904,3992),(21016,4056)});
+        if(args.Contains("--owner-pair-north-denmark")&&Have(193)){
+          WestHop(9,"哥本哈根",new[]{(21832,3800),(21592,3944),(21464,3912),(21416,3896),(21400,3880)});
+          Need(fleet.CurrentTownId==9&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"real Copenhagen resupply from Stockholm");
+          WestHop(5,"漢堡",new[]{(21416,3864),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20904,3992),(21016,4056)});
+        }else WestHop(5,"漢堡",new[]{(21832,3800),(21592,3944),(21416,3848),(21416,3832),(21416,3816),(21400,3800),(21400,3784),(21144,3528),(20840,3688),(20904,3992),(21016,4056)});
         Do(new EnterFacility(10));Need(Have(181)&&s.PlayedEvents.Contains(219),"Hamburg E219 actual");
         if(s.Pending.Screen!=ScreenId.TownSceneView)Do(new LeaveFacility());
         Do(new EnterFacility(3));Need(Have(155)&&s.PlayedEvents.Contains(255),"E255 actual map");

```
