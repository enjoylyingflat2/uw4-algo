using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(var (dissolved,gold) in new[]{(false,100000u),(true,49999u),(true,100000u)})
{
    const int town=67, enemy=18, esconte=19;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
    var f=w.Fleets[w.PlayerFleetId];
    f.CurrentTownId=town;
    f.NavigationFlags&=unchecked((byte)~8);
    w.CurrentFacilityId=13;
    w.Towns[town].TownFlags|=2;
    var player=w.Forces[w.PlayerForceId];
    player.TreasuryGold=gold;
    if(dissolved)w.Forces[enemy].CapitalTownId=98; // Isolated trigger input, not a natural dissolution.
    else if(w.Forces[enemy].CapitalTownId==98)throw new InvalidOperationException("expected live #18");
    int Share(int id)=>w.Towns[town].ForceShares.Where(x=>x.ForceId==id).Sum(x=>x.SharePercent);
    uint t=w.WorldTick, escGold=w.Forces[esconte].TreasuryGold;
    var row=w.Towns[town].ForceShares.First(x=>x.SharePercent==0); row.ForceId=w.PlayerForceId; row.SharePercent=20;
    int beforeHold=Share(w.PlayerForceId);
    if(player.OverlordForceId!=esconte||beforeHold<=0)throw new InvalidOperationException("opening relationships/shares absent");
    var records=Enumerable.Range(1,400).Where(i=>i!=53&&i!=127).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
    void Do(PlayerAction a)
    {
        var r=s.Submit(a);
        if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
    }
    void Drain()
    {
        for(int i=0;i<1000;i++)
        {
            if(s.Pending.Kind!=PendingKind.EventDialog)return;
            Do(new AdvanceDialog());
        }
        throw new InvalidOperationException("dialogue bound");
    }
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.PlayedEvents.Contains(53))throw new InvalidOperationException("expected street scan pending");
    Do(new EnterFacility(4));Drain();
    Do(new SelectTavernMenu(4));Drain();
    uint expected=dissolved?(gold>50000?gold-50000:0):gold;
    Console.WriteLine($"#18 dissolved={dissolved}; street E53={s.PlayedEvents.Contains(53)}; gold {gold}->{player.TreasuryGold}; overlord {player.OverlordForceId}; own Porto shares {beforeHold}->{Share(w.PlayerForceId)}; #19 treasury {escGold}->{w.Forces[esconte].TreasuryGold}; t{t}->{w.WorldTick}.");
    if(s.PlayedEvents.Contains(53)!=dissolved||player.TreasuryGold!=expected||player.OverlordForceId!=(dissolved?26:esconte)||
       Share(w.PlayerForceId)!=(dissolved?0:beforeHold)||w.Forces[esconte].TreasuryGold!=escGold+(dissolved?50000u:0)||
       s.Pending.Screen!=ScreenId.TownSceneView||w.WorldTick!=t)throw new InvalidOperationException("street gate mismatch");
    Do(new EnterFacility(3));Drain();
    if(s.PlayedEvents.Contains(127)!=dissolved||player.TreasuryGold!=expected||w.WorldTick!=t||
       s.PlayedEvents.Contains(116)||s.PlayedEvents.Contains(128))throw new InvalidOperationException("pier gate mismatch");
    Console.WriteLine($"Pier E127={s.PlayedEvents.Contains(127)}; no E116/E128 or further gold/time change.");
}
