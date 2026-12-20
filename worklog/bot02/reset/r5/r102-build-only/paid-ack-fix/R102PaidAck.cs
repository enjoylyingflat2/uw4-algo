namespace Gem01Runner;

// Pure ledger for the ONE accepted post-payment native wait. No game/session/controller dependency.
internal static class R102PaidAck
{
    internal readonly record struct At(uint Tick, int Op, long Gold, int Town);
    internal readonly record struct Prior(At Stamp, long LastSeq, int LogCount, int Q, int? Speaker, string Text);
    internal readonly record struct Line(long Seq, int? Q, int? Speaker, string Text, bool Say, bool? Answer);
    internal readonly record struct BeforeAdvance(At Stamp, bool SameSession, bool Awaiting, bool EventDialog,
        bool BaseSelectTown, bool TopSelectTown, bool PendingSelectTown, bool Story, bool YesNo,
        int QueueCount, int NewLogCount, Line Answer, Line Front, Line LoggedCue, bool TemplateMatches);
    internal readonly record struct AfterAdvance(At Stamp, bool SameSession, bool TavernMenu, bool Awaiting,
        bool Story, bool YesNo, int QueueCount, bool SameFirstTrail, int NewLogCount);

    internal static bool MayAdvance(Prior prior, BeforeAdvance f)
        => prior.Stamp.Town == 52 && f.Stamp.Town == 52 && f.SameSession &&
           f.Stamp.Op == prior.Stamp.Op + 1 && f.Stamp.Tick == prior.Stamp.Tick &&
           prior.Stamp.Gold - f.Stamp.Gold == 1000 &&
           f.Awaiting && f.EventDialog && f.BaseSelectTown && f.TopSelectTown && f.PendingSelectTown &&
           !f.Story && !f.YesNo && f.QueueCount == 1 && f.NewLogCount == 2 &&
           prior.Q is >=1121 and <=1128 && prior.Speaker is >=0 and <236 &&
           !f.Answer.Say && f.Answer.Answer == true && f.Answer.Q == prior.Q &&
           f.Answer.Speaker == prior.Speaker && f.Answer.Text == prior.Text &&
           f.Answer.Seq > prior.LastSeq && f.Front.Seq == f.Answer.Seq + 1 &&
           f.Front.Q is >=1129 and <=1137 && f.Front.Say && f.Front.Answer is null &&
           f.Front.Speaker == prior.Speaker && !string.IsNullOrEmpty(f.Front.Text) && f.TemplateMatches &&
           f.Front == f.LoggedCue;

    // There must be exactly one Advance and no new intervening notes or questions.
    internal static bool IsComplete(Prior prior, AfterAdvance f)
        => prior.Stamp.Town == 52 && f.SameSession && f.Stamp.Town == 52 && f.Stamp.Op == prior.Stamp.Op + 2 &&
           f.Stamp.Tick == prior.Stamp.Tick + 48 && prior.Stamp.Gold - f.Stamp.Gold == 1000 &&
           f.TavernMenu && !f.Awaiting && !f.Story && !f.YesNo && f.QueueCount == 0 &&
           f.SameFirstTrail && f.NewLogCount == 2;
}
