using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.raWWar.PortableProviderFixture;

public sealed class RaWWarContractProvider
{
}

public sealed class RaWWarPortableProviderBundle : IPortableMicroBundle
{
    public const ulong BundleId = 3_411;
    public const ulong RuntimeId = 77_002;
    public const string Version = "1.0.0";
    public const string ProviderId = "rawwar.world-capability";
    public const string ProviderContractVersion = "1.0.0";

    public MicroBundleDescriptor Descriptor { get; } = new(
        BundleId,
        Version,
        providers: [new MicroBundleProvider(ProviderId, ProviderContractVersion)]);

    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];
    public PortableMicroBundleReference PortableIdentity { get; } =
        new("workshop/portable-repository-contract-provider", Version);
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