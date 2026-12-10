# Request from raWWar — StoryBuilder flagship Pages experience

**Requesting project:** TrentBest/raWWar  
**Receiving repository:** [TrentBest/StoryBuilder](https://github.com/TrentBest/StoryBuilder)  
**Status:** Proposed consumer alignment with StoryBuilder's shared Pages contract and proposed historical adaptation partnership; StoryBuilder issue [#26](https://github.com/TrentBest/StoryBuilder/issues/26) is open  
**Scope:** StoryBuilder-authored narrative structure and reusable story assets for the raWWar GitHub Pages flagship, plus a separately proposed historical screen-adaptation workstream recorded below. This request does not authorize changes in StoryBuilder.

## Problem and current evidence

raWWar is intended to be the Workshop's flagship first-person war Experience. Its current Pages site is a substantial field-interface prototype with a procedural WebGL2 planetary-arrival renderer, a CSS-transformed hangar scene, a CSS-transformed shuttle cabin, and an FSM_UserIO-shaped browser input adapter:

- `site/index.html`
- `site/app.js`
- `site/planet-renderer.js`
- `site/hangar.js`
- `site/ship-interior.js`
- `site/userio.js`

The existing browser locomotion is a presentation prototype, not a real 3D starbase, authoritative simulation, or AnyApp-hosted playable game. The [Starbase 3D Implementation Plan](../STARBASE_3D_IMPLEMENTATION_PLAN.md) explicitly records this boundary.

The Pages workflow assembles the site from `development` and now deploys on authorized pushes to that branch; `workflow_dispatch` remains an additional manual trigger. Successful build and deployment are recorded at [run #48448213366](https://github.com/TrentBest/raWWar/actions/runs/48448213366), source commit `dc8fcc1b846786651ae76fdabb3f5e22cb385dcd`. This is evidence of artifact publication, not public-route observation or a live 3D runtime. This request does not authorize bypassing the separate trust, branch, package-release, or merge gates.

## Existing StoryBuilder coordination baseline

StoryBuilder currently has two complementary proposed shared contracts: the [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) for the five-beat narrative and evidence grammar, and the [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md) for repository-owned openings and navigation modes. Both are coordinated through [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26) and remain proposed, not accepted shared dependencies. The roster's raWWar row remains a candidate starbase/cockpit destination, with autopilot, flight controls, approach corridor, pad interaction, and live-versus-illustrative status still requiring owner evidence. The earlier coordination checkpoint recorded StoryBuilder `development` at `9cb0f544ce8e8fde68f33f143db691042cef1139`; a fresh read-only review on 2026-12-08 confirmed both current contract documents remain marked proposed. StoryBuilder PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) is still open, so neither contract is an accepted published dependency.

The StoryBuilder [Repository Experience Roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md) already lists raWWar as a **candidate** destination: starbase/cockpit arrival with domain-specific cockpit controls, not a generic FPS/RPG pilot. It specifically asks raWWar to confirm autopilot, flight controls, approach corridor, pad interaction, and which elements are live versus illustrative. raWWar should use that existing roster entry as the coordination baseline rather than create a competing destination definition.

StoryBuilder also has a [RaWWarEmpireWorkspace quickstart](https://github.com/TrentBest/StoryBuilder/blob/development/samples/StoryBuilder.Quickstart/RaWWarEmpireWorkspace.cs). Its source URI currently pins raWWar's `EMPIRE_HISTORY_AND_FACTION_ORIGINS.md` to historical commit `ddd4c0b5ce34d4a1291b76824b265701cb32e436`. Treat that workspace as provisional, source-attributed historical input; refresh and review source provenance before consuming it as current raWWar canon. Do not silently promote proposed historical claims into accepted canon.

The StoryBuilder contract's shared cinematic grammar is a concise target of approximately **20–45 seconds** with immediate **Skip / Explore now**, followed by five visitor questions: Arrival, Purpose, Composition, Proof, and Handoff. It also requires explicit claim classifications (Implemented, Verified, Illustrative, Planned, Fictional framing), a destination declaration, accessibility controls, and separate reporting of source implementation, exact-revision verification, artifact assembly, publication/deployment, public-route observation, and runtime exercise.

The intended raWWar Pages integration is therefore: **StoryBuilder authors and validates the narrative records and shared grammar; raWWar owns its scene assets, domain claims, browser adapter, evidence links, and destination implementation.** StoryBuilder is not being asked to become raWWar's renderer or to host its runtime.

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

## Historical perspective branch for the Pages experience

The flagship should not present the galaxy's history as a neutral, omniscient encyclopedia. It should let visitors encounter a historically situated account: what students in the relevant society are taught in school, what the current institutions publicly commemorate, and how that account frames the present war.

After the opening arrival/hangar handoff, the visitor should be able to follow an optional historical path:
1. Encounter a concise, age-appropriate school lesson or institutional history artifact from the current era/faction perspective.
2. Inspect the institution, date, audience, cited sources, omissions, and status of that curriculum.
3. Compare another faction's or region's account where raWWar source material supports it.
4. Follow a clue into an archive, recovered record, memorial, abandoned installation, lost battlefield, or ancient ruin.
5. See how physical evidence and surviving records support, complicate, or contradict the public account—without forcing a premature single interpretation.

This is a Pages-authored narrative path, not a claim that the visitor is literally playing the full game or that the site is an authoritative simulation. It should complement the orbital arrival and starbase destination, remain skippable, and provide a clear route back to the main Experience.

The story records must link to raWWar-owned sources and canon status. StoryBuilder may structure the beats and identify missing material; it must not invent historical facts or promote candidate history into canon. The visitor should be able to understand whose perspective they are seeing and why that perspective exists.

## StoryBuilder responsibilities requested

Please evaluate and, if compatible with StoryBuilder's current contracts, provide:

- An authored scene/beat structure for the opening sequence, using StoryBuilder's shared scene grammar and stable identities, ordering, transitions, visitor agency, and optional/interruptible beats.
- A source-grounded narrative crosswalk mapping each authored beat to raWWar-owned implementation assets, design documents, and evidence level.
- A clean separation between **authored story records** (StoryBuilder responsibility) and **runtime campaign occurrences, world state, event history, observer receipts, and player consequences** (raWWar/host responsibility).
- A destination declaration aligned with StoryBuilder's proposed fields (destination identity, repository, exact source revision, purpose, ownership, ordered beats, proof classifications, interaction mode, controls, audio, accessibility, and handoffs), plus a content/asset handoff that the existing static Pages build can consume without inventing a new runtime dependency.
- Guidance for cinematic timing, text/audio cue placement, transitions, accessibility, reduced-motion behavior, and fallback presentation.
- A reviewable StoryBuilder preview or authored source artifact, if supported by its existing workflow, that raWWar can consume by an explicit pinned revision.

StoryBuilder should choose the appropriate representation and implementation. This request does not prescribe an API, schema, renderer, or storage mechanism.

## Acceptance evidence

1. Every scene and beat has a stable authored identity and deterministic ordering, and the destination declaration identifies raWWar's exact source revision.
2. The opening can be reviewed as a complete narrative sequence, including transition and interruption behavior.
3. Authored facts link back to raWWar-owned source material; unresolved canon remains explicitly unresolved.
4. StoryBuilder-authored narrative is not presented as proof of runtime simulation, persistence, or player-world consequences.
5. A pinned, reproducible handoff can be consumed by raWWar's Pages build with no credentials and no privileged repository writes.
6. The raWWar Pages preview remains buildable from `development`; deployment remains behind the existing human-triggered Pages gate.
7. The visitor can bypass or reduce cinematic motion and reach the information architecture using keyboard-accessible controls; the opening includes immediate Skip / Explore now and replay. The 20–45 second duration is a target, not a hard requirement.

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


---

## Additional proposed workstream — Galactic history adaptations

This is a separate proposed StoryBuilder workstream, not a requirement that the flagship Pages opening become a television trailer or that the Pages build consume a screenplay runtime.

raWWar intends to build a coherent historical backdrop for its galaxy. Societies teach students institutional histories; popular screen adaptations dramatize selected periods; archives and physical discoveries preserve material that may confirm or contradict both. raWWar owns the underlying historical events, canon, source records, world consequences, and evidence status.

StoryBuilder is requested to help:
- identify historically significant candidate events, periods, turning points, and character arcs from raWWar-owned source packets;
- assess which stories deserve adaptation and why;
- choose the best format based on natural story length and dramatic structure, with television preferred when a connected period has enough material for episodes and seasons;
- consider feature films, limited series, multi-season television, anthologies, and in-world documentary/propaganda artifacts where appropriate;
- structure season arcs, episodes, scene/beat sequences, character perspectives, and screenplay drafts where supported;
- map every adaptation back to source event identities, exact raWWar revisions, canon status, and unresolved contradictions;
- identify what is compressed, reordered, dramatized, omitted, or invented as connective material.

A long conflict should not be reduced to disconnected battle episodes. Political decisions, logistics, research, command relationships, civilian life, intelligence, betrayal, cultural change, and aftermath can carry the series. Original raWWar characters, factions, history, and visual identity must remain its own; no borrowing another franchise's plot, characters, signature imagery, or distinctive worldbuilding.

The creator remains the canon authority. StoryBuilder may propose candidate stories and adaptations, but a polished screenplay or episode bible does not promote candidate history into canon. The in-world historical event, official school curriculum, screen adaptation, surviving archive, and player interpretation remain separate records.

See [Galactic History on Screen and in the Archives](../GALACTIC_HISTORY_ON_SCREEN_AND_IN_THE_ARCHIVES.md). StoryBuilder's existing proposed shared contract and issue #26 remain the coordination baseline; this request does not authorize changes in StoryBuilder.


## Owner refresh and StoryBuilder coordination — 2026-12-10

The current raWWar `development` head is `346936e2548ccf10f3b13bae7307cfb71c7dba8b`. The exact-head build/browser/contract workflow passed at [run #48457224014](https://github.com/TrentBest/raWWar/actions/runs/48457224014). The current Pages artifact was assembled and deployed at [run #48456709033](https://github.com/TrentBest/raWWar/actions/runs/48456709033) from source `9cdb21cf6554419b8ef38d28cdf86b75f3212560`. A GitHub compare confirms the four commits from that deployed source to the current head modify only `TODO.md`, this implementation plan, and the StoryBuilder coordination record; no Pages source changed.

The owner-provided destination refresh was posted to [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26) as comment [#7576835129](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7576835129). It asks StoryBuilder to refresh its existing raWWar roster row with the orbital arrival → hangar → Shuttle 07 → cockpit/flight → planetary approach → field-operations journey, the domain-specific cockpit navigation choice, exact evidence, and current 3D interior/runtime gaps. StoryBuilder remains the roster and narrative owner; this request does not authorize changes to StoryBuilder files or shared contract status.

The destination remains **in progress / candidate**. The WebGPU exterior is a pinned Visualize-owned standalone presentation proof; the C# arrival trace is an executable raWWar domain handoff example; the CSS hangar/cabin remain prototypes. The next critical capability is a provider-owned navigable 3D interior and observer path. No duplicate renderer, package dependency, canon promotion, or live Physics/runtime claim is introduced by this refresh.
