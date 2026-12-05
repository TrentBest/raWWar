# raWWar — deterministic navigation slice

**Status:** implemented and contract-tested as a coarse navigation primitive. It is not yet connected to a live actor, browser scene, or authoritative world host.

## Contract

`TheSingularityWorkshop.raWWar.Navigation` currently provides:

- `NavigationCell`: integer coordinates in a caller-defined plane;
- `NavigationGrid`: immutable, row-major walkability snapshot;
- `GridNavigationPlanner`: deterministic four-neighbour breadth-first path planning;
- `NavigationPath`: immutable ordered steps, excluding the starting cell and including the destination.

The planner chooses neighbours in a fixed north, west, east, south order. Equal requests over equal grid snapshots therefore produce the same shortest route. Blocked or out-of-bounds origins/destinations and unreachable goals fail closed.

## Boundaries

This is a small, testable navigation substrate—not a navmesh, 3D path planner, collision system, character controller, or physics solver. Grid coordinates have no implicit world units, axis convention, cell size, floor height, or relationship to a rendered mesh. The caller must provide a valid walkability snapshot and map between world positions and cells.

The planner proposes a route only. It does not advance an actor, guarantee that a route remains valid after the snapshot changes, authorize doors, resolve reach, or mutate world history. A host must revalidate each step against current world state and report blocked, interrupted, and completed movement distinctly.

## Next integration

1. Define an explicit mapping from a world-space destination request to a navigation cell.
2. Add an immutable actor locomotion state with bounded per-step advancement and interruption.
3. Make interactable selection win over movement requests, then validate reach/access/state at the authoritative object boundary.
4. Add vertical layers, portals, ramps, and explicit floor transitions only when the world representation can describe them.
5. Feed observer position and interaction horizon into Renderer when the host/backend integration exists; do not imply that the current Renderer package already draws this scene.

The browser Pages adapter remains an input source. It does not execute this .NET planner because static Pages does not load the .NET assembly. A future AnyApp or other .NET host can translate the same FSM_UserIO semantic intent into the domain request.
