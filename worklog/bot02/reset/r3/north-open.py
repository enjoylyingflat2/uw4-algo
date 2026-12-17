#!/usr/bin/env python3
"""W15: scout T3, track F4 global shares, clear London before crossing to F19. Deliver all military goods without risking them at Havana. RESET_RUNBOOK W11 switches."""
import os,sys,runpy
from pathlib import Path
lab=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(lab))
import f19
orig=f19.f19
def attach(name,s):
    s=orig(name,s)
    if name=='CampaignMed.cs':
        s='using Uw4.Core.Prompts;\n'+s
        a=s.index('        var legSG = sail.SailToPort(29,')
        b=s.index('        ts.BuyGuildItem(165,',a)
        c=s.index('        ts.DepartManual(true, "離聖喬治→綠角"')
        s=s[:a]+'''
        var w32=sail.SailToPort(32,mode,45,"R3卡里比布直航綠角");
        LogM($"R3先抵綠角{w32.Ticks}");
        if(!ts.Rules.Town.IsFacilityOpen(32,4))throw new Exception("no tavern in Cape Verde");
        ts.Reach(2,500);
        ts.DepartManual(true,"R3離綠角先清阻塞傳聞");
        if((ts.World.Items[51].Flags&3)==1) sail.SailToSearchItem(51,mode,20,"R3北撈銀盔");
        LogM($"[R3WEST] AF={ts.World.Forces[3].SeaAreaInfluence[2]} #51={ts.World.Items[51].Flags}");
'''+s[a:b]+'''
        bool near=false;
            var req=ts.Rules.Requests;
            int af=ts.World.Forces[3].SeaAreaInfluence[2];
            var map=ts.World.Items[191];
            int visit=0,cancelled=0;
            uint begin=ts.Tick;
            long funds=ts.Gold;
            void Act(PlayerAction a){ts.Submit(a,"聖喬治公會委託");ts.ClearDialogs();}
            while(visit<32 && !req.HasActive && af>=500 && map.HomeTownId==98 && (map.Flags&20)==0 && (map.Flags&3)!=1 && ts.Gold>funds-3600000){
                if(visit==0)for(int i=0;i<int.Parse(Environment.GetEnvironmentVariable("R3WEST_INN")??"0");i++){
                    Act(new EnterFacility(8));if(!ts.IsInTownIdle()) Act(new LeaveFacility());
                }
                Act(new EnterFacility(5));
                if(ts.IsInTownIdle()){visit++;continue;}
                if(ts.Session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("Expected T29 guild");
                var list=req.TownList(29).ToList();
                LogM($"[R3WEST] visit={++visit} list={string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");
                if(list.Count==0){Act(new SelectGuildMenu(5));break;}
                bool stop=false;
                while(list.Count>0 && ts.Gold>funds-3600000){
                    int idx=list.FindIndex(i=>req.Slots[i].Kind==9&&req.Slots[i].ItemId==21);
                    if(idx<0 && list.Any(i=>req.Slots[i].Kind==9)){stop=true;break;}
                    if(idx<0)idx=0;
                    Act(new SelectGuildMenu(3));Act(new ChooseMenuItem(idx));Act(new ChooseMenuItem(0));
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接受公會委託");ts.ClearDialogs();}
                    if(!req.HasActive)throw new Exception("Expected accepted request");
                    bool isLime=req.Active.Kind==9 && req.Active.ItemId==21;
                    Act(new SelectGuildMenu(4));
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"付違約金並取消");ts.ClearDialogs();}
                    if(req.HasActive||ts.Tick!=begin)throw new Exception("Cancel failed or time advanced");
                    cancelled++;
                    if(isLime){near=(ts.World.Items[21].Flags&1)!=0;stop=true;break;}
                    list=req.TownList(29).ToList();
                }
                Act(new SelectGuildMenu(5));
                if(stop)break;
            }
            LogM($"[R3WEST] shortcut={near} visits={visit} cancels={cancelled} delta_t={ts.Tick-begin} paid={funds-ts.Gold} flags21={ts.World.Items[21].Flags}");

        if(!near)LogM("R3: no lime, fallback to London");
'''+s[b:c]+'''
        ts.DepartManual(true,"R3初訪聖喬治離港先拿萊姆");
        if(near){
        var w21=sail.SailToSearchItem(21,mode,25,"R3首趟海搜萊姆");
        LogM($"[R3WEST] #21={Held(ts,21)}");
        if(!Held(ts,21))throw new Exception("missing #21");
        }
'''+s[s.index('        var legCV = sail.SailToPort(32,',c):]
    if name=='CampaignNorthLime.cs':
        a=s.index('        if ((ts.World.Items[21].Flags & 1) == 0)')
        b=s.index('        // 在卡恩內酒館',a)
        s=s[:a]+'''
        if((ts.World.Items[21].Flags & 1)!=0 && !Held(ts,21)){
'''+s[a:b]+'''
        }else{
        if(Held(ts,21))ts.VisitFacilityForEvent(5,"R3倫敦公會再入");
        if(Held(ts,21)||!ts.Session.EventRecordState(257).Completed)throw new Exception("E257 loan failed");
        LogM($"[R3WEST] first loan D{ts.Day}");
        ts.DepartManual(true,"R3借出後直航新大陸");
        if(Environment.GetEnvironmentVariable("R3WEST_CROSS")!="1"){
            sail.SailToPort(32,mode,35,"R3綠角補給");
            ts.DepartManual(true,"R3綠角離港");
        }
        sail.SailToPort(71,mode,48,"R3赴卡恩內");
        LogM("[R3WEST] arrived T71");
        }
'''+s[b:]
    if name=='CampaignNorthProof.cs':
        a=s.index('        // 2. 倫敦(T0) 公會 E258')
        b=s.index('        ts.VisitFacilityForEvent(5, "倫敦公會 E261',a)
        s=s[:a]+'''
        if(Held(ts,21)){
'''+s[a:b]+'''
        }
        LogM("R3 跨洋完成，直接赴公會 E261");
        ts.Phase="解散F4克利福德";
'''+s[b:]
        s=s.replace("倫敦公會未觸發 E261！(Day={ts.Day}, e258Day={e258Day})","倫敦公會未觸發 E261！(Day={ts.Day}, E257={ts.Session.EventRecordState(257).Completed})")
        # W10: shipyard and merchandise take twelve days in the baseline. Try spending them on the London ceasefire clock.
        begin=s.index('        // 先清掉多餘雜貨，並在倫敦買')
        end=s.index('        // 阿姆斯特丹(T2)：酒館 E125',begin)
        cargo=s[begin:end]
        s=s[:begin]+'        if(!preparedInTruce) PrepareLondonCargo();\n'+s[end:]
        key='        // 5. 先壓倫敦 T0'
        assert s.count(key)==1
        s=s.replace(key,'        bool preparedInTruce=false;\n        void PrepareLondonCargo(){\n'+cargo+'            preparedInTruce=true;\n        }\n'+key)
        key='                    ts.RestAtInn("倫敦等F4停戰生效與發壞話");'
        assert s.count(key)==1
        s=s.replace(key,'''                    if (!preparedInTruce && lonBadSent>=2 && ts.CurrentTown==0 && Pct(ts.World,0,3)>50)
                    {
                        LogM($"[W10] substitute cargo for truce wait, K8={lonBadSent}");
                        PrepareLondonCargo();
                        continue;
                    }
'''+key)
    if name=='CampaignCaribbeanPart2.cs':
        mark="        int dockTries = 0;"
        assert s.count(mark)==1
        s=s.replace(mark,'''
        var priorWest=ts.Phase; var wTick=ts.Tick;
        ts.Phase="推骰";
        int nwInns=int.Parse(Environment.GetEnvironmentVariable("R3WEST_E29")??"0");
        for(int runWest=0;runWest<nwInns;runWest++){
            ts.Submit(new EnterFacility(8),"哈瓦那旅館入");ts.ClearDialogs();
            if(!ts.IsInTownIdle()){ts.Submit(new LeaveFacility(),"哈瓦那旅館出");ts.ClearDialogs();}
        }
        ts.Phase=priorWest; if(ts.Tick!=wTick)throw new Exception("inn changed time");
        LogM($"[R3WEST] Havana visits={nwInns} delta={ts.Tick-wTick}");
'''+mark)
    # R6's q884 does not advance days. Never reject T84's shark handover.
    if name=="TapeSession.cs":
        guard="            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 815)"
        assert s.count(guard)==1
        s=s.replace(guard,'''            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 884 && !(CurrentTown==84 && (World.Items[4].Flags&4)!=0))
            {
                Console.WriteLine($"[R3WEST] q884 T{CurrentTown} tick={Tick} n={Ops} decline");
                Answer(false, "保留原產物，先回答交易所主管");
                continue;
            }
'''+guard)
    # R5 9f032f5932980796929fd3499c875927d7447ad5 joint without the London wait
    if os.getenv("R3WEST_CARGO","0")=="1":
        if name=="CampaignNorthProof.cs":
            a=s.index("        // 哥本哈根(T9)：補買")
            b=s.index("        var leg148 =",a)
            s=s[:a]+'''
        if(CountCargo(ts,93)<5){
            ts.DepartManual(true,"北海地圖後先至奧斯陸");
            sail.SailToPort(8,mode,22,"取得甲冑");
            if(Pct(ts.World,8,3)==0 && EmptyPct(ts.World,8)>0)
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,8)),"採購甲冑取得合約");
            if(Pct(ts.World,8,3)>0) BuyCommodityQty(ts,93,5-CountCargo(ts,93),"購足甲冑");
        }
        bool complete5=CountCargo(ts,93)>=5 && CountCargo(ts,90)>=5 && CountCargo(ts,91)>=2;
        LogM($"[R3WEST] armor={(complete5?"full":"missing")} #93={CountCargo(ts,93)}");
        if(complete5)ts.DepartManual(true,"軍貨已滿直搜#148");
        else{
'''+s[a:b]+"        }\n"+s[b:]
            key="        // 返程順靠奧斯陸(T8) 買 5 甲冑(#93)！"
            assert s.count(key)==1
            s=s.replace(key,'        if(complete5)return;\n'+key)
        if name=="CampaignAfricaIndia.cs":
            key='        ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");'
            assert s.count(key)==1
            s=s.replace(key,'''        if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView)ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");
        else if(ts.Rules.Pier.SailableDays()<34){
            sail.SailToPort(8,mode,25,"奧斯陸補給");
            ts.DepartManual(true,"南下西非");
        }''')
    if name=="TapeSession.cs":
        key="        var r = Driver.Execute(op);"
        assert s.count(key)==1
        s=s.replace(key,"        op=VisibleSteering.Map(this,op);\n"+key)
        wheel=(lab/"audit"/"VisibleSteering.cs").read_text()
        s='using Uw4.Core.Sailing;\nusing System.Text.Json;\n'+s+'\n'+wheel[wheel.index("internal static class VisibleSteering"):]
    if name=="CampaignSeaEastEnd.cs":
        s=s.replace('        Console.WriteLine($"[FINISH]','        VisibleSteering.Report();\n        Console.WriteLine($"[FINISH]')
    if name=="CampaignAfricaIndia.cs":
        mark= '            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 35, 12, reserveGold: 55000);\n            CampaignCaribbean.WithHuameiAsStaff(ts, () =>\n'
        assert s.count(mark)==1
        s=s.replace(mark, '\n            var variant35=Environment.GetEnvironmentVariable("R5CAP")!;\n            LogM($"[R5X] T35 {variant35} F3={Pct(ts.World,35,3)} F12={Pct(ts.World,35,12)} tavern={ts.Rules.Town.IsFacilityOpen(35,4)}");\n            if (variant35.EndsWith("99") && (Pct(ts.World,35,3)>0||EmptyPct(ts.World,35)>0) && Pct(ts.World,35,12)>0) {\n                if(Pct(ts.World,35,3)==0) ts.SignContract(Math.Min(20,EmptyPct(ts.World,35)+Pct(ts.World,35,12)),"開普敦簽約");\n                for(int k=0;k<5 && Pct(ts.World,35,3)<99 && Pct(ts.World,35,12)>0;k++){\n                    int amount=Math.Min(20,99-Pct(ts.World,35,3));\n                    if(ts.Rules.Town.IsFacilityOpen(35,6)||ts.Rules.Town.IsFacilityOpen(35,7)) ts.InvestMilitary(amount,"開普敦壓99");\n                    else ts.InvestCommercial(amount,"開普敦壓99");\n                }\n            } else CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 35, 12, reserveGold: 55000);\n            LogM($"[R5X] T35 after F3={Pct(ts.World,35,3)} F12={Pct(ts.World,35,12)}");\n\n            CampaignCaribbean.WithHuameiAsStaff(ts, () =>\n' )
        mark= '        // 首輪先南下開普敦(T35，無敵艦攔阻) → 再由南往北 T36(莫三比克) → T75(蒙巴薩) → T37(摩加迪休)，不走回頭路！\n'
        assert s.count(mark)==1
        s=s.replace(mark, '\n        var opt35=Environment.GetEnvironmentVariable("R5CAP")!;\n        bool use35=opt35.EndsWith("99")||opt35.EndsWith("k8")||opt35.EndsWith("pre");\n        void Cover(int t,int limit){\n            int here=ts.CurrentTown,left=Pct(ts.World,t,12);\n            if(!use35||left<=0||left>18||!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(here,4)||\n                ts.Rules.Schemes.FreePlayerSlot()<0||!ts.Rules.Deck.CheckPlace(3,19).Ok)return;\n            int amt=Math.Min(limit,(left+2)/3)-ts.World.SchemeSlots.Count(i=>i.ForceA==3 && i.ForceB==12 && i.Kind==8 && i.TargetTownId==t);\n            if(amt<=0)return;\n            int sent=CampaignCaribbean.SendBadmouthAsHuamei(ts,12,t,amt,"東非順向減持");\n            LogM($"[R5X] T{here}→T{t} {left}% K8 *{sent}");\n        }\n        // 首輪先南下開普敦(T35，無敵艦攔阻) → 再由南往北 T36(莫三比克) → T75(蒙巴薩) → T37(摩加迪休)，不走回頭路！\n' )
        mark= '            if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;\n'
        assert s.count(mark)==1
        s=s.replace(mark, '\n            if(use35){\n                Cover(35,4);\n                if(pId==35 && Pct(ts.World,35,12)<=18)continue;\n                if(opt35.EndsWith("pre") && pId==37) Cover(34,3);\n            }\n            if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;\n' )
        mark= '            // 所有剩餘 F12 敵股皆 <= 15%（或高股港暫被封鎖）：原地由華梅坐鎮參謀室，對所有剩餘敵港發絕殺壞話並守港迎接解散！\n            CampaignCaribbean.WithHuameiAsStaff(ts, () =>\n'
        assert s.count(mark)==1
        s=s.replace(mark, '            bool sail35=false; // 所有剩餘 F12 敵股皆 <= 15%（或高股港暫被封鎖）：原地由華梅坐鎮參謀室，對所有剩餘敵港發絕殺壞話並守港迎接解散！\n            CampaignCaribbean.WithHuameiAsStaff(ts, () =>\n' )
        mark= '                    ts.RestAtInn("原地守港迎壞話解散F12");\n'
        assert s.count(mark)==1
        s=s.replace(mark, '                    if(ts.CurrentTown==37 && ts.World.Forces[12].CapitalTownId==34 && Pct(ts.World,34,12) is >0 and <=10\n                      && AllF12Ports().Count==1 && ts.World.SchemeSlots.Any(i=>i.ForceA==3 && i.ForceB==12 && i.Kind==8 && i.TargetTownId==34)){\n                         sail35=true;\n                         break;\n                    }\n                    ts.RestAtInn("原地守港迎壞話解散F12");\n' )
        mark= '            LogM($"F12 第{f12Rounds}輪結算後狀態 | F12=[{string.Join(\',\', AllF12Ports().Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");\n'
        assert s.count(mark)==1
        s=s.replace(mark, '            if(sail35){\n                LogM($"[R5X] T37→T34 邊走邊等餘{Pct(ts.World,34,12)}%");\n                ts.DepartManual(true,"T34 壞話在途，順勢回索法拉");\n                sail.SailToPort(34,mode,30,"索法拉等最後壞話");\n            }\n            LogM($"F12 第{f12Rounds}輪結算後狀態 | F12=[{string.Join(\',\', AllF12Ports().Select(p => $"T{p}:{Pct(ts.World, p, 12)}%"))}]");\n' )
    if name=='CampaignAfricaIndia.cs':
        key="        if (!SafeIndiaFirst())\n        {\n            foreach (int pId"
        assert s.count(key)==1
        s=s.replace(key,'''        if(ts.CurrentTown==42 && ts.IsInTownIdle() && !SafeIndiaFirst()){
            var a=MaxRivalInfluence(ts,3);
            LogM($"[W11] in T42, local supply IN={ts.World.Forces[3].SeaAreaInfluence[3]} max={a} target={a+50}");
            ts.Reach(3,a+50);
        }
'''+key)
    # W14: resolve #148 before #154. Deliver the 12 units ahead of the battle refit.
    if name=="CampaignRound2.cs":
        a=s.index('            Mark("seg2a_cayenne");')
        b=s.index('            CampaignCaribbean.ExecuteSeg2B1(')
        c=s.index('            CampaignNorthProof.ExecuteSeg3(')
        d=s.index('            CampaignAfricaIndia.ExecuteSeg4(')
        s=s[:a]+'''            Mark("loan257");
'''+s[c:d]+'''            CampaignAfricaIndia.DeliverWest(ts,sail,mode,opt);
            Mark("deliver176");
            CampaignNorthLime.HeadWest(ts,sail,mode,opt);
'''+s[a:c]+s[d:]
    if name=="CampaignNorthLime.cs":
        a=s.index("    public static void ExecuteSeg2A")
        b=s.index('        LogM("承接 02-med')
        c=s.index('        if((ts.World.Items[21].Flags & 1)!=0 && !Held(ts,21))')
        d=s.index('        if(Held(ts,21))ts.VisitFacilityForEvent(5,"R3倫敦')
        e=s.index('        ts.DepartManual(true,"R3借出後直航新大陸");')
        f=s.index('        // 在卡恩內酒館')
        s=s[:c]+s[d:e]+'''    }

'''+s[a:b].replace("ExecuteSeg2A","HeadWest")+'''        if(!Held(ts,176)||ts.CurrentTown!=29)throw new Exception("[W15] Missing #176");
        ts.DepartManual(true,"軍貨已交，西渡卡恩內");
        if(ts.Rules.Pier.SailableDays()<32){
            sail.SailToPort(32,mode,25,"綠角補給");
            ts.DepartManual(true,"綠角離港");
        }
        sail.SailToPort(71,mode,45,"聖喬治往卡恩內");
        LogM("[W15] T71 with #176, #148");
'''+s[f:]
        k='            var legAms = sail.SailToPort(2, mode, 25,'
        assert s.count(k)==1
        s=s.replace(k,'''            if((ts.World.Towns[1].TownFlags&2)==0) sail.SailToPort(1,mode,16,"沿途發現布利斯特",acceptDock:false);
'''+k)
    if name=="CampaignAfricaIndia.cs":
        a=s.index("    public static void ExecuteSeg4")
        b=s.index('        LogM("承接 06-north-proof')
        c=s.index("        // 若停戰仍未落地且索法拉")
        s=s[:a]+s[a:b].replace("ExecuteSeg4","DeliverWest")+s[b:c]+'''    }

'''+s[a:b]+'''        LogM("[W15] #154 to T69 then Cape Town, no need for London or T29");
        if(ts.IsInTownIdle())ts.DepartManual(true,"出發前往南美");
        if(ts.Rules.Pier.SailableDays()<30){
            sail.SailToPort(68,mode,18,"補給特魯希略");
            ts.DepartManual(true,"往伯南布哥");
        }
        sail.SailToPort(69,mode,40,"伯南布哥補給");
        LogM("[W15] T69 cross to T35");
'''+s[c:]
        s=s.replace('35, mode, 35, "盧安達→開普敦(T35)"','35, mode, 50, "伯南布哥→開普敦(T35)"')
    if name=="CampaignCaribbeanPart2.cs":
        s=s.replace("第二證 #154","第三證 #154").replace("2/7，舊線","3/7，舊線")
    if name=="CampaignNorthProof.cs":
        a=s.index("        if ((ts.World.Towns[1].TownFlags & 2) == 0)")
        b=s.index('        ts.VisitFacilityForEvent(5, "倫敦公會 E261 還藥')
        c=s.index("        // 立刻發對 F4 宣戰")
        d=s.index("        // 倫敦城門(11) E255",c)
        e=s.index("        // 宣戰 9 天空窗",d)
        f=s.index("        // 輔助：出發前若目標港",e)
        k="        EnsureNorthSeaFirst(ts);"
        after='''        LogM($"[W15] London return, elapsed {ts.Day-loanStart}d");
        while(ts.Day<loanStart+30) ts.RestAtInn("最後補足30日領回 #21");
'''+s[b:c]+s[d:e]+'''        if(!Held(ts,174)) throw new Exception("[W15] London gate did not lead to #174");
'''
        s=s[:s.index("        LogM(ts.IsInTownIdle()")]+'''        int loanStart=ts.Day;
        if(ts.CurrentTown!=0||!ts.Session.EventRecordState(257).Completed||Held(ts,21))throw new Exception("[W15] E257 loan missing");
        LogM("[W15] F4 while waiting for E261");
        if (ts.Bot.PlayerShips.Any(q=>q.Durability<ts.Rules.Shipyard.MaxDurabilityOf(q)))
            CampaignCaribbeanPart2.RepairAllAtShipyard(ts,"倫敦修船");
        CampaignCaribbean.EnsureHuameiHealthy(ts);
'''+s[c:d]+'''
        int toLondon=0, toBristol=0;
        CampaignCaribbean.WithHuameiAsStaff(ts, () => {
            for(int move=0;move<26;move++){
                bool opened=Pct(ts.World,0,3)>0||EmptyPct(ts.World,0)>0;
                if(opened && SchemeRules.State(ts.World,3,4)==2 && (toBristol>=1 || EmptyPct(ts.World,1)>0))break;
                if(ts.Rules.Schemes.FreePlayerSlot()>=0&&CampaignCaribbean.CanPlanToday(ts,0)){
                    if(!opened&&toLondon<2){
                        int count=ts.SendTavernBadmouth(4,0,1,"借藥期間先開倫敦股");
                        if(count>0){toLondon+=count;continue;}
                    }
                    if(toBristol<3&&EmptyPct(ts.World,1)==0){
                        int count=ts.SendTavernBadmouth(4,1,1,"預開布港股");
                        if(count>0){toBristol+=count;continue;}
                    }
                }
                ts.RestAtInn("等開缺與戰書");
            }
        });
        CampaignCaribbean.SeatBestSpareInStaffRoom(ts);
        LogM($"[W15] letters {toLondon}/{toBristol}, open={EmptyPct(ts.World,0)}");
        if(SchemeRules.State(ts.World,3,4)!=2||EmptyPct(ts.World,0)+Pct(ts.World,0,3)==0)throw new Exception("[W15] no London entry or no war");
'''+s[f:]
        assert s.count(k)==1
        s=s.replace(k,after+k).replace("[W12] return from #154; head to Nantes","[W15] return from #154; head to Lisbon")
        s=s.replace("第三證 #148","第二證 #148").replace("3/7，舊線","2/7，舊線")
    if name=="CampaignNorthLime.cs":
        k="        var legLon3 = sail.SailToPort(0,"
        assert s.count(k)==1
        s=s.replace(k,'''        if((ts.World.Towns[3].TownFlags&2)==0)
            sail.SailToPort(3,mode,16,"確認布魯日以便送信",acceptDock:false);
'''+k)
    if name=="CampaignNorthProof.cs":
        k="        int loanStart=ts.Day;"
        assert s.count(k)==1
        s=s.replace(k,'''        void CheckF4(){
            var ports=Enumerable.Range(0,ts.World.Towns.Length).Where(p=>Pct(ts.World,p,4)>0).ToArray();
            LogM("[W15] F4 all: "+string.Join(" ",ports.Select(p=>$"T{p}={Pct(ts.World,p,4)}%")));
            if(ports.Any(p=>p>10))throw new Exception("[W15] F4 expanded beyond North. Reorder before clearing instead of idle.");
        }
        CheckF4();
'''+k)
        s=s.replace("            rounds++;","            CheckF4(); rounds++;")
        s=s.replace("                for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)\n                {","                for (int d = 0; d < 16 && ts.World.Forces[4].CapitalTownId != 98; d++)\n                {\n                    if(ts.World.Forces[4].CapitalTownId>10)CheckF4();")
        s=s.replace("            LogM($\"第{rounds}輪結算後狀態\");","            CheckF4(); LogM($\"第{rounds}輪結算後狀態\");")
    return s
f19.f19=attach
os.environ["R5CAP"]="joint99"
sys.argv.insert(1,str(lab/'r6'))
runpy.run_path(str(lab/'relay-x2-mix.py'),run_name='__main__')
