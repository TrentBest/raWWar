/* Shared browser validation for the authored vehicle/chassis inspection catalogues.
 * This mirrors the raWWar C# inspection loader's identity and shape guarantees.
 * It validates authored records only; it does not infer fleet or operational state.
 */
(()=>{"use strict";
 const isRecord=value=>value!==null&&typeof value==="object"&&!Array.isArray(value);
 const requiredString=(owner,property,label)=>{
  const value=owner?.[property];
  if(typeof value!=="string"||!value.trim())throw new Error(label+" requires a non-empty "+property+".");
  return value;
 };
 const requiredObject=(owner,property,label)=>{
  const value=owner?.[property];
  if(!isRecord(value))throw new Error(label+" requires an object "+property+".");
  return value;
 };
 const uniqueStrings=(owner,property,label)=>{
  const values=owner?.[property];
  if(!Array.isArray(values))throw new Error(label+" requires an array "+property+".");
  const seen=new Set();
  for(const value of values){
   if(typeof value!=="string"||!value.trim()||seen.has(value))
    throw new Error(label+" contains an invalid or duplicate "+property+" entry.");
   seen.add(value);
  }
  return values;
 };
 const positiveFinite=(owner,property,label)=>{
  const value=owner?.[property];
  if(typeof value!=="number"||!Number.isFinite(value)||value<=0)
   throw new Error(label+" requires a positive finite "+property+".");
 };
 const nonNegativeInteger=(owner,property,label)=>{
  const value=owner?.[property];
  if(!Number.isInteger(value)||value<0)
   throw new Error(label+" requires a non-negative integer "+property+".");
 };
 const validate=(vehiclesDocument,chassisDocument)=>{
  if(!isRecord(vehiclesDocument)||vehiclesDocument.schema!=="raWWar.vehicle.v1"||
     !Array.isArray(vehiclesDocument.vehicles))
   throw new Error("Expected raWWar.vehicle.v1 with a vehicles array.");
  if(!isRecord(chassisDocument)||chassisDocument.schema!=="raWWar.chassis-catalogue.v1"||
     !Array.isArray(chassisDocument.chassis))
   throw new Error("Expected raWWar.chassis-catalogue.v1 with a chassis array.");
  requiredObject(chassisDocument,"unitPolicy","Chassis catalogue");
  const chassisById=new Map();
  for(const chassis of chassisDocument.chassis){
   const id=requiredString(chassis,"id","Chassis record");
   const label="Chassis '"+id+"'";
   requiredString(chassis,"name",label);
   requiredString(chassis,"environment",label);
   if(chassisById.has(id))throw new Error("Duplicate chassis identity '"+id+"'.");
   positiveFinite(chassis,"dryMassT",label);
   positiveFinite(chassis,"payloadKg",label);
   nonNegativeInteger(chassis,"crewSeats",label);
   nonNegativeInteger(chassis,"passengerSeats",label);
   const dimensions=requiredObject(chassis,"dimensionsM",label);
   for(const axis of ["length","width","height"])positiveFinite(dimensions,axis,label+" dimensions");
   uniqueStrings(chassis,"hardpoints",label);
   for(const property of ["powerBus","thermal","mobility","protection","service"])
    requiredObject(chassis,property,label);
   uniqueStrings(chassis,"dependencies",label);
   uniqueStrings(chassis,"compatibleFamilies",label);
   chassisById.set(id,chassis);
  }
  const vehicleIds=new Set();
  for(const vehicle of vehiclesDocument.vehicles){
   const id=requiredString(vehicle,"id","Vehicle record");
   const label="Vehicle '"+id+"'";
   if(vehicleIds.has(id))throw new Error("Duplicate vehicle identity '"+id+"'.");
   vehicleIds.add(id);
   requiredString(vehicle,"name",label);
   const environment=requiredString(vehicle,"environment",label);
   requiredString(vehicle,"family",label);
   requiredString(vehicle,"role",label);
   const nestedChassisId=requiredString(requiredObject(vehicle,"chassis",label),"id",label+" chassis");
   const canonicalChassisId=requiredString(vehicle,"chassisDefinition",label);
   if(nestedChassisId!==canonicalChassisId)
    throw new Error(label+" has conflicting nested and canonical chassis identities.");
   const chassis=chassisById.get(canonicalChassisId);
   if(!chassis)throw new Error(label+" references unknown chassis '"+canonicalChassisId+"'.");
   if(environment!==chassis.environment)
    throw new Error(label+" and chassis '"+canonicalChassisId+"' have different environments.");
   requiredObject(vehicle,"configuration",label);
   uniqueStrings(vehicle,"crew",label);
   requiredObject(vehicle,"capacity",label);
   uniqueStrings(vehicle,"readinessDependencies",label);
   requiredObject(vehicle,"commanderConsequences",label);
   uniqueStrings(vehicle,"electronicSystems",label);
   requiredObject(vehicle,"integrationModel",label);
   if(Object.hasOwn(vehicle,"cutSheet"))requiredString(vehicle,"cutSheet",label);
  }
  if(vehicleIds.size===0)throw new Error("The vehicle catalogue contains no inspection subjects.");
  return {vehicles:vehiclesDocument.vehicles,chassisById};
 };
 window.raWWarVehicleCatalogueContract=Object.freeze({validate});
})();
