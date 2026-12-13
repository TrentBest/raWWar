/* raWWar hangar-bay first-person scene.
 * FSM_UserIO remains the input boundary; this module owns only this scene's
 * bounded presentation locomotion and never changes authoritative world state.
 */
(()=>{"use strict";
 const world=document.getElementById("hangarWorld"),scene=document.getElementById("hangarScene"),stage=document.getElementById("entryStage");
 if(!world||!scene||!stage||!window.raWWarUserIO)return;
 const state={x:0,z:0,yaw:0,pitch:0,keys:new Set(),last:0,raf:0};
 const registryPanel=document.getElementById("vehicleRegistry");
 const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
 const direction={forward:[0,-1],backward:[0,1],left:[-1,0],right:[1,0]};
 const publish=event=>{const detail=event.detail||{},name=detail.semanticIntent?.name,p=detail.payload||{};
  if(name==="player.move"&&detail.source==="keyboard"){
   if(p.phase==="start"&&direction[p.direction])state.keys.add(p.direction);
   if(p.phase==="stop")state.keys.delete(p.direction);
  }
  if(name==="player.look"&&detail.source==="mouse"){
   state.yaw=clamp(state.yaw+p.deltaX*.12,-72,72);
   state.pitch=clamp(state.pitch+p.deltaY*.08,-22,22);
  }
 };
 window.addEventListener("rawwar:userio-intent",publish);
 window.raWWarUserIO.setMode("fps");
 const active=()=>!document.hidden&&!stage.hidden&&(!registryPanel||registryPanel.hidden);
 const render=now=>{
  state.raf=0;
  if(!active()){state.keys.clear();return;}
  const dt=Math.min(.05,(now-state.last)/1000||0);state.last=now;
  let dx=0,dz=0;
  for(const key of state.keys){const v=direction[key];dx+=v[0];dz+=v[1];}
  const length=Math.hypot(dx,dz)||1;if(dx||dz){dx/=length;dz/=length;
   const angle=state.yaw*Math.PI/180,speed=5.2;
   state.x=clamp(state.x+(dx*Math.cos(angle)-dz*Math.sin(angle))*speed*dt,-13,13);
   state.z=clamp(state.z+(dx*Math.sin(angle)+dz*Math.cos(angle))*speed*dt,-30,9);
  }
  scene.style.setProperty("--walk-x",(state.x*45).toFixed(1)+"px");
  scene.style.setProperty("--walk-z",(state.z*45).toFixed(1)+"px");
  scene.style.setProperty("--look-yaw",state.yaw.toFixed(2)+"deg");
  scene.style.setProperty("--look-pitch",state.pitch.toFixed(2)+"deg");
  const board=document.querySelector(".craft-board");
  if(board)board.disabled=Math.hypot(state.x,state.z+18)>4.2;
  const pos=document.getElementById("hangarPosition");
  if(pos)pos.textContent="POSITION "+Math.round(state.x*10).toString().padStart(3,"0")+" / "+Math.round(state.z*10).toString().padStart(3,"0");
  if(active())state.raf=requestAnimationFrame(render);
 };
 const sync=()=>{
  if(active()&&!state.raf){state.last=0;state.raf=requestAnimationFrame(render);}
  else if(!active()){if(state.raf)cancelAnimationFrame(state.raf);state.raf=0;state.last=0;state.keys.clear();}
 };
 new MutationObserver(sync).observe(stage,{attributes:true,attributeFilter:["hidden"]});
 document.addEventListener("visibilitychange",sync);
 window.addEventListener("blur",()=>state.keys.clear());
 sync();

 // The hangar registry is a read-only presentation of raWWar's authored catalogues.
 // It never turns a catalogue entry into a live fleet, readiness, or Physics state.
 const registryToggle=document.getElementById("vehicleRegistryToggle");
 const registryClose=document.getElementById("vehicleRegistryClose");
 const registryList=document.getElementById("vehicleRegistryList");
 const registryDetail=document.getElementById("vehicleRegistryDetail");
 const registryStatus=document.getElementById("vehicleRegistryStatus");
 let cataloguePromise=null;
 const make=(tag,className,text)=>{
  const node=document.createElement(tag);
  if(className)node.className=className;
  if(text!==undefined)node.textContent=String(text);
  return node;
 };
 const valueText=value=>{
  if(typeof value==="string")return value;
  if(typeof value==="number")return String(value);
  if(typeof value==="boolean")return value?"yes":"no";
  return JSON.stringify(value);
 };
 const loadVehicleCatalogue=()=>{
  if(!cataloguePromise){
   cataloguePromise=Promise.all([
    fetch("data/vehicles.json",{cache:"no-cache"}).then(response=>{if(!response.ok)throw new Error("Vehicle catalogue request failed ("+response.status+").");return response.json();}),
    fetch("data/vehicle-chassis.json",{cache:"no-cache"}).then(response=>{if(!response.ok)throw new Error("Chassis catalogue request failed ("+response.status+").");return response.json();})
   ]).then(([vehicles,chassis])=>{
    if(vehicles.schema!=="raWWar.vehicle.v1"||!Array.isArray(vehicles.vehicles)||
       chassis.schema!=="raWWar.chassis-catalogue.v1"||!Array.isArray(chassis.chassis))
     throw new Error("The authored catalogue schema is not recognized.");
    const chassisById=new Map(chassis.chassis.map(item=>[item.id,item]));
    for(const vehicle of vehicles.vehicles){
     if(!vehicle.id||!vehicle.name||!vehicle.chassis||
        vehicle.chassis.id!==vehicle.chassisDefinition||
        !chassisById.has(vehicle.chassisDefinition))
      throw new Error("Vehicle-to-chassis identity validation failed for "+(vehicle.id||"unknown subject")+".");
    }
    return {vehicles:vehicles.vehicles,chassisById};
   });
  }
  return cataloguePromise;
 };
 const appendObject=(parent,title,object)=>{
  if(!object||typeof object!=="object"||Array.isArray(object))return;
  const section=make("section","registry-section");
  section.append(make("h4","",title));
  const list=make("dl","registry-facts");
  for(const [key,value] of Object.entries(object)){
   const term=make("dt","",key.replace(/([A-Z])/g," $1").replace(/_/g," "));
   const detail=make("dd","",valueText(value));
   list.append(term,detail);
  }
  section.append(list);parent.append(section);
 };
 const appendList=(parent,title,values)=>{
  if(!Array.isArray(values)||values.length===0)return;
  const section=make("section","registry-section");
  section.append(make("h4","",title));
  const list=make("ul","registry-tags");
  for(const value of values)list.append(make("li","",value));
  section.append(list);parent.append(section);
 };
 const appendDisclosure=(parent,title,callback)=>{
  const disclosure=make("details","registry-disclosure");
  disclosure.append(make("summary","",title));
  const body=make("div","registry-disclosure-body");
  callback(body);disclosure.append(body);parent.append(disclosure);
 };
 const renderVehicle=(vehicle,chassis)=>{
  registryDetail.replaceChildren();
  const header=make("div","registry-subject-head");
  header.append(make("div","eyebrow","CATALOGUE SUBJECT / "+vehicle.environment.toUpperCase()));
  header.append(make("h3","",vehicle.name));
  header.append(make("p","registry-subject-id",vehicle.id+" · "+vehicle.family+" · "+vehicle.role));
  header.append(make("p","registry-boundary","AUTHORED CONFIGURATION / NOT A BUILT OR ASSIGNED VEHICLE"));
  registryDetail.append(header);
  appendObject(registryDetail,"CONFIGURATION",vehicle.configuration);
  appendList(registryDetail,"CREW ROLES / NOT AN ASSIGNMENT",vehicle.crew);
  appendObject(registryDetail,"CAPACITY",vehicle.capacity);
  appendList(registryDetail,"READINESS PREREQUISITES / NOT A READINESS VERDICT",vehicle.readinessDependencies);
  appendList(registryDetail,"ELECTRONIC SYSTEM IDENTITIES",vehicle.electronicSystems);
  const envelope=make("section","registry-section");
  envelope.append(make("h4","","CHASSIS / "+chassis.name));
  envelope.append(make("p","registry-subject-id",chassis.id+" · "+chassis.environment));
  appendObject(envelope,"PHYSICAL ENVELOPE",{
   dryMassT:chassis.dryMassT,
   payloadKg:chassis.payloadKg,
   crewSeats:chassis.crewSeats,
   passengerSeats:chassis.passengerSeats,
   dimensionsM:chassis.dimensionsM
  });
  registryDetail.append(envelope);
  appendList(registryDetail,"HARDPOINTS",chassis.hardpoints);
  appendDisclosure(registryDetail,"POWER / THERMAL / MOBILITY / PROTECTION",body=>{
   appendObject(body,"POWER BUS",chassis.powerBus);
   appendObject(body,"THERMAL",chassis.thermal);
   appendObject(body,"MOBILITY",chassis.mobility);
   appendObject(body,"PROTECTION",chassis.protection);
  });
  appendDisclosure(registryDetail,"INTEGRATION / COMMISSIONING",body=>{
   appendObject(body,"INTEGRATION MODEL",vehicle.integrationModel);
   appendObject(body,"SERVICE PROFILE",chassis.service);
   appendList(body,"RESOURCE DEPENDENCIES",chassis.dependencies);
   appendList(body,"COMPATIBLE FAMILIES",chassis.compatibleFamilies);
  });
  appendDisclosure(registryDetail,"COMMANDER CONSEQUENCES",body=>{
   appendObject(body,"STRENGTHS AND WEAKNESSES",vehicle.commanderConsequences);
  });
  if(vehicle.cutSheet)registryDetail.append(make("p","registry-subject-id","CUT SHEET REF · "+vehicle.cutSheet));
  const note=make("p","registry-asset-note","3D PREVIEW UNAVAILABLE: this catalogue record does not link a verified model URI, coordinate frame, origin, or inspection pivot.");
  registryDetail.append(note);
 };
 const selectVehicle=(vehicle,chassisById)=>{
  for(const button of registryList.querySelectorAll("button[data-vehicle-id]")){
   const selected=button.dataset.vehicleId===vehicle.id;
   button.setAttribute("aria-pressed",String(selected));
  }
  const chassis=chassisById.get(vehicle.chassisDefinition);
  if(chassis)renderVehicle(vehicle,chassis);
 };
 const populateRegistry=async()=>{
  if(registryList.dataset.loaded==="true")return;
  registryStatus.textContent="VALIDATING AUTHORED VEHICLE AND CHASSIS RECORDS…";
  try{
   const catalogue=await loadVehicleCatalogue();
   registryList.replaceChildren();
   for(const vehicle of catalogue.vehicles){
    const button=make("button","registry-subject-button");
    button.type="button";button.dataset.vehicleId=vehicle.id;button.setAttribute("aria-pressed","false");
    button.append(make("strong","",vehicle.name));
    button.append(make("small","",vehicle.environment+" / "+vehicle.role));
    button.addEventListener("click",()=>selectVehicle(vehicle,catalogue.chassisById));
    registryList.append(button);
   }
   registryList.dataset.loaded="true";
   registryStatus.textContent=catalogue.vehicles.length+" AUTHORED RECORDS VERIFIED / LOCAL READ-ONLY VIEW";
   if(catalogue.vehicles.length)selectVehicle(catalogue.vehicles[0],catalogue.chassisById);
  }catch(error){
   cataloguePromise=null;
   registryStatus.textContent="CATALOGUE UNAVAILABLE / "+(error?.message||"Unknown loading error");
   registryDetail.replaceChildren(make("p","registry-placeholder","The hangar registry could not load the authored catalogue. No vehicle status has been inferred."));
  }
 };
 const openRegistry=()=>{
  if(!registryPanel||!registryToggle)return;
  registryPanel.hidden=false;registryToggle.setAttribute("aria-expanded","true");
  state.keys.clear();sync();populateRegistry();
 };
 const closeRegistry=()=>{
  if(!registryPanel||!registryToggle)return;
  registryPanel.hidden=true;registryToggle.setAttribute("aria-expanded","false");
  state.keys.clear();sync();registryToggle.focus();
 };
 registryToggle?.addEventListener("click",openRegistry);
 registryClose?.addEventListener("click",closeRegistry);
 document.addEventListener("keydown",event=>{
  if(event.key==="Escape"&&registryPanel&&!registryPanel.hidden){event.stopPropagation();closeRegistry();}
 });

})();