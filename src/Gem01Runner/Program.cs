using System.Diagnostics;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;

namespace Gem01Runner;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("用法: Gem01Runner <d16|sail-bench> [gameRoot] [outDir] [mode]");
            return 1;
        }

        string cmd = args[0];
        string gameRoot = args.Length > 1 ? args[1] : @"D:\UW4_REPLAY";
        string outDir = args.Length > 2 ? args[2] : @"D:\UW4_ALGO\_gem\worklog\gem01\00-d16-truce-bowl";
        string commit = GitHead(gameRoot);
        var data = BotSession.GameData.Load(gameRoot);
        string fp = VideoTape.DataFingerprint(data.Root, 3);
        Console.WriteLine($"[gem01] commit={commit} data_fp={fp}");
        if (fp != "8f495a4803c97ec0fa1136b9")
            throw new InvalidOperationException($"資料指紋不符：{fp}");

        return cmd switch
        {
            "d16" => RunD16(data, commit, outDir, args.Length > 3 ? (SailMode)int.Parse(args[3]) : SailMode.LookaheadDeadzoneFullCrew),
            "sail-bench" => RunSailBench(data, commit, outDir),
            "east-inspect" => EastBaseline.Inspect(data, commit, outDir),
            "east-run" => EastBaseline.RunToEnding(data, commit, args[2], args[3], args.Length > 4 ? args[4] : "B"),
            "seg1a" => MainCampaign.RunSeg1A(data, commit, outDir, args.Length > 3 ? (SailMode)int.Parse(args[3]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg1b" => CampaignMed.RunSeg1B(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg2a" => CampaignNorthLime.RunSeg2A(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg2b1" => CampaignCaribbean.RunSeg2B1(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg2b2" => CampaignCaribbeanPart2.RunSeg2B2(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg3" => CampaignNorthProof.RunSeg3(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg4" => CampaignAfricaIndia.RunSeg4(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "seg5" => CampaignSeaEastEnd.RunSeg5(data, commit, args[2], args[3], args.Length > 4 ? (SailMode)int.Parse(args[4]) : SailMode.LookaheadDeadzoneFullCrew),
            "early-bench" => EarlyBench.Run(data, commit),
            "r2" => CampaignRound2.RunFull(data, commit, outDir, R2Options.ParseArgs(args, 3)),
            "audit" => TapeAudit.Run(data, args[2], args[3]),
            _ => throw new ArgumentException($"未知命令：{cmd}")
        };
    }

    private static string GitHead(string dir)
    {
        try
        {
            var p = Process.Start(new ProcessStartInfo("git", $"-C \"{dir}\" rev-parse HEAD")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            });
            if (p == null) return "nogit";
            string s = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit();
            return string.IsNullOrWhiteSpace(s) ? "nogit" : s;
        }
        catch { return "nogit"; }
    }

    /// <summary>
    /// 步驟 0：從標題跑到京城（T55）停戰＋買 #142 青瓷碗，
    /// 產出錄帶、a_compliance.csv、a_steps.md，並驗前綴重送一致。
    /// </summary>
    private static int RunD16(BotSession.GameData data, string commit, string outDir, SailMode mode)
    {
        Directory.CreateDirectory(outDir);
        string tapePath = Path.Combine(outDir, "run.tape.jsonl");
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        Console.WriteLine($"=== 步驟 0：D0→京城停戰＋買碗（mode={mode}）===");
        string endRs, endFs;
        int opsAtHangzhouDepart;
        int finalOps;
        uint finalTick;

        using (var ts = new TapeSession(data, 503003u, tapePath, $"gem01 A版 步驟0 ({mode})", commit, signEveryStep: true))
        {
            ts.StartHuameiFromTitle();
            Console.WriteLine($"[杭州街道] n={ts.Ops} D{ts.Day}+{ts.RemTick} t={ts.Tick} 金={ts.Gold} 東亞勢力={ts.World.Forces[3].SeaAreaInfluence[5]} 來島勢力={ts.World.Forces[17].SeaAreaInfluence[5]} 關係={SchemeRules.State(ts.World, 3, 17)}");
            Console.WriteLine($"[旗艦艙室] slots={string.Join(',', ts.World.FlagshipCabinPersonIds)}");

            // 杭州：調換艙位 14↔15（讓說服較高者站副官位發停戰信），連寄 3 封停戰給來島(F17)，再換回
            ts.Phase = "東亞開局";
            ts.Goal = "目標：對來島(F17)發送停戰文書並赴京城購 #142 青瓷碗";
            ts.SwapCabinSlots(14, 15, "發信前換副官");
            ts.SendDiplomacyLetter(3, 17, 3, "對來島停戰");
            ts.SwapCabinSlots(15, 14, "發信後還原副官");

            opsAtHangzhouDepart = ts.Ops;
            Console.WriteLine($"[杭州發信完] n={ts.Ops} D{ts.Day}+{ts.RemTick} t={ts.Tick} 金={ts.Gold} 關係={SchemeRules.State(ts.World, 3, 17)}");

            // 出港手動航向京城 (T57)
            ts.DepartManual(acceptAutoSupply: true, doing: "離開杭州赴京城");
            var sail = new SailingEngine(ts);
            var leg = sail.SailToPort(57, mode, maxDays: 30, label: "杭州→京城");
            Console.WriteLine($"[抵京城] n={ts.Ops} D{ts.Day}+{ts.RemTick} t={ts.Tick} 耗刻={leg.Ticks} (撞岸={leg.BlockedTicks}, 半帆={leg.HalfSailTicks}, 死區={leg.DeadzoneTicks}, TurnSail={leg.TurnSailOps}) 金={ts.Gold} 來島關係={SchemeRules.State(ts.World, 3, 17)}");

            // 若抵達時來島停戰信還沒到期，在京城住宿至停戰成立（也先買碗）
            ts.BuyGuildItem(142, "青瓷碗");
            bool hasBowl = (ts.World.Items[142].Flags & DeckRules.PlayerHeldFlag) != 0;
            Console.WriteLine($"[買碗完成] n={ts.Ops} D{ts.Day}+{ts.RemTick} t={ts.Tick} 金={ts.Gold} #142持有={hasBowl} 來島關係={SchemeRules.State(ts.World, 3, 17)}");

            // 記錄如果已停戰或還在等信
            int rel = SchemeRules.State(ts.World, 3, 17);
            Console.WriteLine($"[停戰檢查] 目前關係={rel} (0=普通/停戰, 2=交戰)，在途信件數={ts.World.SchemeSlots.Count(s => s.ForceA == 3 && s.ForceB == 17)}");

            (endRs, endFs) = ts.Finish($"gem01 步驟0完成（京城買碗 #142，mode={mode}）", compPath, stepsPath);
            finalOps = ts.Ops;
            finalTick = ts.Tick;
        }

        // 壓縮 .gz
        TapeSession.GzipFile(tapePath, tapePath + ".gz");

        // 驗證前綴重送還原一致性（04 評審第四節「0」：從杭州發信完等待點重送前綴＋直跑比較）
        Console.WriteLine($"[分岔前綴驗證] 重送前 {opsAtHangzhouDepart} 步並檢查簽章...");
        using (var verify = new TapeSession(data, 503003u, null, "verify", commit, signEveryStep: false))
        {
            verify.ReplayPrefix(tapePath, limitOps: opsAtHangzhouDepart, writeToOut: false, verifyEndSig: true);
            verify.DepartManual(acceptAutoSupply: true, doing: "離開杭州赴京城");
            var sail2 = new SailingEngine(verify);
            sail2.SailToPort(57, mode, maxDays: 30, label: "杭州→京城");
            verify.BuyGuildItem(142, "青瓷碗");
            string rs2 = VideoTape.RuleSig(verify.Session);
            string fs2 = VideoTape.FlowSig(verify.Session);
            if (rs2 != endRs || fs2 != endFs || verify.Ops != finalOps || verify.Tick != finalTick)
                throw new InvalidOperationException($"前綴分岔重跑不一致！orig=({finalOps},{finalTick},{endRs}) vs replay=({verify.Ops},{verify.Tick},{rs2})");
            Console.WriteLine($"[分岔前綴驗證 PASS] n={verify.Ops} t={verify.Tick} rs={rs2} 完全一致！");
        }

        Console.WriteLine($"=== 步驟 0 完成：n={finalOps} D{finalTick / 48}+{finalTick % 48} t={finalTick} rs={endRs} ===");
        return 0;
    }

    /// <summary>
    /// 實驗 4 首輪對照：從自家標題開局一路跑 杭州→京城→泉州→吉阿丁→麻六甲，
    /// 同條件逐一比較 4 種手航模式（BaselineHold / LookaheadSides / DeadzoneFullCrew / DeadzoneEmptyMain）。
    /// </summary>
    private static int RunSailBench(BotSession.GameData data, string commit, string outDir)
    {
        Directory.CreateDirectory(outDir);
        Console.WriteLine("=== 實驗 4 首輪手航實測：杭州→京城→泉州→吉阿丁→麻六甲（同開局、四種手航模式）===");

        foreach (var mode in new[] { SailMode.BaselineHold, SailMode.LookaheadSides, SailMode.LookaheadDeadzoneFullCrew, SailMode.LookaheadDeadzoneEmptyMain })
        {
            string subTape = Path.Combine(outDir, $"bench_{mode}.tape.jsonl");
            using var ts = new TapeSession(data, 503003u, subTape, $"gem01 實驗4手航對照 {mode}", commit, signEveryStep: false);
            ts.StartHuameiFromTitle();
            ts.Phase = "東亞開局";
            ts.Goal = "目標：量測手航四模式從杭州經京城、泉州、吉阿丁抵麻六甲耗刻";
            ts.SwapCabinSlots(14, 15, "發信前換副官");
            ts.SendDiplomacyLetter(3, 17, 3, "對來島停戰");
            ts.SwapCabinSlots(15, 14, "發信後還原副官");

            // 模式 3：空一間主帆艙測試（檢視旗艦有哪些主帆艙，將第一位主帆艙員暫時移到未指派或空位）
            int emptiedSlot = -1;
            if (mode == SailMode.LookaheadDeadzoneEmptyMain)
            {
                var flagShip = ts.World.Ships[ts.Bot.PlayerFleet.ShipInstanceIds[0]];
                for (int k = 0; k < flagShip.RoomTypes.Length && k < ts.World.FlagshipCabinPersonIds.Length; k++)
                {
                    if (flagShip.RoomTypes[k] == 0 && ts.World.FlagshipCabinPersonIds[k] != 255)
                    {
                        emptiedSlot = k;
                        break;
                    }
                }
                if (emptiedSlot >= 0)
                {
                    ts.Submit(new OpenDeck(), "空出一間主帆艙：開甲板");
                    ts.Submit(new DeckOp(DeckOpKind.Slot, emptiedSlot), $"撤下主帆艙 {emptiedSlot} 人員");
                    ts.Submit(new DeckOp(DeckOpKind.Unassigned), "放入待命區");
                    ts.ClearDialogs();
                    ts.Submit(new DeckOp(DeckOpKind.Leave), "離開甲板");
                    Console.WriteLine($"  [{mode}] 已空出主帆艙位 slot={emptiedSlot}");
                }
                else
                {
                    Console.WriteLine($"  [{mode}] 旗艦原本就有空主帆艙（或無佔用主帆艙），直接測試");
                }
            }

            var sail = new SailingEngine(ts);
            var legs = new List<LegStats>();

            // Leg 1: 杭州(54) → 京城(57)
            ts.DepartManual(true, "離杭州→京城");
            legs.Add(sail.SailToPort(57, mode, 30, "杭州→京城"));
            ts.BuyGuildItem(142, "青瓷碗");

            // Leg 2: 京城(57) → 泉州(55)
            ts.DepartManual(true, "離京城→泉州");
            legs.Add(sail.SailToPort(55, mode, 30, "京城→泉州"));

            // Leg 3: 泉州(55) → 吉阿丁(81)
            ts.DepartManual(true, "離泉州→吉阿丁");
            legs.Add(sail.SailToPort(81, mode, 45, "泉州→吉阿丁"));

            // Leg 4: 吉阿丁(81) → 麻六甲(47)
            ts.DepartManual(true, "離吉阿丁→麻六甲");
            legs.Add(sail.SailToPort(47, mode, 45, "吉阿丁→麻六甲"));

            int sumTicks = legs.Sum(l => l.Ticks);
            int sumBlocked = legs.Sum(l => l.BlockedTicks);
            int sumHalf = legs.Sum(l => l.HalfSailTicks);
            int sumDz = legs.Sum(l => l.DeadzoneTicks);
            int sumTs = legs.Sum(l => l.TurnSailOps);
            Console.WriteLine($"[結果 {mode,-28}] 抵達麻六甲 D{ts.Day}+{ts.RemTick} (t={ts.Tick})｜純航行總刻={sumTicks}｜各段={string.Join("+", legs.Select(l => $"{l.Label}:{l.Ticks}"))}｜撞岸={sumBlocked} 半帆={sumHalf} 死區={sumDz} TurnSail={sumTs}｜關係={SchemeRules.State(ts.World, 3, 17)}");
            ts.Finish($"sail-bench {mode}");
        }
        return 0;
    }
}
