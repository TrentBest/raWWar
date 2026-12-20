#!/usr/bin/env node
/**
 * Reject Three.js runtime imports and globals in raWWar's browser experience
 * and in the pinned Visualize Starbase sample assembled by Pages.
 *
 * This is deliberately a narrow dependency guard: it does not ban ordinary
 * prose containing the word "three", nor GitHub Actions used as CI plumbing.
 */
import { readdir, readFile } from "node:fs/promises";
import { extname, join, resolve } from "node:path";

const roots = process.argv.slice(2);
if (roots.length === 0) {
  console.error("Usage: node tools/verify_no_forbidden_rendering_dependencies.mjs <source-root>...");
  process.exit(2);
}

const sourceExtensions = new Set([".html", ".js", ".mjs", ".cjs", ".json"]);
const forbidden = [
  { name: "Three.js module import", pattern: /\b(?:from\s*|import\s*\()\s*["']three(?:\/[^"']*)?["']/i },
  { name: "Three.js script URL", pattern: /(?:src|href)\s*=\s*["'][^"']*(?:three(?:\.min)?(?:\.module)?\.js)(?:[?#][^"']*)?["']/i },
  { name: "Three.js global API", pattern: /\bTHREE\.(?:WebGLRenderer|WebGPURenderer|Scene|PerspectiveCamera|OrthographicCamera|BufferGeometry|Mesh|Object3D|ShaderMaterial)\b/ }
];

async function* filesUnder(root) {
  let entries;
  try {
    entries = await readdir(root, { withFileTypes: true });
  } catch (error) {
    throw new Error(`Cannot inspect source root "${root}": ${error.message}`);
  }
  for (const entry of entries) {
    if (entry.name === "node_modules" || entry.name === ".git") continue;
    const path = join(root, entry.name);
    if (entry.isDirectory()) yield* filesUnder(path);
    else if (entry.isFile() && sourceExtensions.has(extname(entry.name).toLowerCase())) yield path;
  }
}

const violations = [];
for (const root of roots) {
  for await (const path of filesUnder(resolve(root))) {
    const source = await readFile(path, "utf8");
    for (const rule of forbidden) {
      const match = rule.pattern.exec(source);
      if (match) {
        const line = source.slice(0, match.index).split("\n").length;
        violations.push(`${path}:${line}: forbidden ${rule.name}`);
      }
    }
  }
}

if (violations.length) {
  console.error("Forbidden rendering dependency detected:");
  for (const violation of violations) console.error(` - ${violation}`);
  process.exit(1);
}
console.log(`Rendering dependency guard passed: no Three.js runtime references in ${roots.length} source roots.`);
