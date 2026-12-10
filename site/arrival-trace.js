(()=>{"use strict";
 const root=document.getElementById("arrivalTrace");
 const replay=document.getElementById("replayArrivalTrace");
 const status=document.getElementById("arrivalTraceStatus");
 if(!root||!replay||!status)return;
 let timer=0,steps=[];
 const labels={Cinematic:"CINEMATIC",BlinkClosing:"BLINK CLOSED",BlinkOpening:"PLAYER VIEW",FirstPerson:"FIRST PERSON",Failed:"FAILED"};
 const stop=()=>{if(timer){clearInterval(timer);timer=0;}};
 const draw=activeIndex=>{
  root.replaceChildren();
  steps.forEach((step,index)=>{
   const item=document.createElement("li");
   item.className="arrival-trace-step"+(index===activeIndex?" active":index<activeIndex?" complete":"");
   const header=document.createElement("div");header.className="trace-step-head";
   const number=document.createElement("span");number.className="trace-step-number";number.textContent=String(step.index).padStart(2,"0");
   const phase=document.createElement("span");phase.className="trace-phase";phase.textContent=labels[step.phase]||step.phase.toUpperCase();
   header.append(number,phase);
   const title=document.createElement("strong");title.textContent=step.title;
   const detail=document.createElement("p");detail.textContent=step.detail;
   const outcome=document.createElement("small");outcome.className="trace-outcome "+step.outcome;outcome.textContent=step.outcome.toUpperCase();
   item.append(header,title,detail,outcome);root.append(item);
  });
  if(activeIndex<0)status.textContent="TRACE READY // 5 SOURCE-EXECUTED STEPS";
  else if(activeIndex>=steps.length-1)status.textContent="TRACE COMPLETE // FIRST-PERSON INPUT GATE OPEN";
  else status.textContent="REPLAYING STEP "+(activeIndex+1)+" / "+steps.length;
 };
 const load=async()=>{
  try{
   const response=await fetch("evidence/starbase-arrival-trace.json",{cache:"no-store"});
   if(!response.ok)throw new Error("Trace artifact unavailable ("+response.status+").");
   const trace=await response.json();
   if(trace.schemaVersion!=="raWWar.starbase-arrival-trace.v1"||!Array.isArray(trace.steps)||trace.steps.length!==5)throw new Error("Trace schema is not supported.");
   steps=trace.steps;
   document.getElementById("arrivalTraceRevision").textContent=trace.sourceRevision.slice(0,12);
   document.getElementById("arrivalTraceWorld").textContent=trace.fixture.worldId;
   document.getElementById("arrivalTraceFrame").textContent=trace.fixture.coordinateFrameId;
   draw(-1);
  }catch(error){
   status.textContent="TRACE UNAVAILABLE // "+error.message;
   replay.disabled=true;
  }
 };
 replay.addEventListener("click",()=>{
  stop();
  if(!steps.length)return;
  const reduced=window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  if(reduced){draw(steps.length-1);return;}
  let index=0;draw(index);
  timer=window.setInterval(()=>{
   index++;
   draw(index);
   if(index>=steps.length-1)stop();
  },1050);
 });
 document.addEventListener("visibilitychange",()=>{if(document.hidden)stop();});
 load();
})();