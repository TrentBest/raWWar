const $=s=>document.querySelector(s), $$=s=>Array.from(document.querySelectorAll(s));
const views=["starbase","arrival","pilot","galaxy","factions","summons","soldier","world","archive","engineering","extremes"];
let cockpitEntered=false;
function go(name){document.body.classList.toggle("immersive",name==="pilot"&&cockpitEntered);document.body.classList.toggle("preflight",name==="pilot"&&!cockpitEntered);views.forEach(v=>$("#view-"+v).classList.toggle("active",v===name));$$(".navitem").forEach(b=>b.classList.toggle("active",b.dataset.view===name));$("#crumb").textContent=name.toUpperCase().replaceAll("-"," ");$("#rail").classList.remove("open");window.scrollTo({top:0,behavior:matchMedia("(prefers-reduced-motion: reduce)").matches?"auto":"smooth"});}
$$("[data-view]").forEach(b=>b.addEventListener("click",()=>go(b.dataset.view)));
$$("[data-go]").forEach(b=>b.addEventListener("click",()=>go(b.dataset.go)));
$("#menuToggle").addEventListener("click",()=>$("#rail").classList.toggle("open"));
let signal=true;$("#signalBtn").addEventListener("click",()=>{signal=!signal;$("#signalState").textContent=signal?"ON":"QUIET";document.body.classList.toggle("quiet",!signal);});
const regions={
imperial:{title:"The Imperial Heart",tag:"Creator-established context",body:"The Empire spans many star systems and has endured for millennia. Its capital, official name, and precise administrative geography remain unresolved.",rows:[["Imperial authority","Established"],["Capital identity","Unresolved"],["Warp preparation","Days"]]},
frontier:{title:"The Outer Frontier",tag:"Illustrative region",body:"The frontier is where distance, supply, local autonomy, and survival become visible. No specific frontier world is named by this marker.",rows:[["Regional identity","Unresolved"],["Supply resilience","Design concern"],["Local sovereignty","Faction theme"]]},
contested:{title:"The Contested Reach",tag:"Illustrative region",body:"A strategic region where competing factions may make temporary alliances, pursue proxy conflicts, raid, trade, or betray one another. Active fronts are not yet canonically mapped.",rows:[["Active belligerents","Unresolved"],["Current fronts","Unresolved"],["Political alignment","Dynamic"]]},
unknown:{title:"Uncharted Region",tag:"Unknown by design",body:"Not every region is known, inhabited, or accessible. Unknown space should remain genuinely unknown until discovery, authored history, or reliable evidence gives it shape.",rows:[["Coordinates","Not authored"],["Population","Unknown"],["Discoverability","Future system"]]}
};
function showRegion(id){const d=regions[id];if(!d)return;$$(".starpoint").forEach(x=>x.classList.toggle("selected",x.dataset.region===id));$("#regionDetail").innerHTML='<span class="tag candidate">'+d.tag+'</span><h3 style="margin-top:14px">'+d.title+'</h3><p>'+d.body+'</p><div class="rule"></div><ul class="data-list">'+d.rows.map(r=>'<li><span>'+r[0]+'</span><span>'+r[1]+'</span></li>').join("")+'</ul>';}
$$(".starpoint").forEach(x=>{x.addEventListener("click",()=>showRegion(x.dataset.region));x.addEventListener("keydown",e=>{if(e.key==="Enter"||e.key===" "){e.preventDefault();showRegion(x.dataset.region);}})});
const factions=[
["I","House Veyr","The Imperial Loyalists","Stability is valued above freedom; Imperial authority is openly supported."],
["II","House Cael","The Administrators","Order, institutions, and coordinated governance are treated as the foundation of civilization."],
["III","House Oris","The Industrialists","Production, infrastructure, and strategic resources define power and security."],
["IV","House Sere","The Seekers","Knowledge, research, and discovery are central sources of legitimacy and progress."],
["V","House Avar","The Traditionalists","Continuity, inherited obligations, and established social order shape political identity."],
["VI","House Talan","The Commercial Powers","Trade, exchange, and economic independence shape their view of the galaxy."],
["VII","House Merid","The Independents","Political independence resists simple classification within the Imperial order."],
["VIII","House Rhen","The Frontier Houses","Survival, local defense, and distance from central authority define their priorities."],
["IX","House Solenne","The Civilian Advocates","Civilian welfare and protection are central political concerns."],
["X","House Kharos","The Martial Houses","Military independence and the use of force are defining political instruments."],
["XI","House Nyr","The Separatists","The galaxy is too large and centralized for any empire to govern legitimately."],
["XII","House Voss","The Revolutionaries","The existing political order requires fundamental transformation."],
["XIII","House Draven","The Unbound","Imperial power is the fundamental enemy and must be broken."]
];
const grid=$("#factionGrid");grid.innerHTML=factions.map((f,i)=>'<button class="faction '+(i===0?"selected":"")+'" data-faction="'+i+'"><span class="roman">'+f[0]+' / HOUSE DOSSIER</span><strong>'+f[1]+'</strong><small>'+f[2]+'</small></button>').join("");
function factionDetail(i){const f=factions[i];$$(".faction").forEach(b=>b.classList.toggle("selected",Number(b.dataset.faction)===i));$("#factionDetail").innerHTML='<div class="classified">HOUSE DOSSIER / '+f[0]+' / WORKING PROFILE</div><h3>'+f[1]+'</h3><span class="tag candidate">'+f[2]+'</span><p class="doctrine">'+f[3]+'</p><p class="muted">This is a working profile, not a finalized canon biography. The hidden alignment position is a design property, not a player-facing morality score. Relationships, detailed institutions, and current political actions remain subject to reconciliation.</p>';}
$$(".faction").forEach(b=>b.addEventListener("click",()=>factionDetail(Number(b.dataset.faction))));
const roles=[["Soldier","Train, qualify, deploy, and build a personal history."],["Officer / Commander","Lead people, staff, facilities, formations, and operations."],["Researcher","Perform experiments and record discoveries."],["Mechanic","Repair vehicles and equipment through physical work."],["Construction squad","Transport and assemble structural components."],["Logistics / Transport","Move resources where they are needed."],["Pilot & spacecraft crew","Operate aircraft, ship stations, and fleet systems."],["Intelligence / Sabotage","Gather information and conduct covert operations."],["Recreation","Build relationships during downtime and social life."]];
$("#roleList").innerHTML=roles.map(r=>'<div class="statusrow"><div style="min-width:125px;color:var(--ink);font-size:.82rem">'+r[0]+'</div><div style="color:var(--muted);font-size:.76rem">'+r[1]+'</div></div>').join("");
const recordKinds=["Command logs","Personal memories","Crew rosters","Sensor records","Maintenance histories","Damage assessments","Navigation & transit logs","Scientific observations","Manufacturing records","Supply & cargo manifests","Legal decrees","Political correspondence","Propaganda broadcasts","Civilian testimony","Medical & casualty records","Black-box reconstructions","Cultural artifacts","Sealed archive indexes"];
function renderArchive(q=""){const items=recordKinds.filter(x=>x.toLowerCase().includes(q.toLowerCase()));$("#archiveResults").innerHTML=items.length?items.map((x,i)=>'<div class="line" style="padding:8px 0;border-bottom:1px solid var(--line);font-size:.8rem"><span style="color:var(--cyan)">⌕</span> '+x+'</div>').join(""):'<p class="muted small">No record types match. The archive index is illustrative; this is not a live game database.</p>';}
renderArchive();$("#archiveSearch").addEventListener("input",e=>renderArchive(e.target.value));
const terminal=$("#missionTerminal");const initial=terminal.innerHTML;
const outcomes={comply:['[CHOICE / COMPLY]','The Commander proceeds. The immediate execution branch is avoided.','The summons continues toward the palace. The Empress\'s motive remains undisclosed.','[OPEN THREAD] What does the Empress need—and why now?'],refuse:['[CHOICE / REFUSE]','The guards raise their weapons. A warning is issued.','A three-second countdown begins. The Commander is executed.','[OUTCOME] The campaign ends here for this Commander.'],inspect:['[OBSERVATION / CITY]','Rain moves across the public square. Lightning reveals the palace facade.','Civilians and institutions occupy the space below. Their individual identities are not yet authored.','[OPEN THREAD] What does the city know that the Commander does not?']};
$$("[data-choice]").forEach(b=>b.addEventListener("click",()=>{const lines=outcomes[b.dataset.choice];terminal.innerHTML=lines.map((x,i)=>'<div class="line '+(i===0?"stamp":i===3?"accent":"")+'">'+x+'</div>').join("")+'<div class="line muted">[SIMULATION STATUS] Narrative branch preview only. No game state was changed.</div>';terminal.scrollTop=terminal.scrollHeight;}));
$("#resetMission").addEventListener("click",()=>terminal.innerHTML=initial);

/* Browser pilot experience: deterministic visitor-facing training simulation. */
(()=>{
 const el=id=>document.getElementById(id);
 if(!el("throttle"))return;
 const throttle=el("throttle"),heading=el("heading");
 let speed=180,offset=0,progress=0,altitude=1200,banking=0,landed=false,failed=false,recoveryUsed=false,last=0,raf=0,autopilot=false,padsDeployed=false;
 const thrusters=[1,2,3,4].map(n=>el("thruster"+n));
 const guidanceTargets=["throttle","heading","bankButton","deployPadsButton"];
 const voiceButton=el("voiceToggle");
 let voiceEnabled=true,lastGuidance="",lastAnnouncedStage="",assignedLandingPad=7;
 const guidance=(key,message,call,targets=[])=>{
  guidanceTargets.forEach(id=>el(id)?.classList.remove("pilot-cue-active"));
  targets.forEach(id=>el(id)?.classList.add("pilot-cue-active"));
  if(el("pilotCue"))el("pilotCue").textContent=message;
  if(el("pilotCueState"))el("pilotCueState").textContent=call;
  if(key!==lastGuidance&&voiceEnabled&&"speechSynthesis"in window){
   window.speechSynthesis.cancel();
   const utterance=new SpeechSynthesisUtterance(message);
   utterance.rate=.96;utterance.pitch=1;utterance.volume=.9;
   window.speechSynthesis.speak(utterance);
  }
  lastGuidance=key;
 };
 const gimbals=[1,2,3,4].map(n=>el("gimbal"+n));
 const yawControl=el("yawControl"),pitchControl=el("pitchControl"),rollControl=el("rollControl");
 const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
 const say=(message,call)=>{el("towerMessage").textContent=message;el("towerCall").textContent=call;};
 const announce=(message,call)=>{say(message,call);if((call||"").startsWith("TOWER")||(call||"").startsWith("ATC"))playRadioCue();if(voiceEnabled&&"speechSynthesis"in window){window.speechSynthesis.cancel();const utterance=new SpeechSynthesisUtterance(message);utterance.rate=.94;utterance.pitch=.92;utterance.volume=.9;window.speechSynthesis.speak(utterance);}};
  let audioContext=null,audioMaster=null,engineBus=null,cabinBus=null,airframeBus=null,avionicsBus=null,radioBus=null,engineTone=null,engineHarmonic=null,airflowFilter=null,structuralTone=null,structuralFilter=null,engineGain=null,airflowGain=null,structuralGain=null,sfxEnabled=true;
  const sfxButton=el("sfxToggle"),craftNumber="07";
  const makeBus=(level=1)=>{const bus=audioContext.createGain();bus.gain.value=level;bus.connect(audioMaster);return bus;};
  const initAudio=()=>{
   if(audioContext){if(audioContext.state==="suspended")audioContext.resume();return;}
   const AC=window.AudioContext||window.webkitAudioContext;if(!AC){if(sfxButton){sfxButton.disabled=true;sfxButton.textContent="INTERIOR SFX UNAVAILABLE";}return;}
   audioContext=new AC();audioMaster=audioContext.createGain();audioMaster.gain.value=.42;audioMaster.connect(audioContext.destination);
   // Independent buses keep cockpit machinery, cabin environment, airframe,
   // avionics cues, and radio signaling mixable without coupling their controls.
   engineBus=makeBus();cabinBus=makeBus();airframeBus=makeBus();avionicsBus=makeBus();radioBus=makeBus(.72);
   engineTone=audioContext.createOscillator();const engineFilter=audioContext.createBiquadFilter();engineTone.type="sawtooth";engineTone.frequency.value=46;engineFilter.type="lowpass";engineFilter.frequency.value=190;engineGain=audioContext.createGain();engineGain.gain.value=.035;engineTone.connect(engineFilter);engineFilter.connect(engineGain);engineGain.connect(engineBus);engineTone.start();
   engineHarmonic=audioContext.createOscillator();const harmonicGain=audioContext.createGain();engineHarmonic.type="sine";engineHarmonic.frequency.value=92;harmonicGain.gain.value=.012;engineHarmonic.connect(harmonicGain);harmonicGain.connect(engineBus);engineHarmonic.start();
   const buffer=audioContext.createBuffer(1,audioContext.sampleRate*2,audioContext.sampleRate),data=buffer.getChannelData(0);for(let i=0;i<data.length;i++)data[i]=Math.random()*2-1;
   const noise=audioContext.createBufferSource();airflowFilter=audioContext.createBiquadFilter();noise.buffer=buffer;noise.loop=true;airflowFilter.type="bandpass";airflowFilter.frequency.value=420;airflowFilter.Q.value=.55;airflowGain=audioContext.createGain();airflowGain.gain.value=.018;noise.connect(airflowFilter);airflowFilter.connect(airflowGain);airflowGain.connect(cabinBus);noise.start();
   structuralTone=audioContext.createOscillator();structuralFilter=audioContext.createBiquadFilter();structuralTone.type="triangle";structuralTone.frequency.value=28;structuralFilter.type="lowpass";structuralFilter.frequency.value=75;structuralGain=audioContext.createGain();structuralGain.gain.value=.012;structuralTone.connect(structuralFilter);structuralFilter.connect(structuralGain);structuralGain.connect(airframeBus);structuralTone.start();
  };
  const playSfx=(hz=180,duration=.16,level=.045)=>{if(!sfxEnabled||!audioContext||!avionicsBus)return;const now=audioContext.currentTime,o=audioContext.createOscillator(),g=audioContext.createGain();o.type="triangle";o.frequency.setValueAtTime(hz,now);o.frequency.exponentialRampToValueAtTime(Math.max(35,hz*.48),now+duration);g.gain.setValueAtTime(level,now);g.gain.exponentialRampToValueAtTime(.0001,now+duration);o.connect(g);g.connect(avionicsBus);o.start(now);o.stop(now+duration);};
  const playRadioCue=()=>{if(!audioContext||!radioBus)return;const now=audioContext.currentTime;[0,.16].forEach((delay,index)=>{const tone=audioContext.createOscillator(),gain=audioContext.createGain(),start=now+delay;tone.type="sine";tone.frequency.value=index?1040:760;gain.gain.setValueAtTime(.0001,start);gain.gain.linearRampToValueAtTime(.018,start+.012);gain.gain.setValueAtTime(.018,start+.045);gain.gain.exponentialRampToValueAtTime(.0001,start+.075);tone.connect(gain);gain.connect(radioBus);tone.start(start);tone.stop(start+.08);});};
  const updateAudio=()=>{if(!audioContext||!engineGain)return;const now=audioContext.currentTime,intensity=clamp((speed-55)/190,0,1),entry=clamp((progress-10)/32,0,1);engineTone.frequency.setTargetAtTime(38+intensity*24,now,.3);engineHarmonic.frequency.setTargetAtTime(76+intensity*48,now,.3);engineGain.gain.setTargetAtTime((.025+intensity*.035)*(autopilot?1:.92),now,.35);airflowFilter.frequency.setTargetAtTime(320+intensity*230+entry*180,now,.45);airflowGain.gain.setTargetAtTime(.012+intensity*.022+entry*.018,now,.45);structuralTone.frequency.setTargetAtTime(24+entry*9+(failed?5:0),now,.25);structuralFilter.frequency.setTargetAtTime(65+entry*35,now,.25);structuralGain.gain.setTargetAtTime(.006+entry*.025+(failed ? .025 : 0),now,.25);};
  const setSfx=enabled=>{sfxEnabled=enabled;if(audioContext){const now=audioContext.currentTime;[engineBus,cabinBus,airframeBus,avionicsBus].forEach(bus=>bus?.gain.setTargetAtTime(enabled?1:0,now,.08));}if(sfxButton){sfxButton.textContent=enabled?"INTERIOR SFX ON":"INTERIOR SFX OFF";sfxButton.setAttribute("aria-pressed",String(enabled));}};
  const readCrashHistory=()=>{try{return localStorage.getItem("raWWar.hasCrashed")==="true";}catch{return false;}};
  let hasCrashed=readCrashHistory();
  const recordCrash=()=>{hasCrashed=true;try{localStorage.setItem("raWWar.hasCrashed","true");}catch{}playSfx(48,.8,.16);};
  const showCrashWarning=()=>{const message="Space craft "+craftNumber+", is it wise to disengage autopilot? Especially after that last incident?";el("atcIncidentMessage").textContent=message;el("atcCrashWarning").hidden=false;announce(message,"ATC // INCIDENT HISTORY FLAGGED");};
  el("acknowledgeAtc")?.addEventListener("click",()=>{el("atcCrashWarning").hidden=true;});

 const limit=()=>progress<35?220:progress<70?150:85;
 const smoothstep=t=>{const x=clamp(t,0,1);return x*x*(3-2*x);};
 const blend=(p,a,b)=>smoothstep((p-a)/(b-a));
 const sceneStage=p=>{
  const stages=[["ORBITAL DESCENT",0],["ATMOSPHERIC ENTRY",18],["CLOUD BREAK",40],["TERRAIN ACQUIRED",60],["CITY FLYOVER",78],["SPACEPORT APPROACH",94]];
  return stages.reduce((v,s)=>p>=s[1]?s[0]:v,"ORBITAL DESCENT");
 };
 const updateWorld=()=>{
  const p=clamp(progress,0,100);
  const weights=[
   ["orbitLayer",1-blend(p,12,25)],
   ["atmosphereLayer",blend(p,12,27)*(1-blend(p,36,48))],
   ["cloudLayer",blend(p,34,49)*(1-blend(p,56,67))],
   ["terrainLayer",blend(p,54,67)*(1-blend(p,75,84))],
   ["cityLayer",blend(p,73,84)*(1-blend(p,91,97))],
   ["spaceportLayer",blend(p,89,98)]
  ];
  weights.forEach(([id,value])=>el(id)?.setAttribute("opacity",String(value)));
  // A single pilot camera drives layered world parallax. Nearby terrain reacts more
  // strongly than the distant planet, preserving a coherent horizon as the craft moves.
  const yaw=Number(el("yawControl")?.value||0);
  const pitch=Number(el("pitchControl")?.value||0);
  const roll=Number(el("rollControl")?.value||0);
  const cameraX=clamp(yaw*1.35,-70,70);
  const cameraY=clamp(-pitch*1.25,-55,55);
  const cameraRoll=clamp(roll*.22,-9,9);
  const layers=[
   ["orbitLayer",1-blend(p,12,25),1+p*.004,0,0,.18],
   ["atmosphereLayer",blend(p,12,27)*(1-blend(p,36,48)),1+Math.max(0,p-18)*.003,(p-18)*-1.1,0,.32],
   ["cloudLayer",blend(p,34,49)*(1-blend(p,56,67)),1+Math.max(0,p-40)*.004,(p-40)*-1.5,0,.48],
   ["terrainLayer",blend(p,54,67)*(1-blend(p,75,84)),1+Math.max(0,p-60)*.008,(p-60)*-2.2,0,.72],
   ["cityLayer",blend(p,73,84)*(1-blend(p,91,97)),1+Math.max(0,p-78)*.018,(p-78)*-4,0,.9],
   ["spaceportLayer",blend(p,89,98),1+Math.max(0,p-94)*.045,(p-94)*-9,0,1.15]
  ];
  layers.forEach(([id,opacity,scale,stageY,stageX,depth])=>{
   const x=cameraX*depth+stageX,y=cameraY*depth+stageY;
   el(id)?.setAttribute("opacity",String(opacity));
   el(id)?.setAttribute("transform",`translate(${450*(1-scale)+x} ${470*(1-scale)+y}) rotate(${cameraRoll*depth} 450 235) scale(${scale})`);
  });
  const stage=sceneStage(p);
  if(el("flightPhase"))el("flightPhase").textContent=landed?"SPACEPORT TOUCHDOWN CONFIRMED":failed?"CRAFT LOST / INCIDENT RECORDED":stage+" · "+(12.4*(1-p/100)).toFixed(1)+" KM";
 };
 const autopilotPhase=()=>{
  if(progress<18)return "PROFILE: ORBITAL VECTOR / CENTERLINE";
  if(progress<40)return "PROFILE: ATMOSPHERIC ENTRY";
  if(progress<65)return "PROFILE: CLOUD BREAK / TERRAIN ACQUISITION";
  if(progress<82)return "PROFILE: FINAL APPROACH / PAD "+String(assignedLandingPad).padStart(2,"0");
  if(progress<100)return "PROFILE: LANDING PADS DEPLOYED";
  return "PROFILE: TOUCHDOWN";
 };
 const announceFlightPhase=()=>{
  const phase=progress<18?"orbital":progress<40?"entry":progress<65?"cloudbreak":progress<82?"final":"landing";
  if(phase===lastAnnouncedStage)return;
  lastAnnouncedStage=phase;
  const messages={
   orbital:["Approach corridor acquired. Autopilot engaged. Shuttle is aligning for planetary descent.","FLIGHT COMPUTER // APPROACH PROFILE"],
   entry:["Now entering the atmosphere. Thermal load rising. Autopilot is holding the assigned flight corridor.","FLIGHT COMPUTER // ATMOSPHERIC ENTRY"],
   cloudbreak:["Cloud break in progress. Terrain radar is acquiring the installation. Stand by for landing assignment.","FLIGHT COMPUTER // TERRAIN ACQUISITION"],
   final:["Now on final approach, entering critical corridor. Autopilot engaged. Landing at pad "+assignedLandingPad+". Landing gear deploying automatically.","TOWER // FINAL APPROACH / PAD "+String(assignedLandingPad).padStart(2,"0")],
   landing:["Landing pad "+assignedLandingPad+" in sight. Final descent initiated. Maintain restraint unless you choose to disengage autopilot.","TOWER // LANDING SEQUENCE / PAD "+String(assignedLandingPad).padStart(2,"0")]
  };
  const [message,call]=messages[phase];announce(message,call);
 };
 const render=()=>{
  if(autopilot&&!landed&&!failed){
   // Continuous training profile: ease from 180 m/s to 65 m/s over the full approach.
   const desiredSpeed=180-115*smoothstep(progress/100);
   throttle.value=String(clamp(Math.round(desiredSpeed/2.65),0,100));
   // Proportional centreline correction drives the visible lateral-vector slider.
   heading.value=String(Math.round(clamp(-offset*.45,-35,35)));
   if(progress>=78&&!padsDeployed){
    padsDeployed=true;
    say("Autopilot has deployed the landing pads at the final-approach gate. Locks are confirmed; maintaining centerline and reducing to touchdown speed.","AUTOPILOT // LANDING PADS DEPLOYED");
   }
  }
  const laneWidth=progress<70?520-progress*3:310-(progress-70)*5;
  const ratio=offset/Math.max(1,laneWidth/2);
  el("speedReadout").textContent=Math.round(speed);
  el("boardSpeedReadout").textContent=Math.round(speed);
  el("altitudeReadout").textContent=Math.max(0,Math.round(altitude)).toLocaleString();
  el("boardAltitudeReadout").textContent=Math.max(0,Math.round(altitude)).toLocaleString();
  el("offsetReadout").textContent=Math.round(offset);
  el("boardOffsetReadout").textContent=Math.round(offset);
  el("distanceReadout").textContent=Math.max(0,(12.4*(1-progress/100))).toFixed(1);
  el("boardDistanceReadout").textContent=Math.max(0,(12.4*(1-progress/100))).toFixed(1);
  el("flightPhase").textContent=landed?"TOUCHDOWN CONFIRMED":failed?"CRAFT LOST / INCIDENT RECORDED":`FINAL APPROACH · ${(12.4*(1-progress/100)).toFixed(1)} KM`;
  el("limitReadout").textContent=limit()+" m/s";
  el("corridorReadout").textContent=Math.abs(offset)<laneWidth*.34?"NOMINAL":Math.abs(offset)<laneWidth*.5?"CAUTION":"BREACH";
  el("gearReadout").textContent=padsDeployed?"DEPLOYED":progress>78?"AUTO DEPLOY":"STOWED";
  el("sceneStatus").textContent=Math.abs(offset)>laneWidth*.5?"FLIGHT LANE BREACH":speed>limit()?"OVERSPEED WARNING":"CORRIDOR NOMINAL";
  el("throttleValue").textContent=throttle.value+"%";
  el("headingValue").textContent=Number(heading.value)===0?"CENTER":(heading.value<0?"PORT ":"STARBOARD ")+Math.abs(heading.value)+"%";
  thrusters.forEach((control,i)=>{const value=Number(control.value);const angle=Number(gimbals[i].value);el("thruster"+(i+1)+"Value").textContent=value+"%";el("gimbal"+(i+1)+"Value").textContent=angle+"°";const nozzleIds=["nozzle-port-a","nozzle-starboard-a","nozzle-port-b","nozzle-starboard-b"];const flameIds=["flame-port-a","flame-starboard-a","flame-port-b","flame-starboard-b"];const bases=["translate(113 84)","translate(307 84)","translate(113 185)","translate(307 185)"];el(nozzleIds[i]).setAttribute("transform",bases[i]+" rotate("+angle+")");el(flameIds[i]).setAttribute("opacity",String(value/100));el(flameIds[i]).setAttribute("transform","scale(1 "+(.35+value/100)+")");});
  const yaw=Number(yawControl?.value||0),pitch=Number(pitchControl?.value||0),roll=Number(rollControl?.value||0);
  // Translate pilot inputs into a camera-relative view, not just decorative instrument readouts.
  const scene=el("flightScene");
  if(scene){
   const cameraLaneWidth=progress<70?520-progress*3:310-(progress-70)*5;
   const lateral=clamp(offset/Math.max(1,cameraLaneWidth*.5),-1,1);
   const bank=clamp(roll*.55+heading.value*.035+lateral*5,-18,18);
   const nose=clamp(pitch*.42+(speed-90)*.018,-12,12);
   const drift=clamp(-lateral*24+yaw*.22,-42,42);
   const descent=clamp((progress-18)*.035,-1,3);
   // The world layers already receive the shared camera transform below.
   // Keep only optical response here; applying a second SVG transform would double-count pilot input.
   scene.style.transform="none";
   scene.style.transformOrigin="50% 52%";
   scene.style.filter=`saturate(${1.02+Math.min(.22,progress*.002)}) contrast(1.04)`;
   el("flightScene").parentElement.style.setProperty("--canopy-bank",bank+"deg");
   el("flightScene").parentElement.style.setProperty("--canopy-drift",drift+"px");
  }
  if(el("planCraft"))el("planCraft").setAttribute("transform","rotate("+yaw+" 210 125)");
  if(el("yawValue"))el("yawValue").textContent=yaw+"°";
  if(el("yawControlValue"))el("yawControlValue").textContent=yaw+"°";
  if(el("pitchCraft"))el("pitchCraft").setAttribute("transform","rotate("+pitch+" 110 47)");
  if(el("rollCraft"))el("rollCraft").setAttribute("transform","rotate("+roll+" 110 47)");
  if(el("pitchValue"))el("pitchValue").textContent=pitch+"°";
  if(el("rollValue"))el("rollValue").textContent=roll+"°";
  if(el("pitchControlValue"))el("pitchControlValue").textContent=pitch+"°";
  if(el("rollControlValue"))el("rollControlValue").textContent=roll+"°";
  const heat=clamp((speed-95)/125,0,1)*clamp(progress/35,0,1);el("reentryHeatField").setAttribute("opacity",String(heat*.85));document.body.classList.toggle("entry-vibration",heat>.18);document.body.classList.toggle("severe-entry",heat>.68);
  announceFlightPhase();
  updateWorld();
  updateAudio();
  window.raWWarPlanetRenderer?.update({
   progress,
   yaw:yaw*Math.PI/180,
   pitch:pitch*Math.PI/180,
   roll:roll*Math.PI/180,
   offset
  });
  el("flightObjective").textContent=landed?"OBJECTIVE COMPLETE":failed?"RECOVERY REQUIRED":"OBJECTIVE: LAND WITHIN THE FLIGHT ENVELOPE";
  if(el("hudAltitude"))el("hudAltitude").textContent=Math.max(0,Math.round(altitude)).toLocaleString()+" M";
  if(el("hudVertical"))el("hudVertical").textContent="-"+Math.round(speed*.1)+" M/S";
  if(el("hudThermal"))el("hudThermal").textContent=heat>.65?"CRITICAL":heat>.25?"ELEVATED":"NOMINAL";
  if(el("hudAlignment"))el("hudAlignment").textContent=Math.abs(offset)<50?"ALIGNMENT: CENTER":"ALIGNMENT: "+(offset<0?"PORT":"STARBOARD");
  if(el("hullTemp"))el("hullTemp").textContent=Math.round(284+heat*480)+" K";
  if(el("busVoltage"))el("busVoltage").textContent=Math.round(820-heat*90)+" V";
  if(el("busCurrent"))el("busCurrent").textContent=Math.round(42+thrusters.reduce((s,c)=>s+Number(c.value),0)*.18)+" A";
  if(el("landingPadStatus"))el("landingPadStatus").textContent=padsDeployed?"PADS DEPLOYED · LOCKS VERIFIED":"PADS STOWED · DEPLOYMENT READY";
  if(el("landingPads"))el("landingPads").setAttribute("opacity",padsDeployed?"1":"0");
  if(el("deployPadsButton"))el("deployPadsButton").textContent=padsDeployed?"RETRACT LANDING PADS":"DEPLOY LANDING PADS";
  if(el("autopilotStatus"))el("autopilotStatus").textContent=autopilot?"ENGAGED · "+autopilotPhase():"STANDBY · PILOT HAS CONTROL";
  if(el("autopilotButton")){el("autopilotButton").textContent=autopilot?"DISENGAGE AUTOPILOT":"ENGAGE AUTOPILOT";el("autopilotButton").setAttribute("aria-pressed",String(autopilot));el("autopilotButton").parentElement.classList.toggle("engaged",autopilot);}
  const approachRange=12.4*(1-progress/100),laneLimit=limit();
  if(landed)guidance("landed","Touchdown complete. All approach controls are standing by.","FLIGHT DIRECTOR // LANDED");
  else if(failed)guidance("aborted","Approach aborted. Use the recovery vector before attempting another landing.","FLIGHT DIRECTOR // RECOVERY REQUIRED");
  else if(progress>=78&&!padsDeployed)guidance("deploy-pads","Deploy the landing pads now. Confirm deployment before committing to touchdown.","ACTION REQUIRED // LANDING PADS",["deployPadsButton"]);
  else if(speed>laneLimit)guidance("reduce-speed","We need to reduce thrust. We're coming in too fast for this approach.","CORRECTIVE ACTION // REDUCE SPEED",["throttle","bankButton"]);
  else if(Math.abs(offset)>laneWidth*.34)guidance("correct-lane",offset>0?"We're drifting starboard. Bring the lateral vector back toward port to regain the centerline.":"We're drifting port. Bring the lateral vector back toward starboard to regain the centerline.","CORRECTIVE ACTION // CENTERLINE",["heading"]);
  else if(progress>55&&speed>laneLimit-18)guidance("prepare-speed","Prepare to reduce thrust. The next approach segment has a lower speed limit.","ADVISORY // SPEED REDUCTION",["throttle"]);
  else guidance("nominal","Flight path is within the current training envelope. Hold the centerline and monitor the next speed gate.","FLIGHT DIRECTOR // MONITOR");
  if(voiceButton){voiceButton.textContent=voiceEnabled?"VOICE CALLOUTS ON":"VOICE CALLOUTS OFF";voiceButton.setAttribute("aria-pressed",String(voiceEnabled));}
 };
 const finish=success=>{
  landed=success;failed=!success;if(!success)recordCrash();
  el("landingResult").hidden=false;
  el("landingTitle").textContent=success?"Touchdown confirmed.":"Crash recorded.";
  el("landingCopy").textContent=success?"The shuttle settles onto the platform. The tower confirms a safe landing. You made it home. From here, continue into the installation tour to see the people, facilities, and support systems that make a place like this work." :"The training scenario records a crash after the shuttle catastrophically leaves its flight envelope or reaches an unsafe touchdown. This is a scenario-level incident record, not a Physics-system collision result. Restart the approach to fly again.";
  announce(success?"Tower confirms touchdown at pad "+assignedLandingPad+". Landing clamps secure. Welcome to the installation.":"Shuttle 07 has suffered a catastrophic flight-envelope failure. Crash incident recorded. Restart the approach when ready.","FLIGHT CONTROL // "+(success?"LANDING CONFIRMED":"CRASH RECORDED"));
  cancelAnimationFrame(raf);raf=0;render();
 };
 const tick=t=>{
  if(!last)last=t;const dt=Math.min(.05,(t-last)/1000);last=t;
  if(!landed&&!failed){
   // Autopilot owns its guidance commands only while engaged. Disengaging it
   // leaves throttle and lateral-vector inputs entirely in the pilot's hands.
   if(autopilot){
    const guidedSpeed=180-115*smoothstep(progress/100);
    throttle.value=String(clamp(Math.round(guidedSpeed/2.65),0,100));
    heading.value=String(Math.round(clamp(-offset*.45,-35,35)));
   }
   const pilotTarget=Number(throttle.value)*2.65;
   speed+=clamp(pilotTarget-speed,-38*dt,24*dt);
   if(banking>0){speed=Math.max(0,speed-72*dt);banking=Math.max(0,banking-dt);}
   offset+=Number(heading.value)*1.55*dt;
   progress+=Math.max(0,speed)/260*dt*5.2;
   if(progress>=78&&!padsDeployed){
    padsDeployed=true;
    say("Final-approach gate confirmed. Landing pads deployed automatically; locks are verified. Maintain centerline through touchdown.","LANDING SYSTEM // AUTO DEPLOYED");
   }
   altitude=Math.max(0,400000-progress*4000);
   const width=progress<70?520-progress*3:310-(progress-70)*5;
   if(Math.abs(offset)>width*.5){
    say("Shuttle, you have left your assigned flight lane. Correct immediately. Tower is calculating an emergency recovery vector.","WARNING // FLIGHT LANE DEVIATION");
    if(Math.abs(offset)>width*.82){failed=true;finish(false);}
   }else if(speed>limit()+28){
    say("You are above the speed envelope for this segment. Reduce thrust now or we will call you off.","WARNING // OVERSPEED");
   }else if(progress>68&&speed>limit()){
    say("Final approach speed is too high. Use a lateral bank to bleed velocity before the platform.","TOWER // REDUCE SPEED");
   }else if(progress>78){
    say("Landing gear is down. Keep the nose aligned. Small corrections only from here.","TOWER // LANDING CLEARANCE PENDING");
   }
   if(progress>=100){
    if(padsDeployed&&speed>=28&&speed<=92&&Math.abs(offset)<95)finish(true);
    else finish(false);
   }
   render();
  }
  if(!landed&&!failed)raf=requestAnimationFrame(tick);
 };
 const start=(suppressAnnouncement=false)=>{cancelAnimationFrame(raf);autopilot=true;padsDeployed=false;speed=180;offset=0;progress=0;altitude=400000;banking=0;landed=false;failed=false;recoveryUsed=false;last=0;lastAnnouncedStage="orbital";assignedLandingPad=7;throttle.value=68;heading.value=0;thrusters.forEach(control=>control.value=35);gimbals.forEach(control=>control.value=0);if(yawControl)yawControl.value=0;if(pitchControl)pitchControl.value=0;if(rollControl)rollControl.value=0;el("landingResult").hidden=true;el("vectorPanel").hidden=true;if(!suppressAnnouncement)announce("Welcome aboard. Shuttle systems nominal. Autopilot engaged. We are beginning the standard planetary arrival sequence. You may disengage autopilot at any time to take manual control.","FLIGHT COMPUTER // ARRIVAL SEQUENCE");render();raf=requestAnimationFrame(tick);};

 // Direct canopy look: drag the forward window to look around from the pilot seat.
 // The same attitude controls drive the shared world camera and remain synchronized with the instruments.
 const flightViewport=el("flightScene")?.closest(".flight-screen");
 let lookPointer=null,lastLookX=0,lastLookY=0;
 flightViewport?.addEventListener("pointerdown",event=>{
  if(event.button!==0||event.target.closest("button,input,a"))return;
  lookPointer=event.pointerId;lastLookX=event.clientX;lastLookY=event.clientY;
  flightViewport.setPointerCapture?.(lookPointer);
  flightViewport.classList.add("looking");
 });
 flightViewport?.addEventListener("pointermove",event=>{
  if(lookPointer!==event.pointerId)return;
  const dx=event.clientX-lastLookX,dy=event.clientY-lastLookY;
  lastLookX=event.clientX;lastLookY=event.clientY;
  if(yawControl)yawControl.value=String(clamp(Number(yawControl.value)-dx*.18,-180,180));
  if(pitchControl)pitchControl.value=String(clamp(Number(pitchControl.value)+dy*.16,-65,65));
  render();
 });
 const endLook=event=>{
  if(lookPointer!==event.pointerId)return;
  lookPointer=null;flightViewport?.classList.remove("looking");
 };
 document.addEventListener("keydown",event=>{
  if(event.target.closest("input,textarea,select,button,[contenteditable=true]"))return;
  const yawStep=event.shiftKey?8:3,pitchStep=event.shiftKey?6:2;
  if(event.key==="ArrowLeft"&&yawControl){yawControl.value=String(clamp(Number(yawControl.value)-yawStep,-180,180));event.preventDefault();render();}
  else if(event.key==="ArrowRight"&&yawControl){yawControl.value=String(clamp(Number(yawControl.value)+yawStep,-180,180));event.preventDefault();render();}
  else if(event.key==="ArrowUp"&&pitchControl){pitchControl.value=String(clamp(Number(pitchControl.value)-pitchStep,-65,65));event.preventDefault();render();}
  else if(event.key==="ArrowDown"&&pitchControl){pitchControl.value=String(clamp(Number(pitchControl.value)+pitchStep,-65,65));event.preventDefault();render();}
 });
 flightViewport?.addEventListener("pointerup",endLook);
 flightViewport?.addEventListener("pointercancel",endLook);
 yawControl?.addEventListener("input",render);pitchControl?.addEventListener("input",render);rollControl?.addEventListener("input",render);
 throttle.addEventListener("input",render);heading.addEventListener("input",render);thrusters.forEach(control=>control.addEventListener("input",render));gimbals.forEach(control=>control.addEventListener("input",render));
 if(voiceButton)voiceButton.addEventListener("click",()=>{
  voiceEnabled=!voiceEnabled;
  if(!voiceEnabled&&"speechSynthesis"in window)window.speechSynthesis.cancel();
  if(voiceEnabled&&!("speechSynthesis"in window)){voiceEnabled=false;say("This browser does not provide speech synthesis. Visual flight cues remain available.","VOICE // UNAVAILABLE");}
  render();
 });
 el("deployPadsButton")?.addEventListener("click",()=>{
  if(progress<65||padsDeployed){if(padsDeployed){padsDeployed=false;say("Landing pads retracted.","LANDING SYSTEM // RETRACTED");}else say("Landing pads are not yet cleared for deployment. Continue the approach.","LANDING SYSTEM // STANDBY");}
  else {padsDeployed=true;say("Landing pads deployed. Verify the locks and maintain a stable approach.","LANDING SYSTEM // DEPLOYED");}
  render();
 });
 el("autopilotButton")?.addEventListener("click",()=>{autopilot=!autopilot;if(autopilot){playSfx(240,.2,.04);announce("Autopilot engaged. Flight computer resuming the assigned planetary arrival profile.","AUTOPILOT // ENGAGED");}else{playSfx(135,.22,.05);announce("Autopilot disengaged. You have the controls. Manual flight authority transferred to the pilot. Stay aware of speed, alignment, and atmospheric loads.","AUTOPILOT // PILOT CONTROL");if(hasCrashed)showCrashWarning();}render();});
 el("bankButton").addEventListener("click",()=>{banking=2.1;heading.value=String(clamp(Number(heading.value),-25,25));say("Bank maneuver acknowledged. Lateral thrusters are bleeding off forward velocity. Recover to centerline when speed is inside the envelope.","MANEUVER // BANK / SPEED BLEED");render();});
 el("redirectButton").addEventListener("click",()=>{el("vectorPanel").hidden=!el("vectorPanel").hidden;});
 el("closeVector").addEventListener("click",()=>el("vectorPanel").hidden=true);
 el("recoverButton").addEventListener("click",()=>{offset=0;speed=Math.min(speed,135);progress=Math.max(0,progress-8);altitude=400000-progress*4000;heading.value=0;banking=0;failed=false;landed=false;recoveryUsed=true;el("landingResult").hidden=true;say("Emergency maneuver Alpha Seven. Shuttle redirected to the pre-calculated recovery point. Re-enter the flight corridor and resume approach.","EMERGENCY // ALPHA SEVEN");render();if(!raf){last=0;raf=requestAnimationFrame(tick);}});
 el("restartFlight").addEventListener("click",start);
 el("restartFlightFooter")?.addEventListener("click",start);
 sfxButton?.addEventListener("click",()=>setSfx(!sfxEnabled));
  const enterShipInterior=()=>{if(cockpitEntered)return;el("entryStage").hidden=true;el("shipInterior").hidden=false;window.raWWarShipInterior?.activate();};
  const enterCockpit=()=>{if(cockpitEntered)return;cockpitEntered=true;el("shipInterior").classList.add("closing");el("shipPosition").textContent="HATCH CLOSING // DEPARTURE SEQUENCE";initAudio();playSfx(320,.32,.07);announce("Autopilot engaged. Safe flight to the surface, sire.","FLIGHT COMPUTER // DEPARTURE");window.setTimeout(()=>{el("shipInterior").hidden=true;document.body.classList.remove("preflight");document.body.classList.add("immersive");el("cockpitShell").hidden=false;start(true);},1900);};
  // Boarding and taking the pilot's seat are separate semantic world actions.
  window.addEventListener("rawwar:userio-intent",event=>{
   const {semanticIntent,payload}=event.detail||{};
   if(semanticIntent?.name!=="world.interact")return;
   if(payload?.targetId==="station.shuttle-07.airlock"&&payload?.verb==="board")enterShipInterior();
   if(payload?.targetId==="ship.shuttle-07.pilot-seat"&&payload?.verb==="sit")enterCockpit();
  });
})();
