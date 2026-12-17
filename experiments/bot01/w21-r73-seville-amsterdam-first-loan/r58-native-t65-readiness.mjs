// Design/fixtures only. No session, no player input, no Core changes.
const fail=(reason)=>({status:"USE_ORIGINAL_POLICY",reason});
const eq=(x,y)=>JSON.stringify(x)===JSON.stringify(y);
const map=[[65,96,4],[66,99,1],[70,97,3]];
const validTick=(t)=>Number.isSafeInteger(t)&&t>=0&&t<=0xffffffff;
export function admission(s) {
  if(s.beforeAnyNewAction!==true||s.alreadyTried!==false||s.screen!=="TownSceneView"||!s.idle||s.town!==65||s.player!==3||s.e127!==false) return fail("native T65 stage");
  if(!validTick(s.tick)||s.tick>0xffffffff-192||!s.ruleBefore||s.ruleBefore!==s.ruleAfter||s.flowBefore!==s.flowAfter||!s.flowBefore||!Number.isSafeInteger(s.opsBefore)||s.opsBefore<0||s.opsBefore!==s.opsAfter||s.tick!==s.tickAfter) return fail("observations must be pure");
  if(s.cap!==65||s.relation!==2||!s.sameNativeCalendarMonth||s.fullScan!==true||!Array.isArray(s.positive)||!Array.isArray(s.nativeSlots)||!eq(s.positive.map(p=>[p.town,p.ours,p.enemy]).sort((a,b)=>a[0]-b[0]),map)||s.positive.some(p=>!p.knownActive)) return fail("original port situation not present");
  const old=s.ships;
  if(!Array.isArray(old)||old.length!==2||!eq(old.map(x=>[x.id,x.kind,x.crew,x.required,x.hp,x.maxHP]),[[9,29,84,74,80,80],[8,27,10,6,30,30]])||old[1].figure!==114||!s.yardOpen||!s.pierOpen||!Number.isInteger(s.supply)||s.supply<28||!Number.isInteger(s.fatigue)||s.fatigue<0||s.fatigue>=80) return fail("original safe mother ships");
  if(!s.type3NativeEnabled||!Number.isInteger(s.freeSlots)||s.freeSlots<2||s.hullQuote!==13400||s.cannon!==1||s.hullFlags!==0||s.stockShape!=="r58-verified-native-stock"||!eq(s.rig,[7,5,0])||s.refitTicks!==96||s.baseRefit!==8000||s.refitCeiling!==16000||!Number.isSafeInteger(s.outlayUpper)||s.outlayUpper<42800||s.outlayUpper>500000||!Number.isSafeInteger(s.cash)||s.cash<s.outlayUpper+320000) return fail("unchanged native bill / reserve / boats");
  const end=s.tick+192,next=(Math.floor(s.tick/48)+1)*48;
  const seen=new Set(),ready=[];
  for (const k of s.nativeSlots) {
    if(k.kind!==8||k.from!==3||k.to!==19)continue;
    if(!Number.isInteger(k.slot)||k.slot<0||k.slot>23||seen.has(k.slot)||!validTick(k.expire)) return fail("not distinct live scheme slots");
    seen.add(k.slot);
    if(k.actor!==3||k.estimate<140||!Number.isInteger(k.estimate))continue;
    const due=Math.max(next,Math.ceil(k.expire/48)*48);
    if(due<=end)ready.push({town:k.town,due,slot:k.slot});
  }
  // Native minimum loss among successful letters is 2; max 6. A live estimate is not
  // a forecast; an observed 3% with one K8 may leave 1%. Do not authorize a skip.
  if(map.some(([town,,enemy])=>ready.filter(k=>k.town===town).length*6<enemy))return fail("no possible resolution inside the original refit clock");
  if(!ready.some(k=>k.town===65&&k.due>s.tick+96))return fail("no original second-refit overlap");
  return {status:"MAY_TRY_ORIGINAL_TWO_REFITS",end,ready,notCertain:map.filter(([town,,enemy])=>ready.filter(k=>k.town===town).length*2<enemy).map(x=>x[0]),maySkip:false};
}
export function close(s,permit,after) {
  if(permit.status!=="MAY_TRY_ORIGINAL_TWO_REFITS")return fail("never armed");
  if(after.trulyBeforeAnyNewAction)return fail("no new player transaction");
  const ok=after.tick===permit.end&&after.town===65&&after.idle&&after.oldIDsRetained&&after.exactNativeTransactions===true&&after.nativeSpend===42800&&after.reserve>=320000&&Number.isInteger(after.sailableDays)&&after.sailableDays>=24&&after.canUseOriginalSafety&&eq(after.crew,[74,8,6,6])&&after.sameMotherShipRoles&&after.e127===false;
  if(!ok)return {status:"STOP_UNSAFE_OR_UNVERIFIED",maySkip:false};
  if(after.fullScan!==true||after.cap!==98||after.relation!==4||!Array.isArray(after.positive)||after.positive.length) return {status:"USE_ORIGINAL_LIVE_PORT_CLEANUP",maySkip:false};
  return {status:"CLEANUP_CAN_BE_SKIPPED_ONLY",maySkip:true,stillRequireE127:true};
}

const slots=(vals)=>vals.map(([slot,town,expire])=>({slot,town,expire,kind:8,from:3,to:19,actor:3,estimate:360}));
const base={beforeAnyNewAction:true,alreadyTried:false,screen:"TownSceneView",idle:true,town:65,player:3,e127:false,
 tick:17887,tickAfter:17887,opsBefore:13163283,opsAfter:13163283,ruleBefore:"72f7228f44a64ddb",ruleAfter:"72f7228f44a64ddb",flowBefore:"native",flowAfter:"native",
 cap:65,relation:2,sameNativeCalendarMonth:true,fullScan:true,positive:map.map(([town,ours,enemy])=>({town,ours,enemy,knownActive:true})),
 ships:[{id:9,kind:29,crew:84,required:74,hp:80,maxHP:80},{id:8,kind:27,crew:10,required:6,hp:30,maxHP:30,figure:114}],yardOpen:true,pierOpen:true,supply:28,fatigue:0,
 type3NativeEnabled:true,freeSlots:85,hullQuote:13400,cannon:1,hullFlags:0,stockShape:"r58-verified-native-stock",rig:[7,5,0],refitTicks:96,baseRefit:8000,refitCeiling:16000,outlayUpper:84000,cash:37488340,
 nativeSlots:slots([[5,70,17887],[6,65,17983],[7,66,17935],[8,65,17983]])};
const assert=(name,x)=>{if(!x)throw Error(name);return name;};
export function fixtures(){
 const yes=(s)=>admission(s).status==="MAY_TRY_ORIGINAL_TWO_REFITS";
 const permit=admission(base);
 const end={tick:18079,town:65,idle:true,oldIDsRetained:true,exactNativeTransactions:true,nativeSpend:42800,reserve:37445540,sailableDays:28,
 canUseOriginalSafety:true,crew:[74,8,6,6],sameMotherShipRoles:true,e127:false,fullScan:true,cap:98,relation:4,positive:[]};
 const a=[
  ["canonical original snapshots",yes(base)&&eq(permit.ready.map(k=>k.due),[17904,18000,17952,18000])],
  ["old hashes and old position in sequence irrelevant",yes({...base,tick:17932,tickAfter:17932,opsBefore:910,opsAfter:910,ruleBefore:"other",ruleAfter:"other",nativeSlots:slots([[11,70,17932],[12,65,18028],[13,66,17980],[14,65,18028]])})],
  ["different midnight edge uses current clock",admission({...base,tick:17932,tickAfter:17932,nativeSlots:slots([[11,70,17932],[12,65,18028],[13,66,17980],[14,65,18028]])}).ready?.[0].due===17952],
  ["nothing authorizes route skip at admission",!permit.maySkip&&eq(permit.notCertain,[70])],
  ["wrong view",!yes({...base,screen:"InnMenu"})],
  ["read touched time",!yes({...base,tickAfter:17888})],
  ["read touched pending flow",!yes({...base,flowAfter:"dialog"})],
  ["an additional month crossed",!yes({...base,sameNativeCalendarMonth:false})],
  ["an undiscovered extra F19 town",!yes({...base,positive:[...base.positive,{town:98,ours:0,enemy:2,knownActive:false}]})],
  ["late deadline",!yes({...base,nativeSlots:slots([[5,70,18080],[6,65,17983],[7,66,17935],[8,65,17983]])})],
  ["no exact original K8 actor",!yes({...base,nativeSlots:base.nativeSlots.map(k=>k.town===70?{...k,actor:21}:k)})],
  ["duplicate slot is not coverage",!yes({...base,nativeSlots:base.nativeSlots.map(k=>k.town===70?{...k,slot:6}:k)})],
  ["pre native offer has changed",!yes({...base,hullQuote:14000})],
  ["below departure supply",!yes({...base,supply:27})],
  ["missing native list / count",{a:!yes({...base,nativeSlots:undefined}),b:!yes({...base,freeSlots:undefined})}].map((v,i)=>i===1?v.a&&v.b:v),
  ["reserve underquoted",!yes({...base,cash:403999})],
  ["don't reopen a used branch",!yes({...base,alreadyTried:true})],
  ["actual zero F19 with correct receipts still require E127",close(base,permit,end).stillRequireE127===true],
  ["a 1% T70 remnant takes old live cleanup, no sleep override",close(base,permit,{...end,cap:70,relation:2,positive:[{town:70,enemy:1}]}).status==="USE_ORIGINAL_LIVE_PORT_CLEANUP"],
  ["cap98 alone is insufficient",!close(base,permit,{...end,positive:[{town:70,enemy:1}]}).maySkip],
  ["crew dropped below original safety",close(base,permit,{...end,crew:[73,9,6,6]}).status==="STOP_UNSAFE_OR_UNVERIFIED"],
  ["missed actual timing or lost transaction",close(base,permit,{...end,tick:18080}).status==="STOP_UNSAFE_OR_UNVERIFIED"]
 ];
 return a.map(([name,ok])=>assert(name,ok));
}
