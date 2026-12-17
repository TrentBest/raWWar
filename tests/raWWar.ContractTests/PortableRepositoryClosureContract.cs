#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Security.Cryptography;
using TheSingularityWorkshop.raWWar.PortableRootFixture;
using TheSingularityWorkshop.raWWar.PortableProviderFixture;
using System.Text.Json;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Rest;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Exercises Repository REST resolution, digest-pinned transitive closure materialization,
/// platform binding publication, and consumer-scoped provider authorization together.
/// Uses the Repository integration's real AssemblyMicroBundleArtifactMaterializer with
/// separate managed root/provider fixture assemblies. This is not a live Repository-host test.
/// </summary>
public static class PortableRepositoryClosureContract
{
    private const ulong RuntimeId = 77_002;
    private const ulong ConsumerBundleId = 3_401;
    private const ulong ProviderBundleId = 3_411;
    private const ulong ConsumerStorageId = 7_401;
    private const ulong ProviderStorageId = 7_411;
    private const string BundleVersion = "1.0.0";
    private const string ProviderId = "rawwar.world-capability";
    private const string ProviderContractVersion = "1.0.0";
    private static readonly byte[] ConsumerArtifactBytes = File.ReadAllBytes(typeof(RaWWarPortableRootBundle).Assembly.Location);
    private static readonly byte[] ProviderArtifactBytes = File.ReadAllBytes(typeof(RaWWarPortableProviderBundle).Assembly.Location);
    private static readonly string ConsumerArtifactSha256 = Convert.ToHexString(SHA256.HashData(ConsumerArtifactBytes)).ToLowerInvariant();
    private static readonly string ProviderArtifactSha256 = Convert.ToHexString(SHA256.HashData(ProviderArtifactBytes)).ToLowerInvariant();

    private static readonly PortableMicroBundleReference ConsumerIdentity =
        new("rawwar/portable-repository-contract-root", BundleVersion, ConsumerArtifactSha256);

    private static readonly PortableMicroBundleReference ProviderIdentity =
        new("workshop/portable-repository-contract-provider", BundleVersion, ProviderArtifactSha256);

    private static readonly MicroBundleProviderReference ProviderReference =
        new(ProviderBundleId, BundleVersion, ProviderId, ProviderContractVersion);

    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Verify()
    {
        VerifyAuthorizedClosure();
        VerifyDeniedClosureDoesNotLoadBundles();
    }

    private static void VerifyAuthorizedClosure()
    {
        var transport = new ArtifactTransport();
        var repository = new RestMicroBundleRepository(new Uri("https://rawwar-contract.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new AssemblyMicroBundleArtifactMaterializer(),
            new PlatformMicroBundleSlotIndex(slotStore));

        var bindings = catalog.PreloadClosureAsync([ConsumerIdentity]).GetAwaiter().GetResult();
        var resolver = new ScopedProviderResolver(allow: true);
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
            !bindings.Bindings.All(binding => binding.VerifiedSha256 == ConsumerArtifactSha256 || binding.VerifiedSha256 == ProviderArtifactSha256))
        {
            throw new InvalidOperationException(
                "Repository-backed portable closure did not resolve, bind, authorize, and load the exact raWWar capability fixture.");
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
        var resolver = new ScopedProviderResolver(allow: false);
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
                "A denied Repository-backed consumer capability request was not rejected before either bundle loaded.");
        }
    }

    private static bool HasTrueProperty(IMicroBundle bundle, string propertyName) =>
        bundle.GetType().GetProperty(propertyName)?.GetValue(bundle) is true;

    private sealed class ScopedProviderResolver(bool allow) : IConsumerScopedMicroBundleProviderResolver
    {
        public MicroBundleRequesterReference? LastRequester { get; private set; }
        private RaWWarContractProvider ProviderInstance { get; } = new();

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
                ProviderInstance is not TProvider typedProvider)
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
                var digest = ontology == ConsumerIdentity.Ontology ? ConsumerArtifactSha256 :
                    ontology == ProviderIdentity.Ontology ? ProviderArtifactSha256 : null;
                if (storageId == 0 || digest is null)
                    return Task.FromResult(NotFound());

                return Task.FromResult(Ok(JsonSerializer.Serialize(new
                {
                    ontology,
                    version = BundleVersion,
                    contentHash = digest,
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
