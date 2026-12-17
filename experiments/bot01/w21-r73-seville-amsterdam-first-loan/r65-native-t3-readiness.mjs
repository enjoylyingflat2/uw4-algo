// Pure readiness contract, not production adapter and never talks to the game.
// Booleans below must come from the original driver's read-only native observations.
// This file is intentionally independent of prior tape t/n/signature or any engine type.
export function decide(x) {
  const refuse = reason => ({ status:"UNACTIVATED", reason });
  if (x.beforeNativeChange!==true || x.alreadyTried!==false || x.stage!=="after-native-E261") return refuse("stage");
  if (!Number.isSafeInteger(x.tick) || x.tick<0 || x.tick>0xffffffff-350) return refuse("clock");
  if (typeof x.readSigBefore!=="string" || !x.readSigBefore || x.readSigBefore!==x.readSigAfter) return refuse("read not pure");
  if (x.town!==0||!x.trueTownStreet||!x.e261||!x.held154||x.e255!==false||x.e90!==false) return refuse("loan/ownership/town");
  if (x.relationF4!==0||x.f4Capital!==0||x.londonOwn!==1||x.londonF4!==99||x.f4HasCrossSeaShares!==false) return refuse("real F4 state");
  if (!x.originalSeaworthyFleet||!Number.isInteger(x.estimatedSupplyDays)||x.estimatedSupplyDays<7||!x.nativeT3KnownOpen||x.t3HostFacility!==6&&x.t3HostFacility!==7) return refuse("berth or fleet");
  if (x.t3F4!==0||!Number.isInteger(x.t3Vacant)||x.t3Vacant<=0||x.t3Vacant>100||!(x.t3Own>0||x.t3HasEmptyNativeSlot)) return refuse("native vacant share");
  const batches=Math.ceil(x.t3Vacant/20);
  if (batches*48>=350) return refuse("relative turnaround budget");
  return {status:"ELIGIBLE_TO_APPROACH",deadline:x.tick+350,plannedBatches:batches,vacant:x.t3Vacant};
}

// Scalar fixtures are contracts, not game situations claimed as observed on new routes.
// One is the R65 original native preflight shape. Shifted fixture changes only replay metadata.
const old=Object.freeze({tick:27320,n:13432178,legacyReplaySig:"25d06654e0d48892",
  beforeNativeChange:true,alreadyTried:false,stage:"after-native-E261",readSigBefore:"observed",readSigAfter:"observed",
  town:0,trueTownStreet:true,e261:true,held154:true,e255:false,e90:false,relationF4:0,f4Capital:0,
  londonOwn:1,londonF4:99,f4HasCrossSeaShares:false,originalSeaworthyFleet:true,estimatedSupplyDays:7,
  nativeT3KnownOpen:true,t3HostFacility:7,t3F4:0,t3Vacant:49,t3Own:0,t3HasEmptyNativeSlot:true});
const equal=(name,got,expect)=>{if(got!==expect)throw new Error(`${name}: expected ${expect}, got ${got}`);};
const checks=[
  ["strict native original shape",old,"ELIGIBLE_TO_APPROACH"],
  ["different tick, action count and replay sign",{...old,tick:26876,n:13500000,legacyReplaySig:"different"},"ELIGIBLE_TO_APPROACH"],
  ["do not reuse marked attempt",{...old,alreadyTried:true},"UNACTIVATED"],
  ["read must not change the game sign",{...old,readSigAfter:"changed"},"UNACTIVATED"],
  ["event observation required",{...old,e261:false},"UNACTIVATED"],
  ["actual #154 required",{...old,held154:false},"UNACTIVATED"],
  ["enemy at war",{...old,relationF4:2},"UNACTIVATED"],
  ["cross-region F4 residual",{...old,f4HasCrossSeaShares:true},"UNACTIVATED"],
  ["old T3 no longer open",{...old,nativeT3KnownOpen:false},"UNACTIVATED"],
  ["F4 appeared at T3",{...old,t3F4:1},"UNACTIVATED"],
  ["zero vacant share",{...old,t3Vacant:0},"UNACTIVATED"],
  ["vacancy without a valid native slot",{...old,t3HasEmptyNativeSlot:false},"UNACTIVATED"],
  ["not the original seaworthy fleet",{...old,originalSeaworthyFleet:false},"UNACTIVATED"],
  ["missing native supply cannot authorize approach",{...old,estimatedSupplyDays:undefined},"UNACTIVATED"],
  ["do not turn a mid-operation mismatch into a fallback",{...old,beforeNativeChange:false},"UNACTIVATED"]
];
export function runPureFixtures(print=()=>{}) {
 for(const [name,v,want] of checks) {equal(name,decide(v).status,want); print("PASS "+name);}
 equal("observed 49 shares really needs 3 receipts",decide(old).plannedBatches,3);
 equal("new clock has new return cap",decide({...old,tick:26876}).deadline,27226);
 print("PASS relative budget and 49-share batching"); return checks.length+1;
}
if(typeof process!=="undefined" && process.argv[1]?.endsWith("r65-native-t3-readiness.mjs")) runPureFixtures(console.log);
