using Uw4.Core;
using Uw4.Data;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
var data = BotSession.GameData.Load(args[0]);
var s = GameSession.StartAtTitle(data.Texts, GameOptions.Original, new MemorySaveSlotStore(), new FileWorldSource(data.SavesDir), data.Library);
void Check(bool yes, string label)
{
    if(!yes) throw new InvalidOperationException($"{label}; pending={s.Pending.Kind}/{s.Pending.Screen}, msg={s.Pending.MsgId}, tick={s.World.WorldTick}");
}
void Send(PlayerAction action)
{
    var result=s.Submit(action);
    Check(result.Accepted,$"{action}: {result.Reason}");
}
void Dialogs(bool opening = false)
{
    for(int i=0;i<500;i++)
    {
        if(s.Pending.Kind==PendingKind.EventDialog) Send(new AdvanceDialog());
        else if(opening && s.Pending.Screen==ScreenId.EventChoiceMenu) Send(new ChooseMenuItem(0));
        else return;
    }
    throw new InvalidOperationException("Dialogue bound");
}
void Yes()
{
    Check(s.Pending.Kind==PendingKind.YesNo,"Yes/no");
    Check(s.AnswerYesNo(true).Accepted,"Answer yes");
    Dialogs();
}
Send(new ChooseMenuItem(1));Send(new ChooseMenuItem(0));Send(new ChooseMenuItem(0));
Check(s.Pending.Kind==PendingKind.EventDialog,"Opening skill prompt");
Send(new AdvanceDialog());
foreach (var skill in new[]{0,1,2}) Send(new ChooseMenuItem(skill));
Check(s.AnswerYesNo(true).Accepted,"Confirm skill"); Dialogs(true);
var w=s.World; var f=w.Fleets[w.PlayerFleetId]; var ship=w.Ships[f.ShipInstanceIds[0]]; var force=w.Forces[w.PlayerForceId];
Check(w.WorldTick==0 && force.TreasuryGold==30000 && ship.SailorCount==0,"Opening state");
Send(new EnterFacility(4)); Dialogs();
Check(s.Pending.Screen==ScreenId.TavernMenu,"Tavern");
Send(new SelectTavernMenu(2)); Dialogs(); Yes();
Check(s.Pending.Kind==PendingKind.CrewAlloc && s.Pending.CrewTarget>=9,"Allocate 9");
uint hired=force.TreasuryGold;
Check(w.WorldTick==48,"Hire advances one day");
Send(new AdjustCrewAlloc(0,9)); Send(new ConfirmCrewAlloc()); Dialogs();
if(s.Pending.Kind==PendingKind.YesNo) Yes();
Check(ship.SailorCount==9 && s.Pending.Screen==ScreenId.TavernMenu,"Crew assigned");
Send(new LeaveFacility()); Dialogs();
bool autoPier=s.Pending.Screen!=ScreenId.TownSceneView;
if (!autoPier) { Send(new EnterFacility(3)); Dialogs(); }
Check(w.CurrentFacilityId==3 && s.Pending.Kind==PendingKind.YesNo && s.Pending.MsgId==54,"Pier resupply, not exit confirmation");
Yes();
Check(force.TreasuryGold==hired-100 && ship.Water==50 && ship.Food==50 && s.Pending.Screen==ScreenId.PierMenu,"Refill result");
Send(new SelectPierMenu(0)); Dialogs();
Check(s.Pending.Screen==ScreenId.DepartMenu,"Depart choice");
Send(new SelectDepartMenu(0)); Dialogs();
if (s.Pending.Screen==ScreenId.EventChoiceMenu)
{
    var answer=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled && x.Text.Trim()=="沒問題。");
    Check(answer is not null,"Known fixed departure tutorial choice");
    Send(new ChooseMenuItem(answer!.Index)); Dialogs();
}
Check(s.Pending.Screen==ScreenId.OceanSceneView,"Reached at-sea input");
Check(w.WorldTick==48 && w.PlayerFleetDepartureTownId==11 && !s.PlayedEvents.Contains(139),"No-buy departure");
Console.WriteLine($"fixed Raphael opening without market visit: hire {30000-hired}, supply {hired-force.TreasuryGold}, cash {force.TreasuryGold}, crew {ship.SailorCount}, water/food {ship.Water}/{ship.Food}, first departure tick {w.WorldTick}, origin {w.PlayerFleetDepartureTownId}, auto pier {autoPier}. No SailStep or changed seed.");
