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
int? refusal=null;
if (args.Skip(1).SequenceEqual(new[]{"--check-autosail"}))
{
    Send(new SelectDepartMenu(1)); Dialogs();
    Check(s.Pending.Kind==PendingKind.AutoSailTarget,"Auto-sail route map");
    Check(s.Screen.AutoSailTargets?.Select(p=>p.TownId).SequenceEqual(new[]{12})==true,"Only Ceuta in target list");
    Check(ship.RoomTypes.Zip(w.FlagshipCabinPersonIds).Any(x=>x.First==5&&x.Second==0),"Raphael in captain room");
    Check(ship.RoomTypes.Zip(w.FlagshipCabinPersonIds).All(x=>x.First!=3||x.Second==236),"Survey room empty");
    Send(new OpenRouteMapTownInfo(12));
    if(s.Screen.RouteMap?.Frame?.OverlapMenu is not null) Send(new PickRouteMapOverlap(0));
    Check(s.Screen.RouteMap?.Frame?.TownPanel?.CanAutoMove==true,"Ceuta panel offers auto-move button before role validation");
    int priorLines=s.DialogLog.Count;
    Send(new ConfirmAutoSailMove());
    refusal=s.DialogLog.Skip(priorLines).Single(l=>l.MsgId is >=701 and <=709).MsgId!.Value;
    Dialogs();
    Check(s.Pending.Kind==PendingKind.AutoSailTarget && w.WorldTick==48 && s.Screen.RouteMap?.Frame?.TownPanel is not null,"Failed confirmation leaves route map open in port at same tick");
    Send(new AutoSailGoManual()); Dialogs();
}
else
{
    Check(args.Length==1,"Use an optional --check-autosail flag");
    Send(new SelectDepartMenu(0)); Dialogs();
}
if (s.Pending.Screen==ScreenId.EventChoiceMenu)
{
    var answer=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled && x.Text.Trim()=="沒問題。");
    Check(answer is not null,"Known fixed departure tutorial choice");
    Send(new ChooseMenuItem(answer!.Index)); Dialogs();
}
Check(s.Pending.Screen==ScreenId.OceanSceneView && w.WorldTick==48 && w.PlayerFleetDepartureTownId==11 && !s.PlayedEvents.Contains(139),"Manual fallback same tick without market");
Console.WriteLine($"Raphael Lisbon: hire {30000-hired}; supply {hired-force.TreasuryGold}; cash {force.TreasuryGold}; crew {ship.SailorCount}; water/food {ship.Water}/{ship.Food}; manual departure tick {w.WorldTick}; auto pier {autoPier}. No SailStep or changed seed.");
if(refusal is int msg) Console.WriteLine($"Ceuta is sole target and button enabled; public confirmation denied ({msg}, empty survey room); manual fallback at same tick.");
