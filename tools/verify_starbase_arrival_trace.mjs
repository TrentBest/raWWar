import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const path = process.argv[2];
assert.ok(path, "Usage: node tools/verify_starbase_arrival_trace.mjs <trace.json>");
const trace = JSON.parse(await readFile(path, "utf8"));

assert.equal(trace.schemaVersion, "raWWar.starbase-arrival-trace.v1");
assert.equal(trace.traceKind, "deterministic-domain-example");
assert.ok(trace.sourceRevision && trace.evidenceBoundary.includes("not a live host session"));
assert.equal(trace.fixture.worldRevision, 1);
assert.ok(trace.fixture.worldId.endsWith(".candidate"));
assert.ok(trace.fixture.coordinateFrameId.endsWith(".candidate"));
assert.equal(trace.steps.length, 5);
assert.deepEqual(trace.steps.map(step => step.phase), [
  "Cinematic",
  "BlinkClosing",
  "BlinkClosing",
  "BlinkOpening",
  "FirstPerson"
]);
assert.equal(trace.steps[2].outcome, "blocked");
assert.match(trace.steps[2].detail, /PendingInput/);
assert.equal(trace.steps[2].activeObserverId, trace.fixture.cinematicObserverId);
assert.equal(trace.steps[2].isOccluded, true);
assert.equal(trace.steps[2].playerInputEnabled, false);
assert.equal(trace.steps[3].outcome, "accepted");
assert.equal(trace.steps[3].activeObserverId, trace.fixture.playerObserverId);
assert.equal(trace.steps[3].isOccluded, true);
assert.equal(trace.steps[3].playerInputEnabled, false);
assert.equal(trace.steps[4].phase, "FirstPerson");
assert.equal(trace.steps[4].activeObserverId, trace.fixture.playerObserverId);
assert.equal(trace.steps[4].isOccluded, false);
assert.equal(trace.steps[4].playerInputEnabled, true);

console.log("Starbase arrival trace verified: 5 domain steps, stale input rejected, observer handoff accepted, input enabled only after reveal.");
