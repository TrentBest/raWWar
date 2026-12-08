# Request from raWWar — Nested Experience Execution and Process-Group Scheduling

**Requesting project:** TrentBest/raWWar  
**Receiving domain:** AnyApp / FSM_Execution / FSM_COS, according to each repository's ownership  
**Status:** Consumer requirement recorded; not an accepted cross-repository contract  
**Scope:** Define the execution and host boundary needed for independently authored nested Experiences, such as arcade games running inside raWWar's living military base.

## User experience

An off-duty soldier can occupy an arcade cabinet and play a real nested Experience. The cabinet, player body, hand contact, joystick, buttons, power, access, and parent-world relationship belong to the raWWar domain. The smaller game owns its own rules and state.

The nested Experience should be independently authored and should declare the capabilities and process groups it requires, together with scheduling cadence, resource requirements, and lifecycle behavior. It should be possible to step or schedule that nested game on its own process group(s) without requiring the parent world to synchronously execute every internal operation.

The player should operate physical controls through embodied interaction. Hand pose and contact establish grip; movement relative to the grip's initial control frame moves the joystick within its mechanical limits. The other hand physically contacts a button to depress it. Desktop input and VR hand tracking should map to the same semantic actions where the device supports them.

## Requested platform responsibilities

- **FSM_COS:** compose only declared, resolvable capabilities and expose the actual composition result; do not infer or invent providers.
- **FSM_Execution:** candidate owner for reusable process-group scheduling, cadence, stepping, lifecycle, isolation, and resource coordination—but this request does not assume a usable contract exists merely because the repository is named FSM_Execution.
- **AnyApp:** host the parent raWWar Experience and nested runtime work, manage host resources and lifecycle, and provide the practical desktop proving ground. AnyApp's current README describes it as the host and says the host owns Experience meaning and execution; the exact boundary between host orchestration and reusable process-group scheduling must be resolved with the responsible owners.

- **FSM_UserIO / physical-interaction owners:** expose semantic interaction contracts that can represent contact, grip, bounded analog movement, button travel, release, and device-independent intent.
- **MyVR:** present the same world objects in the immersive client and map tracked hand/body input to the shared semantic interaction model. MyVR must not become a second authoritative world simulation.

## Questions for the receiving owners

1. What is the current supported contract, if any, for declaring required capabilities, process groups, cadence, and resource budgets?
2. Can a nested Experience be stepped independently while remaining coordinated with parent-world time and lifecycle?
3. How are resource contention, starvation, cancellation, pause/resume, fault isolation, and nested teardown represented?
4. Which component owns authoritative time, reusable process-group scheduling, and host-level Experience execution when AnyApp is the desktop host and MyVR is a client?
5. What evidence proves a nested Experience was actually composed, scheduled, executed, and presented?
6. Which repository owns generic hand contact, grip frames, physical control travel, and semantic input mapping?

## Acceptance evidence

- A small nested Experience declares its real capability and scheduling needs using an accepted schema.
- FSM_COS resolves only compatible, verified providers and produces an inspectable composition result.
- FSM_Execution schedules and steps the nested process group under explicit parent/child lifecycle and resource rules.
- AnyApp hosts the parent Experience and nested execution without requiring a browser-only prototype.
- The player can physically operate a test joystick and button using desktop input and, where supported, MyVR tracked hands through the same semantic action contract.
- Tests cover timing, cancellation, resource limits, pause/resume, faults, exit, and parent-world continuity.
- All claims cite exact source revisions, package/artifact identities, and executed evidence.

## Non-goals

This request does not prescribe a new API or schema, assign implementation work to another repository, or authorize changes there. raWWar will consume only published or explicitly approved, source-verified contracts. A design request is not evidence of an implemented runtime.
