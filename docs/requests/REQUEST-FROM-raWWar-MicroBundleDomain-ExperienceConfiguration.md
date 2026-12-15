# Request from raWWar: MicroBundle Experience configuration contract

- **Requesting repository:** [TrentBest/raWWar](https://github.com/TrentBest/raWWar)
- **Receiving repository:** [TrentBest/TheSingularityWorkshop.MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain)
- **Status:** Ready for receiving-agent review; not an implementation assignment
- **Priority:** High for configuration-driven Experience composition
- **Related raWWar contract:** [Configuration and Provider Resolution](../architecture/CONFIGURATION_AND_PROVIDER_RESOLUTION.md)
- **Related integration context:** [AnyApp manifest bridge](../integration/ANYAPP_MANIFEST_BRIDGE.md)

## Problem

raWWar needs an Experience to provide configuration overrides to installed MicroBundles without taking ownership of each bundle's configuration schema or default behavior. The current integration investigation has not yet established a fully verified, published contract that raWWar can use end to end for parameter overrides, defaults, validation, and provider declarations.

The concepts must remain distinct:

- **Parameter ID:** identifies a configurable parameter.
- **Override value:** the literal value supplied by the Experience.
- **Provider ID:** identifies a capability provider; it is not a parameter or its value.
- **Default and validation rules:** belong to the MicroBundle that owns the parameter.
- **Missing override:** should preserve the owning bundle's defined default unless its contract explicitly says otherwise.
- **Provider lookup:** may return no provider; required and optional capability absence need explicit behavior.

Transport encoding (for example, a host's Base64 field) is not itself the domain-level configuration contract.

## Desired outcome

A clear, versioned, consumable MicroBundle configuration contract that allows an Experience or host to supply overrides while the owning bundle retains responsibility for parameter meaning, defaults, validation, and declared capabilities.

The receiving agent should choose the appropriate API and representation for MicroBundleDomain. This request does not mandate a particular interface, class layout, serialization format, or dependency.

## Reconciliation findings — 2026-12-15 (current source/package boundary)

The upstream contract has advanced materially since the earlier request. The remaining problem is no longer that the Domain concepts are undefined; it is that raWWar's current build/test path does not consume the source-integrated portable composition stack.

### Domain-owned contracts now present on development

At MicroBundleDomain development head `fdd45a1ba460b246b673c18d43534aa5aa4dabb3`, the source includes:

- `IPortableMicroBundle`, `PortableMicroBundleReference`, and `PortableMicroBundleDependency` for portable identity and dependency declarations;
- `IMicroBundlePreparable` and `IMicroBundlePreparationContext` for the pre-load preparation stage;
- requester-scoped `IConsumerScopedMicroBundlePreparationContext` and `IConsumerScopedMicroBundleProviderResolver`, with requester identity derived by the host from the materialized bundle.

The Domain source's Pack and CiAi development-evidence workflows passed at this exact head (#49468867502 and #49468867596). The public package version currently referenced by raWWar remains `1.0.1`; the newer development contracts are not present in that published package. The Domain Sith workflow remains blocked by its own extra branches.

### FSM_COS and Repository source integration now present

FSM_COS development head `53191ebb6fa9e83a55f8b6fd6d683242926a4202` contains `PortableRuntimeManifest`, `IPortableFsmCos`, `ExecutePortable`, and `ExecutePortableWithConsumerScopedProviderResolver`. These portable entry points are guarded by `WORKSHOP_USE_REPOSITORY_SOURCES`; they are not part of the ordinary public package surface. The project declares version `0.1.0-alpha.7`, but no published package/release evidence establishes that this conditional portable surface is available to a package-only consumer. Its exact-head Pack workflow passed (#49490696916), CodeQL passed (#49490697338), and Sith remains blocked by extra branches.

MicroBundleRepository development head `7fadef355044abdf3c84ed4462da6dfaf6e8e8b1` contains the matching source-only `RestPortableMicroBundleCatalog` path. Its latest exact-head Build/Test (#49467386453), Package (#49467386552), CiAi observation (#49467386435), and Pages artifact (#49467387161) passed; Sith remains blocked. The Repository adapter resolves digest-pinned immutable artifacts, materializes them, validates the portable dependency projection, and returns explicit platform-slot-to-Domain bindings for FSM_COS. This is source-integration evidence, not proof that raWWar currently consumes it.

### raWWar consumer gap — exact current source inspection

- `src/raWWar/raWWar.csproj` conditionally references the Domain development project when a sibling Workshop workspace is present; otherwise it falls back to MicroBundleDomain `1.0.1`.
- `tests/raWWar.ContractTests/raWWar.ContractTests.csproj` still references FSM_COS `0.1.0-alpha.5` as a package and has no source project references to FSM_COS or MicroBundleRepository.
- `.github/workflows/build.yml` checks out raWWar only. It does not provision the sibling Domain/FSM_COS/Repository development sources, so the current exact-head CI run exercises the package-compatible path, not the portable source-integration path.
- `RaWWarMicroBundle.Load` remains a no-op and `Arbitrate` returns `false`; no `IPortableMicroBundle` identity, preparation callback, provider lookup, repository preload, or `ExecutePortable` call is wired into the Experience.

Therefore the previous statement that the typed preparation contracts were merely a proposed direction is superseded: the Domain and platform source contracts now exist. The accurate blocker is **reproducible, exact-revision source integration and consumer acceptance in raWWar**, while retaining the published-package compatibility path. Do not claim the portable stack is available through the current package references or that raWWar consumes it.

### Required next integration proof

1. Define a reproducible workspace build that pins/checks out the exact Domain, FSM_COS, and Repository development revisions and enables the source-integration symbols consistently.
2. Add a real raWWar portable MicroBundle identity/dependency declaration and preparation contract only after that source integration compiles in the consumer test project.
3. Exercise Repository preload of a digest-pinned root/dependency closure, explicit binding validation, and `ExecutePortableWithConsumerScopedProviderResolver`; test provider allow/deny and optional absence without unscoped fallback.
4. Keep the existing package-only build as a separate compatibility lane. Do not silently make a development-only API appear available in Domain `1.0.1` or FSM_COS `0.1.0-alpha.5`.
5. Any change to `.github/workflows/build.yml` or its trusted workflow definition requires the approved CiAi workflow revision/trust process. Do not alter `CIAI_APPROVED_WORKFLOW_SHA` or bypass the fail-closed observer.

No upstream source, package, merge, release, deployment, branch, or trust pin is changed by this consumer request.

---

## Historical reconciliation findings — 2026-12-08

The current source inspection narrows the integration boundary:

- MicroBundleDomain `development` at `15c86ce6956af52f9f6070a2096fb19cf46f020f` contains the optional [`IMicroBundlePreparable`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/15c86ce6956af52f9f6070a2096fb19cf46f020f/IMicroBundlePreparable.cs), [`IMicroBundlePreparationContext`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/15c86ce6956af52f9f6070a2096fb19cf46f020f/IMicroBundlePreparationContext.cs), and [`IMicroBundleProviderResolver`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/15c86ce6956af52f9f6070a2096fb19cf46f020f/IMicroBundleProviderResolver.cs) contracts. These provide an optional, typed host-provider seam during composition preparation. They do not define the Experience override wire format, decode parameter IDs/values, apply MicroBundle defaults, or validate a MicroBundle's parameter schema.
- The currently published MicroBundleDomain `1.0.1` package consumed by raWWar does not include those development-only preparation contracts. Do not implement against them while compiling against 1.0.1.
- FSM_COS `development` at `0ccb2114f687641e141c54517ccf8f0fef735ef3` implements the matching preparation stage, but its project is `0.1.0-alpha.7` and the typed-provider overloads are conditionally compiled under `WorkshopEnableTypedProviderPreparation`. raWWar's contract-test project currently references FSM_COS `0.1.0-alpha.5`.
- Therefore the typed-provider seam is a real development-source direction, not yet a compatible raWWar consumer contract. The Experience root remains a scaffold until the owning repositories' source/package versions and the AnyApp host path are reconciled and exercised together.

This narrows, but does not close, the request. The required Experience configuration semantics remain: stable parameter ID to literal override value only; absent override preserves the MicroBundle-owned default; the MicroBundle owns type/range validation and effective-value resolution. Provider identity and provider-instance availability remain separate concerns.

## Acceptance evidence

raWWar can add executable checks demonstrating, using the actual supported contract, that:

1. A parameter ID is not confused with its override value or a provider ID.
2. An omitted override preserves the owning bundle's default.
3. Supplied overrides are validated according to the owning bundle's rules.
4. Unknown or invalid parameters fail clearly and deterministically, according to the agreed contract.
5. Optional provider absence is handled explicitly, while missing required capability is reported clearly.
6. The behavior is documented and can be consumed without raWWar duplicating generic MicroBundle configuration machinery.

The exact tests should be reconciled with the receiving agent's chosen API rather than assuming these concepts already exist in the current published package.

## Constraints and non-goals

- raWWar owns game-specific configuration meaning; MicroBundleDomain owns reusable configuration mechanics.
- Do not make ProtocolAi a mandatory dependency solely to represent parameter names or values.
- Do not claim a proposed or development-only API is available in a published package until verified.
- This document records a requirement; it does not authorize changes in the receiving repository or a package release.

## Evidence still needed

Before raWWar integrates the final contract, verify the actual receiving-repository API, package version, and behavior against source and tests. Update this request with the verified contract and acceptance evidence when available.
