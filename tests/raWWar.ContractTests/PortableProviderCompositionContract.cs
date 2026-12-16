#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Exercises the pinned source-only portable composition and consumer-scoped preparation
/// boundary with an in-memory materialized closure. This is not Repository transport proof.
/// </summary>
internal static class PortableProviderCompositionContract
{
    private const ulong RuntimeId = 77_001;
    private const ulong ConsumerBundleId = 3_301;
    private const ulong ProviderBundleId = 3_311;
    private const string BundleVersion = "1.0.0";
    private const string ProviderId = "test.world-capability";
    private const string ProviderContractVersion = "1.0.0";

    private static readonly PortableMicroBundleReference ConsumerIdentity =
        new("rawwar/portable-contract-consumer", BundleVersion, new string('a', 64));

    private static readonly PortableMicroBundleReference ProviderIdentity =
        new("workshop/portable-contract-provider", BundleVersion, new string('b', 64));

    private static readonly MicroBundleProviderReference ProviderReference =
        new(ProviderBundleId, BundleVersion, ProviderId, ProviderContractVersion);

    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Verify()
    {
        var consumer = new ConsumerBundle();
        var provider = new ProviderBundle();
        var bindings = CreateBindings(consumer, provider);
        var resolver = new ScopedProviderResolver(allow: true);

        var assembly = new FsmCos(new InMemoryCatalog(consumer, provider))
            .ExecutePortableWithConsumerScopedProviderResolver(
                new PortableRuntimeManifest(RuntimeId, [ConsumerIdentity]),
                bindings,
                resolver);

        if (assembly.RuntimeId != RuntimeId ||
            !assembly.TryGetBundle<ConsumerBundle>(ConsumerBundleId, out var loadedConsumer) ||
            !ReferenceEquals(loadedConsumer, consumer) ||
            !consumer.Loaded ||
            !provider.Loaded ||
            !ReferenceEquals(consumer.PreparedProvider, resolver.ProviderInstance) ||
            resolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion))
        {
            throw new InvalidOperationException(
                "Portable composition did not prepare and load the consumer with its host-authorized provider.");
        }

        var deniedConsumer = new ConsumerBundle();
        var deniedProvider = new ProviderBundle();
        var deniedResolver = new ScopedProviderResolver(allow: false);
        var deniedCompositionRejected = false;

        try
        {
            _ = new FsmCos(new InMemoryCatalog(deniedConsumer, deniedProvider))
                .ExecutePortableWithConsumerScopedProviderResolver(
                    new PortableRuntimeManifest(RuntimeId, [ConsumerIdentity]),
                    CreateBindings(deniedConsumer, deniedProvider),
                    deniedResolver);
        }
        catch (InvalidOperationException)
        {
            deniedCompositionRejected = true;
        }

        if (!deniedCompositionRejected || deniedConsumer.Loaded || deniedProvider.Loaded ||
            deniedConsumer.PreparedProvider is not null ||
            deniedResolver.LastRequester != new MicroBundleRequesterReference(ConsumerBundleId, BundleVersion))
        {
            throw new InvalidOperationException(
                "A denied consumer-scoped provider request was not rejected before bundle loading.");
        }
    }

    private static PlatformMicroBundleDomainBindingSet CreateBindings(
        ConsumerBundle consumer,
        ProviderBundle provider) =>
        new([
            new PlatformMicroBundleDomainBinding(
                ConsumerIdentity.Ontology,
                new PlatformMicroBundleSlot(1),
                consumer.Id,
                consumer,
                BundleVersion,
                ConsumerIdentity.Sha256),
            new PlatformMicroBundleDomainBinding(
                ProviderIdentity.Ontology,
                new PlatformMicroBundleSlot(2),
                provider.Id,
                provider,
                BundleVersion,
                ProviderIdentity.Sha256)
        ]);

    private sealed class ConsumerBundle : IPortableMicroBundle, IMicroBundlePreparable
    {
        public MicroBundleDescriptor Descriptor { get; } = new(
            ConsumerBundleId,
            BundleVersion,
            dependencies: [MicroBundleDependency.Pinned(ProviderBundleId, BundleVersion)]);

        public ulong Id => Descriptor.Id;

        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
            [MicroBundleDependencyRequest.Pinned(ProviderBundleId, BundleVersion)];

        public PortableMicroBundleReference PortableIdentity => ConsumerIdentity;

        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
            [new PortableMicroBundleDependency(ProviderIdentity)];

        public ContractProvider? PreparedProvider { get; private set; }

        public bool Loaded { get; private set; }

        public void Prepare(IMicroBundlePreparationContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context is not IConsumerScopedMicroBundlePreparationContext scoped ||
                scoped.Requester != new MicroBundleRequesterReference(Id, Descriptor.Version))
            {
                throw new InvalidOperationException("FSM_COS did not bind preparation to the actual consumer identity.");
            }

            if (!context.TryGetProvider(ProviderReference, out ContractProvider? provider) ||
                provider is null)
            {
                throw new InvalidOperationException("The required world capability was not granted to this consumer.");
            }

            PreparedProvider = provider;
        }

        public void Load(IMicroBundleLoadContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.RuntimeId != RuntimeId)
                throw new InvalidOperationException("The load context runtime identity changed.");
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
                throw new InvalidOperationException("The load context runtime identity changed.");
            Loaded = true;
        }

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
        {
            ArgumentNullException.ThrowIfNull(context);
            return false;
        }
    }

    private sealed class ContractProvider { }

    private sealed class ScopedProviderResolver : IConsumerScopedMicroBundleProviderResolver
    {
        private readonly bool _allow;

        public ScopedProviderResolver(bool allow) => _allow = allow;
        public MicroBundleRequesterReference? LastRequester { get; private set; }

        public ContractProvider? ProviderInstance { get; } = new();

        public bool TryResolve<TProvider>(
            MicroBundleRequesterReference requester,
            MicroBundleProviderReference providerReference,
            out TProvider? provider)
            where TProvider : class
        {
            LastRequester = requester;
            provider = null;

            if (!_allow ||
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

    private sealed class InMemoryCatalog : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles;

        public InMemoryCatalog(params IMicroBundle[] bundles) =>
            _bundles = bundles.ToDictionary(bundle => bundle.Id);

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            if (_bundles.TryGetValue(bundleId, out bundle) &&
                string.Equals(bundle.Descriptor.Version, version, StringComparison.Ordinal))
                return true;

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }
}
#endif
