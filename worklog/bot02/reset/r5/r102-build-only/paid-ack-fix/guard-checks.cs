namespace Gem01Runner;

internal static class ReadOnlyGuardChecks
{
    private static void Check(bool ok, string name)
    {
        if (!ok) throw new System.InvalidOperationException(name);
        n++;
    }
    private static int n;

    public static void Main()
    {
        var before = new R102PaidAck.At(44548,13990320,13177187,52);
        var prior = new R102PaidAck.Prior(before,100,321,1125,14,"named q1125 T50 F16");
        var answer = new R102PaidAck.Line(101,1125,14,prior.Text,false,true);
        var line = new R102PaidAck.Line(102,1133,14,"stock q1133",true,null);
        var f = new R102PaidAck.BeforeAdvance(before with { Op=before.Op+1, Gold=before.Gold-1000 },
            true,true,true,true,true,true,false,false,1,2,answer,line,line,true);
        Check(R102PaidAck.MayAdvance(prior,f),"fresh native same-tick debit and single visible cue accepted");
        Check(R102PaidAck.MayAdvance(prior with { Stamp=before with { Tick=44596, Op=13990340 } },
            f with { Stamp=f.Stamp with { Tick=44596, Op=13990341 } }),"second letter independent admissible stamps");
        var reject = new (R102PaidAck.BeforeAdvance frame, string title)[]
        {
            (f with {SameSession=false},"new session"),(f with {Awaiting=false},"not waiting"),
            (f with {EventDialog=false},"ordinary pending"),(f with {BaseSelectTown=false},"wrong base"),
            (f with {TopSelectTown=false},"wrong top"),(f with {PendingSelectTown=false},"wrong pending screen"),
            (f with {Story=true},"story"),(f with {YesNo=true},"unanswered prompt"),
            (f with {QueueCount=2},"mixed queue"),(f with {QueueCount=0},"no cue"),
            (f with {NewLogCount=1},"missing paid log"),(f with {NewLogCount=3},"mixed log"),
            (f with {TemplateMatches=false},"mismatched native text"),
            (f with {Stamp=f.Stamp with {Tick=44596}},"already advanced"),
            (f with {Stamp=f.Stamp with {Gold=before.Gold}},"no debit"),
            (f with {Stamp=f.Stamp with {Gold=before.Gold-999}},"incorrect debit"),
            (f with {Stamp=f.Stamp with {Town=51}},"wrong port"),
            (f with {Stamp=f.Stamp with {Op=before.Op+2}},"not immediately after named Yes"),
            (f with {Answer=answer with {Answer=false}},"not accepted"),
            (f with {Answer=answer with {Say=true}},"not a YesNo record"),
            (f with {Answer=answer with {Q=1124}},"different named confirmation"),
            (f with {Answer=answer with {Speaker=3}},"different named advisor"),
            (f with {Answer=answer with {Text="other named target"}},"wrong spoken confirmation"),
            (f with {Answer=answer with {Seq=100}},"stale Yes"),
            (f with {Front=line with {Seq=103},LoggedCue=line with {Seq=103}},"non-adjacent cue"),
            (f with {Front=line with {Q=1188},LoggedCue=line with {Q=1188}},"wrong stock cue"),
            (f with {Front=line with {Say=false},LoggedCue=line with {Say=false}},"not ordinary spoken note"),
            (f with {Front=line with {Speaker=3},LoggedCue=line with {Speaker=3}},"wrong cue advisor"),
            (f with {Front=line with {Text=null!},LoggedCue=line with {Text=null!}},"missing cue text"),
            (f with {LoggedCue=line with {Text="different shown cue"}},"UI/log mismatch")
        };
        foreach (var (frame,title) in reject) Check(!R102PaidAck.MayAdvance(prior,frame),title);
        Check(!R102PaidAck.MayAdvance(prior with { Q=1188 },f),"low estimate not a named yes");
        Check(!R102PaidAck.MayAdvance(prior with { Speaker=null },f),"no named advisor");

        var done = new R102PaidAck.AfterAdvance(before with { Tick=44596, Op=before.Op+2, Gold=before.Gold-1000 },
            true,true,false,false,false,0,true,2);
        Check(R102PaidAck.IsComplete(prior,done),"one wait, exact +48 and −1000 in fresh real tavern");
        var no = new (R102PaidAck.AfterAdvance frame, string title)[]
        {
            (done with {SameSession=false},"different session afterwards"),
            (done with {TavernMenu=false},"not tavern"),
            (done with {Awaiting=true},"second advance forbidden"),
            (done with {Story=true},"entered a story"),
            (done with {YesNo=true},"next question remains unanswered"),
            (done with {QueueCount=1},"additional notice remains unread"),
            (done with {SameFirstTrail=false},"new conversation after the cue"),
            (done with {NewLogCount=3},"unexpected extra dialog"),
            (done with {Stamp=done.Stamp with {Tick=44595}},"wrong time increment"),
            (done with {Stamp=done.Stamp with {Gold=before.Gold-2000}},"double debit"),
            (done with {Stamp=done.Stamp with {Op=before.Op+3}},"two Advances"),
            (done with {Stamp=done.Stamp with {Town=50}},"different port")
        };
        foreach (var (frame,title) in no) Check(!R102PaidAck.IsComplete(prior,frame),title);
        System.Console.WriteLine($"PASS {n} pure public-acknowledgement guard assertions; no simulator loaded");
    }
}
