# raWWar — Command Headquarters and the Living Base

> **The commander directs a war from inside the same living world that its soldiers inhabit.**

**Status:** Creator-directed design, recorded 2026-12-08. The core first-person command premise and living-base principles are established. The specific bunker layout, holographic table interaction model, research-funding controls, nested recreation runtime contract, and detailed hand/body tracking remain design targets requiring implementation and, where noted, further creator illumination.

**Authority:** raWWar owns command, personnel, research, recreation, world state, and the meaning of every in-world activity. AnyApp, MyVR, FSM_COS, FSM_Execution, FSM_UserIO, and the Workshop Renderer own their respective reusable platform boundaries. This document does not claim those integrations are complete.

## 1. The player's normal command loop

The player is typically the Commander, physically present in an underground headquarters bunker. The bunker is the strategic home of the campaign: not a detached RTS screen, but a place the Commander walks through, works in, leaves, and returns to.

The command room contains a holographic war table. It is the primary operational view of the galaxy and the Commander's organization. The table should make two different information sets legible:

- **Current observation / available intelligence:** what the Commander's organization can presently observe, receive, infer, or credibly report. This may be incomplete, delayed, stale, classified, deceptive, or uncertain.
- **Historical knowledge:** what the organization has previously observed or recorded. Past observations remain available as dated knowledge, even when the underlying world has since changed.

The table must not confuse "not currently visible" with "never known," nor imply that historical information is current. A location can have a last-known state, a current confidence estimate, an observation source, and a timestamp. An enemy force that has moved beyond observation should not remain represented as if the table were omniscient.

The world itself remains authoritative. The table is a commander's observer-relative projection over it, with the Commander's knowledge and permissions applied. The player may zoom from galaxy and star-system scale down through worlds, theaters, installations, units, and individual people where the command role and available intelligence permit.

The table supports strategic awareness and command intent. It is not a substitute for walking the base, meeting people, inspecting evidence, or personally participating in an operation.

## 2. Advisors turn command into conversation and delegation

The Commander can approach advisors and staff, discuss the situation, ask for recommendations, challenge assumptions, and issue orders. Advisors are actual qualified people with service histories, specialties, relationships, and limitations—not omniscient menu entries.

The commander's work includes:
- asking for an assessment or options;
- issuing, modifying, delegating, or revoking orders within their authority;
- reviewing readiness, logistics, intelligence, and operational risk;
- comparing advisors who disagree;
- observing whether an order was received, understood, accepted, delegated, delayed, refused, or completed;
- examining the consequences and evidence after execution.

An advisor's recommendation is not the same thing as a commander's order, and an order is not proof of successful execution. The chain of command, subordinate interpretation, communications, qualifications, staffing, and material readiness determine what happens next.

The war table, conversations, reports, and physical visits should complement one another. A report may lead the Commander to question an advisor; that conversation may lead to a visit to the facility where the relevant work is occurring.

See [Advisors and Staff](ADVISORS_AND_STAFF.md) and [Contested History, Betrayal, and the Politics of Memory](CONTESTED_HISTORY_BETRAYAL_AND_MEMORY.md).

## 3. The science wing is a working organization

The Commander can walk from the command room into the science wing once the facility has been constructed and made operational. Researchers are not interchangeable NPCs standing beside a research menu. Each program has a top team of qualified people whose work, results, disagreements, failures, and recommendations can be encountered directly.

The Commander should be able to:
- meet the research head and members of the assigned team;
- ask what they are investigating, what they know, and what remains uncertain;
- inspect current experiments, apparatus, notes, test results, and failed attempts;
- request or schedule a demonstration;
- increase, reduce, or revoke funding;
- change priorities or redirect available resources;
- ask for a risk assessment, milestone, or explanation of a delay;
- compare the team's claims with evidence and independent advice.

Funding is an order with consequences, not an instant technology unlock. A funding change can affect staffing, materials, equipment time, test cadence, morale, competing projects, and the time required to produce a defensible result. A demonstration is an observable event with prerequisites and a result; it is not a guarantee of success.

The intended progression remains distinct: research produces knowledge and candidate capability; engineering and qualification establish whether it works under defined conditions; production and staffing determine availability; deployment introduces the capability into the living world. A breakthrough must not silently skip those steps.

## 4. Leaving command reveals the people behind the war

The Commander can leave the bunker and walk onto the base in first person. The base is not a decorative lobby. It is a functioning community and military organization.

The player may encounter:
- on-duty personnel performing procedures and moving between assignments;
- off-duty soldiers socializing in recreation spaces;
- soldiers playing arcade games, air hockey, or other in-world activities;
- people talking about work, relationships, equipment, rumors, promotions, politics, food, boredom, and recent events;
- researchers, maintenance crews, logistics personnel, security, medical staff, and visitors whose schedules and responsibilities differ;
- spaces that change as facilities are constructed, staffed, damaged, repaired, upgraded, or abandoned.

Soldiers in downtime should have genuine experiences and agency. They are not paused props waiting for the player. The player may observe, join, interrupt, or leave them alone. Their conversations need not exist to explain the plot. Ordinary life is part of the evidence that the world continues beyond the player's attention.

This connects the commander's strategic view to the personal lives affected by command decisions. A staffing decision on the table can change who is available for a shift; a research budget decision can alter activity in the science wing; an operational order can affect the recreation room's conversations later.

## 5. Nested recreation experiences

An arcade cabinet or other recreational activity can host a complete smaller Experience inside raWWar. These are not merely button prompts or pre-rendered diversions. They are independently authored, bounded experiences that can be entered, played, exited, and scheduled as work within the larger simulation.

The intended contract is:

1. The nested Experience declares the capabilities and process groups it requires.
2. It declares its scheduling, cadence, resource, and lifecycle needs in a machine-readable form.
3. The execution environment resolves and schedules those needs according to available capacity and policy.
4. The nested Experience owns its own domain rules and state; it does not reach into the host to manipulate unrelated systems.
5. The parent world remains responsible for the cabinet, occupant, physical controls, location, power, access, and the relationship between the nested activity and the soldier's life.
6. The nested activity can be stepped or scheduled on its own process group(s), independently of unrelated simulation work, while still respecting shared resource and lifecycle constraints.
7. Entering or leaving the game must not corrupt the parent world, erase the soldier's ongoing obligations, or imply that the rest of the universe has stopped.

The player does not press abstract overlay buttons to operate a physical arcade cabinet. The player moves their avatar's hand toward the joystick. Once contact and grip are established, the control's motion follows the hand relative to the grip's original control frame: moving the hand left moves the joystick left; moving it forward moves the stick forward, subject to the physical control's range and mechanics. The other hand reaches and contacts a button; contact and the button's physical travel produce the press. Releasing, losing contact, obstruction, damage, or an invalid grip must have defined outcomes.

This is an embodied interaction target, not a claim that the current raWWar browser prototype or fighter-pilot station already implements a generic hand-tracked arcade resolver. The arcade should use the same semantic physical-interaction principles as other world objects, with device-specific input mapped to the same underlying actions.

## 6. Execution, host, and presentation boundaries

The division of responsibility is intentional:

- **raWWar** defines the arcade game, its rules, parent-world relationships, soldier activity, cabinet controls, and consequences.
- **StoryBuilder** may help author and organize the nested Experience's story/content records; it does not define runtime simulation or execute the game.
- **FSM_COS** composes declared capabilities when the required contracts and artifacts are actually available.
- **FSM_Execution** is the candidate owner for reusable process-group scheduling and stepping, but its supported contract has not yet been verified. AnyApp's current README identifies AnyApp as the host and says the host owns Experience meaning and execution. The precise split between reusable scheduling and host-level execution is therefore an open cross-repository boundary, not an assumed API.
- **AnyApp** is the primary desktop host and heavy-processing companion for raWWar. It is the practical first proving ground for the larger Experience and nested execution.
- **MyVR** is the intended immersive client/presentation path. It should receive the world and interaction information needed for headset presentation and return semantic player input; it is not a replacement for the authoritative world or a prerequisite for desktop play.
- **FSM_UserIO** provides semantic input boundaries where its actual contracts apply.
- **Workshop Renderer / Visualize** present authoritative state and evaluated motion; they do not become the source of truth for the game or physical interaction.

The target is one Experience with different manifestations, not separate desktop and VR games. AnyApp-first and MyVR-next is the platform direction already established in the Game Design Bible. The complete end-to-end AnyApp composition, nested process-group execution, generic embodied hand interaction, and MyVR presentation remain integration work until verified in their owning repositories and in raWWar.

## 7. Consequences and continuity

Command, research, and recreation should all connect to the same persistent world model.

A Commander who diverts researchers to a new program may delay another project. A facility without enough qualified staff may remain unavailable. A soldier who spends downtime in the arcade may build friendships, rivalries, or a reputation. A damaged cabinet may be repaired by a technician; a power shortage may shut it down. A nested game may have its own match history, but the surrounding soldier's experience and the parent world's events remain distinct records.

Do not force every small interaction into a galaxy-changing event. Most life is ordinary. The design goal is that meaningful details can accumulate and become discoverable when they matter.

## 8. Design certainty and implementation evidence

| Statement | Status |
|---|---|
| The player is a first-person Commander in a physical command organization | Established design |
| The Commander's primary strategic view is a holographic war table in an underground HQ bunker | Creator-directed design, recorded 2026-12-08 |
| The table distinguishes current observation/intelligence from historical knowledge | Creator-directed design, recorded 2026-12-08 |
| Advisors are qualified people the Commander can talk to and direct | Established design, expanded here |
| The Commander can visit research teams and affect their funding and priorities | Creator-directed design, recorded 2026-12-08 |
| Off-duty soldiers socialize and play genuine nested recreational Experiences | Creator-directed design, recorded 2026-12-08 |
| Hand/joystick/button operation is embodied and contact-driven | Creator-directed interaction target, not a verified generic implementation |
| Nested Experiences declare process-group needs and are scheduled/stepped by execution | Architecture target; requires verified FSM_Execution contract |
| AnyApp is the primary host; MyVR is the subsequent immersive client path | Established platform direction |
| The entire loop is playable end-to-end | Not yet verified; do not claim |

## 9. Related design and implementation sources

- [Game Design Document](GAME_DESIGN_DOCUMENT.md) — master player experience.
- [Game Design Bible](GAME_DESIGN_BIBLE.md) — foundational design authority and AnyApp/MyVR direction.
- [Advisors and Staff](ADVISORS_AND_STAFF.md) — qualified advisors and command candidates.
- [Diegetic Interaction and Physical Interfaces](DIEGETIC_INTERACTION_AND_PHYSICAL_INTERFACES.md) — physical controls and semantic input.
- [Embodied Interaction, Mechs, and Engineering Operations](EMBODIED_INTERACTION_MECHS_AND_ENGINEERING_OPERATIONS.md) — broader physical interaction model.
- [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) — reusable Workshop boundaries.
- [Open Questions](OPEN_QUESTIONS.md) — unresolved decisions.
- [Maintained Work Queue](../TODO.md) — implementation and evidence gates.
