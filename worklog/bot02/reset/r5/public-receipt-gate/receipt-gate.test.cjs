"use strict";
const assert=require("node:assert/strict");
const {gate}=require("./receipt-gate.cjs");
const run={id:"S",epoch:"title-S",core:"f65a9713691fa784f2ab7332ec59044dd190a08a",data:"8f495a4803c97ec0fa1136b9",hero:3,source:"fixture:title"};
const item149="肯畢西斯的王冠",item172="去古代城市遺跡的地圖";
const lines={
 loan:["倫敦",5,"借給了萊姆的滴汁。","那麼，一個月之後讓我謝謝你。不要忘了來拿。謝謝！"],
 governor:["委拉克路斯",7,"聽說埃斯康特企圖利用政變從西班牙本國獨立出去。多虧你們防患於未然。","新大陸的西部嗎……這可糟了。"],
 guild:["哈瓦那",5,"最近從這裡通過的艦隊一個接一個地被來歷不明的船撞沉了。","對不起，是件危險的工作。拜託了。"]
};
const stamp=(t,op)=>({runId:run.id,epoch:run.epoch,t,op});
const row=(kind,t,op,p)=>({kind,...stamp(t,op),medium:"ui",source:"fixture:"+kind,...p});
const scene=(name,t,op)=>{
 const [port,facility,firstCaption,lastCaption]=lines[name];
 return row("scene",t,op,{scene:name,port,facility,firstCaption,lastCaption,
  afterPublicScene:{...stamp(t,op),surface:"town",port,source:"fixture:scene-exit"}});
};
const entryTravel=[{label:"旗艦",HP:80},{label:"僚艦",HP:30}];
const exitTravel=[{label:"旗艦",HP:80,supplies:200},{label:"僚艦",HP:30,supplies:50}];
const f19={shownPolicy:"普通",shownPorts:[["委拉克路斯",54]]};
function checkpoint(kind,t,op) {
  const entry=kind==="entry";
  const part=(i,surface,vals)=>({source:"fixture:"+surface,surface,...stamp(t,op-i),...vals});
  return row(kind,t,op,{port:entry?"卡恩內":"哈瓦那",surface:"town",
    publicReview:{...stamp(t,op),fromOp:op-4,throughOp:op,viewOnly:true,source:"fixture:view-action-span"},
    parts:{items:part(4,"owned-items",{labels:entry?[item149]:[item149,item172],complete:true}),
     travel:part(3,"public-fleet-summary",{shown:entry?entryTravel:exitTravel}),
     ...(entry?{f19:part(2,"public-f19-summary",{shown:f19})}:
       {crew:part(2,"crew-roster",{labels:["查理‧約翰‧洛雪弗"]}),
        influence:part(1,"route-map-force-card",{region:"新大陸",force:"李家",value:2000})})}});
}
const example={mode:"fixture",run,requirements:{entrySource:"fixture:known-entry",terminalSource:"fixture:known-terminal",
 entryTravel,entryF19:f19,terminalTravel:exitTravel},receipts:[
 row("title",0,1,{medium:"public-action",surface:"title-start",action:"normal-new-game",shownHero:"李華梅"}),
 scene("loan",9500,10),checkpoint("entry",10000,20),
 scene("guild",11100,30), // valid E298 before E127
 row("force",12599,40,{surface:"route-map-force-card",faction:"埃斯康特軍",player:"李家",relation:"勢力下"}),
 row("item172",12600,50,{port:"委拉克路斯",surface:"owned-items",items:[item172]}),
 scene("governor",12600,60),checkpoint("terminal",13850,70)
]};
const g=(fn=()=>{})=>{const d=structuredClone(example);fn(d);return gate(d);};
const check=(why,fn)=>assert.equal(g(fn).reason,why);
assert.equal(g().status,"FIXTURE_ONLY");
assert.equal(g().elapsedTicks,3850);
assert.equal(g().continuation,null);
assert.equal(g().through.anchor,"E127");
assert.equal(g().to.anchor,"T61_ready");
assert.equal(g().winner,undefined);
assert.equal(g().finish,undefined);
assert.equal(g(d=>{d.receipts[4]={...d.receipts[4],surface:"event-notice",caption:"埃斯康特軍解散了。"};}).status,"FIXTURE_ONLY");
check("DIFFERENT_RUN_OR_EPOCH",d=>{d.receipts[6].runId="other same seed";});
check("DIFFERENT_RUN_OR_EPOCH",d=>{d.receipts[6].epoch="reload";});
check("STALE_OR_UNORDERED_RECEIPT",d=>{d.receipts[6].op=41;});
check("STALE_OR_UNORDERED_RECEIPT",d=>{d.receipts[7].t=10000;});
check("UNSOURCED_PUBLIC_RECEIPT",d=>{delete d.receipts[6].source;});
check("UNSOURCED_PUBLIC_RECEIPT",d=>{d.receipts[6].medium="private-runtime";});
check("SCENE_NOT_CONFIRMED_BY_PUBLIC_CAPTIONS_AND_EXIT",d=>{d.receipts[6].afterPublicScene.epoch="reload";});
check("SCENE_NOT_CONFIRMED_BY_PUBLIC_CAPTIONS_AND_EXIT",d=>{d.receipts[6].lastCaption="E127=True";});
check("SCENE_NOT_CONFIRMED_BY_PUBLIC_CAPTIONS_AND_EXIT",d=>{delete d.receipts[3].afterPublicScene;});
check("WRONG_SCENE_PORT_OR_FACILITY",d=>{d.receipts[6].port="卡恩內";});
check("WRONG_SCENE_PORT_OR_FACILITY",d=>{d.receipts[6].facility=6;});
check("WRONG_SCENE_PORT_OR_FACILITY",d=>{d.receipts[3].facility=4;});
check("WRONG_CHECKPOINT_PORT_OR_SURFACE",d=>{d.receipts[7].port="卡恩內";});
check("MISSING_PUBLIC_149",d=>{d.receipts[2].parts.items.labels=[];});
check("NO_CURRENT_PUBLIC_LIME_LOAN_EVIDENCE",d=>{d.receipts[2].parts.items.labels.push("萊姆的滴汁");});
check("NO_CURRENT_PUBLIC_LIME_LOAN_EVIDENCE",d=>{d.receipts.splice(1,1);});
check("T71_PUBLIC_TRAVEL_OR_F19_STATE_NOT_COMPARABLE",d=>{d.receipts[2].parts.f19.shown={wrong:true};});
check("F19_DISSOLUTION_OR_PLAYER_SUBORDINATION_NOT_SHOWN",d=>{d.receipts[4].relation="同盟中";});
check("F19_DISSOLUTION_OR_PLAYER_SUBORDINATION_NOT_SHOWN",d=>{d.receipts[4].player="巴魯迪斯";});
check("F19_DISSOLUTION_OR_PLAYER_SUBORDINATION_NOT_SHOWN",d=>{d.receipts[4].surface="event-notice";d.receipts[4].caption="庫恩軍解散了。";});
check("NO_T65_PUBLIC_HELD_ITEM_172",d=>{d.receipts[5].items=[];});
check("MISSING_CURRENT_PUBLIC_172",d=>{d.receipts[7].parts.items.labels=[item149];});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].parts.items.t=12600;});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].parts.items.op=58;});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].parts.items.epoch="reload";});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].publicReview.viewOnly=false;});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].publicReview.epoch="reload";});
check("MISSING_OR_EXPIRED_PUBLIC_CHECKPOINT",d=>{d.receipts[7].parts.crew.surface="raw-flag";});
check("MISSING_CURRENT_PUBLIC_P21",d=>{d.receipts[7].parts.crew.labels=[];});
check("NO_PUBLIC_T65_GOVERNOR_E127",d=>{d.receipts.splice(6,1);});
check("NO_PUBLIC_T61_GUILD_E298",d=>{d.receipts.splice(3,1);});
check("NO_CURRENT_PUBLIC_NEW_WORLD_2000",d=>{d.receipts[7].parts.influence.value=1999;});
check("T61_PUBLIC_TRAVEL_STATE_NOT_COMPARABLE",d=>{d.receipts[7].parts.travel.shown=[{wrong:true}];});
check("NO_FRESH_T61_STREET_CHECKPOINT",d=>{d.receipts.pop();});
check("MISSING_PUBLIC_NORMAL_TITLE",d=>{d.receipts.shift();});
check("RECEIPT_AFTER_TERMINAL_SNAPSHOT",d=>{d.receipts.push(row("force",13850,71,{}));});
check("MISSING_PINNED_NORMAL_RUN",d=>{d.mode="observed";});
check("MISSING_PUBLIC_NORMAL_TITLE",d=>{d.receipts=[];});
assert.equal(gate(null).reason,"INVALID_PUBLIC_RECEIPT_PACKET");
console.log("47 assertions passed; fixtures never emit live continuation.");
module.exports={example};
