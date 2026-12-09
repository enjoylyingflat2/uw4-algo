using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Events;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

bool london=args.Skip(1).Contains("london");
var data=BotSession.GameData.Load(args[0]);
bool materialBrest=args.Skip(1).Contains("brest-veracruz");
bool materialMadeira=args.Skip(1).Contains("madeira-veracruz");
bool toMaterial=materialBrest||materialMadeira;
if(london&&!toMaterial)throw new ArgumentException("London starts require brest-veracruz or madeira-veracruz.");
bool village=materialBrest||args.Skip(1).Contains("brest-village");
bool brest=village||args.Skip(1).Contains("brest-direct");
bool southern=materialMadeira||args.Skip(1).Contains("madeira-havana-south");
bool withRest=southern||args.Skip(1).Contains("madeira-havana-rest");
bool continueMadeira=withRest||args.Skip(1).Contains("madeira-havana");
foreach(int holds in (brest||continueMadeira?new[]{16}:new[]{9,16}))
{
    var w=WorldStore.Load(Path.Combine(data.SavesDir,"newgame_5.json"));
    var fleet=w.Fleets[w.PlayerFleetId];
    fleet.CurrentTownId=(byte)(london?0:brest?1:30); // London pair shares one prepared start; legacy modes keep their separate fixtures.
    fleet.PosX=(ushort)(london?20136:brest?19624:18152);fleet.PosY=(ushort)(london?4280:brest?4312:6376);
    w.Towns[fleet.CurrentTownId].TownFlags|=2;
    w.CurrentFacilityId=13;
    var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
    ships[0].SailorCount=71;ships[1].SailorCount=80;ships[2].SailorCount=64;
    if(holds==16)
    {
        // Isolate capacity at identical departure date; not evidence that a yard converted it at no cost.
        foreach(int slot in new[]{9,10,11,16,17})ships[0].RoomTypes[slot]=9;
        foreach(int slot in new[]{16,18})ships[1].RoomTypes[slot]=9;
    }
    if(ships.Sum(h=>h.RoomTypes.Count(r=>r==9))!=holds)throw new InvalidOperationException("Room fixture changed");
    var st=new EventStateSnapshot(Enumerable.Range(1,400).Where(i=>!toMaterial||i!=121).ToDictionary(i=>i,_=>new EventRecordState{Locked=true}));
    var s=GameSession.StartGame(w,data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library,st,resumeFromSave:true);
    Drain(s);
    if(london)
    {
        var common=new (int X,int Y)[]{(20216,4280),(20056,4408),(19352,4472)};
        bool reached=brest?Hop([..common,(19352,4296),(19624,4312)],"布利斯特",1):
            Hop([..common,(18152,6376)],"馬德拉",30);
        if(!reached||w.WorldTick!=(brest?671u:629u))throw new InvalidOperationException($"London first leg did not arrive: {Info(s)}");
        Console.WriteLine($"London first leg to {(brest?"Bristol":"Madeira")}: tick {w.WorldTick}, funds {w.Forces[w.PlayerForceId].TreasuryGold}, water/food {ships.Sum(x=>(int)x.Water)}/{ships.Sum(x=>(int)x.Food)}, fatigue {fleet.Fatigue}.");
    }
    Send(s,new EnterFacility(3));Drain(s);
    if(s.Pending.Kind!=PendingKind.YesNo||s.Pending.MsgId!=54)throw new InvalidOperationException($"No supply prompt: {Info(s)}");
    uint initial=w.Forces[w.PlayerForceId].TreasuryGold;
    Yes(s);
    int loaded=ships.Sum(h=>(int)h.Water);
    if(loaded!=holds*50||ships.Sum(h=>(int)h.Food)!=loaded)throw new InvalidOperationException("Not full");
    Send(s,new SelectPierMenu(0));Drain(s);
    Send(s,new SelectDepartMenu(0));Drain(s);
    uint depart=w.WorldTick;
    var at=s.Screen.Ocean??throw new InvalidOperationException($"No ocean: {Info(s)}");
    if(!london&&(at.FleetX!=(brest?19624:18152)||at.FleetY!=(brest?4312:6376)||depart!=0))throw new InvalidOperationException("Departure point/time differs from paired fixture");
    Console.WriteLine($"{(brest?"Bristol":"Madeira")} prepared {holds} holds, started {depart} at {at.FleetX}/{at.FleetY}, wind {at.WindAngle}/{at.WindSpeed}, {loaded}/{loaded}, fee {initial-w.Forces[w.PlayerForceId].TreasuryGold}.");
    (int X,int Y)[] via=village?new[]{(19352,4296),(16880,5688),(16816,5680),(11560,7160),(11288,7160),(10856,7416)}:
        brest?new[]{(19352,4296),(11560,7160),(11288,7160),(10856,7416)}:new[]{(18152,6424),(12664,7928)};
    string end=brest?"哈瓦那":"聖約翰";
    bool resupplied=false;
    int stage=0;
    bool arrived=false;
    for(int steps=0;steps<7200;steps++)
    {
        var v=s.Screen.Ocean??throw new InvalidOperationException($"No public sailing screen: {Info(s)}");
        if(!london&&!brest&&w.WorldTick==1008)
        {
            if(v.FleetX!=13440||v.FleetY!=7719)throw new InvalidOperationException($"Divergent paired position before 9-hold stop: {Info(s)}");
            Console.WriteLine($"Same position at tick 1008, {holds} holds, totals {v.Water}/{v.Food}, fatigue {v.Fatigue}.");
        }
        if(v.Water==0||v.Food==0||v.Fatigue>=100)break;
        var p=via[stage];
        if(stage<via.Length-1&&Math.Abs(v.FleetX-p.X)<=8&&Math.Abs(v.FleetY-p.Y)<=8)p=via[++stage];
        int heading=(int)Math.Round(Math.Atan2(p.X-v.FleetX,-(p.Y-v.FleetY))*128/Math.PI)&255;
        int delta=Signed(heading-v.Heading);
        bool turnSlow=Math.Abs(delta)>=12;
        if(v.HalfSail!=turnSlow)Send(s,new ToggleHalfSail(turnSlow));
        int sail=Signed(v.SailAngle);
        int target=turnSlow?64:Math.Clamp(Signed(v.WindAngle-heading)/2,-40,40)/4*4;
        if(sail!=target)Send(s,new TurnSail(sail>target?-4:4));
        Send(s,new SailStep(1,Heading:heading));Drain(s);
        if(s.Pending.Kind!=PendingKind.YesNo)continue;
        if(s.Pending.Text?.Contains(end,StringComparison.Ordinal)==true)
        {
            Yes(s); arrived=fleet.CurrentTownId==(brest?61:63)&&s.Pending.Screen==ScreenId.TownSceneView;
            if(!arrived)throw new InvalidOperationException($"Did not dock publicly: {Info(s)}");
            break;
        }
        if(village&&!resupplied&&s.Pending.Text?.Contains("速亞群島",StringComparison.Ordinal)==true)
        {
            Yes(s);
            if(s.Pending.Screen!=ScreenId.VillageMenu)throw new InvalidOperationException($"Expected legal village menu: {Info(s)}");
            var supply=s.Pending.MenuOptions!.Single(x=>x.Text=="補給");
            Send(s,new ChooseMenuItem(supply.Index));Drain(s);
            if(ships.Sum(h=>(int)h.Water)!=loaded || ships.Sum(h=>(int)h.Food)!=loaded)throw new InvalidOperationException("Village did not fill supplies");
            var leave=s.Pending.MenuOptions!.Single(x=>x.Text=="出港");
            Send(s,new ChooseMenuItem(leave.Index));Drain(s);
            Console.WriteLine($"Natural Azores discovery and stop at {w.WorldTick}; publicly refilled, current fatigue {fleet.Fatigue}.");
            resupplied=true;
            if(stage==1)stage++;
            continue;
        }
        if(s.Pending.MsgId!=99&&s.Pending.MsgId is not (>=70 and <=76))throw new InvalidOperationException($"Unexpected sea prompt: {Info(s)}");
        if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Could not decline optional prompt: {Info(s)}");
        Drain(s);
    }
    if(!london&&brest&&(ships.Sum(h=>(int)h.SailorCount)!=215||
        (village?(!arrived||!resupplied||w.WorldTick!=1807||ships.Sum(h=>(int)h.Water)!=217||ships.Sum(h=>(int)h.Food)!=184||fleet.Fatigue!=51):
            (arrived||resupplied||w.WorldTick!=1776||ships.Sum(h=>(int)h.Water)!=13||ships.Sum(h=>(int)h.Food)!=5||fleet.Fatigue!=100))))
        throw new InvalidOperationException($"Bristol pair no longer matches expected stops: {Info(s)}");
    if(!london&&!brest&&(ships.Sum(h=>(int)h.SailorCount)!=215||fleet.Fatigue!=43||
       (holds==9?(arrived||w.WorldTick-depart!=1008||ships.Any(h=>h.Water!=0||h.Food!=0)):
          (!arrived||w.WorldTick-depart!=1198||ships.Sum(h=>(int)h.Water)!=282||ships.Sum(h=>(int)h.Food)!=286))))
        throw new InvalidOperationException($"Atlantic pair no longer matches expected stops: {Info(s)}");
    Console.WriteLine($"{(brest?"Bristol":"Madeira")} {holds} holds, village {resupplied}: arrived {arrived}, elapsed {w.WorldTick-depart}, phase {stage}, per-hull water {string.Join('/',ships.Select(h=>h.Water))}, food {string.Join('/',ships.Select(h=>h.Food))}, crew {ships.Sum(h=>(int)h.SailorCount)}, fatigue {fleet.Fatigue}; {Info(s)}");
    if(london&&!arrived)throw new InvalidOperationException($"London route stopped before the first crossing port: {Info(s)}");
    if(continueMadeira)
    {
        if(withRest)
        {
            int f=fleet.Fatigue; uint t=w.WorldTick;
            Send(s,new EnterFacility(8));Drain(s);
            Send(s,new SelectInnMenu(1));Drain(s);
            Send(s,new SelectInnDaysMenu(1));Drain(s);
            for(int i=0;i<12&&s.Pending.Kind==PendingKind.YesNo;i++){if(!s.AnswerYesNo(s.Pending.MsgId!=99).Accepted)throw new InvalidOperationException(Info(s));Drain(s);}
            Send(s,new SelectInnMenu(2));Drain(s);
            if(w.WorldTick-t!=480||fleet.Fatigue!=0)throw new InvalidOperationException("Expected ten-day rest");
            Console.WriteLine($"Saint John rest {f}->{fleet.Fatigue}, tick {t}->{w.WorldTick}.");
        }
        if(southern)
        {
            if(Hop(new[]{(12584,7896),(12504,7912),(12376,8024),(12296,7976)},"聖多明尼加",62)&&
               Hop(new[]{(12120,8088),(11560,8088),(11480,8024)},"牙買加",64))
               Hop(new[]{(11432,8104),(10520,7704),(10536,7352),(10856,7416)},"哈瓦那",61);
        }
        else Hop(new[]{(12584,7896),(12472,7664),(11560,7160),(11288,7160),(10856,7416)},"哈瓦那",61);
        bool havana=fleet.CurrentTownId==61;
        if(!london&&(ships.Sum(h=>(int)h.SailorCount)!=215||
            (southern?(!havana||w.WorldTick!=3602||ships.Sum(h=>(int)h.Water)!=196||ships.Sum(h=>(int)h.Food)!=203):
                (havana||fleet.Fatigue!=100||w.WorldTick!=(withRest?3408u:2400u)))))
            throw new InvalidOperationException($"Unexpected Madeira-Havana comparison outcome: {Info(s)}");
    }
    if(toMaterial)
    {
        if(fleet.CurrentTownId!=61)throw new InvalidOperationException("Expected completed public docking at Havana");
        uint t=w.WorldTick;
        Send(s,new EnterFacility(8));Drain(s);
        Send(s,new SelectInnMenu(1));Drain(s);
        Send(s,new SelectInnDaysMenu(1));Drain(s);
        for(int i=0;i<12&&s.Pending.Kind==PendingKind.YesNo;i++){if(!s.AnswerYesNo(s.Pending.MsgId!=99).Accepted)throw new InvalidOperationException(Info(s));Drain(s);}
        Send(s,new SelectInnMenu(2));Drain(s);
        if(w.WorldTick-t!=480)throw new InvalidOperationException("Expected ten-day Havana rest");
        if(!Hop(new[]{(10536,7352),(10104,7368),(9304,7832)},"委拉克路斯",65))
            throw new InvalidOperationException($"Did not reach Veracruz safely: {Info(s)}");
        uint dock=w.WorldTick;
        Send(s,new EnterFacility(11));Drain(s);
        if(!s.PlayedEvents.Contains(121)||(w.Items[187].Flags&4)==0||w.WorldTick!=dock||
            (w.Items[197].Flags&4)!=0||dock!=(london?(brest?3628u:5443u):(brest?3021u:4953u))||w.Towns[65].ForceShares.Any(a=>a.ForceId==w.PlayerForceId&&a.SharePercent>0))
            throw new InvalidOperationException($"E121 did not produce material #187 after the public crossing: {Info(s)}");
        if(london&&(ships.Sum(h=>(int)h.SailorCount)!=215||w.Forces[w.PlayerForceId].TreasuryGold!=(brest?76634u:96935u)))
            throw new InvalidOperationException($"London pair resource outcome changed: {Info(s)}");
        Console.WriteLine($"{(brest?"Bristol via Azores":"Madeira via south")}, Veracruz E121/#187 at {dock}, treasury {w.Forces[w.PlayerForceId].TreasuryGold}; no contract and no proof.");
    }
    bool Hop((int X,int Y)[] north,string port,int portId)
    {
        Send(s,new EnterFacility(3));Drain(s);
        uint before=w.Forces[w.PlayerForceId].TreasuryGold;
        Yes(s);
        Send(s,new SelectPierMenu(0));Drain(s);
        Send(s,new SelectDepartMenu(0));Drain(s);
        Console.WriteLine($"Port publicly replenished: {before-w.Forces[w.PlayerForceId].TreasuryGold}, depart {w.WorldTick}.");
        int index=0;
        for(int steps=0;steps<3600;steps++)
        {
            var v=s.Screen.Ocean??throw new InvalidOperationException($"No public ocean: {Info(s)}");
            if(v.Water==0||v.Food==0||v.Fatigue>=100)break;
            var q=north[index];
            if(index<north.Length-1&&Math.Abs(v.FleetX-q.X)<=8&&Math.Abs(v.FleetY-q.Y)<=8)q=north[++index];
            int h=(int)Math.Round(Math.Atan2(q.X-v.FleetX,-(q.Y-v.FleetY))*128/Math.PI)&255;
            bool turning=Math.Abs(Signed(h-v.Heading))>=12;
            if(v.HalfSail!=turning)Send(s,new ToggleHalfSail(turning));
            int a=Signed(v.SailAngle), desired=turning?64:Math.Clamp(Signed(v.WindAngle-h)/2,-40,40)/4*4;
            if(a!=desired)Send(s,new TurnSail(a>desired?-4:4));
            Send(s,new SailStep(1,Heading:h));Drain(s);
            if(s.Pending.Kind!=PendingKind.YesNo)continue;
            if(s.Pending.Text?.Contains(port,StringComparison.Ordinal)==true){Yes(s);break;}
            if(s.Pending.MsgId!=99&&s.Pending.MsgId is not (>=70 and <=76))throw new InvalidOperationException($"Unexpected Caribbean prompt: {Info(s)}");
            if(!s.AnswerYesNo(false).Accepted)throw new InvalidOperationException($"Could not decline: {Info(s)}");
            Drain(s);
        }
        bool landed=fleet.CurrentTownId==portId&&s.Pending.Screen==ScreenId.TownSceneView;
        Console.WriteLine($"{port} reached {landed}; index {index}, water {ships.Sum(h=>(int)h.Water)}, food {ships.Sum(h=>(int)h.Food)}, crew {ships.Sum(h=>(int)h.SailorCount)}, fatigue {fleet.Fatigue}; {Info(s)}");
        return landed;
    }
}
static int Signed(int x)=>((x+128)&255)-128;
static string Info(GameSession s)=>$"tick {s.World.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind} {s.Pending.MsgId} {s.Pending.Text}, {s.Screen.Ocean?.FleetX}/{s.Screen.Ocean?.FleetY}";
static void Yes(GameSession s)
{
    if(!s.AnswerYesNo(true).Accepted)throw new InvalidOperationException($"Expected Yes/No: {Info(s)}");
    Drain(s);
}
static void Drain(GameSession s)
{
    for(int i=0;i<500&&s.Pending.Kind==PendingKind.EventDialog;i++)Send(s,new AdvanceDialog());
}
static void Send(GameSession s,PlayerAction a)
{
    var r=s.Submit(a);
    if(!r.Accepted)throw new InvalidOperationException($"{a}: {r.Reason}; {Info(s)}");
}
