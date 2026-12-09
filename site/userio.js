/* raWWar source adapter for the FSM_UserIO semantic boundary.
 * Browser/device events are observations. SemanticIntent-shaped values carry
 * application meaning; the world host still owns policy and execution.
 */
(()=>{
 "use strict";
 const intentEvent="rawwar:userio-intent";
 const ignored=target=>!!target?.closest("input,textarea,select,button,a,[contenteditable=true],[data-userio-ignore]");
 const publish=(name,payload={},source="browser")=>{
  const semanticIntent=Object.freeze({name,protocolId:null});
  const envelope=Object.freeze({semanticIntent,source,payload:Object.freeze({...payload}),observedAt:performance.now()});
  window.dispatchEvent(new CustomEvent(intentEvent,{detail:envelope}));
  return envelope;
 };
 const keys=new Map([["w","forward"],["s","backward"],["a","left"],["d","right"],[" ","jump"]]);
 const activeDirections=new Set();
 let pointer=null,mode="point-click";
 const stopMovement=()=>{
  for(const direction of activeDirections)publish("player.move",{direction,phase:"stop"},"keyboard");
  activeDirections.clear();
 };
 document.addEventListener("click",event=>{
  const target=event.target.closest("[data-userio-interactable]");
  if(target){
   publish("world.interact",{targetId:target.dataset.userioInteractable,verb:target.dataset.userioVerb||"activate"},"mouse");
   return;
  }
  const surface=event.target.closest("[data-userio-world]");
  if(mode==="fps"||!surface||ignored(event.target))return;
  const bounds=surface.getBoundingClientRect();
  if(!bounds.width||!bounds.height)return;
  publish("player.move-to",{
   x:Math.max(0,Math.min(1,(event.clientX-bounds.left)/bounds.width)),
   y:Math.max(0,Math.min(1,(event.clientY-bounds.top)/bounds.height)),
   surfaceId:surface.dataset.userioWorld
  },"mouse");
 },true);
 document.addEventListener("keydown",event=>{
  if(mode!=="fps"||event.repeat||ignored(event.target))return;
  const direction=keys.get(event.key.toLowerCase());
  if(!direction)return;
  event.preventDefault();
  if(activeDirections.has(direction))return;
  activeDirections.add(direction);
  publish("player.move",{direction,phase:"start",sprint:event.shiftKey},"keyboard");
 });
 document.addEventListener("keyup",event=>{
  const direction=keys.get(event.key.toLowerCase());
  if(!direction||!activeDirections.has(direction))return;
  event.preventDefault();
  activeDirections.delete(direction);
  publish("player.move",{direction,phase:"stop"},"keyboard");
 });
 // Prefer pointer lock for a conventional desktop FPS camera. If the browser
 // denies it or does not implement it, retain click-and-drag look as a fallback.
 const releaseLookCapture=()=>{
  pointer=null;
  if(document.pointerLockElement&&typeof document.exitPointerLock==="function")document.exitPointerLock();
 };
 document.addEventListener("pointerdown",event=>{
  if(mode!=="fps")return;
  const surface=event.target.closest("[data-userio-look]");
  if(!surface||event.button!==0||ignored(event.target))return;
  pointer={id:event.pointerId,x:event.clientX,y:event.clientY,surface};
  if(typeof surface.requestPointerLock==="function"){
   try{
    const request=surface.requestPointerLock();
    if(request&&typeof request.catch==="function")request.catch(()=>{});
   }catch{/* Drag-to-look remains available when capture is unavailable. */}
  }
 });
 document.addEventListener("pointermove",event=>{
  if(mode!=="fps")return;
  if(document.pointerLockElement){
   const surface=document.pointerLockElement;
   const dx=event.movementX||0,dy=event.movementY||0;
   if(dx||dy)publish("player.look",{deltaX:dx,deltaY:dy,surfaceId:surface.dataset.userioLook||null,captured:true},"mouse");
   return;
  }
  if(!pointer||pointer.id!==event.pointerId)return;
  const dx=event.clientX-pointer.x,dy=event.clientY-pointer.y;
  pointer.x=event.clientX;pointer.y=event.clientY;
  if(dx||dy)publish("player.look",{deltaX:dx,deltaY:dy,surfaceId:pointer.surface.dataset.userioLook,captured:false},"mouse");
 });
 document.addEventListener("pointerlockchange",()=>{
  if(document.pointerLockElement)pointer=null;
  else if(mode==="fps")stopMovement();
 });
 const release=event=>{if(pointer&&pointer.id===event.pointerId)pointer=null;};
 document.addEventListener("pointerup",release);
 document.addEventListener("pointercancel",release);
 window.addEventListener("blur",()=>{stopMovement();releaseLookCapture();});
 document.addEventListener("visibilitychange",()=>{if(document.hidden){stopMovement();releaseLookCapture();}});
 window.raWWarUserIO=Object.freeze({
  eventName:intentEvent,
  get mode(){return mode;},
  get lookCaptured(){return !!document.pointerLockElement;},
  setMode(next){
   if(!["point-click","fps","myvr"].includes(next))throw new RangeError("Unsupported input mode.");
   if(next!==mode){stopMovement();releaseLookCapture();mode=next;}
   return mode;
  },
  publish,
  // MyVR and other tracked-form adapters submit the same semantic intents.
  submit(name,payload={},source="external-form"){
   if(typeof name!=="string"||!name.trim())throw new TypeError("A semantic intent name is required.");
   return publish(name,payload,source);
  },
  submitVR(name,payload={}){return publish(name,payload,"myvr");}
 });
})();
