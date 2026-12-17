#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Rest;
using TheSingularityWorkshop.raWWar;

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

        VerifyDeterministicOrderJournal(providerBundle);
    }

    private static void VerifyDeterministicOrderJournal(IMicroBundle providerBundle)
    {
        var providerType = providerBundle.GetType();
        var assembly = typeof(RaWWarOrderCommand).Assembly;
        var commandType = assembly.GetType("TheSingularityWorkshop.raWWar.RaWWarOrderCommand", throwOnError: true)!;
        var kindType = assembly.GetType("TheSingularityWorkshop.raWWar.RaWWarOrderKind", throwOnError: true)!;
        var method = providerType.GetMethod("IssueOrder", BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException("The world capability did not expose its order transition.");

        object Command(Guid id, long expectedRevision, ulong commander = 42) =>
            Activator.CreateInstance(
                commandType,
                id,
                commander,
                9_001UL,
                777UL,
                Enum.Parse(kindType, "Advance"),
                expectedRevision)
            ?? throw new InvalidOperationException("Could not construct a deterministic world-order command.");

        object Apply(object command) =>
            method.Invoke(providerBundle, [command])
            ?? throw new InvalidOperationException("The world capability returned no order result.");

        string Status(object result) => result.GetType().GetProperty("Status")!.GetValue(result)!.ToString()!;
        long Revision(object result) => (long)result.GetType().GetProperty("CurrentRevision")!.GetValue(result)!;
        var commandId = Guid.Parse("2f56eab6-4e15-4b4f-9e95-1a2fbd5bde01");

        var accepted = Apply(Command(commandId, expectedRevision: 0));
        var duplicate = Apply(Command(commandId, expectedRevision: 0));
        var stale = Apply(Command(Guid.Parse("2f56eab6-4e15-4b4f-9e95-1a2fbd5bde02"), expectedRevision: 0));
        var invalid = Apply(Command(Guid.Parse("2f56eab6-4e15-4b4f-9e95-1a2fbd5bde03"), expectedRevision: 1, commander: 0));

        if (Status(accepted) != "Accepted" || Revision(accepted) != 1 ||
            Status(duplicate) != "Duplicate" || Revision(duplicate) != 1 ||
            Status(stale) != "RevisionConflict" || Revision(stale) != 1 ||
            Status(invalid) != "InvalidCommand" || Revision(invalid) != 1)
        {
            throw new InvalidOperationException(
                "The raWWar world authority did not preserve deterministic command identity, revision checks, and idempotent replay.");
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
                candidate is not TProvider typedProvider)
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
