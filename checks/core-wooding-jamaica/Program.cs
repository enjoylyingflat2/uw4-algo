using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data = BotSession.GameData.Load(args[0]);
foreach (bool invest in new[]{false,true})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    const int town=64;
    int player=(int)w.PlayerForceId;
    w.Fleets[w.PlayerFleetId].CurrentTownId=town;
    w.Towns[town].TownFlags |= 2;
    w.CurrentFacilityId=13;
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(Enumerable.Range(1,400).ToDictionary(x=>x,_=>new EventRecordState{Locked=true})),resumeFromSave:true);
    int Share(int f)=>w.Towns[town].ForceShares.Where(x=>x.ForceId==f).Sum(x=>(int)x.SharePercent);
    void Check(bool v, string m) { if(!v) throw new Exception($"{m}; pending {s.Pending.Kind}/{s.Pending.Screen} msg {s.Pending.MsgId}, shares {Share(18)}/{Share(19)}/{Share(player)} tick {w.WorldTick}"); }
    void Send(PlayerAction a){var r=s.Submit(a);Check(r.Accepted,$"{a}: {r.Reason}");}
    void Drain(){for(int i=0;i<600&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(new AdvanceDialog());}
    void U(PlayerAction a){Send(a);Drain();}
    Drain();
    var playerForce=w.Forces[player];
    uint before=playerForce.TreasuryGold;
    var c18=w.Forces[18].CapitalTownId;var c19=w.Forces[19].CapitalTownId;
    Check(Share(18)==15 && Share(19)==10 && Share(player)==0 && c18!=98 && c19!=98,"original Jamaica before");
    U(new EnterFacility(7));
    Check(s.Pending.Screen==ScreenId.PalaceMenu,"governor");
    U(new ChooseMenuItem(0));
    Check(s.Pending.Kind==PendingKind.Amount,"contract prompt");
    int fee=s.Pending.Step;
    U(new CommercialInvest(fee));
    Check(Share(player)==1 && Share(18)==15 && Share(19)==10 && playerForce.TreasuryGold==before-fee,"contract fills empty only");
    U(new ChooseMenuItem(7));
    U(new EnterFacility(1));
    Check(s.Pending.Screen==ScreenId.TradeMenu,"exchange");
    U(new SelectTradeMenu(1));
    Check(s.Pending.Kind==PendingKind.Amount,"commercial prompt");
    int cost=invest?s.Pending.Step:0;
    uint tick=w.WorldTick;
    U(new CommercialInvest(cost));
    Check(Share(18)==15 && Share(19)==10 && Share(player)==(invest?2:1),"commercial fills empty only");
    Check(w.Forces[18].CapitalTownId==c18 && w.Forces[19].CapitalTownId==c19 && playerForce.TreasuryGold==before-fee-cost && w.WorldTick-tick==(invest?48u:0u),"no dissolution/expected gold and time");
    Console.WriteLine($"Jamaica branch {(invest?"paid":"cancelled")}: first treaty {fee} then investment {cost}; P/#18/#19 {Share(player)}/{Share(18)}/{Share(19)}; capital {c18}/{c19}, gold {before}->{playerForce.TreasuryGold}, tick {w.WorldTick}.");
}
