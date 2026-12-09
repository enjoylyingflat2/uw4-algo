using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Core.Rules;
using Uw4.Data;
var data=BotSession.GameData.Load(args[0]);
foreach(int crew in new[]{39,20})
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_1.json"));
    var f=w.Fleets[w.PlayerFleetId];
    f.CurrentTownId=30; // Independent fixed departure; there is no simulated arrival at Madeira.
    f.PosX=w.TownStatics[30].SeaEntryX; f.PosY=w.TownStatics[30].SeaEntryY;
    w.Towns[30].TownFlags|=2;
    w.Towns[31].TownFlags|=2;
    var hull=w.Ships[f.ShipInstanceIds.Single(id=>id!=Uw4Constants.NO_SHIP)];
    hull.SailorCount=(ushort)crew;
    hull.Water=hull.Food=150;
    f.Fatigue=0;
    w.PlayerFleetStatus=Uw4Constants.FLEET_STATUS_NORMAL;
    w.NextWeatherChangeTick=w.WorldTick+2001; // Hold the chosen starting weather, not wind by location or tides.
    var rules=new RuleBook(new RuleContext(w,data.Texts,null!,GameOptions.Original));
    rules.Sailing.MarkDeparting();
    rules.Sailing.DepartManual();
    var s=GameSession.StartInTown(w,data.Texts,GameOptions.Original);
    uint start=w.WorldTick;
    var before=s.Screen.Ocean??throw new InvalidOperationException("No initial ocean view");
    bool arrived=false;
    for(int n=0;n<2000;n++)
    {
        var r=s.Submit(new SailStep(1,Heading:128));
        if(!r.Accepted) throw new InvalidOperationException($"Step rejected: {r.Reason}. {Info(s)}");
        Drain(s);
        if(s.Pending.Kind==PendingKind.YesNo)
        {
            var q=s.Pending.Text??"";
            if(q.Contains("拉斯帕馬斯",StringComparison.Ordinal))
            {
                var view=s.Screen.Ocean??throw new InvalidOperationException("No arrival ocean view");
                if(!s.AnswerYesNo(true).Accepted) throw new InvalidOperationException("Could not dock");
                Drain(s);
                if(f.CurrentTownId!=31 || (f.NavigationFlags&8)!=0)
                    throw new InvalidOperationException($"Port not committed: {Info(s)}");
                if(w.WorldTick-start!=(crew==39?188u:249u)) throw new InvalidOperationException($"Unexpected measured duration {w.WorldTick-start}");
                Console.WriteLine($"Crew={crew} ticks={w.WorldTick-start}; heading {before.Heading}->{view.Heading}; wind={before.WindAngle}/{before.WindSpeed}->{view.WindAngle}/{view.WindSpeed}; water={view.Water}, food={view.Food}, fatigue={view.Fatigue}.");
                arrived=true;
                break;
            }
            if(!q.Contains("馬德拉",StringComparison.Ordinal) || !s.AnswerYesNo(false).Accepted)
                throw new InvalidOperationException($"Unexpected modal: {Info(s)}");
            Drain(s);
        }
        else if(s.Pending.Screen!=ScreenId.OceanSceneView) throw new InvalidOperationException($"Unexpected screen: {Info(s)}");
    }
    if(!arrived)throw new InvalidOperationException($"Route did not arrive: {Info(s)}");
}
static string Info(GameSession s)
{
    var v=s.Screen.Ocean;
    return $"tick={s.World.WorldTick}, screen={s.Pending.Screen}, msg={s.Pending.MsgId} {s.Pending.Text}, pos={v?.FleetX}/{v?.FleetY}, heading={v?.Heading}, wind={v?.WindAngle}/{v?.WindSpeed}, speedbar={v?.SpeedBar}";
}
static void Drain(GameSession s)
{
    for(int i=0;i<300;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        if(!s.Submit(new AdvanceDialog()).Accepted)throw new InvalidOperationException($"Dialog: {Info(s)}");
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
