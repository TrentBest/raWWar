# Request from raWWar — StoryBuilder flagship Pages experience

**Requesting project:** TrentBest/raWWar  
**Receiving repository:** The Singularity Workshop StoryBuilder (repository identity/API to be confirmed by its responsible agent)  
**Status:** Proposed; ready for StoryBuilder owner review  
**Scope:** StoryBuilder-authored narrative structure and reusable story assets for the raWWar GitHub Pages flagship. This request does not authorize changes in StoryBuilder.

## Problem and current evidence

raWWar is intended to be the Workshop's flagship first-person war Experience. Its current Pages site is a substantial field-interface prototype with a procedural WebGL2 planetary-arrival renderer, a CSS-transformed hangar scene, a CSS-transformed shuttle cabin, and an FSM_UserIO-shaped browser input adapter:

- `site/index.html`
- `site/app.js`
- `site/planet-renderer.js`
- `site/hangar.js`
- `site/ship-interior.js`
- `site/userio.js`

The existing browser locomotion is a presentation prototype, not a real 3D starbase, authoritative simulation, or AnyApp-hosted playable game. The [Starbase 3D Implementation Plan](../STARBASE_3D_IMPLEMENTATION_PLAN.md) explicitly records this boundary.

The existing Pages workflow assembles the site from `development`, but its deploy job runs only after an explicit human `workflow_dispatch`. A push validates/queues the workflow; it does not publish automatically. This request does not ask StoryBuilder or raWWar automation to bypass that gate.

## Desired narrative experience

Create an authored, memorable opening that makes the player feel they have entered a living galactic war rather than opened a repository website. The current intended sequence is:

1. **Orbital arrival:** establish the planet, its scale, orbital traffic, and the station as a destination. Use cinematic pacing and readable environmental storytelling.
2. **Station reveal:** approach the orbital structure and establish continuity of place, traffic, docking infrastructure, and the hangar.
3. **Hangar embodiment:** hand the visitor into a first-person hangar view with concise, optional control onboarding. Keyboard/mouse interaction should be discoverable; inaccessible or unsupported devices must retain a clear alternative.
4. **Shuttle transfer:** invite the visitor to enter and explore the shuttle interior, then approach the pilot station.
5. **Pilot handoff:** present the pilot-seat/autopilot beat as a story moment, with clear distinction between authored cinematic behavior and any actually implemented simulation.
6. **Surface / warfront transition:** carry the same narrative identity toward a meaningful planetary destination and introduce the wider conflict without pretending the entire galaxy is already simulated.
7. **World discovery:** let visitors continue into the atlas, factions, soldier, living-world, archive, and engineering material as diegetic field intelligence rather than disconnected marketing panels.

The sequence is a proposed presentation order, not new game canon. The responsible raWWar owner retains authority over names, motives, faction identity, historical facts, and unresolved setting decisions.

## StoryBuilder responsibilities requested

Please evaluate and, if compatible with StoryBuilder's current contracts, provide:

- An authored scene/beat structure for the opening sequence, including stable scene and beat identities, ordering, transitions, visitor agency, and optional/interruptible beats.
- A source-grounded narrative crosswalk mapping each authored beat to raWWar-owned implementation assets, design documents, and evidence level.
- A clean separation between **authored story records** (StoryBuilder responsibility) and **runtime campaign occurrences, world state, event history, observer receipts, and player consequences** (raWWar/host responsibility).
- A content/asset handoff contract that can be consumed by the existing static Pages build without inventing a new runtime dependency or requiring StoryBuilder to own raWWar's browser renderer.
- Guidance for cinematic timing, text/audio cue placement, transitions, accessibility, reduced-motion behavior, and fallback presentation.
- A reviewable StoryBuilder preview or authored source artifact, if supported by its existing workflow, that raWWar can consume by an explicit pinned revision.

StoryBuilder should choose the appropriate representation and implementation. This request does not prescribe an API, schema, renderer, or storage mechanism.

## Acceptance evidence

1. Every scene and beat has a stable authored identity and deterministic ordering.
2. The opening can be reviewed as a complete narrative sequence, including transition and interruption behavior.
3. Authored facts link back to raWWar-owned source material; unresolved canon remains explicitly unresolved.
4. StoryBuilder-authored narrative is not presented as proof of runtime simulation, persistence, or player-world consequences.
5. A pinned, reproducible handoff can be consumed by raWWar's Pages build with no credentials and no privileged repository writes.
6. The raWWar Pages preview remains buildable from `development`; deployment remains behind the existing human-triggered Pages gate.
7. The visitor can bypass or reduce cinematic motion and reach the information architecture using keyboard-accessible controls.

## Constraints and non-goals

- raWWar owns game-domain meaning, runtime world state, authoritative event occurrences, and Experience-specific acceptance.
- StoryBuilder owns authored narrative tooling and authored-story validation, not raWWar runtime simulation.
- Do not invent creator canon to fill an empty beat. Mark unknowns as unresolved or request creator illumination.
- Do not describe CSS scene transforms as genuine 3D, a procedural WebGL2 presentation as a complete planetary simulation, or a Pages prototype as an AnyApp-hosted game.
- Do not add an unverified StoryBuilder package/API dependency to raWWar.
- No merge, release, NuGet publication, deployment, canonical branch mutation, branch deletion, secret configuration, or privileged workflow dispatch is authorized by this request.
- Keep the existing raWWar Pages manual-deployment gate intact.

## Related raWWar work

- [Flagship Experience Story](../FLAGSHIP_EXPERIENCE_STORY.md)
- [Starbase Cinematic Opening](../STARBASE_CINEMATIC_OPENING.md)
- [Starbase 3D Implementation Plan](../STARBASE_3D_IMPLEMENTATION_PLAN.md)
- [Station-to-Surface Experience](../STATION_TO_SURFACE_EXPERIENCE.md)
- [Shared-Experience architecture issue #8](https://github.com/TrentBest/raWWar/issues/8), which requires authored StoryBuilder records to remain distinct from runtime campaign occurrences.
- [Maintained work queue](../../TODO.md)
