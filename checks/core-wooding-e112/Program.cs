using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
using Uw4.Data;

var data = BotSession.GameData.Load(args[0]);
foreach (var (name, relation, overlord, destroyed, doneE12, expected) in new[]
{
    ("independent", 0, 26, false, false, false),
    ("ordinary-alliance", 1, 26, false, false, false),
    ("player-overlord", 0, 13, false, false, true),
    ("third-party-overlord", 0, 10, false, false, true),
    ("destroyed", 0, 26, true, false, true),
    ("third-party-overlord-but-E12-done", 0, 10, false, true, false),
})
{
    var w = WorldStore.Load(Path.Combine(data.SavesDir, "newgame_5.json"));
    int player = (int)w.PlayerForceId;
    if (player != 13) throw new InvalidOperationException("Expected Woodin (force 13).");
    var fleet = w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId = 22;
    w.Towns[22].TownFlags |= 2;
    w.CurrentFacilityId = 13;
    w.Forces[9].DiplomaticStates[player] = (byte)relation;
    w.Forces[9].OverlordForceId = (byte)overlord;
    if (destroyed) w.Forces[9].CapitalTownId = 98;
    if ((w.Items[182].Flags & 4) != 0) throw new InvalidOperationException("Fixture already holds reward.");
    var snapshot = new EventStateSnapshot(Enumerable.Range(1, 400).Where(i => i != 112)
        .ToDictionary(i => i, _ => new EventRecordState { Locked = true }));
    if (doneE12) snapshot = snapshot.With(12, new EventRecordState { Locked = true, Completed = true });

    var s = GameSession.StartGame(w, data.Texts, GameOptions.Original, new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir), data.Library, snapshot, resumeFromSave:true);
    Drain(s);
    if (!s.EventScans.Any(k => k.Kind == 5 && k.W1 == 22))
    {
        Send(s, new EnterFacility(1));
        Drain(s);
        Send(s, new SelectTradeMenu(3));
        Drain(s);
    }

    bool scan = s.EventScans.Any(k => k.Kind == 5 && k.W1 == 22);
    bool played = s.PlayedEvents.Contains(112);
    bool completed = s.EventRecordState(112).Completed;
    bool rewarded = (w.Items[182].Flags & 4) != 0;
    if (!scan || played != expected || completed != expected || rewarded != expected || (w.Items[193].Flags & 4) != 0)
        throw new InvalidOperationException($"{name}: scan={scan}; played={played}; completed={completed}; item182={rewarded}; screen={s.Pending.Screen}");
    Console.WriteLine($"{name}: E112={played}, item182={rewarded}, item193=false.");
}
static void Send(GameSession s, PlayerAction action)
{
    var result = s.Submit(action);
    if (!result.Accepted) throw new InvalidOperationException($"{action}: {result.Reason}; {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for (int i = 0; i < 200; i++)
    {
        if (s.Pending.Kind != PendingKind.EventDialog) return;
        Send(s, new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit.");
}

