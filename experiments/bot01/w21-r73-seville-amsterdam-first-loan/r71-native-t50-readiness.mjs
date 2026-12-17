// Pure R71 intent contract, no players/actions/state mutation, not used by canonical.
const no=why=>({status:"USE_ORIGINAL_SAFE_POLICY",why,bags:null});
const integer=Number.isSafeInteger;
const phaseOK=(s)=>s.town===50&&s.cap===50&&s.player===3&&s.enemy===16&&s.relation===2&&s.realMilitaryVenue===true&&s.knownActive===true;
const same=(a,b)=>a.length===b.length&&a.every((v,i)=>v===b[i]);
function schedule(s,start) {
 if(!Array.isArray(s.orders))return null;
 const k=s.orders.filter(k=>k.kind===8&&k.from===3&&k.to===16&&k.actor===3&&k.town===50&&k.inFlight===true);
 if(k.length!==2||k[0].id===k[1].id||k.some(x=>!integer(x.id)||x.id<0||x.id>23||!integer(x.expire)||x.expire<=s.tick))return null;
 const due=k.map(x=>Math.max((Math.floor(s.tick/48)+1)*48,Math.ceil(x.expire/48)*48)).sort((a,b)=>a-b);
 if(due[0]<=start+96||due[0]>=due[1])return null;
 return k.map(o=>o.id+":"+o.expire).sort();
}
export function offer(s,prior=null) {
 const stage=prior===null?1:2, start=prior?.start??s.tick, qty=stage===1?4:3;
 if(!integer(s.tick)||s.tick!==start+(stage-1)*48||!phaseOK(s)||s.screen!=="InvestmentPadView"||s.prompt!=="Amount"||!integer(s.quoteStep)||s.quoteStep<=0||!integer(s.trueMax)||s.realMin!==s.quoteStep||s.trueMax<20*s.quoteStep||!integer(s.gold)||!integer(s.legalBags)||!integer(s.enemyShare)||!integer(s.oursShare)||s.enemyShare+s.oursShare!==100) return no("native military quote or original day");
 if(s.actionWouldSqueezeThirdParty!==false||s.canRetainExistingOriginalVisit!==true)return no("native legal amount or route");
 if((stage===1?s.originalBags!==20:s.originalBags<3)||s.legalBags<qty||s.quoteStep*qty>s.trueMax||s.gold<s.quoteStep*qty)return no("original payment not available");
 const token=schedule(s,start);
 if(!token||stage===2&&(!prior.accepted||!same(token,prior.token)||prior.expectedFoe!==s.enemyShare||prior.expectedOwn!==s.oursShare))return no("native letters / actual intermediate share changed");
 if(s.enemyShare-qty-(stage===1?3:0)<13)return no("retain ≥13 real enemy share until original departure");
 return {status:"USE_EXISTING_AMOUNT",start,stage,bags:qty,token,beforeCash:s.gold,beforeRng:s.rng,quoteStep:s.quoteStep,
 expectedFoe:s.enemyShare-qty,expectedOwn:s.oursShare+qty,leaveExistingBuyout:stage===2&&integer(s.enemyShare)};
}
export function receipt(plan,immediate,street) {
 if(plan?.status!=="USE_EXISTING_AMOUNT")return no("not armed");
 const paid=plan.beforeCash-immediate.cash;
 if(immediate.q1355!==true||immediate.tick!==plan.start+(plan.stage-1)*48||!integer(plan.beforeRng)||plan.beforeRng!==immediate.rng||paid!==plan.quoteStep*plan.bags||immediate.enemyShare!==plan.expectedFoe||immediate.oursShare!==plan.expectedOwn||!phaseOK(immediate)) return {status:"CHANGED_THEN_ORIGINAL_SAFE",changed:true};
 if(!phaseOK(street)||street.screen!=="TownSceneView"||street.tick!==plan.start+plan.stage*48||street.enemyShare!==plan.expectedFoe||street.oursShare!==plan.expectedOwn||!same(schedule(street,plan.start)??[],plan.token))return {status:"CHANGED_THEN_ORIGINAL_SAFE",changed:true};
 return {...plan,accepted:true,status:plan.stage===2?"USE_ORIGINAL_DEPARTURE":"CONTINUE_ORIGINAL_SECOND_AMOUNT"};
}
const start={town:50,cap:50,player:3,enemy:16,relation:2,realMilitaryVenue:true,knownActive:true,tick:40572,screen:"InvestmentPadView",prompt:"Amount",quoteStep:1750,realMin:1750,trueMax:35000,gold:14614119,rng:3711660568,
 legalBags:20,enemyShare:20,oursShare:80,actionWouldSqueezeThirdParty:false,canRetainExistingOriginalVisit:true,originalBags:20,
 orders:[{id:4,kind:8,from:3,to:16,actor:3,town:50,expire:40716,inFlight:true},{id:5,kind:8,from:3,to:16,actor:3,town:50,expire:40860,inFlight:true}]};
export function fixtures(){
 const step=(s,p)=>[{...s,q1355:true,cash:s.gold-p.quoteStep*p.bags,enemyShare:p.expectedFoe,oursShare:p.expectedOwn},
 {...s,screen:"TownSceneView",tick:s.tick+48,enemyShare:p.expectedFoe,oursShare:p.expectedOwn}];
 const p=offer(start), both=step(start,p), r=receipt(p,...both);
 const next={...start,tick:40620,enemyShare:16,oursShare:84,gold:14607119,rng:93875104,originalBags:3};
 const q=offer(next,r), nextBoth=step(next,q);
 const shifted={...start,tick:40000,quoteStep:1770,realMin:1770,trueMax:35400,enemyShare:22,oursShare:78,orders:start.orders.map(o=>({...o,id:o.id+4,expire:o.expire-572}))};
 const a=[
  ["old first 4",p.bags===4],["old second 3",q.bags===3],["old final original clock and shares",receipt(q,...nextBoth).status==="USE_ORIGINAL_DEPARTURE"&&q.expectedFoe===13],
  ["same rule at other date/quotes and other shares",offer(shifted).expectedFoe===18],
  ["don't fit 87:13 artificially",offer({...start,enemyShare:23,oursShare:77}).expectedFoe===19],
  ["minimum 12 plus 1",offer({...start,enemyShare:19,oursShare:81}).bags===null],
  ["same true capital",offer({...start,cap:53}).bags===null],
  ["native amount quote",offer({...start,screen:"PalaceMenu"}).bags===null],
  ["short amount pad could repeat the old loop",offer({...start,trueMax:7000}).bags===null],
  ["wrong native amount step",offer({...start,realMin:1}).bags===null],
  ["no opening new plan",offer({...start,orders:start.orders.slice(0,1)}).bags===null],
  ["both native letters after original departure",offer({...start,orders:start.orders.map((o,i)=>i===0?{...o,expire:40600}:o)}).bags===null],
  ["no substitute other target",offer({...start,orders:start.orders.map((o,i)=>i===0?{...o,town:53}:o)}).bags===null],
  ["no third party shares squeezed",offer({...start,actionWouldSqueezeThirdParty:true}).bags===null],
  ["first amount not 20",offer({...start,originalBags:5}).bags===null],
  ["receipt native message",receipt(p,{...both[0],q1355:false},both[1]).status==="CHANGED_THEN_ORIGINAL_SAFE"],
  ["receipt immediate RNG exactly unchanged",receipt(p,{...both[0],rng:4},both[1]).status==="CHANGED_THEN_ORIGINAL_SAFE"],
  ["fail during day one not same-route victory",receipt(p,both[0],{...both[1],tick:40621}).status==="CHANGED_THEN_ORIGINAL_SAFE"],
  ["changed second plan does not approve altered second",offer({...next,orders:start.orders.map((o,i)=>i===0?{...o,id:15}:o)},r).bags===null],
  ["original second amount needed",offer({...next,originalBags:2},r).bags===null],
  ["treasury receipt must be native amount",receipt(p,{...both[0],cash:100},both[1]).status==="CHANGED_THEN_ORIGINAL_SAFE"]
 ];
 for(const [n,v] of a)if(!v)throw Error(n);
 return a.map(([n])=>n);
}
