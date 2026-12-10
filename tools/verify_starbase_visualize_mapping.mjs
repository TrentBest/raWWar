import { readFile } from "node:fs/promises";
import path from "node:path";
import { pathToFileURL } from "node:url";
import { validateStarbaseManifest } from "./starbase-manifest-contract.mjs";

const [manifestPath, geometryModulePath, htmlPath, expectedRevision] = process.argv.slice(2);
if (!manifestPath || !geometryModulePath || !htmlPath || !expectedRevision) {
  throw new Error("Usage: node verify_starbase_visualize_mapping.mjs <manifest.json> <geometry.mjs> <site.html> <expected-revision>");
}
const manifest = JSON.parse(await readFile(manifestPath, "utf8"));
const html = await readFile(htmlPath, "utf8");
const geometryModule = await import(pathToFileURL(path.resolve(geometryModulePath)).href);
const scene = geometryModule.buildStarbaseGeometry();
const result = validateStarbaseManifest(manifest, scene, html, expectedRevision);
console.log("Starbase integration verified: " + result.entityCount + " raWWar entities, " +
  result.componentCount + " pinned Visualize components, " + result.worldSurfaceCount +
  " world surfaces, " + result.interactionTargetCount + " semantic interaction targets.");
