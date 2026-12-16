using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Rules;

namespace Gem01Runner;

/// <summary>
/// 快速無頭重播正式操作帶（checkpoint=false，約 5 秒），從 Uw4.Core 真實狀態精確提取：
/// - 七證 #148..#154 各自「第一次持有」之步號 (op)、天數 (day)、刻數 (tick)
/// - E54 / E56 / 回到標題 終點核對
/// - 完整里程碑表（含七海域勢力、船數與水手、金錢），供 segments.csv 與 summary.json 使用
/// </summary>
public static class TapeAudit
{
    private sealed record Milestone(int op, int day, uint tick, string @event, long gold, string influence, string ships_crew, string note);

    public static int Run(BotSession.GameData data, string tapePath, string outJsonPath)
    {
        var tape = TapeFile.Load(tapePath);
        uint seed = tape.Head.Seed;
        var session = HeadlessVideo.StartAtTitle(data, seed);
        var bot = BotSession.Attach(session, data, $"audit_{seed}");
        var driver = new TrialDriver(session, new SessionExecutor(session), signEveryStep: false);

        var proofs = new Dictionary<string, object>();
        var seenProof = new HashSet<int>();
        var seenItem = new HashSet<int>();
        var seenEvent = new HashSet<int>();
        var seenDissolved = new HashSet<int>();
        var seenProxy = new HashSet<int>();
        var milestones = new List<Milestone>();

        string InfStr()
        {
            var inf = bot.World.Forces[3].SeaAreaInfluence;
            return $"NS={inf[0]} MED={inf[1]} AF={inf[2]} IN={inf[3]} SEA={inf[4]} EA={inf[5]} NW={inf[6]}";
        }

        string ShipStr()
        {
            var ships = bot.PlayerShips.ToList();
            int crew = ships.Sum(s => s.SailorCount);
            int pf = Enumerable.Range(63, 6).Count(fid => bot.Queries.For(bot.World).Proxy.IsActive(fid));
            return $"{ships.Count}艦/{crew}水手" + (pf > 0 ? $"+{pf}地方隊" : "");
        }

        void AddM(int opN, string ev, string note)
        {
            uint tk = bot.World.WorldTick;
            milestones.Add(new Milestone(opN, (int)(tk / 48), tk, ev, bot.Gold, InfStr(), ShipStr(), note));
        }

        var keyItems = new (int Id, string Name)[]
        {
            (142, "購得 #142 黑琉璃碗（青瓷碗）"),
            (114, "取得 #114 大鷲像（Seg1A 完成）"),
            (21,  "取得 #21 萊姆（開啟大西洋直渡）"),
            (180, "取得 #180 典禮用的小刀"),
            (176, "聖喬治交 12 軍貨得 #176"),
            (184, "巴斯拉取得 #184"),
            (178, "麻六甲取得 #178 古代王國的錢幣"),
        };

        var proofNames = new Dictionary<int, string>
        {
            [149] = "1/7 地中海霸者之證 #149",
            [154] = "2/7 新大陸霸者之證 #154",
            [148] = "3/7 北海霸者之證 #148",
            [150] = "4/7 非洲霸者之證 #150",
            [151] = "5/7 印度洋霸者之證 #151",
            [152] = "6/7 東南亞霸者之證 #152",
            [153] = "7/7 東亞霸者之證 #153",
        };

        var keyEvents = new (int Id, string Name)[]
        {
            (93,  "E93 休達限時往返完成"),
            (298, "E298 新大陸勢力破 2,000"),
            (29,  "E29 擊沉幽靈船"),
            (105, "E105 擊沉鯊魚（無傷曲射）"),
            (54,  "E54 杭州七證齊全收官"),
            (56,  "E56 結局觸發完賽"),
        };

        var keyForces = new (int Id, string Name)[]
        {
            (19, "解散 F19 埃斯康特軍"),
            (4,  "解散 F4 克利福德軍"),
            (12, "解散 F12 埃斯皮諾沙軍"),
            (16, "解散 F16 庫恩商會"),
        };

        bool recordedStart = false;
        bool reachedMalaccaFirst = false;
        bool reachedMalaccaSeg4 = false;

        for (int i = 0; i < tape.Ops.Count; i++)
        {
            var src = tape.Ops[i];
            var r = driver.Replay(src, checkpoint: false);
            if (r.K != src.K || r.Ok != src.Ok)
                throw new InvalidOperationException($"Audit replay mismatch at n={i + 1}: expected {src.K}/{src.Ok}, got {r.K}/{r.Ok}");

            int opN = src.N;
            var w = bot.World;
            uint tk = w.WorldTick;
            int day = (int)(tk / 48);

            if (!recordedStart)
            {
                if (w.Fleets.Length > 0 && session.Screen.TopScreen == ScreenId.TownSceneView && bot.CurrentTown == 54)
                {
                    recordedStart = true;
                    AddM(opN, "標題開局抵杭州街道", "李華梅從標題新遊戲開場，執行 V4 開局整備");
                }
                continue;
            }

            if (!reachedMalaccaFirst && w.Fleets.Length > 0 && bot.CurrentTown == 47 && day > 0)
            {
                reachedMalaccaFirst = true;
                AddM(opN, "V4 開局首抵麻六甲", "D0 賣2船+改[13,13,0]+京城收#28乙鳳+跳泉州直下，僅 25 天抵麻六甲");
            }

            if (w.Items.Length > 190)
            {
                foreach (var pid in new[] { 148, 149, 150, 151, 152, 153, 154 })
                {
                    if (!seenProof.Contains(pid) && (w.Items[pid].Flags & DeckRules.PlayerHeldFlag) != 0)
                    {
                        seenProof.Add(pid);
                        proofs[pid.ToString()] = new { op = opN, day, tick = tk };
                        AddM(opN, $"取得 {proofNames[pid]}", $"第 {seenProof.Count}/7 張霸者之證首次持有");
                    }
                }

                foreach (var (id, name) in keyItems)
                {
                    if (!seenItem.Contains(id) && (w.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0)
                    {
                        seenItem.Add(id);
                        AddM(opN, name, $"首次持有道具 #{id}");
                    }
                }
            }

            if (!reachedMalaccaSeg4 && seenProof.Contains(151) && bot.CurrentTown == 47)
            {
                reachedMalaccaSeg4 = true;
                AddM(opN, "五證抵麻六甲啟動 F16First", "帶 73 萬+ 現金與三地方艦隊啟動百萬富豪零停戰閃電清 F16");
            }

            foreach (var (eid, ename) in keyEvents)
            {
                if (!seenEvent.Contains(eid) && session.EventRecordState(eid).Completed)
                {
                    seenEvent.Add(eid);
                    AddM(opN, ename, $"事件 E{eid} 完成");
                }
            }

            if (w.Forces.Length > 20)
            {
                foreach (var (fid, fname) in keyForces)
                {
                    if (!seenDissolved.Contains(fid) && w.Forces[fid].CapitalTownId == 98)
                    {
                        seenDissolved.Add(fid);
                        AddM(opN, fname, $"勢力 F{fid} 首都歸零正式解散");
                    }
                }
            }

            if (w.Fleets.Length > 68)
            {
                var rules = bot.Queries.For(w);
                foreach (int pfid in new[] { 63, 64, 65 })
                {
                    if (!seenProxy.Contains(pfid) && rules.Proxy.IsActive(pfid))
                    {
                        seenProxy.Add(pfid);
                        int sc = w.Fleets[pfid].ShipInstanceIds.Count(id => id != 208);
                        string label = pfid == 65 ? $"成立北海第 3 地方艦隊 #{pfid} ({sc}×10型 25貨)" : $"成立新大陸地方艦隊 #{pfid} ({sc}×3型 20貨)";
                        AddM(opN, label, $"地方艦隊 #{pfid} 啟航（總貨艙運力再升級）");
                    }
                }
            }
        }

        bool all7 = Enumerable.Range(148, 7).All(id => (bot.World.Items[id].Flags & DeckRules.PlayerHeldFlag) != 0);
        bool e54 = session.EventRecordState(54).Completed;
        bool e56 = session.EventRecordState(56).Completed;
        bool atTitle = session.Screen.Title != null && session.Screen.TopScreen == ScreenId.TitleView;
        uint finalTick = bot.World.WorldTick;

        AddM(tape.Ops.Count, "完賽回到標題畫面", $"全七證={all7}, E54={e54}, E56={e56}, AtTitle={atTitle}, D{finalTick / 48}+{finalTick % 48} (tick={finalTick})");

        var result = new
        {
            seed,
            ops = tape.Ops.Count,
            finalDay = (int)(finalTick / 48),
            finalRemTick = (int)(finalTick % 48),
            finalTick,
            finalGold = bot.Gold,
            all7,
            e54,
            e56,
            atTitle,
            proofs,
            milestones,
        };

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outJsonPath))!);
        File.WriteAllText(outJsonPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"[AUDIT OK] ops={tape.Ops.Count} D{finalTick / 48}+{finalTick % 48} (tick={finalTick}) all7={all7} e54={e54} e56={e56} atTitle={atTitle} milestones={milestones.Count}");
        return (all7 && e54 && e56 && atTitle) ? 0 : 2;
    }
}
