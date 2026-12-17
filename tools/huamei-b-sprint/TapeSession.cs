using System.Globalization;
using System.IO.Compression;
using System.Text;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Gem01Runner;

public sealed record ZeroTickEntry(string Action, string PurposeId, string Purpose, int OpId);

/// <summary>
/// 乾淨的 gem01 A 版操作驅動器：
/// - 嚴格由標題 StartAtTitle 開局（或重送自家前綴），只送正常玩家畫面操作
/// - 不預看骰子、不讀敵艦內部命令、不用 SelectAutoSailTarget
/// - 自動追蹤零刻動作並匯出 a_compliance.csv 與 a_steps.md
/// </summary>
public sealed class TapeSession : IDisposable
{
    public BotSession.GameData Data { get; }
    public GameSession Session { get; }
    public BotSession Bot { get; }
    public TrialDriver Driver { get; }
    public World World => Bot.World;
    public RuleBook Rules => Bot.Queries.For(World);
    public uint Tick => World.WorldTick;
    public int Day => (int)(Tick / 48);
    public int RemTick => (int)(Tick % 48);
    public long Gold => Bot.Gold;
    public int CurrentTown => Bot.CurrentTown;
    public int Ops => Driver.Ops;

    public string Phase { get; set; } = "開局";
    public string Goal { get; set; } = "目標：從標題開局";
    public bool AutoRepairBeforeDepart { get; set; } = false;
    public int? ActiveDeliveryQuestItemId { get; set; }

    private readonly TapeWriter? _writer;
    private readonly bool _signEveryStep;
    private readonly List<ZeroTickEntry> _zeroTickEntries = new();
    private readonly List<TapeRecord> _recorded = new();
    private bool _disposed;

    public IReadOnlyList<TapeRecord> Recorded => _recorded;

    public TapeSession(BotSession.GameData data, uint seed, string? outTapePath, string sourceLabel, string commit, bool signEveryStep = true)
    {
        Data = data;
        Session = HeadlessVideo.StartAtTitle(data, seed);
        Bot = BotSession.Attach(Session, data, $"gem01_title_seed_{seed}");
        Driver = new TrialDriver(Session, new SessionExecutor(Session), signEveryStep: false);
        _signEveryStep = signEveryStep;

        if (!string.IsNullOrEmpty(outTapePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outTapePath))!);
            var head = new TapeHead
            {
                Source = sourceLabel,
                Hero = 3,
                Seed = seed,
                BotSeed = seed,
                DataFingerprint = VideoTape.DataFingerprint(data.Root, 3),
                Commit = commit,
                StartRuleSig = VideoTape.RuleSig(Session),
                StartFlowSig = VideoTape.FlowSig(Session),
                Created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            };
            _writer = new TapeWriter(outTapePath, head);
        }
    }

    /// <summary>快速重播前綴（可選是否寫入新帶）。checkpoint=false 時省去中間簽章計算。</summary>
    public void ReplayPrefix(string tapePath, int? limitOps = null, bool writeToOut = true, bool verifyEndSig = false)
    {
        var tape = TapeFile.Load(tapePath);
        int count = limitOps ?? tape.Ops.Count;
        for (int i = 0; i < count; i++)
        {
            var src = tape.Ops[i];
            bool check = verifyEndSig && i == count - 1;
            var r = Driver.Replay(src, checkpoint: check ? true : false);
            if (r.K != src.K || r.Ok != src.Ok)
                throw new InvalidOperationException($"前綴重播分歧 n={i + 1}: 期望 {src.K}/{src.Ok} 實際 {r.K}/{r.Ok} ({r.Reason})");
            if (writeToOut)
            {
                _writer?.Write(src);
                _recorded.Add(src);
            }
        }
        if (verifyEndSig && count > 0)
        {
            var last = tape.Ops[count - 1];
            string rs = Driver.SignNow();
            string fs = VideoTape.FlowSig(Session);
            if (!string.IsNullOrEmpty(last.RuleSig) && last.RuleSig != rs)
                throw new InvalidOperationException($"前綴終點規則簽章不符 n={count}: 期望 {last.RuleSig} 實際 {rs}");
            if (!string.IsNullOrEmpty(last.FlowSig) && last.FlowSig != fs)
                throw new InvalidOperationException($"前綴終點流程簽章不符 n={count}: 期望 {last.FlowSig} 實際 {fs}");
        }
    }

    public TapeRecord Exec(TrialOp op, bool? signOverride = null)
    {
        if (op.Action is SelectAutoSailTarget)
            throw new InvalidOperationException("禁止使用 SelectAutoSailTarget（違反 A 版規則）");
        if (op.Action is SailStep ss && ss.FramePhase != null)
            throw new InvalidOperationException("禁止指定 SailStep.FramePhase（違反 A 版規則）");

        var r = Driver.Execute(op);
        ResearchInit();
        if (op.Kind is TrialOpKind.Submit or TrialOpKind.YesNo && r.Ok == false)
            throw new InvalidOperationException($"操作被拒 n={r.N} {op.Kind} {op.Action}: {r.Reason} | screen={VideoTape.FlowSig(Session)}");

        Bot.ObserveExternal(op.Action?.GetType().Name ?? op.Kind.ToString(), r.Ok, r.Reason);
        r.Day = r.Tick / 48;
        bool sign = signOverride ?? _signEveryStep;
        if (sign) r.RuleSig = Driver.SignNow();
        _writer?.Write(r);

        return r;
    }

    private bool IsOceanCameraResetting()
        => Session.Pending.Screen == ScreenId.OceanSceneView
        && World.PlayerFleetStatus != SeaHazardRules.Aurora
        && (Session.Screen.Ocean?.Scene?.Projection.Rows[^1].Q ?? 0.0) < -0.001;

    public TapeRecord Submit(PlayerAction action, string doing, bool sea = false)
    {
        if (sea && IsOceanCameraResetting())
        {
            for (int k = 0; k < 25 && IsOceanCameraResetting(); k++)
                SeaStep(1, "等待極光海面相機復位");
        }
        return Exec(new TrialOp(TrialOpKind.Submit, action, false, Goal, doing, Phase, sea));
    }

    public TapeRecord Answer(bool yes, string doing)
        => Exec(new TrialOp(TrialOpKind.YesNo, null, yes, Goal, doing, Phase));

    public TapeRecord Dismiss(string doing = "關閉對話")
        => Exec(new TrialOp(TrialOpKind.Dismiss, null, false, Goal, doing, Phase));

    public TapeRecord SeaStep(int ticks = 1, string doing = "航行")
        => Exec(new TrialOp(TrialOpKind.SeaStep, new SailStep(ticks), false, Goal, doing, Phase, true));

    /// <summary>記錄一筆 A 版零刻動作（只在為同一目的可反覆刷取的零刻操作時呼叫）。</summary>
    public void TrackZeroTick(string action, string purposeId, string purpose, int opId)
    {
        _zeroTickEntries.Add(new ZeroTickEntry(action, purposeId, purpose, opId));
        int count = _zeroTickEntries.Count(e => e.Action == action && e.PurposeId == purposeId);
        if (count > 20)
            throw new InvalidOperationException($"違反 A 版 20 次零刻上限：{action} / {purposeId} ({purpose}) 已達 {count} 次！");
    }

    /// <summary>清除一般對話、事件對話、與月初地方艦隊月報確認（MsgId == 99）。</summary>
    public void ClearDialogs(Action<string>? onMonthReport = null, Func<IReadOnlyList<MenuChoice>, int>? onEventChoice = null)
    {
        for (int i = 0; i < 400; i++)
        {
            if(Session.Pending.Screen==ScreenId.BootyCargoView){Submit(new CancelBootyCargo(),"放棄戰利品");continue;}
            if (Session.Pending.Kind == PendingKind.EventDialog)
            {
                Submit(new AdvanceDialog(), "推進劇情對話");
                continue;
            }
            if (Session.Screen.Dialogs.Count > 0)
            {
                Dismiss("關閉對話");
                continue;
            }
            if (IsOceanCameraResetting())
            {
                SeaStep(1, "等待極光海面相機復位");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 99)
            {
                string txt = Session.Screen.YesNo?.Text ?? "";
                onMonthReport?.Invoke(txt);
                Console.WriteLine($"  [月報 D{Day}+{RemTick}] 金前={Gold:N0} | {txt.Replace('\n', ' ')}");
                Answer(true, "確認月初地方艦隊匯款");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 1523)
            {
                Answer(false, "婉拒支援他國海戰");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 815)
            {
                Answer(false, "婉拒廣場隨機載客請求");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 382)
            {
                Answer(false, "拒絕敵國求和(續打至解散)");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 2878)
            {
                Answer(false, "婉拒公會委託地圖報酬改領現金");
                continue;
            }
            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 376)
            {
                Answer(false, "拒絕他國聯合對抗提案");
                continue;
            }
            if (Session.Pending.Screen == ScreenId.EventChoiceMenu && Session.Pending.MenuOptions != null)
            {
                int pick = onEventChoice?.Invoke(Session.Pending.MenuOptions) ?? Session.Pending.MenuOptions[0].Index;
                Submit(new ChooseMenuItem(pick), $"劇情選項 {pick}");
                continue;
            }
            return;
        }
        throw new InvalidOperationException($"對話清除超過 400 步：{VideoTape.FlowSig(Session)}");
    }

    /// <summary>從標題選擇新遊戲 → 李華梅（3）→ 決定，並推完開場劇情到杭州街道。</summary>
    private readonly HashSet<int> trained = new();
    public void ResearchInit()
    {
        if(Driver.Ops<48) return;
        if(Driver.Ops==48){
            if(Tick!=0||CurrentTown!=54||Gold!=40000)throw new Exception("research start");
            World.Forces[3].TreasuryGold=99990000;
            Console.WriteLine($"RESEARCH D0 {Gold}");
        }
        if(Session.Pending.Screen==ScreenId.OceanSceneView || Session.Pending.Screen==ScreenId.NavalBattleView)return;
        for(int id=0;id<39;id++){
            var p=World.GetPerson(id);
            if(p.ForceId!=3||!trained.Add(id))continue;
            p.SeaExp=p.TradeExp=300000;
            Console.WriteLine($"RESEARCH t={Tick} n={Ops} P{id} level={AbilityRules.CompositeLevel(p)}");
        }
    }
    public void Reach(int area,int target){
        var w=World;
        int start=Ops;uint tick=Tick;
        for(int j=0;w.Forces[3].SeaAreaInfluence[area]<target;j++){
            if(j>120000||Tick!=tick)throw new Exception("influence gate");
            TreatTavern("區域勢力");
        }
        Console.WriteLine($"BOOST area={area} target={target} ops={Ops-start} D{Day}");
    }
    public void StartHuameiFromTitle()
    {
        Phase = "開局";
        Goal = "目標：從標題選擇李華梅開始新遊戲並完成杭州開場劇情";
        Submit(new ChooseMenuItem(1), "標題選「新遊戲」");
        Submit(new ChooseMenuItem(3), "選擇主角「李華梅」");
        Submit(new ChooseMenuItem(0), "確認開局");
        while (!IsInTownIdle())
        {
            if (Session.Pending.Kind == PendingKind.EventDialog)
                Submit(new AdvanceDialog(), "推進杭州開場劇情");
            else if (Session.Screen.Dialogs.Count > 0)
                Dismiss("關閉開場對話");
            else
                throw new InvalidOperationException($"開場出現非預期畫面：{VideoTape.FlowSig(Session)}");
        }
    }

    public bool IsInTownIdle()
    {
        var sc = Session.Screen;
        return sc.Title == null
            && World.Fleets.Length > 0
            && sc.TopScreen == ScreenId.TownSceneView
            && sc.Dialogs.Count == 0
            && sc.Event == null
            && Session.Pending.Kind == PendingKind.Action
            && (sc.TownInfo?.TownId ?? -1) >= 0;
    }

    public void SwapCabinSlots(int slotA, int slotB, string doing)
    {
        if (World.FlagshipCabinPersonIds[slotA] == 236 && World.FlagshipCabinPersonIds[slotB] == 236) return;
        if (World.FlagshipCabinPersonIds[slotA] == 236) (slotA, slotB) = (slotB, slotA);
        Submit(new OpenDeck(), $"{doing}：開甲板");
        ClearDeckEvents();
        Submit(new DeckOp(DeckOpKind.Slot, slotA), $"{doing}：選艙位 {slotA}");
        Submit(new DeckOp(DeckOpKind.Slot, slotB), $"{doing}：換至艙位 {slotB}");
        ClearDialogs();
        // 若 slotB 原本有人，交換後會拿在手上（DeckHeldPersonId != 236）；放回 slotA（若 slotA 不可放則回待命區）
        if (World.DeckHeldPersonId != 236)
        {
            if (Rules.Deck.CheckPlace(World.DeckHeldPersonId, Rules.Deck.RoomTypeOf(slotA)).Ok)
                Submit(new DeckOp(DeckOpKind.Slot, slotA), $"{doing}：被換出者放回槽 {slotA}");
            else
                Submit(new DeckOp(DeckOpKind.Unassigned), $"{doing}：被換出者回待命區");
            ClearDialogs();
        }
        while (Session.Pending.Screen is ScreenId.DeckPersonnelView or ScreenId.DeckView)
        {
            Submit(new DeckOp(DeckOpKind.Leave), $"{doing}：離開甲板");
            ClearDialogs();
        }
    }

    public void ClearDeckEvents()
    {
        for (int i = 0; i < 40; i++)
        {
            ClearDialogs();
            if (Session.Screen.Panel is DeckPanel dp && dp.EventFlashSlot >= 0)
            {
                Submit(new DeckOp(DeckOpKind.EventAdvance), "推進甲板偷懶演出");
                continue;
            }
            break;
        }
    }

    /// <summary>在公會寄送外交文書（menuIdx: 0=宣戰, 3=停戰, 等）。</summary>
    public void SendDiplomacyLetter(int letterMenuIdx, int targetForceId, int count, string purposeLabel)
    {
        string forceName = Rules.Schemes.ForceName(targetForceId);
        void EnsureViceCaptain()
        {
            if (Rules.Crew.FindFlagshipRolePerson(1) != 236) return;
            var cand = Rules.Deck.CompanionPool()
                .FirstOrDefault(p => p != 3 && p != 15 && p != 22 && p != 13 && p != 18 && p != 24 && p != 26 && Rules.Deck.CheckPlace(p, 6).Ok, -1);
            if (cand < 0) cand = 3; // 萬一無他人，暫用華梅
            MainCampaign.SeatOfficer(this, cand, 15, $"{purposeLabel}：復位P{cand}副官");
        }
        EnsureViceCaptain();
        Submit(new EnterFacility(5), $"{purposeLabel}：進公會");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.TownSceneView)
        {
            EnsureViceCaptain();
            Submit(new EnterFacility(5), $"{purposeLabel}：劇情後重進公會");
            ClearDialogs();
        }
        if (Session.Pending.MenuOptions?.Any(m => m.Index == 2 && m.Enabled) != true)
        {
            Submit(new SelectGuildMenu(5), $"{purposeLabel}：暫離公會補副官");
            ClearDialogs();
            EnsureViceCaptain();
            Submit(new EnterFacility(5), $"{purposeLabel}：補副官後重進公會");
            ClearDialogs();
        }
        if (Session.Pending.MenuOptions?.Any(m => m.Index == 2 && m.Enabled) != true)
        {
            Submit(new SelectGuildMenu(5), $"{purposeLabel}：無可發外交文書，離開公會");
            ClearDialogs();
            return;
        }
        Submit(new SelectGuildMenu(2), $"{purposeLabel}：選外交文書");
        ClearDialogs();
        for (int k = 0; k < count; k++)
        {
            if (Session.Pending.Screen == ScreenId.GuildMenu || Session.Pending.MenuOptions?.Any(m => m.Index == letterMenuIdx && m.Enabled) != true) break;
            Submit(new ChooseMenuItem(letterMenuIdx), $"{purposeLabel}：選文書項目 ({k + 1}/{count})");
            ClearDialogs();
            var opt = Session.Pending.MenuOptions?.SingleOrDefault(m => m.Enabled && m.Text.Contains(forceName));
            if (opt == null)
            {
                if (Session.Pending.MenuOptions?.Any(m => m.Index == -1) == true || Session.Pending.Screen != ScreenId.GuildMenu)
                {
                    Submit(new ChooseMenuItem(-1), "取消選外交目標");
                    ClearDialogs();
                }
                break;
            }
            Submit(new ChooseMenuItem(opt.Index), $"{purposeLabel}：指定 {forceName}");
            ClearDialogs();
            if (Session.Pending.Kind != PendingKind.YesNo)
                throw new InvalidOperationException($"預期確認發信 YesNo，實際 {VideoTape.FlowSig(Session)}");
            Answer(true, $"{purposeLabel}：確認寄出第 {k + 1} 封");
            ClearDialogs();
        }
        if (Session.Pending.Screen != ScreenId.GuildMenu && Session.Pending.MenuOptions?.Any(m => m.Index == 6 && m.Enabled) == true)
        {
            Submit(new ChooseMenuItem(6), $"{purposeLabel}：退出文書選單");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.GuildMenu)
        {
            Submit(new SelectGuildMenu(5), $"{purposeLabel}：離開公會");
            ClearDialogs();
        }
    }

    /// <summary>在公會購買指定寶物；若不在櫃檯（被運送委託占用，如 #165/#164/#172/#168）且 allowRequest=true 則自動改從委託清單接下取得。</summary>
    public bool BuyGuildItem(int itemId, string itemName, bool allowRequest = true)
    {
        Submit(new EnterFacility(5), $"取得 {itemName}：進公會");
        ClearDialogs();
        Submit(new SelectGuildMenu(0), $"取得 {itemName}：查買寶物清單");
        ClearDialogs();
        bool onCounter = Session.Screen.ItemSelect?.Items.Any(i => i.ItemId == itemId) == true;
        if (onCounter)
        {
            Submit(new SelectItemSlot(itemId), $"選取 #{itemId} {itemName}");
            ClearDialogs();
            Submit(new ConfirmItemInfo(), $"確認購買 #{itemId} {itemName}");
            ClearDialogs();
            if (Session.Pending.Kind == PendingKind.YesNo)
                Answer(true, $"付款買 #{itemId} {itemName}");
            ClearDialogs();
            if (Session.Pending.Screen == ScreenId.ItemSelectView)
            {
                Submit(new CancelItemSelect(), "離開寶物清單");
                ClearDialogs();
            }
        }
        else
        {
            // 不在櫃檯 → 若 allowRequest=false 則暫緩接委託（避免長期占住公會委託欄卡死哈瓦那 #84 委託 +96k！）
            if (Session.Pending.Screen == ScreenId.ItemSelectView)
            {
                Submit(new CancelItemSelect(), $"{itemName}不在架上");
                ClearDialogs();
            }
            if (!allowRequest)
            {
                if (Session.Pending.Screen == ScreenId.GuildMenu) { Submit(new SelectGuildMenu(5), "離開公會"); ClearDialogs(); }
                return false;
            }
            string realName = Data.Texts.ItemName(itemId);
            Submit(new SelectGuildMenu(3), $"查委託清單找 {realName}");
            ClearDialogs();
            bool got = false;
            if (Session.Pending.Screen == ScreenId.GuildRequestMenu && Session.Pending.MenuOptions != null)
            {
                var opts = Session.Pending.MenuOptions.Where(o => o.Enabled && o.Index >= 0 && !o.Text.Contains("取消") && !o.Text.Contains("離開")).ToList();
                foreach (var opt in opts)
                {
                    Submit(new ChooseMenuItem(opt.Index), $"查看委託 {opt.Index}:{opt.Text}");
                    ClearDialogs();
                    var panel = Session.Screen.Panel as RequestInfoPanel;
                    string desc = panel?.Info.ToString() ?? "";
                    if (!string.IsNullOrEmpty(realName) && desc.Contains(realName))
                    {
                        Submit(new ChooseMenuItem(0), $"決定接受 {realName} 運送委託");
                        ClearDialogs();
                        if (Session.Pending.Kind == PendingKind.YesNo)
                        {
                            Answer(true, $"確認接受 {realName} 委託");
                            ClearDialogs();
                        }
                        got = true;
                        ActiveDeliveryQuestItemId = itemId;
                        Console.WriteLine($"  [公會委託] 透過委託取得 #{itemId} ({realName})");
                        break;
                    }
                    // 不是這件，取消回委託清單
                    if (Session.Pending.Screen == ScreenId.RequestInfoView)
                    {
                        Submit(new ChooseMenuItem(1), "取消此委託視窗");
                        ClearDialogs();
                    }
                }
                if (Session.Pending.Screen == ScreenId.GuildRequestMenu)
                {
                    var cancelOpt = Session.Pending.MenuOptions?.LastOrDefault(o => o.Enabled);
                    Submit(new ChooseMenuItem(cancelOpt?.Index ?? -1), "退出委託清單");
                    ClearDialogs();
                }
            }
            // ★關鍵防呆：種類 7 運送委託取得的道具會被 BlocksBarmaidGift 鎖住（不能送女郎，且會占住委託欄阻擋哈瓦那 #84！）
            //   立刻在同公會中斷委託（Cancel 會把該道具放到本港公會買寶櫃檯並清空委託欄），隨即自櫃檯正常買回！
            if (got && Session.Pending.Screen == ScreenId.GuildMenu
                && Rules.Requests.HasActive && Rules.Requests.Active.Kind == 7 && Rules.Requests.Active.ItemId == itemId)
            {
                long penalty = Rules.Requests.Penalty();
                int basePrice = Data.Texts.Facilities.Items.TryGetValue(itemId, out var spec) ? spec.BasePrice : 0;
                bool isBarmaidGift = itemId is 142 or 136 or 128;
                if (Gold >= penalty + basePrice + (isBarmaidGift ? 500 : 3000))
                {
                    Submit(new SelectGuildMenu(4), $"中斷 #{itemId} 運送委託釋放櫃檯與委託欄");
                    ClearDialogs();
                    if (Session.Pending.Kind == PendingKind.YesNo)
                    {
                        Answer(true, $"付違約金 {penalty} 中斷 #{itemId} 委託");
                        ClearDialogs();
                    }
                    if (!Rules.Requests.HasActive && Session.Pending.Screen == ScreenId.GuildMenu)
                    {
                        ActiveDeliveryQuestItemId = -1;
                        Submit(new SelectGuildMenu(0), $"中斷後從櫃檯正式購買 #{itemId} {itemName}");
                        ClearDialogs();
                        if (Session.Screen.ItemSelect?.Items.Any(i => i.ItemId == itemId) == true)
                        {
                            Submit(new SelectItemSlot(itemId), $"選購 #{itemId} {itemName}");
                            ClearDialogs();
                            Submit(new ConfirmItemInfo(), $"確認購買 #{itemId} {itemName}");
                            ClearDialogs();
                            if (Session.Pending.Kind == PendingKind.YesNo) { Answer(true, $"付款買 #{itemId} {itemName}"); ClearDialogs(); }
                            Console.WriteLine($"  [公會委託] 已中斷並正式買回 #{itemId} ({realName})，解除送禮保護並釋放委託欄！");
                        }
                        if (Session.Pending.Screen == ScreenId.ItemSelectView)
                        {
                            Submit(new CancelItemSelect(), "離開寶物清單");
                            ClearDialogs();
                        }
                    }
                }
            }
            if (!got && (World.Items[itemId].Flags & DeckRules.PlayerHeldFlag) == 0)
                throw new InvalidOperationException($"公會架上與委託皆未找到 #{itemId} ({realName})");
        }
        if (Session.Pending.Screen == ScreenId.GuildMenu)
        {
            Submit(new SelectGuildMenu(5), "離開公會");
            ClearDialogs();
        }
        return (World.Items[itemId].Flags & DeckRules.PlayerHeldFlag) != 0;
    }

    /// <summary>在公會出售指定寶物。</summary>
    public void SellGuildItem(int itemId, string itemName)
    {
        Submit(new EnterFacility(5), $"賣 {itemName}：進公會");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.TownSceneView) { Submit(new EnterFacility(5), $"賣 {itemName}：再進公會"); ClearDialogs(); }
        Submit(new SelectGuildMenu(1), $"賣 {itemName}：選賣寶物");
        ClearDialogs();
        if (Session.Screen.ItemSelect?.Items.Any(i => i.ItemId == itemId) == true)
        {
            Submit(new SelectItemSlot(itemId), $"選取賣出 #{itemId} {itemName}");
            ClearDialogs();
            if (Session.Pending.Kind == PendingKind.YesNo)
                Answer(true, $"確認賣出 #{itemId} {itemName}");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.ItemSelectView)
        {
            Submit(new CancelItemSelect(), "離開寶物清單");
            ClearDialogs();
        }
        Submit(new SelectGuildMenu(5), "離開公會");
        ClearDialogs();
    }

    /// <summary>進碼頭（可選是否自動補給）並手動出港。</summary>
    public void DepartManual(bool acceptAutoSupply = true, string doing = "出港")
    {
        if (AutoRepairBeforeDepart && IsInTownIdle() && Rules.Town.IsFacilityOpen(CurrentTown, 2) && Gold > 5000
            && Bot.PlayerShips.Any(s => s.Durability < s.MaxDurability * 92 / 100))
        {
            Submit(new EnterFacility(2), $"{doing}：出港前0天自動修船");
            ClearDialogs();
            while (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 947)
            {
                Answer(true, $"{doing}：同意0天修船");
                ClearDialogs();
            }
            if (Session.Pending.Screen == ScreenId.ShipyardMenu)
            {
                Submit(new SelectShipyardMenu(5), $"{doing}：修船完離造船廠");
                ClearDialogs();
            }
        }
        if (AutoRepairBeforeDepart && IsInTownIdle() && Rules.Town.IsFacilityOpen(CurrentTown, 4) && Gold > 2000)
        {
            var ships = Bot.PlayerShips.ToList();
            int totalReq = ships.Sum(s => Rules.Ships.RequiredCrew(s));
            int totalCur = ships.Sum(s => s.SailorCount);
            if (totalCur < totalReq + 4 || ships.Any(s => s.SailorCount < Rules.Ships.RequiredCrew(s)))
            {
                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");
                ClearDialogs();
                if (Session.Pending.Screen == ScreenId.TavernMenu)
                {
                    Submit(new SelectTavernMenu(2), "募水手補最低需求");
                    ClearDialogs();
                    for (int d = 0; d < 6 && Session.Pending.Kind == PendingKind.YesNo; d++)
                    {
                        bool cont = d < 4 && (d == 0 || (totalCur + Rules.Tavern.LastRecruited < totalReq + 12));
                        Answer(cont, cont ? "續募水手" : "足夠停募");
                        ClearDialogs();
                        if (!cont) break;
                    }
                    while (Session.Pending.Kind == PendingKind.YesNo) { Answer(false, "停募水手"); ClearDialogs(); }
                    if (Session.Pending.Screen == ScreenId.CrewAllocView)
                    {
                        int avail = Session.Screen.CrewAlloc!.Target;
                        int rem = avail;
                        for (int k = ships.Count - 1; k >= 0; k--) Submit(new AdjustCrewAlloc(k, 0), $"歸零船{k}");
                        for (int k = 0; k < ships.Count; k++)
                        {
                            int req = Rules.Ships.RequiredCrew(ships[k]);
                            int cap = Rules.Ships.MaxCrewCapacity(ships[k]);
                            int want = k == 0 ? Math.Min(cap, Math.Max(req + 10, 40)) : Math.Min(cap, Math.Max(req, 10));
                            int put = Math.Min(rem, want);
                            Submit(new AdjustCrewAlloc(k, put), $"補水手船{k}={put}");
                            rem -= put;
                        }
                        Submit(new ConfirmCrewAlloc(), "確認補員");
                        ClearDialogs();
                        while (Session.Pending.Kind == PendingKind.YesNo) { Answer(true, "解僱多餘水手"); ClearDialogs(); }
                    }
                    if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離酒館"); ClearDialogs(); }
                }
            }
        }
        Submit(new EnterFacility(3), $"{doing}：進碼頭");
        ClearDialogs();
        while (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            bool ans = Session.Pending.MsgId is 961 or 962 ? false : acceptAutoSupply;
            Answer(ans, ans ? $"{doing}：確認碼頭自動補給(q{Session.Pending.MsgId})" : $"{doing}：略過(q{Session.Pending.MsgId})");
            ClearDialogs();
        }
        Submit(new SelectPierMenu(0), $"{doing}：選「出航」");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.PierMenu)
        {
            // 若「出航」被拒而留在 PierMenu（例如某船水手為 0 或需手動分配/補給）：先手動補給並補水手再重試！
            Submit(new SelectPierMenu(3), $"{doing}：出航被拒暫離碼頭檢修水手");
            ClearDialogs();
            if (IsInTownIdle() && Rules.Town.IsFacilityOpen(CurrentTown, 4) && Gold > 500)
            {
                var ships2 = Bot.PlayerShips.ToList();
                Submit(new EnterFacility(4), $"{doing}：補救募水手進酒館");
                ClearDialogs();
                if (Session.Pending.Screen == ScreenId.TavernMenu)
                {
                    Submit(new SelectTavernMenu(2), "補救募水手");
                    ClearDialogs();
                    for (int d = 0; d < 4 && Session.Pending.Kind == PendingKind.YesNo; d++)
                    {
                        Answer(d < 2, d < 2 ? "續募水手" : "停募");
                        ClearDialogs();
                    }
                    while (Session.Pending.Kind == PendingKind.YesNo) { Answer(false, "停募"); ClearDialogs(); }
                    if (Session.Pending.Screen == ScreenId.CrewAllocView)
                    {
                        int avail = Session.Screen.CrewAlloc!.Target;
                        int rem = avail;
                        for (int k = ships2.Count - 1; k >= 0; k--) Submit(new AdjustCrewAlloc(k, 0), $"歸零船{k}");
                        var alloc = new int[ships2.Count];
                        for (int k = 0; k < ships2.Count && rem > 0; k++) { alloc[k] = 1; rem--; }
                        for (int k = 0; k < ships2.Count && rem > 0; k++)
                        {
                            int req = Rules.Ships.RequiredCrew(ships2[k]);
                            int add = Math.Min(rem, Math.Max(0, req - alloc[k]));
                            alloc[k] += add; rem -= add;
                        }
                        for (int k = 0; k < ships2.Count && rem > 0; k++)
                        {
                            int cap = Rules.Ships.MaxCrewCapacity(ships2[k]);
                            int add = Math.Min(rem, Math.Max(0, cap - alloc[k]));
                            alloc[k] += add; rem -= add;
                        }
                        for (int k = 0; k < ships2.Count; k++) Submit(new AdjustCrewAlloc(k, alloc[k]), $"補救配員船{k}={alloc[k]}");
                        Submit(new ConfirmCrewAlloc(), "確認補救配員");
                        ClearDialogs();
                        while (Session.Pending.Kind == PendingKind.YesNo) { Answer(true, "解僱餘員"); ClearDialogs(); }
                    }
                    if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離酒館"); ClearDialogs(); }
                }
            }
            Submit(new EnterFacility(3), $"{doing}：重進碼頭");
            ClearDialogs();
            while (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
            {
                bool ans = Session.Pending.MsgId is not (961 or 962);
                Answer(ans, ans ? $"{doing}：補救補給" : $"{doing}：略過");
                ClearDialogs();
            }
            Submit(new SelectPierMenu(0), $"{doing}：重選「出航」");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.DepartMenu)
        {
            Submit(new SelectDepartMenu(0), $"{doing}：選「手動航行」");
            ClearDialogs();
        }
    }

    /// <summary>進碼頭純補給後退回街道。</summary>
    public void SupplyAtPier(string doing = "碼頭補給")
    {

        if (AutoRepairBeforeDepart && IsInTownIdle() && Rules.Town.IsFacilityOpen(CurrentTown, 4) && Gold > 2000)
        {
            var ships = Bot.PlayerShips.ToList();
            int totalReq = ships.Sum(s => Rules.Ships.RequiredCrew(s));
            int totalCur = ships.Sum(s => s.SailorCount);
            if (totalCur < totalReq + 4 || ships.Any(s => s.SailorCount < Rules.Ships.RequiredCrew(s)))
            {
                Submit(new EnterFacility(4), $"{doing}：補齊最低水手({totalCur}/{totalReq})進酒館");
                ClearDialogs();
                if (Session.Pending.Screen == ScreenId.TavernMenu)
                {
                    Submit(new SelectTavernMenu(2), "募水手補最低需求");
                    ClearDialogs();
                    for (int d = 0; d < 6 && Session.Pending.Kind == PendingKind.YesNo; d++)
                    {
                        bool cont = d < 4 && (d == 0 || (totalCur + Rules.Tavern.LastRecruited < totalReq + 12));
                        Answer(cont, cont ? "續募水手" : "足夠停募");
                        ClearDialogs();
                        if (!cont) break;
                    }
                    while (Session.Pending.Kind == PendingKind.YesNo) { Answer(false, "停募水手"); ClearDialogs(); }
                    if (Session.Pending.Screen == ScreenId.CrewAllocView)
                    {
                        int avail = Session.Screen.CrewAlloc!.Target;
                        int rem = avail;
                        for (int k = ships.Count - 1; k >= 0; k--) Submit(new AdjustCrewAlloc(k, 0), $"歸零船{k}");
                        for (int k = 0; k < ships.Count; k++)
                        {
                            int req = Rules.Ships.RequiredCrew(ships[k]);
                            int cap = Rules.Ships.MaxCrewCapacity(ships[k]);
                            int want = k == 0 ? Math.Min(cap, Math.Max(req + 10, 40)) : Math.Min(cap, Math.Max(req, 10));
                            int put = Math.Min(rem, want);
                            Submit(new AdjustCrewAlloc(k, put), $"補水手船{k}={put}");
                            rem -= put;
                        }
                        Submit(new ConfirmCrewAlloc(), "確認補員");
                        ClearDialogs();
                        while (Session.Pending.Kind == PendingKind.YesNo) { Answer(true, "解僱多餘水手"); ClearDialogs(); }
                    }
                    if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離酒館"); ClearDialogs(); }
                }
            }
        }
        Submit(new EnterFacility(3), $"{doing}：進碼頭");
        ClearDialogs();
        while (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId is 54 or 958 or 951 or 957 or 961 or 962)
        {
            bool ans = Session.Pending.MsgId is not (961 or 962);
            Answer(ans, ans ? $"{doing}：同意自動補給(q{Session.Pending.MsgId})" : $"{doing}：略過(q{Session.Pending.MsgId})");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.PierMenu)
        {
            Submit(new SelectPierMenu(3), $"{doing}：離開碼頭");
            ClearDialogs();
        }
    }

    /// <summary>住宿一晚（設施 8＝旅館）。</summary>
    public void RestAtInn(string doing = "住宿")
    {

        Submit(new EnterFacility(8), $"{doing}：進旅館");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.InnMenu)
        {
            Submit(new SelectInnMenu(0), $"{doing}：選住宿");
            ClearDialogs();
            if (Session.Pending.Screen == ScreenId.InnDaysMenu)
            {
                Submit(new SelectInnDaysMenu(0), $"{doing}：住 1 晚");
                ClearDialogs();
            }
            if (Session.Pending.Kind == PendingKind.YesNo)
            {
                Answer(true, $"{doing}：確認住宿");
                ClearDialogs();
            }
            if (Session.Pending.Screen == ScreenId.InnMenu)
            {
                Submit(new LeaveFacility(), $"{doing}：離開旅館");
                ClearDialogs();
            }
        }
    }

    /// <summary>進入任一設施觸發事件並自動退回街道。</summary>
    public void VisitFacilityForEvent(int facilityId, string doing, Func<IReadOnlyList<MenuChoice>, int>? onEventChoice = null)
    {
        Submit(new EnterFacility(facilityId), doing);
        ClearDialogs(onEventChoice: onEventChoice);
        while (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId is 54 or 958 or 951 or 957 or 947 or 961 or 962)
        {
            bool ans = Session.Pending.MsgId is not (961 or 962);
            Answer(ans, $"{doing}：設施詢問(q{Session.Pending.MsgId})");
            ClearDialogs(onEventChoice: onEventChoice);
        }
        if (Session.Pending.Screen is ScreenId.PierMenu)
        {
            Submit(new SelectPierMenu(3), $"{doing}：離開碼頭");
            ClearDialogs(onEventChoice: onEventChoice);
        }
        else if (Session.Pending.Screen is ScreenId.TradeMenu)
        {
            Submit(new SelectTradeMenu(3), $"{doing}：離開交易所");
            ClearDialogs(onEventChoice: onEventChoice);
        }
        else if (Session.Pending.Screen is ScreenId.GuildMenu or ScreenId.TavernMenu or ScreenId.InnMenu or ScreenId.PalaceMenu or ScreenId.PlazaMenu)
        {
            Submit(new LeaveFacility(), $"{doing}：離開設施");
            ClearDialogs(onEventChoice: onEventChoice);
        }
        else if (Session.Pending.Screen == ScreenId.ShipyardMenu)
        {
            Submit(new SelectShipyardMenu(5), $"{doing}：離開造船廠");
            ClearDialogs(onEventChoice: onEventChoice);
        }
    }

    /// <summary>在王宮(6)或總督府(7)簽約（每次最多 20 點）。</summary>
    public int SignContract(int qty, string doing = "簽約")
    {
        int fac = Rules.Town.IsFacilityOpen(CurrentTown, 6) ? 6 : 7;
        Submit(new EnterFacility(fac), $"{doing}：進王宮/總督府");
        ClearDialogs();
        Submit(new ChooseMenuItem(0), $"{doing}：選簽約");
        ClearDialogs();
        int step = Session.Pending.Step;
        int maxBags = step > 0 ? Math.Min(qty, Session.Pending.MaxAmount / step) : 0;
        if (maxBags <= 0) throw new InvalidOperationException($"{doing} 無法簽約：step={step} max={Session.Pending.MaxAmount} gold={Gold}");
        Submit(new CommercialInvest(step * maxBags), $"{doing} {maxBags} 股（單價 {step}）");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.PalaceMenu)
        {
            Submit(new LeaveFacility(), $"{doing}：離開王宮/總督府");
            ClearDialogs();
        }
        return maxBags;
    }

    /// <summary>在交易所(1)商業投資（一次最多 20 點，自動分次投完）。</summary>
    public int InvestCommercial(int totalBags, string doing = "商業投資")
    {
        int done = 0;
        while (done < totalBags)
        {
            int want = Math.Min(20, totalBags - done);
            Submit(new EnterFacility(1), $"{doing}：進交易所");
            ClearDialogs();
            Submit(new SelectTradeMenu(1), $"{doing}：選商業投資");
            ClearDialogs();
            int step = Session.Pending.Step;
            int maxBags = step > 0 ? Math.Min(want, Session.Pending.MaxAmount / step) : 0;
            if (maxBags <= 0)
            {
                if (Session.Pending.Screen == ScreenId.TradeMenu) { Submit(new SelectTradeMenu(3), "離開交易所"); ClearDialogs(); }
                break;
            }
            Submit(new CommercialInvest(step * maxBags), $"{doing} {maxBags} 點（單價 {step}）");
            ClearDialogs();
            if (Session.Pending.Screen == ScreenId.TradeMenu)
            {
                Submit(new SelectTradeMenu(3), $"{doing}：離開交易所");
                ClearDialogs();
            }
            done += maxBags;
        }
        return done;
    }

    /// <summary>在王宮(6)或總督府(7)軍事投資（一次最多 20 點，自動分次投完）。</summary>
    public int InvestMilitary(int totalBags, string doing = "軍事投資")
    {
        int fac = Rules.Town.IsFacilityOpen(CurrentTown, 6) ? 6 : 7;
        int done = 0;
        while (done < totalBags)
        {
            int want = Math.Min(20, totalBags - done);
            Submit(new EnterFacility(fac), $"{doing}：進王宮/總督府");
            ClearDialogs();
            Submit(new ChooseMenuItem(1), $"{doing}：選軍事投資");
            ClearDialogs();
            int step = Session.Pending.Step;
            int maxBags = step > 0 ? Math.Min(want, Session.Pending.MaxAmount / step) : 0;
            if (maxBags <= 0)
            {
                if (Session.Pending.Screen == ScreenId.PalaceMenu) { Submit(new LeaveFacility(), "離開王宮/總督府"); ClearDialogs(); }
                break;
            }
            Submit(new CommercialInvest(step * maxBags), $"{doing} {maxBags} 點（單價 {step}）");
            ClearDialogs();
            if (Session.Pending.Screen == ScreenId.PalaceMenu)
            {
                Submit(new LeaveFacility(), $"{doing}：離開王宮/總督府");
                ClearDialogs();
            }
            done += maxBags;
        }
        return done;
    }

    /// <summary>在酒館喝酒認識女郎（menu 0）。</summary>
    public void DrinkInTavern(string doing = "酒館喝酒")
    {
        Submit(new EnterFacility(4), $"{doing}：進酒館");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.TavernMenu)
        {
            Submit(new SelectTavernMenu(0), $"{doing}：點酒認識女郎");
            ClearDialogs();
            while (Session.Pending.Kind == PendingKind.YesNo)
            {
                // q991 是問要不要送禮給女郎；純喝酒認識時選否，其他（付酒錢）選是
                bool yes = Session.Pending.MsgId != 991;
                Answer(yes, yes ? $"{doing}：確認付酒錢" : $"{doing}：本次先不送禮");
                ClearDialogs();
            }
            if (Session.Pending.Screen == ScreenId.TavernMenu)
            {
                Submit(new LeaveFacility(), $"{doing}：離開酒館");
                ClearDialogs();
            }
        }
    }

    /// <summary>在酒館請全場喝酒（menu 1，打聽寶物傳聞或認識勢力）。</summary>
    public void TreatTavern(string doing = "酒館請全場")
    {
        Submit(new EnterFacility(4), $"{doing}：進酒館");
        ClearDialogs();
        if (Session.Pending.Screen == ScreenId.TavernMenu)
        {
            Submit(new SelectTavernMenu(1), $"{doing}：選請全場喝酒");
            ClearDialogs();
            while (Session.Pending.Kind == PendingKind.YesNo)
            {
                Answer(true, $"{doing}：確認請全場(q{Session.Pending.MsgId})");
                ClearDialogs();
            }
            if (Session.Pending.Screen == ScreenId.TavernMenu)
            {
                Submit(new LeaveFacility(), $"{doing}：離開酒館");
                ClearDialogs();
            }
        }
    }

    /// <summary>透過「資訊→海員」替指定同伴裝備寶物（自動挑選空槽 0武器/1防具/2..4裝備品）。</summary>
    public void EquipItemOnPerson(int personId, int itemId, string doing)
    {
        var p = World.GetPerson(personId);
        if (p.EquippedItems.Any(x => x == itemId)) return;
        int cat = Data.Texts.Facilities.Items.TryGetValue(itemId, out var spec) ? spec.CategoryId : 4;
        int slot = cat == 2 ? 0 : cat == 3 ? 1 : Array.FindIndex(p.EquippedItems, 2, x => x == Uw4Constants.NO_ITEM);
        if (slot < 0) throw new InvalidOperationException($"{doing}：P{personId} 沒有空裝備槽可裝 #{itemId}");

        Submit(new OpenInfo(), $"{doing}：開資訊");
        ClearDialogs();
        Submit(new ChooseMenuItem(0), $"{doing}：選海員");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Pick, personId), $"{doing}：選 P{personId}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.EquipSlot, slot), $"{doing}：點裝備格 {slot}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Pick, itemId), $"{doing}：選取 #{itemId}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Close), $"{doing}：關詳情觸發裝備確認");
        ClearDialogs();
        if (Session.Pending.Kind == PendingKind.YesNo)
        {
            Answer(true, $"{doing}：確認裝備 #{itemId}");
            ClearDialogs();
        }
        Submit(new PanelOp(PanelOpKind.Close), $"{doing}：離開海員一覽");
        ClearDialogs();
        Submit(new ChooseMenuItem(7), $"{doing}：離開資訊選單");
        ClearDialogs();
    }

    /// <summary>透過「資訊→海員」從指定同伴身上卸下寶物。</summary>
    public void UnequipItemFromPerson(int personId, int itemId, string doing)
    {
        var p = World.GetPerson(personId);
        int slot = Array.FindIndex(p.EquippedItems, x => x == itemId);
        if (slot < 0) return;

        Submit(new OpenInfo(), $"{doing}：開資訊");
        ClearDialogs();
        Submit(new ChooseMenuItem(0), $"{doing}：選海員");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Pick, personId), $"{doing}：選 P{personId}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.EquipSlot, slot), $"{doing}：點已裝格 {slot}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Unequip), $"{doing}：卸下 #{itemId}");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Close), $"{doing}：關詳情");
        ClearDialogs();
        Submit(new PanelOp(PanelOpKind.Close), $"{doing}：離開海員一覽");
        ClearDialogs();
        Submit(new ChooseMenuItem(7), $"{doing}：離開資訊選單");
        ClearDialogs();
    }

    /// <summary>在造船廠把旗艦（槽 0）的指定唯一艙位改裝成目標房型（例如把槽 12 改為參謀室 19）。</summary>
    public void RemodelFlagshipCabin(int cabinSlot, int targetRoomType, string doing)
    {
        var flag = World.Ships[Bot.PlayerFleet.ShipInstanceIds[0]];
        if (flag.RoomTypes[cabinSlot] == targetRoomType) return;

        Submit(new EnterFacility(2), $"{doing}：進造船廠");
        ClearDialogs();
        if (Session.Pending.Kind == PendingKind.YesNo)
        {
            Answer(true, $"{doing}：處理進廠自動修理(q{Session.Pending.MsgId})");
            ClearDialogs();
        }
        Submit(new SelectShipyardMenu(3), $"{doing}：選改造");
        ClearDialogs();
        Submit(new SelectShipSlot(0), $"{doing}：選旗艦");
        ClearDialogs();
        for (int tries = 0; tries < 15 && Session.Screen.Remodel!.Rooms[cabinSlot] != targetRoomType; tries++)
        {
            Submit(new RemodelAction(cabinSlot), $"{doing}：輪替槽 {cabinSlot}");
        }
        if (Session.Screen.Remodel!.Rooms[cabinSlot] != targetRoomType)
            throw new InvalidOperationException($"{doing}：無法將槽 {cabinSlot} 輪替至房型 {targetRoomType}（目前 {Session.Screen.Remodel.Rooms[cabinSlot]}）");
        Submit(new ConfirmRemodel(), $"{doing}：確認改造");
        ClearDialogs();
        if (Session.Pending.Kind == PendingKind.YesNo)
        {
            Answer(true, $"{doing}：確認付費／施工");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.DeckRemodelView)
        {
            Submit(new CancelRemodel(), $"{doing}：取消未變動改造");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.ShipSelectView)
        {
            Submit(new SelectShipSlot(-1), $"{doing}：退出改造選單");
            ClearDialogs();
        }
        if (Session.Pending.Screen == ScreenId.ShipyardMenu)
        {
            Submit(new SelectShipyardMenu(5), $"{doing}：離開造船廠");
            ClearDialogs();
        }
    }

    /// <summary>在酒館發送「壞話」(kind=8) 給目標勢力的目標港（要求旗艦參謀室有人；每封過 1 天扣 1,000 金）。</summary>
    public int SendTavernBadmouth(int targetForceId, int targetTownId, int count, string doing)
    {
        int sent = 0;
        string forceName = Rules.Schemes.ForceName(targetForceId);
        string townName = World.TownStatics[targetTownId].Name;
        for (int k = 0; k < count; k++)
        {
            if (Rules.Schemes.FreePlayerSlot() < 0) break;
            Submit(new EnterFacility(4), $"{doing}：進酒館({k + 1}/{count})");
            ClearDialogs();
            if (Session.Pending.Screen != ScreenId.TavernMenu) break;
            if (Session.Pending.MenuOptions?.Any(m => m.Index == 3 && m.Enabled) != true)
            {
                Submit(new LeaveFacility(), $"{doing}：無計畫選項離開酒館");
                ClearDialogs();
                break;
            }
            Submit(new SelectTavernMenu(3), $"{doing}：選確定計劃");
            ClearDialogs();
            if (Session.Pending.Screen != ScreenId.PlanMenu)
            {
                if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離開酒館"); ClearDialogs(); }
                break;
            }
            if (Session.Pending.MenuOptions?.Any(m => m.Index == 8 && m.Enabled) != true)
            {
                if (Session.Pending.MenuOptions?.Any(m => m.Index == 10 && m.Enabled) == true)
                {
                    Submit(new ChooseMenuItem(10), $"{doing}：無說壞話選項離開計畫");
                    ClearDialogs();
                }
                if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離開酒館"); ClearDialogs(); }
                break;
            }
            Submit(new ChooseMenuItem(8), $"{doing}：選說壞話");
            ClearDialogs();
            var fOpt = Session.Pending.MenuOptions?.FirstOrDefault(m => m.Enabled && m.Text.Contains(forceName));
            if (fOpt == null)
            {
                Submit(new ChooseMenuItem(-1), "取消選勢力"); ClearDialogs();
                if (Session.Pending.Screen == ScreenId.PlanMenu) { Submit(new ChooseMenuItem(10), "取消計畫"); ClearDialogs(); }
                if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離開酒館"); ClearDialogs(); }
                break;
            }
            Submit(new ChooseMenuItem(fOpt.Index), $"{doing}：目標勢力 {forceName}");
            ClearDialogs();
            var tOpt = Session.Pending.MenuOptions?.FirstOrDefault(m => m.Enabled && m.Text.Contains(townName));
            if (tOpt == null)
            {
                Submit(new ChooseMenuItem(-1), "取消選港"); ClearDialogs();
                if (Session.Pending.Screen == ScreenId.SelectForceView) { Submit(new ChooseMenuItem(-1), "取消選勢力"); ClearDialogs(); }
                if (Session.Pending.Screen == ScreenId.PlanMenu) { Submit(new ChooseMenuItem(10), "取消計畫"); ClearDialogs(); }
                if (Session.Pending.Screen == ScreenId.TavernMenu) { Submit(new LeaveFacility(), "離開酒館"); ClearDialogs(); }
                break;
            }
            Submit(new ChooseMenuItem(tOpt.Index), $"{doing}：目標港 {townName}");
            ClearDialogs();
            if (Session.Pending.Kind == PendingKind.YesNo)
            {
                Answer(true, $"{doing}：確認發出壞話 ({k + 1}/{count})");
                ClearDialogs();
                sent++;
            }
            if (Session.Pending.Screen == ScreenId.TavernMenu)
            {
                Submit(new LeaveFacility(), $"{doing}：離開酒館");
                ClearDialogs();
            }
        }
        return sent;
    }

    /// <summary>寫出 tape end 並可同時產生 a_compliance.csv 與 a_steps.md。</summary>
    public (string RuleSig, string FlowSig) Finish(string stopReason, string? complianceCsvPath = null, string? stepsMdPath = null)
    {
        string rs = VideoTape.RuleSig(Session);
        string fs = VideoTape.FlowSig(Session);
        _writer?.End(new TapeEnd
        {
            Stop = stopReason,
            Ops = Driver.Ops,
            Days = Tick / 48,
            RuleSig = rs,
            FlowSig = fs,
        });
        if (!string.IsNullOrEmpty(complianceCsvPath)) WriteComplianceCsv(complianceCsvPath);
        if (!string.IsNullOrEmpty(stepsMdPath)) WriteStepsMd(stepsMdPath);
        return (rs, fs);
    }

    public void WriteComplianceCsv(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var sb = new StringBuilder();
        sb.AppendLine("action,purpose_id,purpose,first_op,last_op,count,op_ids");
        var groups = _zeroTickEntries
            .GroupBy(e => (e.Action, e.PurposeId))
            .OrderBy(g => g.Min(x => x.OpId));
        foreach (var g in groups)
        {
            var ids = g.Select(x => x.OpId).OrderBy(x => x).ToList();
            string purpose = g.First().Purpose.Replace("\"", "\"\"");
            sb.AppendLine($"{g.Key.Action},{g.Key.PurposeId},\"{purpose}\",{ids[0]},{ids[^1]},{ids.Count},\"{string.Join(' ', ids)}\"");
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    public void WriteStepsMd(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var sb = new StringBuilder();
        sb.AppendLine("# 李華梅 A 版操作表（由 gem01 正式帶自動產生）");
        sb.AppendLine();
        sb.AppendLine("| 步號區間 | 天+刻 | 階段 | 操作摘要 | 結束金錢 |");
        sb.AppendLine("|---|---|---|---|---:|");

        int i = 0;
        while (i < _recorded.Count)
        {
            var r = _recorded[i];
            int startIdx = i;
            // 合併連續海上操作或連續對話翻頁
            if (r.Act is "SailStep" or "SteerWheel" or "SteerRudder" or "TurnSail" or "HoldControls" or "ToggleHalfSail" || r.K == "c")
            {
                while (i + 1 < _recorded.Count && (_recorded[i + 1].Act is "SailStep" or "SteerWheel" or "SteerRudder" or "TurnSail" or "HoldControls" or "ToggleHalfSail" || _recorded[i + 1].K == "c") && _recorded[i + 1].Phase == r.Phase)
                    i++;
                var last = _recorded[i];
                uint dt = last.Tick - r.Tick;
                sb.AppendLine($"| n{r.N}–{last.N} | D{r.Tick / 48}+{r.Tick % 48}→D{last.Tick / 48}+{last.Tick % 48} | {r.Phase} | 手動航行（共 {dt} 刻，{i - startIdx + 1} 筆控制） | {last.Gold:N0} |");
            }
            else if (r.Act == "AdvanceDialog" || r.K == "d")
            {
                while (i + 1 < _recorded.Count && (_recorded[i + 1].Act == "AdvanceDialog" || _recorded[i + 1].K == "d") && _recorded[i + 1].Phase == r.Phase)
                    i++;
                var last = _recorded[i];
                sb.AppendLine($"| n{r.N}–{last.N} | D{last.Tick / 48}+{last.Tick % 48} | {r.Phase} | 推進／關閉對話（{i - startIdx + 1} 次） | {last.Gold:N0} |");
            }
            else
            {
                string actDesc = r.K == "y" ? $"回答 {(r.Yes == true ? "是" : "否")}" : $"{r.Act}";
                sb.AppendLine($"| n{r.N} | D{r.Tick / 48}+{r.Tick % 48} | {r.Phase} | {r.Doing}（`{actDesc}`） | {r.Gold:N0} |");
            }
            i++;
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    public static void GzipFile(string srcPath, string gzPath)
    {
        using var src = File.OpenRead(srcPath);
        using var dst = File.Create(gzPath);
        using var gz = new GZipStream(dst, CompressionLevel.Optimal);
        src.CopyTo(gz);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _writer?.Dispose();
            _disposed = true;
        }
    }
}
