#!/usr/bin/env python3
"""Single W21 503003 hypothesis: train new escort/crew via the existing zero-clock UI exploration loop."""
from pathlib import Path
import sys
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(stage):
    f=stage/"CampaignCaribbeanPart2.cs"
    s=f.read_text()
    k='            SailOutOfHavana(ts, sail, mode);'
    s=once(s,k,k+'''
            if (dockTries==1) R6Open.TrainHavana(ts, appointed);
''')
    f.write_text(s)
    f=stage/"R6Open.cs"
    s=f.read_text()
    at=s.rfind("\n}")
    assert at>=0
    s=s[:at]+'''
 public static void TrainHavana(TapeSession ts,IEnumerable<int> captains){
  var s=ts.Session;var p=ts.Bot.PlayerFleet;
  var roster=ts.Rules.Deck.CompanionPool().Select(pid=>(int)pid).Concat(captains).Append(3)
      .Select(pid=>(Pid:pid,Person:ts.World.GetPerson(pid))).DistinctBy(x=>x.Pid).OrderBy(x=>x.Pid).ToArray();
  string Levels()=>string.Join(" ",roster.Select(x=>$"P{x.Pid}={AbilityRules.ExpLevel(ts.World.GetPerson(x.Pid).SeaExp)}/{AbilityRules.ExpLevel(ts.World.GetPerson(x.Pid).TradeExp)}"));
  uint t=ts.Tick;long gold=ts.Gold;
  int n=ts.Ops,x=p.PosX,y=p.PosY,oldFatigue=p.Fatigue;
  var ocean0=s.Screen.Ocean;
  Console.WriteLine($"[HAVA-TRAIN] start t={t} n={n} xy=({x},{y}) F={oldFatigue} captains={string.Join(',',captains)} levels={Levels()}");
  if(s.Pending.Kind!=PendingKind.Action||s.Pending.Screen!=ScreenId.OceanSceneView||s.Screen.Dialogs.Count!=0
    ||ocean0==null||ocean0.Anchored||ts.Rules.SeaSearch.IsNearLand(x,y)||ts.Rules.SeaSearch.FindTreasure()!=null){
      Console.WriteLine($"[HAVA-TRAIN] skipped: no ordinary empty-water option at first natural outbound point: {s.Pending.Kind}/{s.Pending.Screen}");
      return;
  }
  var oldPhase=ts.Phase;
  ts.Phase="推骰";
  ts.Submit(new ToggleAnchor(true),"哈瓦那外海正常下錨");
  for(int i=1;i<=30000;i++){
   ts.Submit(new OpenExplore(),"後來加入團員的離岸訓練");
   if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId is <2272 or >2279)throw new Exception("no normal empty search at Havana");
   ts.Answer(true,"空搜");
   if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId is not (>=2145 and <=2150))throw new Exception("unexpected Havana search result");
   ts.Submit(new AdvanceDialog(),"空搜結束");
   if(s.Screen.Dialogs.FirstOrDefault()?.Line.MsgId!=327)throw new Exception("no Havana fatigue dialog");
   ts.Submit(new AdvanceDialog(),"確認疲勞");
   if(ts.Tick!=t||ts.Gold!=gold||!s.Screen.Ocean!.Anchored)throw new Exception("Havana search changed time or money");
  }
  var after=s.Screen.Ocean!;
  Console.WriteLine($"[HAVA-TRAIN] done t={ts.Tick} dt={ts.Tick-t} n={ts.Ops} dn={ts.Ops-n} xy=({p.PosX},{p.PosY}) F={p.Fatigue} supplies={ocean0.Water}/{ocean0.Food}->{after.Water}/{after.Food} levels={Levels()}");
  if(p.PosX!=x||p.PosY!=y||ocean0.Water!=after.Water||ocean0.Food!=after.Food)throw new Exception("Havana search changed position or stores");
  ts.Submit(new ToggleAnchor(false),"復原正常航行");
  ts.Phase=oldPhase;
 }
'''+s[at:]
    f.write_text(s)
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
s=p.read_text()
s=once(s,'    s=stage/"R2Options.cs"','    adjust(stage)\n    s=stage/"R2Options.cs"')
s=once(s,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(s,str(p),"exec"))
