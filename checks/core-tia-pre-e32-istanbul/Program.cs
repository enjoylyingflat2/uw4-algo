using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool withMap in new[]{false,true})
{
// Still-subordinate, pre-E32 Tia at a fixed Istanbul street: isolates the public gate, not the Atlantic crossing.
var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_6.json"));
var fleet=w.Fleets[w.PlayerFleetId];
fleet.CurrentTownId=22;
fleet.NavigationFlags&=unchecked((byte)~8);
w.Towns[22].TownFlags|=2;
w.CurrentFacilityId=13;
var p=w.Forces[w.PlayerForceId];
Array.Clear(p.SeaAreaInfluence);
p.SeaAreaInfluence[6]=71;
p.TreasuryGold=48908;
if(withMap)w.Items[164].Flags|=4; // Publicly carried Athens cave-village map fixture; not a purchase.
else w.Items[164].Flags&=unchecked((byte)~4);
var records=Enumerable.Range(1,400).Where(i=>i is not (151 or 82)).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
records[115]=new EventRecordState{Locked=true,Completed=true};
var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,
  new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(records),resumeFromSave:true);
void Check(bool ok,string label)
{
   if(!ok)throw new InvalidOperationException($"{label}; tick {w.WorldTick}, UI {s.Pending.Kind}/{s.Pending.Screen}/{s.Pending.MsgId}, played {string.Join(',',s.PlayedEvents)}");
}
void Do(PlayerAction a)
{
   var r=s.Submit(a);Check(r.Accepted,$"{a}: {r.Reason}");
}
void Drain()
{
   for(int i=0;i<900;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}
   throw new InvalidOperationException("Too many dialogue prompts.");
}
bool Has(int i)=>(w.Items[i].Flags&4)!=0;
Drain();
uint tick=w.WorldTick,cash=p.TreasuryGold;
Check(w.PlayerForceId==21&&p.OverlordForceId==19&&w.Persons[36].ForceId!=w.PlayerForceId&&
 p.SeaAreaInfluence.Sum(x=>(int)x)==71&&(w.RuinStates[8]&1)==0&&Has(164)==withMap&&!Has(182)&&
 !s.PlayedEvents.Contains(151)&&!s.PlayedEvents.Contains(82)&& (w.EventFlags[0]&16)==0,
 "fixed pre-E32 Istanbul street; map is the only prefilled material");
Do(new EnterFacility(11));Drain();
Console.WriteLine($"Public fixed Istanbul gate, map #164={withMap}, E151={s.PlayedEvents.Contains(151)}, ruin8={(w.RuinStates[8]&1)!=0}, E82={s.PlayedEvents.Contains(82)}, #182={Has(182)}, flag4={(w.EventFlags[0]&16)!=0}, t{tick}->{w.WorldTick}, cash {cash}->{p.TreasuryGold}, world {p.SeaAreaInfluence.Sum(x=>(int)x)}, screen {s.Pending.Screen}.");
Check(s.PlayedEvents.Contains(151)&&((w.RuinStates[8]&1)!=0)==withMap&&
 s.PlayedEvents.Contains(82)==withMap&&Has(182)==withMap&&Has(164)==withMap&&
 p.SeaAreaInfluence.Sum(x=>(int)x)==(withMap?81:71)&&
 !Has(175)&&!Has(193)&&!Has(187)&&!s.PlayedEvents.Contains(32)&&w.Persons[36].ForceId!=w.PlayerForceId&&
 p.OverlordForceId==19&&(w.EventFlags[0]&16)==0&&w.WorldTick==tick&&p.TreasuryGold==cash&&s.Pending.Screen==ScreenId.TownSceneView,
 "isolated cave-village gate acquires necessary #182 without E32 or cost");
}
Console.WriteLine("PASS Istanbul with/without #164: gate E151→ruin8→town E82 only with map; #182 without #36 or 350, no real sail, #164 purchase, or seal.");
