const fail = message => { throw new Error("Starbase integration contract: " + message); };

export function validateStarbaseManifest(manifest, scene, html, expectedRevision) {
  if (!manifest || manifest.schemaVersion !== "raWWar.starbase-instance.v1") fail("unsupported raWWar manifest schema");
  if (manifest.status !== "candidate-instance" || manifest.canonStatus !== "candidate-not-confirmed") {
    fail("candidate instance must not be silently promoted to canon");
  }
  if (!manifest.presentation || manifest.presentation.sourceRevision !== expectedRevision) {
    fail("manifest revision does not match the pinned Visualize checkout");
  }
  if (scene.sceneId !== manifest.presentation.sceneId) fail("scene identity mismatch");
  if (scene.coordinateSpaceId !== manifest.presentation.coordinateSpaceId) fail("sample coordinate-space identity mismatch");
  const frame = manifest.presentation.coordinateSystem;
  if (!frame || !scene.coordinateSystem) fail("coordinate declaration is missing");
  for (const key of ["handedness", "units", "up", "forward"]) {
    if (scene.coordinateSystem[key] !== frame[key]) fail("sample coordinate-system mismatch at " + key);
  }
  if (frame.right !== "+X") fail("raWWar mapping must state the sample's +X right axis");
  if (typeof manifest.presentation.frameAuthority !== "string" ||
      !manifest.presentation.frameAuthority.includes("not adopted as the authoritative")) {
    fail("sample coordinate frame must remain explicitly non-authoritative for raWWar/Physics");
  }

  if (!Array.isArray(manifest.entities) || manifest.entities.length === 0) fail("entity graph is empty");
  const entityIds = manifest.entities.map(entity => entity.id);
  if (entityIds.some(id => typeof id !== "string" || !id.trim())) fail("entity identity is missing");
  if (new Set(entityIds).size !== entityIds.length) fail("duplicate raWWar entity identity");
  const entityById = new Map(manifest.entities.map(entity => [entity.id, entity]));
  for (const entity of manifest.entities) {
    if (entity.parentId !== null && !entityById.has(entity.parentId)) fail("unresolved parent for " + entity.id);
    if (!Array.isArray(entity.presentationComponentIds)) fail("presentation component list is missing for " + entity.id);
  }

  const requiredParents = [
    ["station.starbase-01", null],
    ["station.hangar-bay-01", "station.starbase-01"],
    ["ship.shuttle-07", "station.hangar-bay-01"],
    ["ship.shuttle-07.cabin", "ship.shuttle-07"]
  ];
  for (const [id, parentId] of requiredParents) {
    const entity = entityById.get(id);
    if (!entity) fail("required candidate entity is missing: " + id);
    if (entity.parentId !== parentId) fail("continuity parent mismatch for " + id);
  }

  const componentIds = manifest.entities.flatMap(entity => entity.presentationComponentIds);
  if (componentIds.some(id => typeof id !== "string" || !id.trim())) fail("empty presentation component identity");
  if (new Set(componentIds).size !== componentIds.length) fail("one Visualize component is mapped to multiple raWWar entities");
  const actualComponents = new Set((scene.components || []).map(component => component.id));
  for (const componentId of componentIds) {
    if (!actualComponents.has(componentId)) fail("Visualize component is absent at pinned revision: " + componentId);
  }

  if (!Array.isArray(manifest.worldSurfaces)) fail("world surface list is missing");
  const surfaceIds = manifest.worldSurfaces.map(surface => surface.id);
  if (surfaceIds.some(id => typeof id !== "string" || !id.trim()) || new Set(surfaceIds).size !== surfaceIds.length) {
    fail("world surface identities must be non-empty and unique");
  }
  for (const surface of manifest.worldSurfaces) {
    if (!html.includes('data-userio-world="' + surface.id + '"')) fail("Pages world surface is missing: " + surface.id);
  }

  if (!Array.isArray(manifest.interactionTargets)) fail("interaction target list is missing");
  const targetIds = manifest.interactionTargets.map(target => target.id);
  if (targetIds.some(id => typeof id !== "string" || !id.trim()) || new Set(targetIds).size !== targetIds.length) {
    fail("semantic interaction target identities must be non-empty and unique");
  }
  for (const target of manifest.interactionTargets) {
    if (!html.includes('data-userio-interactable="' + target.id + '"')) fail("Pages interaction target is missing: " + target.id);
    if (!entityById.has(target.parentId)) fail("interaction parent is unresolved: " + target.id);
    if (typeof target.verb !== "string" || !target.verb.trim()) fail("interaction verb is missing: " + target.id);
  }
  const requiredTargets = [
    ["station.shuttle-07.airlock", "ship.shuttle-07", "board"],
    ["ship.shuttle-07.pilot-seat", "ship.shuttle-07.cabin", "sit"]
  ];
  for (const [id, parentId, verb] of requiredTargets) {
    const target = manifest.interactionTargets.find(item => item.id === id);
    if (!target || target.parentId !== parentId || target.verb !== verb) {
      fail("required semantic interaction mapping is missing or incorrect: " + id);
    }
  }

  return {
    entityCount: entityIds.length,
    componentCount: componentIds.length,
    worldSurfaceCount: surfaceIds.length,
    interactionTargetCount: targetIds.length
  };
}
