"use strict";

const assert = require("node:assert/strict");
const {evaluate,score,hasGate} = require("./proof-order.cjs");
const input = require("./proof-order.receipts.json");
const source = input.adopted.source;
const order = ["Title_start","#148","#149","#150","#151","#152","#153","#154","Title_end"];
const points = order.map((anchor,n)=>({anchor,t:n*100,n}));
const factsOf = anchor => anchor === "Title_end" ? input.adopted.facts : {proofs:[anchor]};
const runspec = {runId:"synthetic",nativeTitle:true,...input.pins};
const all = points.slice(0,-1).map((from,i)=>({from,to:points[i+1],source,native:true,
  runId:runspec.runId,facts:factsOf(points[i+1].anchor)}));
const plan = options => ({id:"synthetic",order,source,...runspec,...options});
let n = 0;
function check(fn){ fn(); n++; }
check(()=>assert.equal(evaluate(input).status,"no-evaluated-candidate"));
check(()=>assert.equal(evaluate(input).currentGap,5613));
check(()=>assert.equal(evaluate(input).decisions[0].comparison.optimisticLocalLatenessTicks,557));
check(()=>assert.equal(evaluate(input).decisions[1].localTicksLeft,3010));
check(()=>assert.deepEqual(evaluate(input).controls.map(x=>x.residualIfZeroAndRestUnchanged),[873,698]));
check(()=>assert.throws(()=>evaluate({...input,threshold:48000}),/strict 47999/));
check(()=>assert.equal(score(plan({receipts:all}),input.pins).status,"observed-under-budget"));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-1)}),input.pins).maxUnmeasuredTicks,47299));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-1)}),input.pins).status,"one-edge-conditional"));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2)}),input.pins).unpricedEdges,2));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-3).concat(all.slice(-2))}),input.pins).status,"unjoined-tail"));
check(()=>assert.equal(score(plan({receipts:[{...all[0],runId:"different same-seed run"}]}),input.pins).status,"different-run"));
check(()=>assert.equal(score(plan({receipts:[all[0],{...all[1],from:{...all[1].from,t:99}}]}),input.pins).status,"noncontiguous-receipts"));
check(()=>assert.equal(score(plan({receipts:[all[0],{...all[1],from:{...all[1].from,n:12}}]}),input.pins).status,"invalid-receipt"));
check(()=>assert.equal(score(plan({receipts:[{...all[0],to:{anchor:"#148",t:null,n:1}}]}),input.pins).status,"invalid-receipt"));
check(()=>assert.equal(score(plan({receipts:[{...all[0],facts:{proofs:[]}}]}),input.pins).status,"missing-native-gate"));
check(()=>assert.equal(score(plan({receipts:[...all.slice(0,-1),{...all.at(-1),facts:{...input.adopted.facts,E56:false}}]}),input.pins).status,"missing-native-gate"));
check(()=>assert.equal(score(plan({receipts:[...all.slice(0,-1),{...all.at(-1),to:{...all.at(-1).to,t:47999}}]}),input.pins).status,"observed-under-budget"));
check(()=>assert.equal(score(plan({receipts:[...all.slice(0,-1),{...all.at(-1),to:{...all.at(-1).to,t:48000}}]}),input.pins).status,"observed-over-budget"));
check(()=>assert.equal(score(plan({closure:{firstMissing:"same exact variant"},receipts:all}),input.pins).status,"closed-variant"));
check(()=>assert.equal(score(plan({id:"new variant same ordering",receipts:all}),input.pins).status,"observed-under-budget"));
check(()=>assert.equal(hasGate("E127",{E127:true,F19:{capital:65,overlord:3}}),true));
check(()=>assert.equal(hasGate("E127",{E127:false,flag19:true,F19:{capital:98}}),false));
check(()=>assert.equal(hasGate("E127",{E127:true,F19:{capital:65,overlord:18}}),false));
check(()=>assert.equal(hasGate("F4_exit",{F4:{capital:0,overlord:3}}),true));
check(()=>assert.equal(hasGate("T61_ready",{E298:true,E127:true,F19:{capital:98},item172:true,P21:false,NW:2000}),false));
check(()=>assert.equal(hasGate("T61_ready",{T61street:true,E298:true,E127:true,F19:{capital:65,overlord:3},
  item172:true,P21:true,NW:2000,matchTravelState:true}),true));
check(()=>assert.equal(hasGate("T61_ready",{T61street:true,E298:true,E127:false,F19:{capital:65,overlord:3},
  item172:true,P21:true,NW:2000,matchTravelState:true}),false));
check(()=>assert.equal(hasGate("T29_cargo",{T29street:true,proofs:["#148","#149","#154"],cargo:{"90":5,"91":2,"93":4}}),false));
const tail={source,from:"#154",to:"Title_end",slot:"#154 -> Title_end",charge:"synthetic mandatory serial step",
  ticks:48,kind:"native-serial-fixed",mandatoryByRule:true,nonoverlapByRule:true};
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2),serialFloors:[tail]}),input.pins).maxUnmeasuredTicks,47351));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2),serialFloors:[{...tail,kind:"E261-calendar-with-overlap"}]}),input.pins).status,"unsupported-floor"));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2),serialFloors:[{...tail,nonoverlapByRule:false}]}),input.pins).status,"unsupported-floor"));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2),serialFloors:[tail,{...tail,from:"#153",to:"#154",slot:"#153 -> #154"}]}),input.pins).status,"unsupported-floor"));
check(()=>assert.equal(score(plan({receipts:all.slice(0,-2),serialFloors:[{...tail,ticks:48000}]}),input.pins).status,"no-evaluated-candidate"));
console.log(n+" tests passed (synthetic controls do not enter the project receipts).");
