namespace Gem01Runner;

/// <summary>
/// 二輪極限壓天數引擎與 Colab 多種子／參數掃描的純 A 版確定性設定。
/// 所有選項皆為公開策略參數，絕不碰 RNG、不偷看內部世界、不改 Core。
/// </summary>
public sealed class R2Options
{
    public static readonly R2Options Baseline = new() { Round2 = false };

    public uint Seed { get; init; } = 503003u;
    public bool Round2 { get; init; } = true;
    public bool WriteTape { get; init; } = true;
    public bool SignEveryStep { get; init; } = false;

    // Seg1A：V4 開局（D0 賣2船 + 28型改帆 [13,13,0] + D0排艙 + 京城0天收乙鳳 + 跳泉州直下吉阿丁，實測省 15.23 天！）
    public bool UseV4Opening { get; init; } = true;

    // Seg2A：#95 後直赴阿姆斯特丹賣 #95＋買 #162/#128＋NS≥700，省掉倫敦多餘中停（估省 6–8 天）
    public bool SkipDuplicateLondonStop { get; init; } = true;

    // Seg2B-2：幽靈船後當場同步成立 #63 + #64 雙地方艦隊並跳過南美後回哈瓦那折返（省 17.6 天＋提早 4.5 月收 +20 萬金！）
    public bool SimultaneousDualFleets { get; init; } = true;
    public bool Fleet64NoRemodel { get; init; } = false;  // 0金2天把 #64 3型改滿5貨2補（+67%運力，25個月多賺15萬+！）
    public bool Sell86After64 { get; init; } = true;      // #63+#64 雙隊成立後立刻賣 #86 笛子變現 +67.2k（0 天）

    // Seg2B-2 & Seg3：Wave 11 印鈔革命！5 船滿編地方艦隊(25貨/隊)＋倫敦 D925 零敵艦北海第 3 地方艦隊 #65 (總 75 貨艙！)＋富豪直滅 F16 再獵鯊！
    public bool FiveShipFleets { get; init; } = false;
    public bool ThirdFleetLondon { get; init; } = false;
    public bool F16First { get; init; } = false;

    // Seg4：印度洋先卡利亥特搶F14停戰 → 和平進巴斯拉一次破千拿#184 → 順搶荷姆玆/馬斯喀特雙向反超F13登頂 → 返卡利亥特#151！
    public bool SinglePassIndia { get; init; } = false;

    // Seg2B1：僅持股加勒比近港（不買南美遠港 T71/T69），把 #63/#64 鎖在黃金三角高頻印鈔！
    public bool CaribOnlyPorts { get; init; } = false;

    // Seg4：印度洋出巴斯拉後戰時順搶荷姆茲(T41)/馬斯喀特(T40)雙向反超 F13
    public bool GulfIndia { get; init; } = false;

    // Seg5：5A 全程和平破 SEA≥1000（不開戰燒乾國庫餓死雙地方艦隊，改買便宜空股＋單月破千）
    public bool Peace5A { get; init; } = false;

    // Seg5：對齊 brain/15 帶足 34–44 萬真實軍費（兼集火單港融到 0%）一波 60–90 天絕殺 F16，零停戰波！
    public double F16CostFactor { get; init; } = 0.88;
    public int F16WarChestMin { get; init; } = 340000;
    public int F16WarChestCap { get; init; } = 440000;
    public bool SharkDual3Gun { get; init; } = true;

    public static R2Options ParseArgs(string[] args, int startIdx)
    {
        uint seed = 503003u;
        bool writeTape = true;
        bool sign = false;
        bool v4 = true;
        bool skipLon = true;
        bool dualNow = true;
        bool f64NoRem = false;
        bool sell86 = true;
        bool ships5 = false;
        bool fleet65 = false;
        bool f16First = false;
        bool singleIndia = false;
        bool caribOnly = false;
        bool gulfIndia = false;
        bool peace5a = false;
        double f16Factor = 0.88;
        int f16Min = 340000;
        int f16Cap = 440000;

        for (int i = startIdx; i < args.Length; i++)
        {
            string a = args[i];
            if (a == "--seed" && i + 1 < args.Length) seed = uint.Parse(args[++i]);
            else if (a.StartsWith("--seed=")) seed = uint.Parse(a[7..]);
            else if (a == "--notape") writeTape = false;
            else if (a == "--sign") sign = true;
            else if (a.StartsWith("--v4=")) v4 = a[5..] != "0";
            else if (a.StartsWith("--skiplon=")) skipLon = a[10..] != "0";
            else if (a.StartsWith("--dualnow=")) dualNow = a[10..] != "0";
            else if (a.StartsWith("--f64norem=")) f64NoRem = a[11..] != "0";
            else if (a.StartsWith("--sell86=")) sell86 = a[9..] != "0";
            else if (a.StartsWith("--ships5=")) ships5 = a[9..] != "0";
            else if (a.StartsWith("--fleet65=")) fleet65 = a[10..] != "0";
            else if (a.StartsWith("--f16first=")) f16First = a[11..] != "0";
            else if (a.StartsWith("--singleindia=")) singleIndia = a[14..] != "0";
            else if (a.StartsWith("--caribonly=")) caribOnly = a[12..] != "0";
            else if (a.StartsWith("--gulfindia=")) gulfIndia = a[12..] != "0";
            else if (a.StartsWith("--peace5a=")) peace5a = a[10..] != "0";
            else if (a.StartsWith("--f16factor=")) f16Factor = double.Parse(a[12..]);
            else if (a.StartsWith("--f16min=")) f16Min = int.Parse(a[9..]);
            else if (a.StartsWith("--f16cap=")) f16Cap = int.Parse(a[9..]);
        }
        return new R2Options
        {
            Seed = seed,
            Round2 = true,
            WriteTape = writeTape,
            SignEveryStep = sign,
            UseV4Opening = v4,
            SkipDuplicateLondonStop = skipLon,
            SimultaneousDualFleets = dualNow,
            Fleet64NoRemodel = f64NoRem,
            Sell86After64 = sell86,
            FiveShipFleets = ships5,
            ThirdFleetLondon = fleet65,
            F16First = f16First,
            SinglePassIndia = singleIndia,
            CaribOnlyPorts = caribOnly,
            GulfIndia = gulfIndia,
            Peace5A = peace5a,
            F16CostFactor = f16Factor,
            F16WarChestMin = f16Min,
            F16WarChestCap = f16Cap,
        };
    }
}
