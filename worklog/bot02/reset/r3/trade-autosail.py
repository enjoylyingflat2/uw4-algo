#!/usr/bin/env python3
"""W20: W11, add 1% stakes only at already-visited T71/T69, then use the ordinary pier route map for T69→T67.
Heading choices, route events and the game are unchanged; no scenario commands or RNG operations."""
from pathlib import Path
import runpy,sys
lab=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(lab))
import f19
prev=f19.f19

def rep(s,a,b):
    if s.count(a)!=1: raise ValueError(a)
    return s.replace(a,b)

def change(name,s):
    s=prev(name,s)
    if name=='CampaignNorthLime.cs':
        k='        LogM($"卡恩內完成！'
        i=s.index(k)
        s=s[:i]+'''        if(ts.CurrentTown==71 && ts.IsInTownIdle() && !ts.Rules.Sailing.IsPassableForPlayer(71) &&
          ts.World.Towns[71].ForceShares.Sum(x=>(int)x.SharePercent)<100 &&
          (ts.Rules.Town.IsFacilityOpen(71,6) || ts.Rules.Town.IsFacilityOpen(71,7))){
            uint t0=ts.Tick;
            ts.SignContract(1,"W20 卡恩內正規自航持股");
            LogM($"[W20] T71 contract active={ts.Rules.Sailing.IsPassableForPlayer(71)} cost={ts.Tick-t0}");
        }
'''+s[i:]
    if name=='TapeSession.cs':
        s=rep(s,'public void DepartManual(bool acceptAutoSupply = true, string doing = "出港")',
          'public void DepartManual(bool acceptAutoSupply = true, string doing = "出港", int autoTown = -1)')
        k='            Submit(new SelectDepartMenu(0), $"{doing}：選「手動航行」");'
        s=rep(s,k,'''            if(autoTown>=0){
                Submit(new SelectDepartMenu(1),"W20 航線圖自動移動");
                ClearDialogs();
                if(Session.Screen.RouteMap!.AreaId!=6){
                    Submit(new SwitchRouteMapArea(6),"W20 正規切換新大陸圖");
                    ClearDialogs();
                }
                if(Session.Screen.RouteMap!.Frame!.PortSpots.Any(x=>x.TownId==autoTown)){
                    Submit(new OpenRouteMapTownInfo(autoTown),"W20 點已知港口");
                    ClearDialogs();
                    if(Session.Screen.RouteMap!.Frame!.OverlapMenu!=null){
                        Submit(new PickRouteMapOverlap(0),"W20 重疊點選港");
                        ClearDialogs();
                    }
                    if(Session.Screen.RouteMap!.Frame!.TownPanel?.CanAutoMove==true){
                        Submit(new ConfirmAutoSailMove(),"W20 點港口面板自動移動");
                        ClearDialogs();
                        if(Session.Pending.Screen==ScreenId.OceanSceneView)return;
                    }
                }
                Submit(new AutoSailGoManual(),"W20 自航條件未成立，正常出海");
                ClearDialogs();
                return;
            }
'''+k)
    if name=='CampaignCaribbeanPart2.cs':
        k='        ts.DepartManual(true, "離伯南布哥海搜第二證 #154");'
        s=rep(s,k,'''        uint moveBegin=ts.Tick;
        if(ts.CurrentTown==69 && ts.IsInTownIdle() && !ts.Rules.Sailing.IsPassableForPlayer(69) &&
          ts.World.Towns[69].ForceShares.Sum(x=>(int)x.SharePercent)<100 &&
          (ts.Rules.Town.IsFacilityOpen(69,6)||ts.Rules.Town.IsFacilityOpen(69,7))){
            ts.SignContract(1,"W20 伯南布哥正規自航持股");
            LogM($"[W20] T69 contract active={ts.Rules.Sailing.IsPassableForPlayer(69)} cost={ts.Tick-moveBegin}");
        }
        var auto=ts.Rules.Sailing.AutoSailPath(69,67);
        if(auto is {Count:>0}){
            var pre=ts.World.FlagshipCabinPersonIds.ToArray();
            foreach(var (p,slot) in new (int,int)[]{(13,0),(14,1),(24,2),(21,7),(15,8),(3,14),(28,15)})
                if(ts.Rules.Deck.CompanionPool().Contains(p) && ts.Rules.Deck.CheckPlace(p,ts.Rules.Deck.RoomTypeOf(slot)).Ok)
                    MainCampaign.SeatOfficer(ts,p,slot,"W20 航線配置");
            LogM($"[W20] route={string.Join(',',auto.Select(a=>a.Id))} reserve={ts.Rules.Pier.SailableDays()} crew={string.Join(',',ts.World.FlagshipCabinPersonIds.Take(16))}");
            ts.DepartManual(true,"W20 自航 T69→T67",67);
            bool began=ts.Rules.Sailing.IsAutoSailing;
            int start=(int)ts.Tick;
            while(ts.Tick<start+1800 && (ts.Rules.Sailing.IsAutoSailing || ts.Rules.Sailing.AutoSailArrivedTown!=null)){
                ts.ClearDialogs();
                if(ts.Session.Pending.Kind==PendingKind.YesNo){
                    if(ts.Session.Pending.MsgId is >=70 and <=76){
                        ts.Answer(false,"W20 到達 T67 停止自航、直接海搜");
                        ts.ClearDialogs();
                        break;
                    }
                    ts.Answer(false,"W20 略過非航程提示");
                    ts.ClearDialogs();
                    continue;
                }
                if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView) break;
                ts.SeaStep(1,"W20 正規自航一刻");
            }
            ts.ClearDialogs();
            if(ts.Session.Pending.Screen==ScreenId.NavalBattleView)
              sail.RetreatFromNavalBattle(false);
            if(ts.Session.Pending.Screen==ScreenId.OceanSceneView && ts.Rules.Sailing.IsAutoSailing){
                ts.Submit(new StopAutoSail(),"W20 時間上限後轉手航");
                ts.ClearDialogs();
            }
            if(ts.Session.Pending.Screen==ScreenId.OceanSceneView){
                for(int slot=0;slot<pre.Length;slot++)
                    if(pre[slot]!=236 && ts.World.FlagshipCabinPersonIds[slot]!=pre[slot] &&
                        ts.Rules.Deck.CompanionPool().Contains(pre[slot]) && ts.Rules.Deck.CheckPlace(pre[slot],ts.Rules.Deck.RoomTypeOf(slot)).Ok)
                            MainCampaign.SeatOfficer(ts,pre[slot],slot,"W20 復原手航配置");
                for(int slot=0;slot<pre.Length;slot++)
                    if(pre[slot]==236 && ts.World.FlagshipCabinPersonIds[slot]!=236){
                        ts.Submit(new OpenDeck(),"W20 復位開甲板");
                        ts.ClearDeckEvents();
                        ts.Submit(new DeckOp(DeckOpKind.Slot,slot),"W20 取下臨時人員");
                        ts.ClearDialogs();
                        ts.Submit(new DeckOp(DeckOpKind.Unassigned),"W20 放回待命");
                        ts.ClearDialogs();
                        while(ts.Session.Pending.Screen is ScreenId.DeckView or ScreenId.DeckPersonnelView){
                            ts.Submit(new DeckOp(DeckOpKind.Leave),"W20 離開甲板");
                            ts.ClearDialogs();
                        }
                    }
            }
            LogM($"[W20] started={began} autoTicks={ts.Tick-start} total={ts.Tick-moveBegin} xy=({ts.Bot.PlayerFleet.PosX},{ts.Bot.PlayerFleet.PosY})");
        }else{
            LogM("[W20] no held-share route, use W11 manual");
            ts.DepartManual(true,"離伯南布哥海搜第二證 #154");
        }
''')
    return s
f19.f19=change
runpy.run_path(str(Path(__file__).with_name('india-cargo.py')),run_name='__main__')
