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
        if (args.Length < 3 || args.Length > 4 || (args.Length==4 && args[3]!="--notape") || args[0] is not ("r2" or "verify"))
            throw new ArgumentException("r2|verify <gameRoot> <runDir> [--notape]");
        string cmd=args[0], gameRoot=Path.GetFullPath(args[1]), outDir=Path.GetFullPath(args[2]);
        if (cmd=="r2" && File.Exists(Path.Combine(outDir,"run.tape.jsonl")))
            throw new IOException("請指定新的輸出目錄以保留舊操作帶");
        string commit = GitHead(gameRoot);
        var data = BotSession.GameData.Load(gameRoot);
        string fp = VideoTape.DataFingerprint(data.Root, 3);
        Console.WriteLine($"[gem01] commit={commit} data_fp={fp}");
        if (fp != "8f495a4803c97ec0fa1136b9")
            throw new InvalidOperationException($"資料指紋不符：{fp}");

        if (cmd=="verify") return ResearchReplay.Verify(data,commit,outDir,fp);
        return CampaignRound2.RunFull(data,commit,outDir,R2Options.Research(!args.Contains("--notape")));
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

}
