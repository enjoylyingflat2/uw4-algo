using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Uw4.Bot.Harness;
using Uw4.Core;
using Uw4.Core.Flow;
using Uw4.Core.Persistence;

var data=BotSession.GameData.Load(args[0]);
var s=GameSession.StartAtTitle(data.Texts,GameOptions.Original,new MemorySaveSlotStore(),new FileWorldSource(data.SavesDir),data.Library);
Do(new ChooseMenuItem(1));Do(new ChooseMenuItem(5));Do(new ChooseMenuItem(0));
var w=s.World;
var fleet=w.Fleets[w.PlayerFleetId];
var gold=w.Forces[w.PlayerForceId];
Console.WriteLine($"Opening E37 {s.PlayedEvents.Contains(37)} t{w.WorldTick} gold {gold.TreasuryGold}");
var ships=fleet.ShipInstanceIds.Where(i=>i!=208).Select(i=>w.Ships[i]).ToArray();
Do(new OpenCrewAlloc());
int[] crew={71,80,64};
for(int i=0;i<crew.Length;i++)Do(new AdjustCrewAlloc(i,crew[i]));
Do(new ConfirmCrewAlloc());Yes();
Need(s.PlayedEvents.Contains(37)&&ships.Select(x=>(int)x.SailorCount).SequenceEqual(crew),"opening");
Need(gold.TreasuryGold==170000,"normal");
var rc0=new Uw4.Core.Rules.RuleContext(w,data.Texts,null!,GameOptions.Original);
var price0=new Uw4.Core.Rules.PriceRules(rc0,new Uw4.Core.Rules.SpecialtyRules(rc0));
Console.WriteLine("holds="+string.Join(",",ships.Select(x=>x.RoomTypes.Count(r=>r==10))));
void Freight(int dest,bool buy){
    Log($"p{fleet.CurrentTownId} {(buy?"BUY":"SELL")}");
    Do(new EnterFacility(1));Console.WriteLine(string.Join("|",s.Pending.MenuOptions?.Select(x=>x.Text)??[]));if(s.Pending.Screen==ScreenId.EventChoiceMenu)Do(new ChooseMenuItem(s.Pending.MenuOptions!.Single(x=>x.Enabled&&x.Text=="不問").Index));Do(new SelectTradeMenu(0));
    long Delta(OfferView o)=>(long)price0.GetSellPrice(dest,o.CommodityId,o.Grade)-o.Price;
    int units=0;
    if(buy)Console.WriteLine(string.Join("|",s.Screen.Trading!.Offers.Select(o=>$"{o.Name} q{o.Remaining} {o.Price} diff{Delta(o)}")));
    for(int i=0;i<ships.Length;i++){
        if(buy){
            Do(new SelectShip(i));
            for(int j=0;j<ships[i].RoomTypes.Count(r=>r==10);j++){
                var o=s.Screen.Trading!.Offers.Where(a=>!a.DoublePrice&&a.Remaining>0&&Delta(a)>0).OrderByDescending(Delta).FirstOrDefault();
                if(o==null)break;
                Console.WriteLine($"load {i} {o.Name} {o.Price}");Do(new BuySpecialty(o.OfferRow));units++;
            }
        }else for(int j=ships[i].CargoSlots.Length-1;j>=0;j--)
            if(ships[i].CargoSlots[j].CommodityId<106){Do(new MoveCargoToSell(i,j));units++;}
    }
    Need(units>0,"cargo");
    uint money=gold.TreasuryGold;
    Do(new ConfirmTrade());Yes();
    Console.WriteLine($"t{w.WorldTick} units {units} delta {(long)gold.TreasuryGold-money}, gold {gold.TreasuryGold}");
    Do(new SelectTradeMenu(3));
}
Freight(41,true);
Hop(41,"荷姆",new[]{(25928,7112),(26200,7112),(26264,7000)},radius:12);
Freight(41,false);Freight(40,true);
Hop(40,"馬斯喀特",new[]{(26344,7176),(26520,7368)});
Freight(40,false);Freight(38,true);
Hop(38,"巴斯拉",new[]{(26344,7176),(26296,7048),(26200,7048),(26176,7104),(25928,7112),(25336,6736),(25368,6696)},radius:14);
Freight(38,false);Log("DONE");return;
void Need(bool condition,string tag)
{if(!condition)throw new InvalidOperationException($"{tag}: t{s.World.WorldTick}, {s.Pending.Screen}/{s.Pending.Kind}/{s.Pending.MsgId} {s.Pending.Text}");}
void Do(PlayerAction a)
{
    var result=s.Submit(a);Need(result.Accepted,$"{a} {result.Reason}");
    for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)
        Need(n<300&&s.Submit(new AdvanceDialog()).Accepted,"advance dialogue");
}
void Answer(bool yes)
{
    Need(s.Pending.Kind==PendingKind.YesNo&&s.AnswerYesNo(yes).Accepted,"answer");
    for(int n=0;s.Pending.Kind==PendingKind.EventDialog;n++)
        Need(n<300&&s.Submit(new AdvanceDialog()).Accepted,"advance dialogue");
}
void Yes()=>Answer(true);
void Log(string label)=>Console.WriteLine($"{label}: t{w.WorldTick}, {gold.TreasuryGold} gold, crew {ships.Sum(x=>x.SailorCount)}, water/food {ships.Sum(x=>x.Water)}/{ships.Sum(x=>x.Food)}, fatigue {fleet.Fatigue}");
int Signed(int a)=>((a+128)&255)-128;
void Hop(int id,string name,(int X,int Y)[] path,bool maneuver=false,int radius=8){
 Do(new EnterFacility(3));if(s.Pending.Kind==PendingKind.YesNo&&s.Pending.MsgId==54)Yes();
if(s.Pending.Screen==ScreenId.TownSceneView){Do(new EnterFacility(3));if(s.Pending.MsgId==54)Yes();}
 Do(new SelectPierMenu(0));Do(new SelectDepartMenu(0));Log("depart");
 int idx=0;
 for(int n=0;n<1600;n++){
 if(s.Pending.Kind==PendingKind.YesNo){Console.WriteLine($"prompt t{w.WorldTick} {s.Pending.Text}");bool target=s.Pending.Text?.Contains(name)==true;Answer(target);if(target){Need(fleet.CurrentTownId==id,"dock");return;}continue;}
        var v=s.Screen.Ocean;
        Need(v!=null&&v.Water>0&&v.Food>0,$"cannot continue to {name}, at {v?.FleetX}/{v?.FleetY}, waypoint {idx}, stores {v?.Water}/{v?.Food}");
        var o=v!; var p=path[idx];
        if(idx<path.Length-1&&Math.Abs(p.X-o.FleetX)<=radius&&Math.Abs(p.Y-o.FleetY)<=radius)p=path[++idx];
        int heading=(int)Math.Round(Math.Atan2(p.X-o.FleetX,-(p.Y-o.FleetY))*128/Math.PI)&255;
        bool turning=maneuver&&Math.Abs(Signed(heading-o.Heading))>=12;
        if(maneuver&&o.HalfSail!=turning)Do(new ToggleHalfSail(turning));
        int trim=turning?64:Math.Clamp(Signed(o.WindAngle-heading)/2,-40,40)/4*4;
 {var ship=ships[0];
            int Bit(int b)=>(ship.EquipmentFlags>>b)&1;
            int Sq(int p)=>((ship.SailConfig[p]&3)==3?7:0)+((ship.SailConfig[p]&4)!=0?3:0);
            int Tri(int p)=>((ship.SailConfig[p]&3)==1?8:0)+((ship.SailConfig[p]&8)!=0?4:0);
            int weight=4+Bit(2)+Bit(3)+2*Bit(4)+2*Bit(5);
            int front=Math.Max(0,(Sq(1)+2*Bit(0))*8-weight),main=Math.Max(0,(Sq(0)+Sq(2))*5-weight);
            int mizzen=Math.Max(0,(3*Bit(1)+Tri(1))*8-weight),lateen=Math.Max(0,(Tri(0)+Tri(2))*6-weight);
            var delta=Math.Abs(heading-o.WindAngle);
            int sq=delta<32?main*delta/32+front:main+front;
            int tri=delta<32?lateen*delta/32+mizzen:lateen+mizzen;
            int Dir(int signed)=>(int)Math.Round(256*Math.Sin(signed*Math.PI/128.0));
            long Progress(int angle)
            {
                int a=angle&255,d1=Dir(a+64),d2=Dir(a+heading-o.WindAngle+64);
                return (a>42&&a<214?(long)d1*d2*tri:((long)d1*sq+((long)tri<<7))*d2)*o.WindSpeed;
            }
            trim=Enumerable.Range(-20,41).Select(a=>a*4).OrderByDescending(Progress).ThenBy(a=>Math.Abs(a-Signed(o.SailAngle))).First();
        }
        int sail=Signed(o.SailAngle);
        if(sail!=trim)Do(new TurnSail(sail>trim?-4:4));
if(n%150==0)Console.WriteLine($"t{w.WorldTick} pos{o.FleetX},{o.FleetY} idx{idx} gold{gold.TreasuryGold}");
        Do(new SailStep(1,Heading:heading));
}Need(false,"stuck");}
