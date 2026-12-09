using Uw4.Algo.Calculators;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
const int player = 13;
var calc = ObservedPortSurrender.AfterConfirmedPlayerCapture;
void Unit(bool ok, string description) { if (!ok) throw new Exception(description); }
ObservedPortSurrender.Slot E=new(26,88), x=new(18,15), y=new(19,10);
Unit(calc(false,player,[x,y,E]) is null, "Unconfirmed capture");
Unit(calc(true,player,[x,y]) is null && calc(true,player,[x,y,new(-1,0)]) is null, "Hidden slot");
Unit(calc(true,player,[x,new(18,10),E]) is null, "Unknown side effects for duplicate slot");
Unit(calc(true,player,[x,new(player,1),E]) is null, "Unknown own last share lost");
Unit(calc(true,player,[x,y,new(20,5)]) is {LossPerOccupiedSlot:4, PlayerGain:0}, "Three survivor slots");
Unit(calc(true,player,[x,y,new(20,0)]) is {LossPerOccupiedSlot:4, PlayerGain:10}, "Occupied zero counts in divisor");
Unit(calc(true,player,[new(18,100),E,E]) is {LossPerOccupiedSlot:12, PlayerGain:10}, "Vacancies after single owner");
Console.WriteLine("PASS seven bounds and unsupported-state checks");
var data=BotSession.GameData.Load(args[0]);
foreach(bool last in new[]{false,true})
{
   const int town=64;
   var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
   var fleet=w.Fleets[w.PlayerFleetId];
   var port=w.TownStatics[town];
   w.CurrentFacilityId=13;
   fleet.CurrentTownId=town;
   fleet.NavigationFlags &= 247;
   fleet.PosX=port.SeaEntryX;
   fleet.PosY=port.SeaEntryY;
   foreach (var f in w.Fleets.Where((f,i)=>i!=(int)w.PlayerFleetId&&f.CurrentTownId==town)) f.CurrentTownId=98; // fixed no defender pull
   if(last)
   {
      for(int t=0;t<w.Towns.Length;t++)
      foreach(var row in w.Towns[t].ForceShares.Where(row=>row.ForceId==18))
      {
          row.SharePercent=(byte)(t==town?1:0);
          if(t!=town) row.ForceId=26;
      }
      w.Forces[18].CapitalTownId=town;
   }
   var state=new EventStateSnapshot(Enumerable.Range(1,400).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
   var sess=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,state,resumeFromSave:true);
   int Sh(int f)=>w.Towns[town].ForceShares.Where(x=>x.ForceId==f).Sum(x=>(int)x.SharePercent);
   void Check(bool x,string where){if(!x)throw new Exception($"{where} case {last}: {sess.Pending.Kind}/{sess.Pending.Screen}; shares {Sh(18)}/{Sh(19)}/{Sh((int)w.PlayerForceId)} port {w.UnderFireTownId}, caps {w.Forces[18].CapitalTownId}/{w.Forces[19].CapitalTownId}");}
   void Send(PlayerAction a){var r=sess.Submit(a);Check(r.Accepted,$"{a} {r.Reason}");}
   void Drain(){for(int i=0;i<600&&sess.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
   Drain();
   Send(new EnterFacility(3));Drain();
   for(int i=0;i<8 && sess.Pending.Kind==PendingKind.YesNo;i++)
   { Check(sess.AnswerYesNo(true).Accepted,"resupply"); Drain(); }
   Send(new SelectPierMenu(0));Drain();
   Send(new SelectDepartMenu(0));Drain();
   for(int i=0;i<8 && sess.Pending.Kind==PendingKind.YesNo;i++)
   { Check(sess.AnswerYesNo(true).Accepted,"depart anyway"); Drain(); }
   Check(sess.Pending.Screen==ScreenId.OceanSceneView && Sh(18)==(last?1:15)&&Sh(19)==10,"fixture");
   var pre=w.Towns[town].ForceShares.Select(x=>new ObservedPortSurrender.Slot(x.ForceId,x.SharePercent)).ToArray();
   Send(new OpenBattleTargetSelect());Drain();
   Send(new SelectBattleTarget("town",town));Drain();
   Check(sess.Pending.Kind==PendingKind.YesNo,"public attack prompt");
   Check(sess.AnswerYesNo(true).Accepted,"confirm attack");Drain();
   Check(w.UnderFireTownId==town,"public siege entered");
   // Terminal fixture only: port has reached zero defence. No claim of replaying combat to this point.
   w.Towns[town].MilitaryDev=0;
   Send(new SailStep(1,BattleFrames:1));Drain();
   Check(w.UnderFireTownId==98,"confirmed surrender and cleared siege");
   var estimate=calc(true,(int)w.PlayerForceId,pre);
   var publicAfter=w.Towns[town].ForceShares.Where(x=>x.ForceId!=26 && x.SharePercent>0)
      .Select(x=>((int)x.ForceId,(int)x.SharePercent)).OrderBy(x=>x.Item1);
   Check(estimate is {LossPerOccupiedSlot:6,PlayerGain:10} &&
      publicAfter.SequenceEqual(estimate.Value.PositiveShares.Select(x=>(x.Key,x.Value)).OrderBy(x=>x.Key)), "projection matches all positive shares");
   Check(Sh(18)==(last?0:9) && Sh(19)==4 && Sh((int)w.PlayerForceId)==10,"observed post-capture shares");
   Check(w.Forces[18].CapitalTownId==(last?98:61)&&w.Forces[19].CapitalTownId==65,"observed survival");
   Console.WriteLine($"case last={last}: Jamaica #18={Sh(18)}, #19={Sh(19)}, player={Sh((int)w.PlayerForceId)}, capitals {w.Forces[18].CapitalTownId}/{w.Forces[19].CapitalTownId}, clock {w.WorldTick}");
}
