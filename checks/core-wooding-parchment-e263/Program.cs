using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
foreach(bool second in new[]{false,true})
{
    const int town=67, item=161, proof=198;
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var f=w.Fleets[w.PlayerFleetId];
    // Controlled harbor: stage the region and port entry plus the two clue inputs, not a completed voyage.
    f.CurrentTownId=town;
    f.PosX=w.TownStatics[town].SeaEntryX;
    f.PosY=w.TownStatics[town].SeaEntryY;
    f.NavigationFlags&=unchecked((byte)~8);
    w.CurrentSeaAreaId=w.TownStatics[town].SeaAreaId;
    w.Towns[town].TownFlags|=2;
    w.CurrentFacilityId=13;
    w.Items[180].Flags|=4;
    if(second)w.Items[187].Flags|=4;
    bool Held(int n)=>(w.Items[n].Flags&4)!=0;
    Check(!Held(item)&&!Held(proof),"No preloaded map/proof");
    var rs=Enumerable.Range(1,400).Where(i=>i!=263).ToDictionary(i=>i,_=>new EventRecordState{Locked=true});
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,new EventStateSnapshot(rs),resumeFromSave:true);
    void Check(bool b,string msg){if(!b)throw new InvalidOperationException(msg);}
    void Do(PlayerAction a){var r=s.Submit(a);if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {s.Pending.Screen}");}
    void Drain(){for(int i=0;i<900;i++){if(s.Pending.Kind!=PendingKind.EventDialog)return;Do(new AdvanceDialog());}throw new InvalidOperationException("dialogue did not finish");}
    void Step(PlayerAction a){Do(a);Drain();}
    void LeaveOptional()
    {
        for(int i=0;i<6&&s.Pending.Kind==PendingKind.YesNo;i++)
        {
            Check(s.Pending.MsgId is 54 or 958 or 962 or 347,"Unexpected yes/no, do not auto-answer");
            Check(s.AnswerYesNo(false).Accepted,"decline optional room/supply change");Drain();
        }
    }
    Drain();
    Check(s.Pending.Screen==ScreenId.TownSceneView&&s.Screen.TownInfo?.FacilityOpen.ElementAtOrDefault(3)==true,"Public pier opened");
    Step(new EnterFacility(3));
    Check(s.PlayedEvents.Contains(263)==second&&Held(item)==second&&Held(180)!=second&&!Held(187)&&!Held(proof),"E263 is public, requires both clues and grants a map, not proof");
    if(!second)
    {
        LeaveOptional();
        if(s.Pending.Screen==ScreenId.PierMenu)Step(new SelectPierMenu(3));
        Step(new OpenInfo());Step(new ChooseMenuItem(5));Step(new PanelOp(PanelOpKind.Tab,5));
        Check(s.Screen.Panel is EquipListPanel list&&list.Items.All(i=>i.ItemId!=item),"unowned map not listed");
        Check(!s.Submit(new PanelOp(PanelOpKind.Pick,item)).Accepted,"unowned map cannot open");
        Console.WriteLine("PASS missing second clue: no E263, no owned map, direct pick rejected.");continue;
    }
    LeaveOptional();
    byte[]? firstGrid=null;
    void Map(string context)
    {
        string before=WorldRequests.ToJson(w);
        var parent=s.Screen.BaseScreen;
        var events=s.PlayedEvents.ToArray();
        Check((w.Items[proof].Flags&1)==1&&!Held(proof),"E263 enables search, does not award the proof");
        Step(new OpenInfo());Step(new ChooseMenuItem(5));Step(new PanelOp(PanelOpKind.Tab,5));Step(new PanelOp(PanelOpKind.Pick,item));
        Check(s.Screen.Panel is ItemDetailPanel {CanUse:true,ShowNavButtons:true,FromList:null,HegemonyMap:null,Item.ItemId:161},"own map card, no inventory backing list");
        int log=s.DialogLog.Count;
        foreach(var close in new[]{PanelOpKind.Close,PanelOpKind.Cancel})
        {
            Step(new PanelOp(PanelOpKind.UseItem));
            var m=(s.Screen.Panel as ItemDetailPanel)?.HegemonyMap??throw new InvalidOperationException("Parchment did not open");
            Check(m.AreaId==6&&m.Width==64&&m.Height==80&&m.LandGrid.Length==5120&&m.LandGrid.All(x=>x<=1),"New World 64×80 terrain");
            int land=m.LandGrid.Count(x=>x==1);
            Check(land>0&&land<5120&&(firstGrid==null||m.LandGrid.SequenceEqual(firstGrid)),"Mixed land/sea and stable public shape");
            firstGrid=m.LandGrid.ToArray();
            Check(!s.Submit(new PanelOp(PanelOpKind.UseItem)).Accepted,"Map modal rejects reentrant use");
            Step(new PanelOp(close));
            Check(s.Screen.Panel is ItemDetailPanel {CanUse:true,Item.ItemId:161,HegemonyMap:null}&&WorldRequests.ToJson(w)==before,"Same card, unchanged serialized world");
        }
        Step(new PanelOp(PanelOpKind.Close));Step(new PanelOp(PanelOpKind.Close));Step(new ChooseMenuItem(7));
        Check(s.Screen.BaseScreen==parent&&s.PlayedEvents.SequenceEqual(events)&&WorldRequests.ToJson(w)==before&&!s.DialogLog.Skip(log).Any(x=>x.MsgId==2518),"No item/clock/RNG/events/search change");
        Console.WriteLine($"PASS {context} t{w.WorldTick}: 64×80 public parchment, stable land/sea, two dismissals return to card, no state changes.");
    }
    if(s.Pending.Screen==ScreenId.PierMenu)Step(new SelectPierMenu(3));
    Map("Harbor");
    if(s.Pending.Screen==ScreenId.TownSceneView){Step(new EnterFacility(3));LeaveOptional();}
    Check(s.Pending.Screen==ScreenId.PierMenu,"at pier after close");
    Step(new SelectPierMenu(0));Step(new SelectDepartMenu(0));
    for(int i=0;i<6&&s.Pending.Kind==PendingKind.YesNo;i++)
    {
        Check(s.Pending.Text?.Contains("宣戰")!=true&&s.AnswerYesNo(true).Accepted,"public departure only");Drain();
    }
    Check(s.Pending.Screen==ScreenId.OceanSceneView,"normal departure, zero sailing steps");
    Map("At sea");
}
