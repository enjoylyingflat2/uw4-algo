using System.Text.Json;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
namespace Gem01Runner;
static class ResearchReplay
{
    public static int Verify(BotSession.GameData data,string commit,string dir,string fp)
    {
        using var lines = File.ReadLines(Path.Combine(dir,"run.tape.jsonl")).GetEnumerator();
        if(!lines.MoveNext()) throw new Exception("empty");
        var h=JsonSerializer.Deserialize<TapeHead>(lines.Current,VideoTape.Json)!;
        using var ts=new TapeSession(data,h.Seed,null,"replay",commit,false);
        if(fp!=h.DataFingerprint||h.Commit!=commit||h.StartRuleSig!=ts.Driver.SignNow()||h.StartFlowSig!=VideoTape.FlowSig(ts.Session))throw new Exception("header");
        while(lines.MoveNext()){
            if(lines.Current.StartsWith("{\"t\":\"end\""))break;
            var s=JsonSerializer.Deserialize<TapeRecord>(lines.Current,VideoTape.Json)!;
            var a=ts.Driver.Replay(s, checkpoint:s.RuleSig!=null?true:null);
            ts.ResearchInit();
            var diff=TrialDriver.Compare(s,a);
            if(diff.Detail!=null||s.Tick!=a.Tick||s.Gold!=a.Gold||s.N!=ts.Ops||s.FlowSig!=a.FlowSig)throw new Exception($"n={s.N} {diff.Detail}");
        }
        var end=JsonSerializer.Deserialize<TapeEnd>(lines.Current,VideoTape.Json)!;
        if(lines.MoveNext()||ts.Ops!=end.Ops||ts.Driver.SignNow()!=end.RuleSig||VideoTape.FlowSig(ts.Session)!=end.FlowSig)throw new Exception("end");
        bool all=Enumerable.Range(148,7).All(id=>(ts.World.Items[id].Flags&DeckRules.PlayerHeldFlag)!=0);
        bool e54=ts.Session.EventRecordState(54).Completed,e56=ts.Session.EventRecordState(56).Completed;
        bool title=ts.Session.Pending.Screen==ScreenId.TitleView;
        Console.WriteLine($"replayed {ts.Ops} ops D{ts.Day}+{ts.RemTick} tick={ts.Tick} rs={end.RuleSig} seven={all} E54={e54} E56={e56} title={title}");
        return all&&e54&&e56&&title?0:1;
    }
}
