import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { runInNewContext } from "node:vm";

const read = path => readFileSync(new URL(path, import.meta.url), "utf8");
const vehiclesDocument = JSON.parse(read("../data/vehicles.json"));
const chassisDocument = JSON.parse(read("../data/vehicle-chassis.json"));
const html = read("../site/index.html");
const script = read("../site/hangar.js");
const catalogueContractScript = read("../site/vehicle-catalogue-contract.js");
const catalogueContractWindow = {};
runInNewContext(catalogueContractScript, { window: catalogueContractWindow });
const validateCatalogue = catalogueContractWindow.raWWarVehicleCatalogueContract.validate;
const pagesWorkflow = read("../.github/workflows/pages.yml");

test("authored vehicle catalogue has stable unique subjects and valid chassis crosswalks", () => {
  assert.equal(vehiclesDocument.schema, "raWWar.vehicle.v1");
  assert.equal(chassisDocument.schema, "raWWar.chassis-catalogue.v1");
  assert.equal(vehiclesDocument.vehicles.length, 10);
  const chassisById = new Map(chassisDocument.chassis.map(chassis => [chassis.id, chassis]));
  assert.equal(chassisById.size, chassisDocument.chassis.length);
  const vehicleIds = new Set();
  for (const vehicle of vehiclesDocument.vehicles) {
    assert.ok(vehicle.id && !vehicleIds.has(vehicle.id), "vehicle IDs must be non-empty and unique");
    vehicleIds.add(vehicle.id);
    assert.equal(vehicle.chassis.id, vehicle.chassisDefinition);
    assert.ok(chassisById.has(vehicle.chassisDefinition), "canonical chassis must resolve");
    assert.equal(vehicle.environment, chassisById.get(vehicle.chassisDefinition).environment);
    assert.equal(typeof vehicle.configuration, "object");
    assert.ok(Array.isArray(vehicle.crew));
    assert.equal(typeof vehicle.capacity, "object");
    assert.ok(Array.isArray(vehicle.readinessDependencies));
    assert.ok(Array.isArray(vehicle.electronicSystems));
    assert.equal(typeof vehicle.integrationModel, "object");
  }
});

test("numeric and mixed-type authored values remain native JSON values", () => {
  const starfighter = vehiclesDocument.vehicles.find(vehicle => vehicle.id === "vehicle.starfighter_mk1");
  const scout = vehiclesDocument.vehicles.find(vehicle => vehicle.id === "vehicle.scout_mk1");
  assert.equal(typeof starfighter.configuration.missiles, "number");
  assert.equal(typeof scout.capacity.crew, "number");
  assert.equal(typeof scout.capacity.cargo, "string");
});

test("hangar exposes an accessible, honest read-only registry surface", () => {
  for (const id of ["vehicleRegistryToggle", "vehicleRegistry", "vehicleRegistryClose",
    "vehicleRegistryStatus", "vehicleRegistryList", "vehicleRegistryDetail"]) {
    assert.equal((html.match(new RegExp('id="' + id + '"', "g")) || []).length, 1, id + " must occur exactly once");
  }
  assert.match(html, /OPEN HANGAR REGISTRY/);
  assert.match(html, /AUTHORED VEHICLE RECORDS \/ READ ONLY/);
  assert.match(html, /NO LIVE FLEET STATE/);
  assert.match(html, /NO MODEL URI OR VERIFIED PREVIEW FRAME IS LINKED IN THIS CATALOGUE/);
});

test("browser registry validates catalogue identities and uses safe DOM text APIs", () => {
  assert.match(script, /fetch\("data\/vehicles\.json"/);
  assert.match(script, /fetch\("data\/vehicle-chassis\.json"/);
  assert.match(script, /raWWarVehicleCatalogueContract\.validate/);
  assert.match(script, /document\.createElement/);
  assert.match(script, /textContent/);
  assert.doesNotMatch(script, /innerHTML/);
  assert.match(script, /aria-pressed/);
  assert.match(script, /event\.key==="Escape"/);
  assert.match(script, /3D PREVIEW UNAVAILABLE/);
});

test("Pages artifact includes the exact authored catalogues consumed by the browser", () => {
  assert.match(pagesWorkflow, /cp data\/vehicles\.json data\/vehicle-chassis\.json _site\/data\//);
  assert.match(pagesWorkflow, /data\/vehicles\.json/);
  assert.match(pagesWorkflow, /data\/vehicle-chassis\.json/);
  assert.match(pagesWorkflow, /vehicle-inspection-browser-contract\.test\.mjs/);
});

test("browser validator rejects duplicate identities and invalid vehicle/chassis crosswalks", () => {
  const clone = value => JSON.parse(JSON.stringify(value));
  const validVehicles = clone(vehiclesDocument);
  const validChassis = clone(chassisDocument);
  const validated = validateCatalogue(validVehicles, validChassis);
  assert.equal(validated.vehicles.length, vehiclesDocument.vehicles.length);
  assert.equal(validated.chassisById.size, chassisDocument.chassis.length);

  const duplicateChassis = clone(validChassis);
  duplicateChassis.chassis.push(clone(duplicateChassis.chassis[0]));
  assert.throws(() => validateCatalogue(clone(validVehicles), duplicateChassis), /Duplicate chassis identity/);

  const duplicateVehicle = clone(validVehicles);
  duplicateVehicle.vehicles.push(clone(duplicateVehicle.vehicles[0]));
  assert.throws(() => validateCatalogue(duplicateVehicle, clone(validChassis)), /Duplicate vehicle identity/);

  const mismatchedEnvironment = clone(validVehicles);
  mismatchedEnvironment.vehicles[0].environment = "orbital_space";
  assert.throws(() => validateCatalogue(mismatchedEnvironment, clone(validChassis)), /different environments/);

  const conflictingIdentity = clone(validVehicles);
  conflictingIdentity.vehicles[0].chassis.id = "chassis.not_the_canonical_record";
  assert.throws(() => validateCatalogue(conflictingIdentity, clone(validChassis)), /conflicting nested and canonical/);

  const unknownChassis = clone(validVehicles);
  unknownChassis.vehicles[0].chassisDefinition = "chassis.missing";
  unknownChassis.vehicles[0].chassis.id = "chassis.missing";
  assert.throws(() => validateCatalogue(unknownChassis, clone(validChassis)), /references unknown chassis/);
});
