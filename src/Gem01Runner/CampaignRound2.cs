using System.Diagnostics;
using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Core.Flow;

namespace Gem01Runner;

/// <summary>
/// gem01 二輪極限單命令全程引擎（D0 標題 → E56 結局，支援任意 --seed 與策略參數、--notape 供 Colab 8核高速掃描）。
/// </summary>
public static class CampaignRound2
{
    public static int RunFull(BotSession.GameData data, string commit, string outDir, R2Options opt, SailMode mode = SailMode.LookaheadDeadzoneFullCrew)
    {
        if (opt.WriteTape) Directory.CreateDirectory(outDir);
        string? tapePath = opt.WriteTape ? Path.Combine(outDir, "run.tape.jsonl") : null;
        string compPath = Path.Combine(outDir, "a_compliance.csv");
        string stepsPath = Path.Combine(outDir, "a_steps.md");

        var sw = Stopwatch.StartNew();
        var splits = new Dictionary<string, int>();
        bool ok = false;
        string? err = null;
        int finalDay = -1, finalRem = 0, finalOps = 0;
        uint finalTick = 0;
        long finalGold = 0;
        string endRs = "";

        Console.WriteLine($"=== gem01 R2 全程極限跑 (seed={opt.Seed}, v4={opt.UseV4Opening}, skipLon={opt.SkipDuplicateLondonStop}, dualNow={opt.SimultaneousDualFleets}, f64NoRem={opt.Fleet64NoRemodel}, sell86={opt.Sell86After64}, singleIN={opt.SinglePassIndia}, f16Fac={opt.F16CostFactor:F2}, tape={opt.WriteTape}, sign={opt.SignEveryStep}) ===");

        using var ts = new TapeSession(data, opt.Seed, tapePath, $"gem01 R2 seed={opt.Seed}", commit, signEveryStep: opt.SignEveryStep)
        {
            AutoRepairBeforeDepart = true
        };
        var sail = new SailingEngine(ts);

        void Mark(string name)
        {
            splits[name] = ts.Day;
            Console.WriteLine($"  [SPLIT] {name,-14} D{ts.Day,4}+{ts.RemTick:D2} | 金={ts.Gold,10:N0} | T{ts.CurrentTown} | n={ts.Ops} | elapsed={sw.Elapsed.TotalSeconds:F1}s");
        }

        try
        {
            MainCampaign.ExecuteSeg1A(ts, sail, mode, opt);
            Mark("seg1a_malacca");

            CampaignMed.ExecuteSeg1B(ts, sail, mode, opt);
            Mark("seg1b_149");

            CampaignNorthLime.ExecuteSeg2A(ts, sail, mode, opt);
            Mark("seg2a_cayenne");

            CampaignCaribbean.ExecuteSeg2B1(ts, sail, mode, opt);
            Mark("seg2b1_f19");

            CampaignCaribbeanPart2.ExecuteSeg2B2(ts, sail, mode, opt);
            Mark("seg2b2_154");

            CampaignNorthProof.ExecuteSeg3(ts, sail, mode, opt);
            Mark("seg3_148");

            CampaignAfricaIndia.ExecuteSeg4(ts, sail, mode, opt);
            Mark("seg4_151");

            ok = CampaignSeaEastEnd.ExecuteSeg5(ts, sail, mode, opt);
            Mark("seg5_end");

            finalDay = ts.Day;
            finalRem = ts.RemTick;
            finalTick = ts.Tick;
            finalOps = ts.Ops;
            finalGold = ts.Gold;

            if (opt.WriteTape)
            {
                var (rs, _) = ts.Finish($"gem01 R2 完賽 seed={opt.Seed} D{ts.Day}+{ts.RemTick}", compPath, stepsPath);
                endRs = rs;
            }
        }
        catch (Exception ex)
        {
            string topFrame = (ex.StackTrace ?? "").Split('\n').FirstOrDefault(l => l.Contains("Gem01Runner"))?.Trim() ?? "";
            err = string.IsNullOrEmpty(topFrame) ? ex.Message : $"{ex.Message} @ {topFrame}";
            finalDay = ts.Day;
            finalRem = ts.RemTick;
            finalTick = ts.Tick;
            finalOps = ts.Ops;
            finalGold = ts.Gold;
            Console.WriteLine($"[R2 ERROR] seed={opt.Seed} D{ts.Day}+{ts.RemTick} T{ts.CurrentTown} 金={ts.Gold:N0}: {err}");
        }

        ts.Dispose();
        if (opt.WriteTape && ok && tapePath != null && File.Exists(tapePath))
            TapeSession.GzipFile(tapePath, tapePath + ".gz");

        var summary = new
        {
            seed = opt.Seed,
            ok,
            day = finalDay,
            remTick = finalRem,
            tick = finalTick,
            ops = finalOps,
            gold = finalGold,
            sec = Math.Round(sw.Elapsed.TotalSeconds, 2),
            rs = endRs,
            err,
            splits,
            flags = new
            {
                v4 = opt.UseV4Opening,
                skipLon = opt.SkipDuplicateLondonStop,
                dualNow = opt.SimultaneousDualFleets,
                f64NoRem = opt.Fleet64NoRemodel,
                sell86 = opt.Sell86After64,
                singleIndia = opt.SinglePassIndia,
                f16Factor = opt.F16CostFactor,
                f16Cap = opt.F16WarChestCap,
            }
        };
        Console.WriteLine("RESULT_JSON:" + JsonSerializer.Serialize(summary));
        return ok ? 0 : 2;
    }
}
