using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// Portable declaration of the raWWar world-authority provider contract.
/// The executable authority is supplied by the host resolver; this bundle does not
/// smuggle service registration into Load.
/// </summary>
public sealed class RaWWarWorldCapabilityBundle : IPortableMicroBundle
{
    public const ulong BundleId = 3302;
    public const ulong WorldId = 330_100;
    public const ulong RuntimeIdentity = 3311;
    public const string Version = "1.0.0";
    public const string Ontology = "rawwar/world-capability";
    public const string ProviderId = "rawwar.world-authority";
    public const string ContractVersion = "1.0.0";
    public static readonly byte[] Configuration = [1, 0, 0];

    public MicroBundleDescriptor Descriptor { get; } =
        new(BundleId, Version, providers: [new MicroBundleProvider(ProviderId, ContractVersion)]);

    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];
    public PortableMicroBundleReference PortableIdentity { get; } = new(Ontology, Version);
    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies => [];
    public bool Loaded { get; private set; }

    public void Load(IMicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.RuntimeId != RuntimeIdentity)
            throw new InvalidOperationException("The world-capability declaration received an unexpected runtime identity.");
        Loaded = true;
    }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }
}
