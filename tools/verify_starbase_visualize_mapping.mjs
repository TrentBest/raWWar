import { readFile } from "node:fs/promises";
import path from "node:path";
import { pathToFileURL } from "node:url";

const [manifestPath, geometryModulePath, htmlPath, expectedRevision] = process.argv.slice(2);
if (!manifestPath || !geometryModulePath || !htmlPath || !expectedRevision) {
  throw new Error("Usage: node verify_starbase_visualize_mapping.mjs <manifest.json> <geometry.mjs> <site.html> <expected-revision>");
}
const manifest = JSON.parse(await readFile(manifestPath, "utf8"));
const html = await readFile(htmlPath, "utf8");
const geometryModule = await import(pathToFileURL(path.resolve(geometryModulePath)).href);
const scene = geometryModule.buildStarbaseGeometry();
const fail = message => { throw new Error("Starbase integration contract: " + message); };

if (manifest.schemaVersion !== "raWWar.starbase-instance.v1") fail("unsupported raWWar manifest schema");
if (manifest.presentation.sourceRevision !== expectedRevision) fail("manifest revision does not match the pinned Visualize checkout");
if (scene.sceneId !== manifest.presentation.sceneId) fail("scene identity mismatch");
if (scene.coordinateSpaceId !== manifest.presentation.coordinateSpaceId) fail("sample coordinate-space identity mismatch");
const frame = manifest.presentation.coordinateSystem;
for (const key of ["handedness", "units", "up", "forward"]) {
  if (scene.coordinateSystem[key] !== frame[key]) fail("sample coordinate-system mismatch at " + key);
}
if (frame.right !== "+X") fail("raWWar mapping must state the sample's +X right axis");
if (!manifest.presentation.frameAuthority.includes("not adopted as the authoritative")) {
  fail("sample coordinate frame must remain explicitly non-authoritative for raWWar/Physics");
}

const entityIds = manifest.entities.map(entity => entity.id);
if (new Set(entityIds).size !== entityIds.length) fail("duplicate raWWar entity identity");
const entitySet = new Set(entityIds);
for (const entity of manifest.entities) {
  if (entity.parentId !== null && !entitySet.has(entity.parentId)) fail("unresolved parent for " + entity.id);
}
const componentIds = manifest.entities.flatMap(entity => entity.presentationComponentIds);
if (new Set(componentIds).size !== componentIds.length) fail("one Visualize component is mapped to multiple raWWar entities");
const actualComponents = new Set(scene.components.map(component => component.id));
for (const componentId of componentIds) {
  if (!actualComponents.has(componentId)) fail("Visualize component is absent at pinned revision: " + componentId);
}
for (const surface of manifest.worldSurfaces) {
  if (!html.includes('data-userio-world="' + surface.id + '"')) fail("Pages world surface is missing: " + surface.id);
}
for (const target of manifest.interactionTargets) {
  if (!html.includes('data-userio-interactable="' + target.id + '"')) fail("Pages interaction target is missing: " + target.id);
  if (!entitySet.has(target.parentId)) fail("interaction parent is unresolved: " + target.id);
}
console.log("Starbase integration verified: " + entityIds.length + " raWWar entities, " +
  componentIds.length + " pinned Visualize components, " + manifest.worldSurfaces.length +
  " world surfaces, " + manifest.interactionTargets.length + " semantic interaction targets.");
