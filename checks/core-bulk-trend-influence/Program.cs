using Uw4.Core.Original;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach((int share,int qty) in new[]{(79,3),(79,4),(80,4)})
{
 var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));const int town=38;
 var f=w.Fleets[w.PlayerFleetId]; var pf=w.Forces[w.PlayerForceId];
 w.CurrentFacilityId=13;w.IsFairSaveMode=0;f.CurrentTownId=town;
 w.Towns[town].TrendSlots[0].CommodityId=0;w.Towns[town].TrendSlots[0].TrendRate=10;
 w.Towns[town].TrendSlots[1].CommodityId=106;
 foreach(var row in w.Towns[town].ForceShares){row.ForceId=26;row.SharePercent=0;}
 w.Towns[town].ForceShares[0].ForceId=w.PlayerForceId;w.Towns[town].ForceShares[0].SharePercent=(byte)share;
 Array.Fill(f.ShipInstanceIds,(byte)208);
 for(int i=0;i<7;i++)
 {
  int a=i/5,b=i%5;f.ShipInstanceIds[a]=(byte)a;var h=w.Ships[a];
  if(b==0){Array.Clear(h.RoomTypes);foreach(var x in h.CargoSlots)x.CommodityId=106;}
  h.RoomTypes[b]=10;h.CargoSlots[b].CommodityId=(byte)(i<qty?0:106);h.CargoSlots[b].Grade=1;
 }
 var snap=new EventStateSnapshot(Enumerable.Range(1,400).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
 var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,snap,new MemorySystemSettingsStore(),resumeFromSave:true);
 void Send(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new Exception($"{a}: {r.Reason} {s.Pending.Screen}/{s.Pending.Kind}");}
 void Drain(){for(int i=0;i<500&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
 (int share,int score) Read()
 {
   int sh=s.Screen.TownInfo!.TopForces.Single(q=>q.IsPlayerForce).SharePercent;
   Send(new OpenRouteMap());Drain();if(s.Screen.RouteMap!.AreaId!=3){Send(new SwitchRouteMapArea(3));Drain();}
   Send(new SelectRouteMapForce(w.PlayerForceId));Drain();var q=s.Screen.RouteMap!.Frame!.ForceInfo!;
   if(!q.IsPlayer)throw new Exception("bad region card");
   Send(new CloseRouteMapForceInfo());Drain();Send(new CloseRouteMap());Drain();return(sh,q.AreaInfluence);
 }
 Drain();var before=Read();
 Console.WriteLine($"Fixture {share}% / {qty} units, public trends {string.Join(';',s.Screen.TownInfo!.TrendCommodities)}");
 Send(new EnterFacility(1));Drain();Send(new SelectTradeMenu(0));Drain();
 if(s.Pending.Screen!=ScreenId.TradingView)throw new Exception("missing trade view");
 for(int i=qty-1;i>=0;i--) { Send(new MoveCargoToSell(0,i));Drain(); }
 Send(new ConfirmTrade());Drain();if(s.Pending.Kind!=PendingKind.YesNo||!s.AnswerYesNo(true).Accepted)throw new Exception("no public trade confirmation");Drain();
 while(s.Pending.Kind==PendingKind.YesNo){if(!s.AnswerYesNo(false).Accepted)throw new Exception("follow up");Drain();}
 if(s.Pending.Screen==ScreenId.TradeMenu){Send(new SelectTradeMenu(3));Drain();}
 var after=Read();
 Console.WriteLine($"{share}%, sold {qty}: public share {before.share}->{after.share}, regional {before.score}->{after.score} (+{after.score-before.score}), tick {w.WorldTick}, gold {pf.TreasuryGold}");
 if(before!=(share,667)||after.share!=(share==79&&qty==4?80:share)||after.score-before.score!=(share==79&&qty==4?8:qty)||w.WorldTick!=48)throw new Exception("unexpected results");
}
