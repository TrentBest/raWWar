#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Security.Cryptography;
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
/// The fixture materializer deliberately stands in for trusted artifact-specific loading;
/// this is not a production assembly-loading or live Repository-host test.
/// </summary>
internal static class PortableRepositoryClosureContract
{
    private const ulong RuntimeId = 77_002;
    private const ulong ConsumerBundleId = 3_401;
    private const ulong ProviderBundleId = 3_411;
    private const ulong ConsumerStorageId = 7_401;
    private const ulong ProviderStorageId = 7_411;
    private const string BundleVersion = "1.0.0";
    private const string ProviderId = "rawwar.world-capability";
    private const string ProviderContractVersion = "1.0.0";
    private static readonly byte[] ArtifactBytes = [0x52, 0x57, 0x57, 0x41, 0x52, 0x01, 0x02, 0x03];
    private static readonly string ArtifactSha256 =
        Convert.ToHexString(SHA256.HashData(ArtifactBytes)).ToLowerInvariant();

    private static readonly PortableMicroBundleReference ConsumerIdentity =
        new("rawwar/portable-repository-contract-root", BundleVersion, ArtifactSha256);

    private static readonly PortableMicroBundleReference ProviderIdentity =
        new("workshop/portable-repository-contract-provider", BundleVersion, ArtifactSha256);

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
            new FixtureMaterializer(),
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
            !assembly.TryGetBundle<ConsumerBundle>(ConsumerBundleId, out var consumer) ||
            consumer is null ||
            !consumer.Loaded ||
            !consumer.ProviderPrepared ||
            !catalog.TryResolve(ProviderBundleId, BundleVersion, out var providerBundle) ||
            providerBundle is not ProviderBundle provider ||
            !provider.Loaded ||
            resolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion) ||
            !bindings.Bindings.All(binding => binding.VerifiedSha256 == ArtifactSha256))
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
            new FixtureMaterializer(),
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
            consumerBundle is not ConsumerBundle consumer ||
            consumer.Loaded ||
            consumer.ProviderPrepared ||
            !catalog.TryResolve(ProviderBundleId, BundleVersion, out var providerBundle) ||
            providerBundle is not ProviderBundle provider ||
            provider.Loaded ||
            resolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion))
        {
            throw new InvalidOperationException(
                "A denied Repository-backed consumer capability request was not rejected before either bundle loaded.");
        }
    }

    private sealed class FixtureMaterializer : IPortableMicroBundleArtifactMaterializer
    {
        public IPortableMicroBundle Materialize(
            MicroBundleArtifact artifact,
            PortableMicroBundleReference expectedIdentity)
        {
            if (!artifact.Content.Span.SequenceEqual(ArtifactBytes) ||
                artifact.Address.ContentHash != ArtifactSha256 ||
                expectedIdentity.Sha256 != ArtifactSha256 ||
                artifact.Address.Version != expectedIdentity.Version)
            {
                throw new InvalidOperationException("Repository fixture bytes or digest did not match the requested portable revision.");
            }

            return expectedIdentity.Ontology switch
            {
                "rawwar/portable-repository-contract-root" => new ConsumerBundle(),
                "workshop/portable-repository-contract-provider" => new ProviderBundle(),
                _ => throw new InvalidOperationException("The Repository returned an unknown portable fixture identity.")
            };
        }
    }

    private sealed class ConsumerBundle : IPortableMicroBundle, IMicroBundlePreparable
    {
        private static readonly byte[] Configuration = [9, 8, 7];

        public MicroBundleDescriptor Descriptor { get; } = new(
            ConsumerBundleId,
            BundleVersion,
            dependencies: [MicroBundleDependency.Pinned(ProviderBundleId, BundleVersion)]);

        public ulong Id => Descriptor.Id;
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
            [MicroBundleDependencyRequest.Pinned(ProviderBundleId, BundleVersion, Configuration)];
        public PortableMicroBundleReference PortableIdentity => ConsumerIdentity;
        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
            [new PortableMicroBundleDependency(ProviderIdentity, Configuration)];
        public bool ProviderPrepared { get; private set; }
        public bool Loaded { get; private set; }

        public void Prepare(IMicroBundlePreparationContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context is not IConsumerScopedMicroBundlePreparationContext scoped ||
                scoped.Requester != new MicroBundleRequesterReference(Id, Descriptor.Version) ||
                !context.TryGetProvider(ProviderReference, out ContractProvider? provider) ||
                provider is null)
            {
                throw new InvalidOperationException("The raWWar root was not granted its declared world capability.");
            }

            ProviderPrepared = true;
        }

        public void Load(IMicroBundleLoadContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (!ProviderPrepared || context.RuntimeId != RuntimeId)
                throw new InvalidOperationException("The raWWar root cannot load before authorized preparation.");
            Loaded = true;
        }

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
        {
            ArgumentNullException.ThrowIfNull(context);
            return false;
        }
    }

    private sealed class ProviderBundle : IPortableMicroBundle
    {
        public MicroBundleDescriptor Descriptor { get; } = new(
            ProviderBundleId,
            BundleVersion,
            providers: [new MicroBundleProvider(ProviderId, ProviderContractVersion)]);

        public ulong Id => Descriptor.Id;
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];
        public PortableMicroBundleReference PortableIdentity => ProviderIdentity;
        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies => [];
        public bool Loaded { get; private set; }

        public void Load(IMicroBundleLoadContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.RuntimeId != RuntimeId)
                throw new InvalidOperationException("The provider received an unexpected runtime identity.");
            Loaded = true;
        }

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
        {
            ArgumentNullException.ThrowIfNull(context);
            return false;
        }
    }

    private sealed class ContractProvider { }

    private sealed class ScopedProviderResolver(bool allow) : IConsumerScopedMicroBundleProviderResolver
    {
        public MicroBundleRequesterReference? LastRequester { get; private set; }
        private ContractProvider ProviderInstance { get; } = new();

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
                if (storageId == 0)
                    return Task.FromResult(NotFound());

                return Task.FromResult(Ok(JsonSerializer.Serialize(new
                {
                    ontology,
                    version = BundleVersion,
                    contentHash = ArtifactSha256,
                    bundleId = storageId
                })));
            }

            if (request.Uri.AbsolutePath.Contains("/api/microbundles/", StringComparison.Ordinal))
            {
                var segments = request.Uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                var storageId = ulong.Parse(segments[^3], System.Globalization.CultureInfo.InvariantCulture);
                var version = Uri.UnescapeDataString(segments[^2]);
                if ((storageId != ConsumerStorageId && storageId != ProviderStorageId) ||
                    version != BundleVersion ||
                    segments[^1] != ArtifactSha256)
                {
                    return Task.FromResult(NotFound());
                }

                return Task.FromResult(Ok(JsonSerializer.Serialize(new
                {
                    bundleId = storageId,
                    version,
                    contentHash = ArtifactSha256,
                    contentBase64 = Convert.ToBase64String(ArtifactBytes)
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
