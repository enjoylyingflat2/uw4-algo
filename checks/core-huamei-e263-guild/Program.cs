using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;
var data=BotSession.GameData.Load(args[0]);
var gateMap=args.Skip(1).SequenceEqual(new[]{"ruin-map"});
var delivery=gateMap||args.Skip(1).SequenceEqual(new[]{"caviar"});
foreach (var (influence,caviar,hasMap) in gateMap?new[]{(1000,true,false),(1000,true,true)}:delivery?new[]{(1000,false,false),(1000,true,false)}:new[]{(999,false,false),(1000,false,false)})
{
    // Isolated fixture only. No campaign save, travel, or influence acquisition is exercised.
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_3.json"));
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=47; fleet.NavigationFlags&=247;
    w.Towns[47].TownFlags|=3; w.CurrentFacilityId=13;
    var owner=w.Forces[w.PlayerForceId];
    foreach (int companion in new[]{20,25}){ w.Persons[companion].ForceId=w.PlayerForceId;
        if(w.Fleets.Any(f=>f!=fleet&&(f.NavigationFlags&1)==0&&f.CommanderPersonId==companion))
            throw new InvalidOperationException("Fixture companion leads another fleet");
    }
    owner.SeaAreaInfluence[4]=(ushort)influence;
    var flagShip=w.Ships[fleet.ShipInstanceIds[0]];
    if(delivery&&caviar){
        var slot=flagShip.CargoSlots.First(x=>x.CommodityId==106);
        slot.CommodityId=20;slot.Grade=1;slot.BuyPrice=0;
    }
    if(gateMap){
        if((w.Items[168].Flags&4)!=0 || (w.Items[178].Flags&4)!=0 || (w.RuinStates[14]&1)!=0)
            throw new Exception("fixed initial state must have no held map/material and no explored ruin");
        if(hasMap)w.Items[168].Flags|=4;  // only A/B difference, fixed scenario; no claimed transaction.
    }
    var state=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>i!=263&&(!delivery||i!=265)&&(!gateMap||i is not (262 or 266))).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),
        new FileWorldSource(data.SavesDir),data.Library,state,resumeFromSave:true);
    void Drain(){for(int i=0;i<100&&s.Pending.Kind==PendingKind.EventDialog;i++) Send(new AdvanceDialog());}
    void Send(PlayerAction action){var r=s.Submit(action);if(!r.Accepted)throw new Exception($"{action}: {r.Reason}/{s.Pending.Screen}");}
    Drain();
    if(s.Pending.Screen!=ScreenId.TownSceneView||s.PlayedEvents.Contains(263))throw new Exception("unexpected entry");
    uint money=owner.TreasuryGold,tick=w.WorldTick;
    int first=s.DialogLog.Count;
    Send(new EnterFacility(5));Drain();
    bool ran=s.PlayedEvents.Contains(263);
    var publicLines=s.DialogLog.Skip(first).Select(x=>x.Text).Where(x=>x.Contains("魚翅")).ToArray();
    bool heard=publicLines.Any(x=>x.Contains("麻六甲的領主"));
    if(ran!=(influence==1000)||heard!=ran||owner.SeaAreaInfluence[4]!=influence||
       owner.TreasuryGold!=money||w.WorldTick!=tick||(w.Items[178].Flags&4)!=0)
        throw new Exception($"Bad result {influence}, E263={ran}, heard={heard}, tick {w.WorldTick-tick}, gold {owner.TreasuryGold}/{money}; {s.Pending.Screen}; {s.Pending.Text}. {string.Join(" | ",publicLines)}");
    Console.WriteLine($"PASS fixed Malacca #47 guild (both #20/#25 main): SEA={influence}, visible fish-fin request={heard}, E263={ran}, #178=False, +0 tick / +0 gold; {s.Pending.Screen}. {string.Join(" | ",publicLines)}");
    if(delivery)
    {
        const uint GateBit=1u<<11;
        bool VisibleGate()=>s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(11)==true;
        if(!ran||s.PlayedEvents.Contains(265)||s.Pending.Screen!=ScreenId.TownSceneView||
           (w.Towns[47].FacilityBitmask&GateBit)!=0||VisibleGate())throw new Exception("caviar fixture must have real E263 and no open ruin before second visit");
        int deliveryFirst=s.DialogLog.Count;
        Send(new EnterFacility(5));Drain();
        bool ran265=s.PlayedEvents.Contains(265);
        bool gate=(w.Towns[47].FacilityBitmask&GateBit)!=0;
        bool saysReward=s.DialogLog.Skip(deliveryFirst).Any(x=>x.Text.Contains("３００００枚金幣"));
        uint gain=owner.TreasuryGold-money;
        int cells=flagShip.CargoSlots.Count(x=>x.CommodityId==20);
        if(ran265!=caviar||gate!=caviar||saysReward!=caviar||gain!=(caviar?30000u:0u)
           ||cells!=(caviar?1:0)||w.WorldTick!=tick||(w.Items[178].Flags&4)!=0)
            throw new Exception($"Wrong delivery: with caviar={caviar}, E265={ran265}, gate={gate}, award={saysReward}, +gold={gain}, cargo={cells} t={w.WorldTick}; {s.Pending.Screen} {s.Pending.Text}");
        if(s.Pending.Screen==ScreenId.GuildMenu){Send(new SelectGuildMenu(5));Drain();}
        if(caviar&&!VisibleGate())throw new Exception("Gate flag should match TownInfo facility open");
        Console.WriteLine($"PASS fixed same public Malacca guild, E263 newly played: preset #20 caviar cells={(caviar?1:0)}, E265={ran265}, ruin gate bit11={gate}, gain {gain}, caviar cells now={cells}, #178 absent, +0 ticks.");
        if(gateMap)
        {
            if(s.Pending.Screen!=ScreenId.TownSceneView||(w.RuinStates[14]&1)!=0||(w.Items[178].Flags&4)!=0||
               !VisibleGate()||s.PlayedEvents.Contains(266))
                throw new Exception("pre-entry boundary missing");
            bool refused=false, discovered=false, escaped=false;
            for(int visit=1;visit<=2;visit++)
            {
                int dialogStart=s.DialogLog.Count;
                Send(new EnterFacility(11));
                for(int step=0;step<150;step++)
                {
                    if(s.Pending.Kind==PendingKind.EventDialog){Send(new AdvanceDialog()); continue;}
                    if(s.Pending.Screen==ScreenId.EventChoiceMenu)
                    {
                        var visible=s.Pending.MenuOptions?.SingleOrDefault(x=>x.Enabled&&x.Text=="快逃！");
                        if(visible==null)throw new Exception("unexpected visible choice: "+string.Join("|",s.Pending.MenuOptions?.Select(x=>x.Text)??[]));
                        escaped=true; Send(new ChooseMenuItem(visible.Index)); continue;
                    }
                    if(s.Pending.Screen==ScreenId.TownSceneView) break;
                    throw new Exception($"unexpected visible boundary {s.Pending.Screen}: {s.Pending.Text}");
                }
                if(s.Pending.Screen!=ScreenId.TownSceneView)throw new Exception("gate dialogue did not end");
                var lines=s.DialogLog.Skip(dialogStart).Select(x=>x.Text).ToArray();
                refused|=lines.Any(x=>x.Contains("叢林")&&(x.Contains("危險")||x.Contains("地圖")||x.Contains("不要命")));
                discovered|=lines.Any(x=>x.Contains("發現了"));
                var material=(w.Items[178].Flags&4)!=0;
                Console.WriteLine($"RUIN visit {visit}: fixture #168={hasMap}, public refusal={refused}, escape choice={escaped}, public discovery={discovered}, ruin14={(w.RuinStates[14]&1)!=0}, E266={s.PlayedEvents.Contains(266)}, #178={material}, tick={w.WorldTick}; {string.Join(" | ",lines.TakeLast(5))}");
                if(!hasMap||material)break;
            }
            if(((w.RuinStates[14]&1)!=0)!=hasMap||((w.Items[178].Flags&4)!=0)!=hasMap
                ||s.PlayedEvents.Contains(266)!=hasMap||refused==hasMap||escaped!=hasMap||discovered!=hasMap)
                throw new Exception("ruin-map public A/B invariant failed");
        }

    }

}
