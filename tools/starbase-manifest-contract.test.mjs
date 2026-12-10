import test from "node:test";
import assert from "node:assert/strict";
import { validateStarbaseManifest } from "./starbase-manifest-contract.mjs";

const revision = "a".repeat(40);
function fixture() {
  return {
    manifest: {
      schemaVersion: "raWWar.starbase-instance.v1",
      status: "candidate-instance",
      canonStatus: "candidate-not-confirmed",
      presentation: {
        sourceRevision: revision,
        sceneId: "starbase-01.exterior",
        coordinateSpaceId: "starbase-01.world",
        coordinateSystem: { handedness: "right", units: "metres", right: "+X", up: "+Y", forward: "+Z" },
        frameAuthority: "visualize-sample-only; not adopted as the authoritative raWWar or Physics world frame"
      },
      entities: [
        { id: "station.starbase-01", parentId: null, presentationComponentIds: ["ring"] },
        { id: "station.hangar-bay-01", parentId: "station.starbase-01", presentationComponentIds: ["hangar"] },
        { id: "ship.shuttle-07", parentId: "station.hangar-bay-01", presentationComponentIds: [] },
        { id: "ship.shuttle-07.cabin", parentId: "ship.shuttle-07", presentationComponentIds: [] }
      ],
      worldSurfaces: [
        { id: "station.hangar-bay-01", kind: "hangar-world", status: "existing-css-prototype" },
        { id: "ship.shuttle-07.interior", kind: "shuttle-interior-world", status: "existing-css-prototype" }
      ],
      interactionTargets: [
        { id: "station.shuttle-07.airlock", parentId: "ship.shuttle-07", verb: "board" },
        { id: "ship.shuttle-07.pilot-seat", parentId: "ship.shuttle-07.cabin", verb: "sit" }
      ]
    },
    scene: {
      sceneId: "starbase-01.exterior",
      coordinateSpaceId: "starbase-01.world",
      coordinateSystem: { handedness: "right", units: "metres", up: "+Y", forward: "+Z" },
      components: [{ id: "ring" }, { id: "hangar" }]
    },
    html: 'data-userio-world="station.hangar-bay-01" data-userio-world="ship.shuttle-07.interior" data-userio-interactable="station.shuttle-07.airlock" data-userio-interactable="ship.shuttle-07.pilot-seat"'
  };
}
const validate = f => validateStarbaseManifest(f.manifest, f.scene, f.html, revision);

test("accepts the candidate hangar-to-shuttle identity graph", () => {
  const result = validate(fixture());
  assert.deepEqual(result, { entityCount: 4, componentCount: 2, worldSurfaceCount: 2, interactionTargetCount: 2 });
});

test("rejects canon promotion of the candidate instance", () => {
  const f = fixture(); f.manifest.canonStatus = "canon";
  assert.throws(() => validate(f), /must not be silently promoted/);
});

test("rejects a stale Visualize source pin", () => {
  const f = fixture(); f.manifest.presentation.sourceRevision = "b".repeat(40);
  assert.throws(() => validate(f), /revision does not match/);
});

test("rejects duplicate or unresolved entity identity", () => {
  const duplicate = fixture(); duplicate.manifest.entities.push({ ...duplicate.manifest.entities[0] });
  assert.throws(() => validate(duplicate), /duplicate raWWar entity/);
  const unresolved = fixture(); unresolved.manifest.entities[2].parentId = "missing";
  assert.throws(() => validate(unresolved), /unresolved parent/);
});

test("rejects broken hangar-to-shuttle continuity", () => {
  const f = fixture(); f.manifest.entities[2].parentId = "station.starbase-01";
  assert.throws(() => validate(f), /continuity parent mismatch/);
});

test("rejects duplicate or absent Visualize component mappings", () => {
  const duplicate = fixture(); duplicate.manifest.entities[1].presentationComponentIds = ["ring"];
  assert.throws(() => validate(duplicate), /mapped to multiple/);
  const absent = fixture(); absent.manifest.entities[1].presentationComponentIds = ["not-in-pinned-scene"];
  assert.throws(() => validate(absent), /absent at pinned revision/);
});

test("rejects adopting the sample coordinate frame as authoritative", () => {
  const f = fixture(); f.manifest.presentation.frameAuthority = "authoritative raWWar frame";
  assert.throws(() => validate(f), /must remain explicitly non-authoritative/);
});

test("rejects missing world surfaces and semantic interaction targets", () => {
  const surface = fixture(); surface.html = "";
  assert.throws(() => validate(surface), /world surface is missing/);
  const target = fixture(); target.html = target.html.replace('data-userio-interactable="ship.shuttle-07.pilot-seat"', "");
  assert.throws(() => validate(target), /interaction target is missing/);
});

test("rejects incorrect semantic interaction ownership", () => {
  const f = fixture(); f.manifest.interactionTargets[0].parentId = "ship.shuttle-07.cabin";
  assert.throws(() => validate(f), /required semantic interaction mapping/);
});
