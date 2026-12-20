"use strict";

const CORE = "f65a9713691fa784f2ab7332ec59044dd190a08a", DATA = "8f495a4803c97ec0fa1136b9";
const PORT = {0:"倫敦",61:"哈瓦那",65:"委拉克路斯",71:"卡恩內"};
const F19 = "埃斯康特軍", PLAYER = "李家", CHARLIE = "查理·約翰·洛雪弗";
const ITEM149 = "肯畢西斯的王冠", ITEM172 = "去古代城市遺跡的地圖", LIME = "萊姆的滴汁";
const SCENES = {
  loan:[0,5,"借給了萊姆的滴汁。","那麼，一個月之後讓我謝謝你。不要忘了來拿。謝謝！"],
  governor:[65,7,"聽說埃斯康特企圖利用政變從西班牙本國獨立出去。多虧你們防患於未然。","新大陸的西部嗎……這可糟了。"],
  guild:[61,5,"最近從這裡通過的艦隊一個接一個地被來歷不明的船撞沉了。","對不起，是件危險的工作。拜託了。"]
};
const MARKERS = {entry:"T71_ready",governor:"E127",terminal:"T61_ready"};
const PANELS = {items:"owned-items",travel:"public-fleet-summary",f19:"public-f19-summary",crew:"crew-roster",influence:"route-map-force-card"};
const isInt = v => Number.isSafeInteger(v) && v >= 0;
const norm = s => typeof s === "string" ? s.normalize("NFKC").replace(/[·‧・]/gu,"·").replace(/\s+/gu,"") : "";
const same = (a,b)=>!!norm(a) && norm(a) === norm(b);
const shown = (xs,label)=>Array.isArray(xs) && xs.some(x=>same(x,label));
const equal = (a,b)=>a!=null && b!=null && JSON.stringify(canon(a)) === JSON.stringify(canon(b));
function canon(x){ return Array.isArray(x) ? x.map(canon) : x && typeof x==="object" ?
  Object.fromEntries(Object.keys(x).sort().map(k=>[k,canon(x[k])])) : x; }
function stop(reason, at, missing = null) {
  return {status:"STOP",reason,missing,at:at ? {t:at.t,n:at.op} : null};
}

function gate(d) {
  if (!d || typeof d!=="object" || Array.isArray(d)) return stop("INVALID_PUBLIC_RECEIPT_PACKET");
  const fixture = d.mode === "fixture";
  const valid = x => typeof x === "string" && (fixture ? /^fixture:[\w/-]+$/.test(x) :
    /^https:\/\/github\.com\/[\w.-]+\/[\w.-]+\/blob\/[0-9a-f]{40}\/.+#L\d+(?:-L\d+)?$/u.test(x));
  if (!fixture && d.mode !== "observed") return stop("UNRECOGNIZED_MODE");
  const run = d.run;
  if (!run?.id || !run?.epoch || run.core !== CORE || run.data !== DATA || run.hero !== 3 || !valid(run.source))
    return stop("MISSING_PINNED_NORMAL_RUN", null, "run ref, epoch, Core/data, hero and public title capture");
  const need = d.requirements;
  let prev = null, title = false, loan = null, entry = null, force = null, e127 = null, e298 = null, item = null, terminal = null;
  const trace = d.receipts;
  if (!Array.isArray(trace)) return stop("NO_PUBLIC_RECEIPTS");
  for (let i=0; i<trace.length; i++) {
    const r=trace[i];
    if (r?.runId !== run.id || r.epoch !== run.epoch) return stop("DIFFERENT_RUN_OR_EPOCH",r);
    if (!isInt(r.t) || !isInt(r.op) || (prev && (r.t < prev.t || r.op <= prev.op))) return stop("STALE_OR_UNORDERED_RECEIPT",r);
    const publicRules = ["ui","public-action"].includes(r.medium);
    if (!publicRules || !valid(r.source)) return stop("UNSOURCED_PUBLIC_RECEIPT",r);
    if (terminal) return stop("RECEIPT_AFTER_TERMINAL_SNAPSHOT",r);
    if (i===0 && (r.kind!=="title" || r.t!==0)) return stop("MISSING_PUBLIC_NORMAL_TITLE",r);
    prev=r;
    if (r.kind==="title") {
      if (title || r.medium!=="public-action" || r.surface!=="title-start" || r.action!=="normal-new-game" ||
          !["華梅·瑪莉亞·李","李華梅"].some(hero=>same(r.shownHero,hero))) return stop("MISSING_PUBLIC_NORMAL_TITLE",r);
      title=true;
    } else if (r.kind==="scene") {
      const named=SCENES[r.scene];
      if (!Array.isArray(named) || !same(r.port,PORT[named[0]]) || r.facility!==named[1])
        return stop("WRONG_SCENE_PORT_OR_FACILITY",r);
      if (!same(r.firstCaption,named[2]) || !same(r.lastCaption,named[3]) ||
          !r.afterPublicScene || !["town","facility-menu"].includes(r.afterPublicScene.surface) ||
          !same(r.afterPublicScene.port,r.port) || !valid(r.afterPublicScene.source) ||
          r.afterPublicScene.runId!==run.id || r.afterPublicScene.epoch!==run.epoch ||
          r.afterPublicScene.t!==r.t || r.afterPublicScene.op!==r.op)
        return stop("SCENE_NOT_CONFIRMED_BY_PUBLIC_CAPTIONS_AND_EXIT",r);
      if (r.scene==="loan") {
        if (entry || loan) return stop("UNEXPECTED_LOAN_SCENE",r);
        loan=r;
      } else if (!entry) return stop("NO_SAME_RUN_T71_ENTRY",r);
      else if (r.scene==="governor") {
        if (!force) return stop("F19_DISSOLUTION_OR_PLAYER_SUBORDINATION_NOT_SHOWN",r);
        e127={r,force};
      } else e298=r; // no forced E127 -> E298 order
    } else if (r.kind==="loan-return") {
      if (!same(r.port, PORT[0]) || r.facility!==5 ||
          !same(r.caption,"啊，是你。你幫了大忙。多虧了你，大家才能完全恢復健康。"))
        return stop("UNRECOGNIZED_PUBLIC_LOAN_RETURN",r);
      return stop("VISIBLE_LIME_LOAN_RETURNED",r);
    } else if (r.kind==="force") {
      if (!entry) return stop("NO_SAME_RUN_T71_ENTRY",r);
      if (r.surface==="event-notice" && same(r.caption,F19+"解散了。")) force={capital:98};
      else if (r.surface==="route-map-force-card" && same(r.faction,F19) && same(r.player,PLAYER) && same(r.relation,"勢力下"))
        force={overlord:3};
      else if (r.surface==="route-map-force-card" && same(r.faction,F19)) { force=null; e127=null; }
      else return stop("F19_DISSOLUTION_OR_PLAYER_SUBORDINATION_NOT_SHOWN",r);
    } else if (r.kind==="item172") {
      if (!entry || !same(r.port,PORT[65]) || r.surface!=="owned-items" || !shown(r.items,ITEM172))
        return stop("NO_T65_PUBLIC_HELD_ITEM_172",r);
      item=r; // legitimate early possession may precede E127; terminal must show it again
    } else if (["entry","terminal"].includes(r.kind)) {
      const dest=r.kind==="entry" ? PORT[71] : PORT[61];
      if (r.surface!=="town" || !same(r.port,dest)) return stop("WRONG_CHECKPOINT_PORT_OR_SURFACE",r);
      const parts=r.parts ?? {};
      const mandatory=r.kind==="entry" ? ["items","travel","f19"] : ["items","travel","crew","influence"];
      // This attests only an evidence-linked, continuous review of read-only menus. Never infer freshness from game ticks alone.
      const w=r.publicReview;
      if (!w || w.viewOnly!==true || !valid(w.source) || !isInt(w.fromOp) || w.fromOp>r.op ||
          w.throughOp!==r.op || w.runId!==run.id || w.epoch!==run.epoch || w.t!==r.t ||
          (i>0 && w.fromOp<trace[i-1].op) ||
          mandatory.some(k=>!parts[k] || !valid(parts[k].source) || parts[k].t!==r.t ||
             parts[k].runId!==run.id || parts[k].epoch!==run.epoch || parts[k].surface!==PANELS[k] ||
             !isInt(parts[k].op) || parts[k].op<w.fromOp || parts[k].op>r.op))
        return stop("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",r,mandatory.find(k=>!parts[k] || parts[k].t!==r.t)??"linked view-only public action interval");
      if (!shown(parts.items.labels,ITEM149)) return stop("MISSING_PUBLIC_149",r);
      if (r.kind==="entry") {
        if (entry) return stop("DUPLICATE_T71_ENTRY",r);
        if (!loan || parts.items.complete!==true || shown(parts.items.labels,LIME))
          return stop("NO_CURRENT_PUBLIC_LIME_LOAN_EVIDENCE",r);
        if (!valid(need?.entrySource) || !equal(parts.travel.shown,need.entryTravel) || !equal(parts.f19.shown,need.entryF19))
          return stop("T71_PUBLIC_TRAVEL_OR_F19_STATE_NOT_COMPARABLE",r);
        entry=r;
      } else {
        if (!entry) return stop("NO_SAME_RUN_T71_ENTRY",r);
        if (!e127) return stop("NO_PUBLIC_T65_GOVERNOR_E127",r);
        if (!item || !shown(parts.items.labels,ITEM172)) return stop("MISSING_CURRENT_PUBLIC_172",r);
        if (!shown(parts.crew.labels,CHARLIE)) return stop("MISSING_CURRENT_PUBLIC_P21",r);
        if (!e298) return stop("NO_PUBLIC_T61_GUILD_E298",r);
        if (!same(parts.influence.region,"新大陸") || !same(parts.influence.force,PLAYER) ||
            !isInt(parts.influence.value) || parts.influence.value<2000)
          return stop("NO_CURRENT_PUBLIC_NEW_WORLD_2000",r);
        if (!valid(need?.terminalSource) || !equal(parts.travel.shown,need.terminalTravel))
          return stop("T61_PUBLIC_TRAVEL_STATE_NOT_COMPARABLE",r);
        terminal=r;
      }
    } else return stop("UNKNOWN_PUBLIC_RECORD_KIND",r);
  }
  if (!title) return stop("MISSING_PUBLIC_NORMAL_TITLE",prev);
  if (!entry) return stop("NO_SAME_RUN_T71_ENTRY",prev);
  if (!e127) return stop("NO_PUBLIC_T65_GOVERNOR_E127",prev);
  if (!item) return stop("NO_T65_PUBLIC_HELD_ITEM_172",prev);
  if (!e298) return stop("NO_PUBLIC_T61_GUILD_E298",prev);
  if (!terminal) return stop("NO_FRESH_T61_STREET_CHECKPOINT",prev);
  const point=(anchor,r)=>({anchor,t:r.t,n:r.op});
  const from=point(MARKERS.entry,entry), through=point(MARKERS.governor,e127.r),
        to=point(MARKERS.terminal,terminal);
  if (fixture) return {status:"FIXTURE_ONLY",from,through,to,elapsedTicks:to.t-from.t,continuation:null};
  const facts={T61street:true,E127:true,F19:e127.force,item172:true,P21:true,NW:terminal.parts.influence.value,E298:true,matchTravelState:true};
  return {status:"CONTINUATION",runId:run.id,epoch:run.epoch,from,through,to,elapsedTicks:to.t-from.t,
    sources:{entry:entry.source,E127:e127.r.source,E298:e298.source,T65item172:item.source,
      T61items:terminal.parts.items.source,T61crew:terminal.parts.crew.source,T61influence:terminal.parts.influence.source},
    edges:[{runId:run.id,from,to:through,source:e127.r.source,native:true,facts:{E127:true,F19:e127.force}},
           {runId:run.id,from:through,to,source:terminal.source,native:true,facts}]};
}
function main(args,read=require("node:fs").readFileSync,out=console.log) {
  if (args.length!==1) throw new Error("Usage: node receipt-gate.cjs RECEIPTS.json|-");
  out(JSON.stringify(gate(JSON.parse(read(args[0]==="-"?0:args[0],"utf8"))),null,2));
}
module.exports={gate,main};
if(require.main===module) main(process.argv.slice(2));
