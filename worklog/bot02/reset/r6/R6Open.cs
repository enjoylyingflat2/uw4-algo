using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

internal static class R6Open {
 public static void Cash(TapeSession ts) {
  var s=ts.Session;
  int target=int.Parse(Environment.GetEnvironmentVariable("R6CASH")??"2000000");
  if(ts.Gold!=40000||ts.Tick!=0||ts.CurrentTown!=54) throw new Exception("R6 starting state");
  int attempts=0,sold=0;
  var block=new HashSet<int>();
  bool Held(int i)=>(ts.World.Items[i].Flags&4)!=0;
  void Enter(int id){ts.Submit(new EnterFacility(id),"設施");ts.ClearDialogs();}
  string phase=ts.Phase;ts.Phase="推骰";Enter(0);
  while(ts.Gold<target) {
   if(++attempts>40000000||ts.Tick!=0||s.Pending.Screen!=ScreenId.PlazaMenu)throw new Exception("bad plaza");
   var shop=s.Screen.Plaza!.Shops.First(q=>!block.Contains(q.Index)&&s.Pending.MenuOptions!.Any(m=>m.Index==q.Index&&m.Enabled));
   ts.Submit(new ChooseMenuItem(shop.Index),"廣場店主");
   if(s.Screen.Dialogs.Any(d=>d.Line.MsgId is 727 or 728 or 729 or 806 or 807 or 808 or 809 or 810))block.Add(shop.Index);
   if(Held(94)&&!s.Screen.Dialogs.Any(d=>d.Line.MsgId==366))throw new Exception("prize not shown");
   while(s.Screen.Dialogs.Count>0){if(s.Pending.Kind==PendingKind.EventDialog)throw new Exception("unexpected story");ts.Dismiss("店主對話");}
   if(!Held(94))continue;
   ts.Submit(new LeaveFacility(),"離廣場");ts.ClearDialogs();Enter(5);
   ts.Submit(new SelectGuildMenu(1),"寶物出售");ts.ClearDialogs();
   if(!s.Screen.ItemSelect!.Items.Any(q=>q.ItemId==94))throw new Exception("not on sale");
   ts.Submit(new SelectItemSlot(94),"出售94");
   if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=1274)throw new Exception("not offer");
   var before=ts.Gold;ts.Answer(true,"收四萬");ts.ClearDialogs();
   if(ts.Gold!=before+40000||Held(94)||ts.World.Items[94].HomeTownId!=54||ts.Tick!=0)throw new Exception("wrong cash");
   if(s.Pending.Kind==PendingKind.Item){ts.Submit(new CancelItemSelect(),"取消續賣");ts.ClearDialogs();}
   ts.Submit(new LeaveFacility(),"離公會");ts.ClearDialogs();sold++;
   if(sold%100==0||ts.Gold>=target)Console.WriteLine($"[R62-CASH] sold={sold} clicks={attempts} gold={ts.Gold} tick={ts.Tick} n={ts.Ops}");
   if(ts.Gold<target){block.Clear();Enter(0);}
  }
  ts.Phase=phase;
 }
 static bool trained=false;
 public static void TryTrain(TapeSession ts){
  if(trained)return;
  var s=ts.Session;var p=ts.Bot.PlayerFleet;
  if(s.Pending.Kind!=PendingKind.Action||s.Pending.Screen!=ScreenId.OceanSceneView||s.Screen.Dialogs.Count!=0
    ||s.Screen.Ocean!.Anchored||ts.Rules.SeaSearch.IsNearLand(p.PosX,p.PosY)||ts.Rules.SeaSearch.FindTreasure()!=null)return;
  var oldPhase=ts.Phase;ts.Phase="推骰";
  ts.Submit(new ToggleAnchor(true),"正常下錨");
  uint t=ts.Tick;long gold=ts.Gold;
  for(int i=1;i<=30000;i++){
   ts.Submit(new OpenExplore(),"離岸訓練");
   if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId is <2272 or >2279)throw new Exception("no search");
   ts.Answer(true,"空搜");
   if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId is not (>=2145 and <=2150))throw new Exception("unexpected search result");
   ts.Submit(new AdvanceDialog(),"空搜結束");
   if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId!=327)throw new Exception("no fatigue dialog");
   ts.Submit(new AdvanceDialog(),"確認疲勞");
   if(ts.Tick!=t||ts.Gold!=gold||!s.Screen.Ocean!.Anchored)throw new Exception("search changed time");
  }
  var levels=new[]{3,13,14,15,24}.Select(i=>AbilityRules.CompositeLevel(ts.World.GetPerson(i))).ToArray();
  Console.WriteLine($"[R62-TRAIN] tick={t} n={ts.Ops} x={p.PosX} y={p.PosY} fat={p.Fatigue} levels={string.Join(',',levels)} stores={s.Screen.Ocean!.Water}/{s.Screen.Ocean!.Food}");
  if(levels.Any(x=>x!=200))throw new Exception("level gate");
  trained=true;ts.Submit(new ToggleAnchor(false),"續航");ts.Phase=oldPhase;
 }
}

