using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
var f=w.Fleets[w.PlayerFleetId];
if(f.CurrentTownId!=38) throw new InvalidOperationException("Expected fixed Basra opening");
w.CurrentFacilityId=13; // Fixed resumed town state; no opening storyline or travel.
var ids=new[]{0,8,9};
var hulls=ids.Select(i=>w.Ships[i]).ToArray();
var savedBattle=hulls.Select(h=>(h.CannonId, h.SailorCount, h.RoomTypes.Count(t=>t==4), h.RoomTypes.Count(t=>t==6))).ToArray();
var originalRooms=hulls.Select(h=>h.RoomTypes.ToArray()).ToArray();
var planned=new[]{new[]{9,10,11,16,17},new[]{16,18},Array.Empty<int>()};
var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
    new FileWorldSource(data.SavesDir),data.Library,eventState:null,resumeFromSave:true);
Drain(s);
Send(s,new EnterFacility(2)); Drain(s);
Send(s,new SelectShipyardMenu(3)); Drain(s);
var gold=w.Forces[w.PlayerForceId]; uint baselineGold=gold.TreasuryGold, baselineTick=w.WorldTick;
if(hulls.Sum(x=>x.RoomTypes.Count(t=>t==9))!=9 || hulls.Sum(x=>x.RoomTypes.Count(t=>t==10))!=10)
    throw new InvalidOperationException("Unexpected fixture hold counts");
for(int j=0;j<2;j++)
{
    if(s.Pending.ShipChoices?.Take(3).Select(x=>x.ShipId).SequenceEqual(ids)!=true)
        throw new InvalidOperationException("Unexpected ship list");
    Send(s,new SelectShipSlot(j)); Drain(s);
    foreach(int slot in planned[j])
    {
        if(originalRooms[j][slot]!=10) throw new InvalidOperationException($"Not original cargo room: {j}/{slot}");
        for(int n=0;n<3;n++) Send(s,new RemodelAction(slot));
    }
    Send(s,new ConfirmRemodel()); Drain(s);
    var holds=hulls.Select(h=>h.RoomTypes.Count(t=>t==9)).ToArray();
    int cargo=hulls.Sum(h=>h.RoomTypes.Count(t=>t==10));
    if(holds.Sum()!=(j==0?14:16) || cargo!=(j==0?5:3) || (w.WorldTick-baselineTick)!=(uint)((j+1)*96) || gold.TreasuryGold!=baselineGold)
        throw new InvalidOperationException($"refit {j}: holds [{string.Join(',',holds)}], cargo {cargo}, ticks {w.WorldTick-baselineTick}, gold {baselineGold}->{gold.TreasuryGold}, pending {s.Pending.Screen}");
    for(int k=0;k<hulls.Length;k++)
    {
        var sh=hulls[k];
        if((sh.CannonId,sh.SailorCount,sh.RoomTypes.Count(t=>t==4),sh.RoomTypes.Count(t=>t==6))!=savedBattle[k] ||
            sh.RoomTypes.Where((t,i)=>k<=j&&planned[k].Contains(i)?t!=9:t!=originalRooms[k][i]).Any())
            throw new InvalidOperationException("Unexpected change to a non-target room, cannon or sailor count");
    }
    Console.WriteLine($"Refit {j+1}: supply [{string.Join(',',holds)}], cargo {cargo}, elapsed {(w.WorldTick-baselineTick)/48} days, yard cost {baselineGold-gold.TreasuryGold}, other rooms and crew unchanged.");
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted) throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");
}
static void Drain(GameSession s)
{
    for(int i=0;i<200;i++)
    {
        if(s.Pending.Kind!=PendingKind.EventDialog) return;
        Send(s,new AdvanceDialog());
    }
    throw new InvalidOperationException("Dialogue limit reached");
}
