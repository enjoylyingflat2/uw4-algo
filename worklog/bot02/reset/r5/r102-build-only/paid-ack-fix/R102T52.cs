using System.Runtime.CompilerServices;
using Uw4.Core.Dialogue;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;

namespace Gem01Runner;

// Isolated R102 short-probe. No forecast, no changed port order, no roster repair.
internal static class R102T52
{
    internal static readonly bool Enabled = Environment.GetEnvironmentVariable("BOT02_R102_T52") == "1";
    internal const string Core = "f65a9713691fa784f2ab7332ec59044dd190a08a";
    private const uint AnchorTick = 44548, Deadline = 46211;
    private const int AnchorOp = 13990308;
    private const string ForceName = "庫恩商會", TownName = "雅加達";

    private sealed class Probe
    {
        internal bool Armed, Released;
        internal int Paid, PairStage, NamedNotices, NamedSuccess, NamedFailure;
        internal long Seq = -1, NoticeSeq = -1;
    }
    private static readonly ConditionalWeakTable<TapeSession, Probe> States = new();
    internal static bool Active(TapeSession ts)
        => Enabled && States.TryGetValue(ts, out var p) && p.Armed;

    private static InvalidOperationException Halt(TapeSession ts, string reason)
    {
        Console.WriteLine($"[R102-STOP] {reason} t={ts.Tick} n={ts.Ops} T{ts.CurrentTown} " +
            $"screen={ts.Session.Pending.Screen} q={ts.Session.Pending.MsgId} " +
            $"{SettlementSummary(States.TryGetValue(ts,out var p) ? p : null)} 未完賽");
        return new InvalidOperationException($"R102 {reason}");
    }

    private static bool Named(string? s) => s is not null &&
        s.Contains(ForceName, StringComparison.Ordinal) && s.Contains(TownName, StringComparison.Ordinal) &&
        s.Contains("壞話", StringComparison.Ordinal);

    private static string SettlementSummary(Probe? p)
    {
        int notices = p?.NamedNotices ?? 0, success = p?.NamedSuccess ?? 0, failure = p?.NamedFailure ?? 0;
        return $"namedNotices={notices} namedSuccess={success} namedFailure={failure} " +
               $"namedUnpaired={notices-success-failure} namedOutcome={(success+failure==0 ? "unknown" : "observed")} " +
               "letterIdentity=unattributed publicShareDelta=unobserved";
    }

    // Drain only visible stock notes specific to this menu stage. No generic answer/dismiss sweep.
    private static int Notes(TapeSession ts, Func<int, bool> allow)
    {
        int n = 0;
        for (int i = 0; i < 16; i++)
        {
            var sc = ts.Session.Screen;
            var line = sc.DialogQueue.FirstOrDefault();
            if (line is null || line.Kind == DialogKind.YesNo) return n;
            if (ts.Session.Pending.Kind == PendingKind.EventDialog || sc.Event is not null ||
                line.Kind != DialogKind.Say || line.MsgId is not int q)
                throw Halt(ts, "unexpected scene or dialog; no additional input");
            if (OriginalDialogueTables.TavernFull.Contains(q))
                throw Halt(ts, $"native TavernFull q{q}; no slot, no resting");
            if (!allow(q))
                throw Halt(ts, $"unrecognized native note q{q}; no additional input");
            n++;
            if (sc.AwaitsAdvance) ts.Submit(new AdvanceDialog(), $"R102 normal note q{q}");
            else ts.Dismiss($"R102 normal note q{q}");
        }
        throw Halt(ts, "public note bound");
    }

    private static int Row(TapeSession ts, ScreenId screen, Func<MenuChoice, bool> match, string label)
    {
        if (ts.Session.Pending.Screen != screen || ts.Session.Screen.Event is not null ||
            ts.Session.Screen.YesNo is not null || ts.Session.Pending.MenuOptions is not { } options)
            throw Halt(ts, $"missing visible {label} screen {screen}");
        var rows = options.Where(x => x.Enabled && match(x)).ToArray();
        if (rows.Length != 1) throw Halt(ts, $"missing or ambiguous visible {label}");
        return rows[0].Index;
    }

    private static void NamedPanel(TapeSession ts, int row, int id, bool towns)
    {
        if (ts.Session.Screen.Panel is not SelectListPanel p || p.Towns != towns ||
            row < 0 || row >= p.Ids.Count || p.Ids[row] != id)
            throw Halt(ts, $"visible list row not target ID {id}");
    }

    internal static void AfterT52Clear(TapeSession ts)
    {
        if (!Enabled) return;
        if (ts.Tick != AnchorTick || ts.Ops != AnchorOp || ts.CurrentTown != 52 || !ts.IsInTownIdle())
            throw Halt(ts, "original T52-clear t/n/street anchor mismatch");
        var probe = States.GetValue(ts, _ => new Probe());
        if (probe.Armed) throw Halt(ts, "T52 hook repeated");
        probe.Armed = true;
        var roster = ts.World.FlagshipCabinPersonIds.ToArray();
        var fleet = ts.Bot.PlayerFleet.ShipInstanceIds.ToArray();
        var crew = ts.Bot.PlayerShips.Select(s=>s.SailorCount).ToArray();
        Console.WriteLine("[R102-ENTRY] original T52 clear; existing advisor only; two native K8 or fail-stop. No roster change.");

        for (int i = 0; i < 2; i++)
        {
            uint tick = AnchorTick + (uint)(i * 48);
            if (ts.Tick != tick || !ts.IsInTownIdle() || ts.CurrentTown != 52 || ts.Gold < 1000)
                throw Halt(ts, "letter start not original T52 street/time/treasury");
            long gold = ts.Gold;
            ts.Submit(new EnterFacility(4), "R102 enter T52 tavern");
            Notes(ts, q => q is 55 or 56);
            int plan = Row(ts, ScreenId.TavernMenu, x => x.Index == 3 && x.Text == "確定計劃", "existing advisor plan");
            ts.Submit(new SelectTavernMenu(plan), "R102 existing advisor: plan");
            Notes(ts, q => OriginalDialogueTables.PlanAskStrategy.Contains(q));
            int kind = Row(ts, ScreenId.PlanMenu, x => x.Index == 8 && x.Text == "壞話", "native K8");
            ts.Submit(new ChooseMenuItem(kind), "R102 ordinary K8");
            Notes(ts, q => OriginalDialogueTables.PlanPickForce.Contains(q));
            int f = Row(ts, ScreenId.SelectForceView, x => x.Text == ForceName, "F16 庫恩商會");
            NamedPanel(ts, f, 16, false);
            ts.Submit(new ChooseMenuItem(f), "R102 visible F16");
            Notes(ts, q => OriginalDialogueTables.PlanPickRumorTown.Contains(q));
            int target = Row(ts, ScreenId.SelectTownView, x => x.Text == TownName, "T50 雅加達");
            NamedPanel(ts, target, 50, true);
            ts.Submit(new ChooseMenuItem(target), "R102 visible T50");
            var pending = ts.Session.Pending;
            if (ts.Tick != tick || ts.Gold != gold || ts.CurrentTown != 52 ||
                pending.Kind != PendingKind.YesNo || pending.MsgId is not (>=1121 and <=1128) ||
                ts.Session.Screen.YesNo is not { } yesNo || yesNo.MsgId != pending.MsgId ||
                !Named(yesNo.Text))
                throw Halt(ts, "missing named native q1121–1128; never answer unnamed/low estimate");
            if (ts.Session.Screen is not { BaseScreen:ScreenId.SelectTownView, TopScreen:ScreenId.YesNoDialog,
                    Event:null, DialogQueue.Count:0, TownInfo.TownId:52 })
                throw Halt(ts, "named confirmation does not cover the original T52 town selector");
            PaidAnswerThenOneAdvance(ts, yesNo, i+1);
            probe.Paid++;
            int leave = Row(ts, ScreenId.TavernMenu, x => x.Index == 4 && x.Text == "離開酒館", "native tavern exit");
            ts.Submit(new SelectTavernMenu(leave), "R102 leave T52 tavern");
            if (ts.Tick != tick + 48 || gold - ts.Gold != 1000 || !ts.IsInTownIdle() ||
                !ts.World.FlagshipCabinPersonIds.SequenceEqual(roster) ||
                !ts.Bot.PlayerFleet.ShipInstanceIds.SequenceEqual(fleet) ||
                !ts.Bot.PlayerShips.Select(s=>s.SailorCount).SequenceEqual(crew))
                throw Halt(ts, "native T52 return did not preserve clock, treasury, roster and fleet");
            Console.WriteLine($"[R102-DEBIT] letter={probe.Paid} cost=1000 ticks=48 t={ts.Tick} n={ts.Ops}");
        }
        probe.Released = true;
    }

    private static R102PaidAck.At At(TapeSession ts) => new(ts.Tick,ts.Ops,ts.Gold,ts.CurrentTown);

    private static R102PaidAck.Line Line(DialogLine? d)
        => d is null ? default : new(d.Seq,d.MsgId,d.SpeakerPersonId,d.ShownText,d.Kind==DialogKind.Say,d.Answer);

    // Only this already-paid call may advance a non-story EventDialog. The ordinary notes helper remains closed.
    private static void PaidAnswerThenOneAdvance(TapeSession ts, YesNoView yesNo, int letter)
    {
        var session = ts.Session;
        var log = session.DialogLog;
        var prior = new R102PaidAck.Prior(At(ts),log.LastOrDefault()?.Seq ?? -1,log.Count,
            yesNo.MsgId!.Value,yesNo.Speaker.PersonId,yesNo.Text);
        Console.WriteLine($"[R102-COMMIT] letter={letter} q{prior.Q} '{prior.Text}' t={ts.Tick} n={ts.Ops} gold={ts.Gold}");
        ts.Answer(true, "R102 confirm named native T52→F16/T50 K8");
        var screen = session.Screen;
        var pending = session.Pending;
        var fresh = session.DialogLog.Skip(prior.LogCount).ToArray();
        var head = screen.DialogQueue.FirstOrDefault();
        var front = new R102PaidAck.BeforeAdvance(At(ts),ReferenceEquals(session,ts.Session),screen.AwaitsAdvance,
            pending.Kind==PendingKind.EventDialog,screen.BaseScreen==ScreenId.SelectTownView,
            screen.TopScreen==ScreenId.SelectTownView,pending.Screen==ScreenId.SelectTownView,
            screen.Event is not null || screen.Title is not null || screen.TownInfo?.TownId!=52,
            screen.YesNo is not null,screen.DialogQueue.Count,fresh.Length,
            fresh.FirstOrDefault()?.Kind==DialogKind.YesNo ? Line(fresh[0]) : default,
            Line(head),Line(fresh.ElementAtOrDefault(1)),
            head?.MsgId is int q && OriginalDialogueTables.PlanCommitDone.Contains(q) &&
                head.ShownText==ts.Data.Texts.TemplateOrPlaceholder(q));
        if (!R102PaidAck.MayAdvance(prior,front))
            throw Halt(ts,$"unverified just-paid native acknowledgement; no Advance (q{head?.MsgId}, seq={head?.Seq})");
        Console.WriteLine($"[R102-PAID-CUE] letter={letter} q{front.Front.Q} seq={front.Front.Seq} t={ts.Tick} n={ts.Ops} preDayDebit=1000");
        ts.Submit(new AdvanceDialog(), "R102 read the one just-paid native acknowledgement");
        screen = session.Screen;
        pending = session.Pending;
        var after = session.DialogLog.Skip(prior.LogCount).ToArray();
        var completed = new R102PaidAck.AfterAdvance(At(ts),ReferenceEquals(session,ts.Session),
            pending.Kind==PendingKind.Menu && pending.Screen==ScreenId.TavernMenu &&
                screen.BaseScreen==ScreenId.TavernMenu && screen.TopScreen==ScreenId.TavernMenu &&
                screen.Menu is not null && screen.TownInfo?.TownId==52,
            screen.AwaitsAdvance,screen.Event is not null || screen.Title is not null,screen.YesNo is not null,
            screen.DialogQueue.Count,
            after.Length==2 && Line(after[0])==front.Answer && Line(after[1])==front.LoggedCue,
            after.Length);
        if (!R102PaidAck.IsComplete(prior,completed))
            throw Halt(ts,$"wrong native state after one paid acknowledgement; no second Advance (t={ts.Tick}, debit={prior.Stamp.Gold-ts.Gold})");
    }

    internal static void BeforeInput(TapeSession ts, Uw4.Bot.Video.TrialOp op)
    {
        if (States.TryGetValue(ts, out var probe) && probe.Released && ts.CurrentTown == 52 && !ts.Bot.AtSea &&
            (op.Action is EnterFacility {FacilityId:not 3} or OpenDeck))
            throw Halt(ts, "T52 extra facility/roster input after two letters; no compensation");
    }

    internal static void RouteGuard(TapeSession ts, int target)
    {
        if (Active(ts) && target != 51) throw Halt(ts, $"original T51 route diverged: T{target}; no detour");
    }

    internal static void DenyRouteFallback(TapeSession ts)
    {
        if (Active(ts)) throw Halt(ts, "original T51 approach failed; no reroute or rescue");
    }

    internal static void BeforeNativeE112(TapeSession ts, bool areaFirst)
    {
        if (!Enabled) return;
        if (!Active(ts) || ts.CurrentTown != 51 || !ts.IsInTownIdle() || !areaFirst ||
            ts.World.Forces[16].CapitalTownId != 98 || ts.Session.EventRecordState(112).Completed ||
            ts.Session.EventRecordState(263).Completed)
            throw Halt(ts, "original T51 E112 context missing; no extra purchase, port or retry");
    }

    internal static bool EndBeforeE263(TapeSession ts)
    {
        if (!Enabled) return false;
        var p = States.GetValue(ts, _ => new Probe());
        if (!p.Armed || p.Paid != 2 || ts.Tick > Deadline || ts.CurrentTown != 51 ||
            !ts.IsInTownIdle() || ts.World.Forces[16].CapitalTownId != 98 ||
            !ts.Session.PlayedEvents.Contains(112) || !ts.Session.EventRecordState(112).Completed ||
            ts.Session.EventRecordState(263).Completed)
            throw Halt(ts, "missing same-run native T51 E112/cap98 <=46211 before E263");
        Console.WriteLine($"[R102-CHECKPOINT] t={ts.Tick} n={ts.Ops} T51 native E112 true cap=98 E263=false " +
            $"letters={p.Paid} includedTicks=96 {SettlementSummary(p)} 未完賽");
        return true;
    }

    internal static void Observe(TapeSession ts)
    {
        if (!States.TryGetValue(ts, out var p) || !p.Armed) return;
        // Only read current front public dialog. Same-town remote shares are not projected here.
        if (ts.Session.Screen.DialogQueue.FirstOrDefault() is { MsgId: int q } line && line.Seq != p.Seq)
        {
            p.Seq = line.Seq;
            if (q == 398)
            {
                p.PairStage = Named(line.ShownText) ? 1 : 0;
                p.NoticeSeq = line.Seq;
                if (p.PairStage == 1)
                {
                    p.NamedNotices++;
                    Console.WriteLine($"[R102-NOTICE] t={ts.Tick} n={ts.Ops} seq={line.Seq} q398 '{line.ShownText}'");
                }
            }
            else if (p.PairStage != 0)
            {
                if (p.PairStage == 1 && q is 2833 or 2834) p.PairStage = 2;
                else if (p.PairStage == 1 && q is 2836 or 2837) p.PairStage = 4;
                else if (p.PairStage == 2 && q == 2835) p.PairStage = 3;
                else
                {
                    if ((p.PairStage == 3 && q == 399) || (p.PairStage == 4 && q == 400))
                    {
                        if (q == 399) p.NamedSuccess++; else p.NamedFailure++;
                        Console.WriteLine($"[R102-SETTLEMENT] t={ts.Tick} n={ts.Ops} q398seq={p.NoticeSeq} q{q} " +
                            $"seq={line.Seq} nativeOutcome={(q == 399 ? "success" : "failure")} " +
                            "letterIdentity=unattributed publicShareDelta=unobserved");
                    }
                    p.PairStage = 0;
                }
            }
        }
        if (ts.Tick > Deadline) throw Halt(ts, "past research gate <=46211; no more actions");
    }
}
