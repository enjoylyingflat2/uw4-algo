# 伍丁五證同局：卡恩內外海返航，真播 E97

接續[卡恩內勢力實跑](https://github.com/enjoylyingflat2/uw4-algo/commit/b4ca245026314f4a183df652431301d30542139d)。官方 Core `1b322013fba165046ef2c6954c20135407d36c16`，執行 `a517ef5534915aca950805b555971e378abab9f0`，差異僅文件。真實日誌 SHA256 `ff8e33ebd6166da83ef07a1aba9da45da777c2d5740614e22234fdffc54c120b`。

t99304 已達 1048，改從卡恩內向北接外海航點再進聖約翰，t101657 真泊，船隊仍有215水/116糧、五船232人，原手航耗盡的位置是深水，不把耗盡糧食說成擱淺。自航替代未開航。t102371 聖多明尼加、t103256 哈瓦那，t103693 委拉克路斯**真 E97**，雙方仍中立、五真證仍持有。還沒取刀鞘和新大陸真證。

加 `--owner-five-cayenne-openreturn --veracruz-only` 與補丁。未使用的自航分支不算成功。

```diff
--- a/Program.cs
+++ b/Program.cs
@@ -2702,7 +2702,13 @@
             WestHop(71,"卡恩內",new[]{(16184,10824),(16184,10600),(14216,9384),(14104,9384)});
         }
         Need(gold.SeaAreaInfluence[6]>=1000,"actual peaceful influence reached");
-        WestHop(63,"聖約翰",new[]{(14216,9384),(13240,8728),(12744,7984),(12696,7936),(12664,7928)});
+        if(args.Contains("--owner-five-cayenne-openreturn")&&fleet.CurrentTownId==71){
+          Hop(63,"聖約翰",new[]{(14216,9384),(14160,8752),(13768,8248),(13200,7848),(12744,7848),(12696,7912),(12664,7928)},maneuver:true,radius:8,maxTicks:4200);
+          Need(fleet.CurrentTownId==63&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"genuine offshore Cayenne return to owned Saint John");
+        }else if(args.Contains("--owner-five-cayenne-autoreturn")&&fleet.CurrentTownId==71&&EnemyShare(63,w.PlayerForceId)>0&&EnemyShare(71,w.PlayerForceId)>0){
+          AutoHop(63,"聖約翰");
+          Need(fleet.CurrentTownId==63&&(fleet.NavigationFlags&8)==0&&s.Pending.Screen==ScreenId.TownSceneView,"genuine Cayenne return to owned Saint John");
+        }else WestHop(63,"聖約翰",new[]{(14216,9384),(13240,8728),(12744,7984),(12696,7936),(12664,7928)});
         WestHop(62,"聖多明尼加",new[]{(12648,7912),(12488,7928),(12344,8040),(12296,7992),(12296,7976)});
         WestHop(61,"哈瓦那",new[]{(12280,7992),(11976,8088),(11688,7976),(11800,7736),(11224,7432),(10888,7384),(10872,7400),(10856,7416)});
         var hull=w.Ships[fleet.ShipInstanceIds.First(x=>x!=208)];

```
