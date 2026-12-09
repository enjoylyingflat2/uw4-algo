using Uw4.Core;
using Uw4.Data;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Core.Events;
var d=BotSession.GameData.Load(args[0]);
bool direct=args.Skip(1).SequenceEqual(new[]{"e288-direct"});
var cases=direct?new[]{(false,2,false),(false,2,true)}:new[]{(false,2,true),(true,2,true),(true,1,true)};
foreach(var (map,wine,e288) in cases){
 var w=WorldStore.Load(Path.Combine(d.SavesDir,"newgame_2.json"));
 var f=w.Fleets[w.PlayerFleetId];f.CurrentTownId=0;w.CurrentFacilityId=13;w.Towns[0].TownFlags|=2;
 var ship=w.Ships[f.ShipInstanceIds[0]];
 for(int i=0;i<wine;i++){ship.CargoSlots[i].CommodityId=35;ship.CargoSlots[i].Grade=1;}
 if(map)w.Items[162].Flags|=4;
 var recs=Enumerable.Range(1,399).Where(i=>i is not (290 or 108)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
 if(direct)recs[287]=new EventRecordState{Locked=true,Completed=true};
 recs[288]=new EventRecordState{Locked=true,Completed=e288}; // requirement in E290, script/raw predecessor E288
 var s=GameSession.StartGame(w,d.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(d.SavesDir),d.Library,new EventStateSnapshot(recs),resumeFromSave:true);
 uint initial=w.Forces[w.PlayerForceId].TreasuryGold;
 Drain(s);
 if(direct && (s.Pending.Screen!=ScreenId.TownSceneView || f.CurrentTownId!=0 ||
   ship.CargoSlots.Count(x=>x.CommodityId==35)!=2 || (w.Items[162].Flags&4)!=0))
   throw new InvalidOperationException("Both variants must share the same London street and two wines, no map");
 Send(s,new EnterFacility(1));Drain(s);
 if(direct)
 {
    int left=ship.CargoSlots.Count(x=>x.CommodityId==35);
    long delta=(long)w.Forces[w.PlayerForceId].TreasuryGold-initial;
    Console.WriteLine($"Controlled London public entry: E287 prepared true / E288 prepared {e288} -> E290 {s.PlayedEvents.Contains(290)}, wines left {left}, treasury delta {delta}, t{w.WorldTick}, {s.Pending.Screen}.");
    if(s.Pending.Screen!=(e288?ScreenId.TownSceneView:ScreenId.TradeMenu)||s.PlayedEvents.Contains(290)!=e288||
       s.PlayedEvents.Contains(108)||left!=(e288?0:2)||delta!=(e288?8000:0)||w.WorldTick!=0)
        throw new InvalidOperationException("Unexpected controlled London exchange E288 dependency");
    continue;
 }
 if(s.PlayedEvents.Contains(290)!=(wine==2)||ship.CargoSlots.Count(x=>x.CommodityId==35)!=(wine==2?0:1)||
    w.Forces[w.PlayerForceId].TreasuryGold-initial!=(wine==2?8000u:0u)||w.WorldTick!=0)
    throw new InvalidOperationException("Task delivery material/time/cash changed");
 Console.WriteLine($"map {map},wine {wine}: events {string.Join(',',s.PlayedEvents)}, owned {w.Items[162].Flags&4}, remaining {ship.CargoSlots.Count(x=>x.CommodityId==35)}, gold {w.Forces[w.PlayerForceId].TreasuryGold}, tick {w.WorldTick}, UI {s.Pending.Screen}");
 if(s.Pending.Screen==ScreenId.TradeMenu){Send(s,new SelectTradeMenu(3));Drain(s);}
 var result=s.Submit(new EnterFacility(11)); Drain(s);
 if(result.Accepted!=(wine==2)||(w.RuinStates[0]&1)!=(wine==2?1:0)||
    ((w.Items[174].Flags&4)!=0)!=(wine==2)||w.WorldTick!=(wine==2?192u:0u))
    throw new InvalidOperationException("Wine gate proof-material outcome changed");
 Console.WriteLine($"gate {result.Accepted}/{result.Reason}, events {string.Join(',',s.PlayedEvents)}, ruin {w.RuinStates[0]}, #174 held {w.Items[174].Flags&4}, tick {w.WorldTick}");
}
static void Drain(GameSession s)
{
    int i=0;
    for(;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(s,new AdvanceDialog());
    if(i==600)throw new InvalidOperationException("Too many dialogs");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}, {s.Pending.Screen}");
}
