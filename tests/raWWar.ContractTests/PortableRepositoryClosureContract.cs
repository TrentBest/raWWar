#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Rest;
using TheSingularityWorkshop.raWWar;
using TheSingularityWorkshop.raWWar.History;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Exercises the real raWWar Experience assembly through Repository REST identity
/// resolution, digest-pinned closure materialization, platform bindings, and
/// consumer-scoped provider authorization. REST is deterministic test transport;
/// the managed artifact materializer and raWWar bundles are production code.
/// </summary>
public static class PortableRepositoryClosureContract
{
    private const ulong RuntimeId = RaWWarMicroBundle.RuntimeId;
    private const ulong ConsumerBundleId = RaWWarMicroBundle.BundleId;
    private const ulong ProviderBundleId = RaWWarWorldCapabilityBundle.BundleId;
    private const ulong ConsumerStorageId = 7_401;
    private const ulong ProviderStorageId = 7_411;
    private const string BundleVersion = "1.0.0";
    private const string ProviderId = RaWWarWorldCapabilityBundle.ProviderId;
    private const string ProviderContractVersion = RaWWarWorldCapabilityBundle.ContractVersion;
    private static readonly byte[] ConsumerArtifactBytes = File.ReadAllBytes(typeof(RaWWarMicroBundle).Assembly.Location);
    private static readonly byte[] ProviderArtifactBytes = File.ReadAllBytes(typeof(RaWWarWorldCapabilityBundle).Assembly.Location);
    private static readonly string ConsumerArtifactSha256 = Convert.ToHexString(SHA256.HashData(ConsumerArtifactBytes)).ToLowerInvariant();
    private static readonly string ProviderArtifactSha256 = Convert.ToHexString(SHA256.HashData(ProviderArtifactBytes)).ToLowerInvariant();

    private static readonly PortableMicroBundleReference ConsumerIdentity =
        new("rawwar/experience", BundleVersion, ConsumerArtifactSha256);

    private static readonly PortableMicroBundleReference ProviderIdentity =
        new(RaWWarWorldCapabilityBundle.Ontology, BundleVersion, ProviderArtifactSha256);

    private static readonly MicroBundleProviderReference ProviderReference =
        new(ProviderBundleId, BundleVersion, ProviderId, ProviderContractVersion);

    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Verify()
    {
        VerifyAuthorizedClosureAndWorldTransition();
        VerifyDeniedClosureDoesNotLoadBundles();
    }

    private static void VerifyAuthorizedClosureAndWorldTransition()
    {
        var transport = new ArtifactTransport();
        var repository = new RestMicroBundleRepository(new Uri("https://rawwar-contract.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new AssemblyMicroBundleArtifactMaterializer(),
            new PlatformMicroBundleSlotIndex(slotStore));

        var bindings = catalog.PreloadClosureAsync([ConsumerIdentity]).GetAwaiter().GetResult();
        var resolver = new ScopedProviderResolver(catalog, allow: true);
        var assembly = new FsmCos(catalog).ExecutePortableWithConsumerScopedProviderResolver(
            new PortableRuntimeManifest(RuntimeId, [ConsumerIdentity]),
            bindings,
            resolver);

        if (transport.RequestCount != 4 ||
            bindings.Bindings.Count != 2 ||
            slotStore.Read().Assignments.Count != 2 ||
            !catalog.TryResolveDomainId(ConsumerIdentity.Ontology, out var rootId) ||
            rootId != ConsumerBundleId ||
            !catalog.TryResolveDomainId(ProviderIdentity.Ontology, out var providerId) ||
            providerId != ProviderBundleId ||
            assembly.RuntimeId != RuntimeId ||
            !catalog.TryResolve(ConsumerBundleId, BundleVersion, out var consumer) ||
            consumer is null ||
            !HasTrueProperty(consumer, "Loaded") ||
            !HasTrueProperty(consumer, "ProviderPrepared") ||
            !catalog.TryResolve(ProviderBundleId, BundleVersion, out var providerBundle) ||
            providerBundle is null ||
            !HasTrueProperty(providerBundle, "Loaded") ||
            resolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion) ||
            !bindings.Bindings.Any(binding => binding.VerifiedSha256 == ConsumerArtifactSha256) ||
            !bindings.Bindings.Any(binding => binding.VerifiedSha256 == ProviderArtifactSha256))
        {
            throw new InvalidOperationException(
                "The real raWWar Experience assembly did not resolve, bind, authorize, and load its declared world capability.");
        }

        VerifyDeterministicOrderJournal(consumer, resolver.WorldAuthority);
    }

    private static void VerifyDeterministicOrderJournal(IMicroBundle consumer, IRaWWarWorldCapability worldAuthority)
    {
        var materializedWorld = consumer.GetType().GetProperty("World")?.GetValue(consumer);
        if (!ReferenceEquals(materializedWorld, worldAuthority))
            throw new InvalidOperationException("The Experience root did not retain the host-authorized world capability.");

        var address = Convert.FromHexString("5257534101002A00000002030405090001");
        var acceptedCommand = new RaWWarOrderCommand(42, 9_001, 777, RaWWarOrderKind.Advance, 1, 0);
        var accepted = worldAuthority.IssueOrder(acceptedCommand);
        var duplicate = worldAuthority.IssueOrder(acceptedCommand);
        var conflictingPayload = worldAuthority.IssueOrder(
            acceptedCommand with { Kind = RaWWarOrderKind.Withdraw });
        var stale = worldAuthority.IssueOrder(
            new RaWWarOrderCommand(42, 9_001, 778, RaWWarOrderKind.Hold, 2, 0));
        var invalid = worldAuthority.IssueOrder(
            new RaWWarOrderCommand(0, 9_001, 779, RaWWarOrderKind.Hold, 2, 1));
        var acceptedSecond = worldAuthority.IssueOrder(
            new RaWWarOrderCommand(42, 9_001, 777, RaWWarOrderKind.Withdraw, 2, 1));
        var expectedIdentity = SimulationEventId.Create(
            123,
            "v1",
            address,
            RaWWarWorldAuthority.EventDomain,
            1,
            "tick:00000000000000000001").Value;
        var authority = worldAuthority as RaWWarWorldAuthority
            ?? throw new InvalidOperationException("The host resolver did not supply the raWWar authority implementation.");
        var replay = authority.ReplayOrders();
        var malformedEvent = SimulationEvent.Create(
            123,
            "v1",
            address,
            RaWWarWorldAuthority.EventDomain,
            1,
            "tick:00000000000000000001",
            [0x01]);
        var malformedRejected = false;
        try
        {
            _ = RaWWarMissionOrderReplay.Replay([malformedEvent]);
        }
        catch (FormatException)
        {
            malformedRejected = true;
        }

        var duplicateRejected = false;
        var existingEvents = authority.ReadOrderHistory();
        try
        {
            _ = RaWWarMissionOrderReplay.Replay(existingEvents.Concat([existingEvents[0]]));
        }
        catch (ArgumentException)
        {
            duplicateRejected = true;
        }

        if (accepted.Status != RaWWarOrderStatus.Accepted || accepted.CurrentRevision != 1 ||
            accepted.EventSequence != 1 || accepted.EventIdentity != expectedIdentity ||
            duplicate.Status != RaWWarOrderStatus.Duplicate || duplicate.CurrentRevision != 1 ||
            conflictingPayload.Status != RaWWarOrderStatus.IdentityConflict || conflictingPayload.CurrentRevision != 1 ||
            stale.Status != RaWWarOrderStatus.RevisionConflict || stale.CurrentRevision != 1 ||
            invalid.Status != RaWWarOrderStatus.InvalidCommand || invalid.CurrentRevision != 1 ||
            acceptedSecond.Status != RaWWarOrderStatus.Accepted || acceptedSecond.CurrentRevision != 2 ||
            replay.Revision != 2 ||
            !replay.Orders.TryGetValue(new RaWWarMissionTarget(9_001, 777), out var currentOrder) ||
            currentOrder.Kind != RaWWarOrderKind.Withdraw ||
            currentOrder.EventSequence != 2 ||
            currentOrder.CommanderId != 42 ||
            !malformedRejected ||
            !duplicateRejected)
        {
            throw new InvalidOperationException(
                "The raWWar mission-order authority/reducer did not preserve History V1 identity, conflict semantics, and deterministic target-order replay.");
        }
    }

    private static void VerifyDeniedClosureDoesNotLoadBundles()
    {
        var transport = new ArtifactTransport();
        var repository = new RestMicroBundleRepository(new Uri("https://rawwar-contract.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new AssemblyMicroBundleArtifactMaterializer(),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));

        var bindings = catalog.PreloadClosureAsync([ConsumerIdentity]).GetAwaiter().GetResult();
        var resolver = new ScopedProviderResolver(catalog, allow: false);
        var rejected = false;

        try
        {
            _ = new FsmCos(catalog).ExecutePortableWithConsumerScopedProviderResolver(
                new PortableRuntimeManifest(RuntimeId, [ConsumerIdentity]),
                bindings,
                resolver);
        }
        catch (InvalidOperationException)
        {
            rejected = true;
        }

        if (!rejected ||
            !catalog.TryResolve(ConsumerBundleId, BundleVersion, out var consumerBundle) ||
            consumerBundle is null ||
            HasTrueProperty(consumerBundle, "Loaded") ||
            HasTrueProperty(consumerBundle, "ProviderPrepared") ||
            !catalog.TryResolve(ProviderBundleId, BundleVersion, out var providerBundle) ||
            providerBundle is null ||
            HasTrueProperty(providerBundle, "Loaded") ||
            resolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion))
        {
            throw new InvalidOperationException(
                "A denied raWWar world-capability request was not rejected before either production bundle loaded.");
        }
    }

    private static bool HasTrueProperty(IMicroBundle bundle, string propertyName) =>
        bundle.GetType().GetProperty(propertyName)?.GetValue(bundle) is true;

    private sealed class ScopedProviderResolver(
        RestPortableMicroBundleCatalog catalog,
        bool allow) : IConsumerScopedMicroBundleProviderResolver
    {
        public MicroBundleRequesterReference? LastRequester { get; private set; }
        public IRaWWarWorldCapability WorldAuthority { get; } = new RaWWarWorldAuthority(
            RuntimeId,
            RaWWarWorldCapabilityBundle.WorldId,
            123,
            "v1",
            Convert.FromHexString("5257534101002A00000002030405090001"));

        public bool TryResolve<TProvider>(
            MicroBundleRequesterReference requester,
            MicroBundleProviderReference providerReference,
            out TProvider? provider)
            where TProvider : class
        {
            LastRequester = requester;
            provider = null;
            if (!allow ||
                requester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion) ||
                providerReference != ProviderReference ||
                !catalog.TryResolve(ProviderBundleId, BundleVersion, out var candidate) ||
                candidate is null ||
                WorldAuthority is not TProvider typedProvider)
            {
                return false;
            }

            provider = typedProvider;
            return true;
        }
    }

    private sealed class ArtifactTransport : IRestTransport
    {
        public int RequestCount { get; private set; }

        public Task<RestResponse> SendAsync(RestRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestCount++;

            if (request.Uri.AbsolutePath.EndsWith("/api/microbundles/identity", StringComparison.Ordinal))
            {
                var query = ParseQuery(request.Uri.Query);
                var ontology = query["ontology"];
                var storageId = ontology == ConsumerIdentity.Ontology ? ConsumerStorageId :
                    ontology == ProviderIdentity.Ontology ? ProviderStorageId : 0UL;
                if (storageId == 0)
                    return Task.FromResult(NotFound());

                return Task.FromResult(Ok(JsonSerializer.Serialize(new
                {
                    ontology,
                    version = BundleVersion,
                    contentHash = ontology == ConsumerIdentity.Ontology ? ConsumerArtifactSha256 : ProviderArtifactSha256,
                    bundleId = storageId
                })));
            }

            if (request.Uri.AbsolutePath.Contains("/api/microbundles/", StringComparison.Ordinal))
            {
                var segments = request.Uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                var storageId = ulong.Parse(segments[^3], System.Globalization.CultureInfo.InvariantCulture);
                var version = Uri.UnescapeDataString(segments[^2]);
                var digest = storageId == ConsumerStorageId ? ConsumerArtifactSha256 :
                    storageId == ProviderStorageId ? ProviderArtifactSha256 : null;
                var bytes = storageId == ConsumerStorageId ? ConsumerArtifactBytes :
                    storageId == ProviderStorageId ? ProviderArtifactBytes : null;
                if (digest is null || bytes is null || version != BundleVersion || segments[^1] != digest)
                    return Task.FromResult(NotFound());

                return Task.FromResult(Ok(JsonSerializer.Serialize(new
                {
                    bundleId = storageId,
                    version,
                    contentHash = digest,
                    contentBase64 = Convert.ToBase64String(bytes)
                })));
            }

            return Task.FromResult(NotFound());
        }

        private static Dictionary<string, string> ParseQuery(string query) =>
            query.TrimStart('?')
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split('=', 2))
                .ToDictionary(
                    pair => Uri.UnescapeDataString(pair[0]),
                    pair => Uri.UnescapeDataString(pair.Length > 1 ? pair[1] : string.Empty),
                    StringComparer.Ordinal);

        private static RestResponse Ok(string body) =>
            new(200, "OK", new Dictionary<string, string>(), body);

        private static RestResponse NotFound() =>
            new(404, "Not Found", new Dictionary<string, string>(), string.Empty);
    }

    private sealed class InMemorySlotStore : IPlatformMicroBundleSlotStore
    {
        private PlatformMicroBundleSlotSnapshot _snapshot =
            new(0, new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal));

        public PlatformMicroBundleSlotSnapshot Read() => _snapshot;

        public bool TryWrite(
            long expectedRevision,
            PlatformMicroBundleSlotSnapshot replacement,
            out PlatformMicroBundleSlotSnapshot current)
        {
            if (_snapshot.Revision != expectedRevision)
            {
                current = _snapshot;
                return false;
            }

            _snapshot = replacement;
            current = _snapshot;
            return true;
        }
    }
}
#endif
