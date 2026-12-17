using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.raWWar.PortableProviderFixture;

namespace TheSingularityWorkshop.raWWar.PortableRootFixture;

public sealed class RaWWarPortableRootBundle : IPortableMicroBundle, IMicroBundlePreparable
{
    public const ulong BundleId = 3_401;
    public const ulong RuntimeId = 77_002;
    public const string Version = "1.0.0";
    public const string ProviderOntology = "workshop/portable-repository-contract-provider";
    public const string ProviderId = "rawwar.world-capability";
    public const string ProviderContractVersion = "1.0.0";

    private static readonly byte[] Configuration = [9, 8, 7];

    public MicroBundleDescriptor Descriptor { get; } = new(
        BundleId,
        Version,
        dependencies: [MicroBundleDependency.Pinned(RaWWarPortableProviderBundle.BundleId, Version)]);

    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        [MicroBundleDependencyRequest.Pinned(RaWWarPortableProviderBundle.BundleId, Version, Configuration)];

    public PortableMicroBundleReference PortableIdentity { get; } =
        new("rawwar/portable-repository-contract-root", Version);

    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies =>
    [
        new(
            new PortableMicroBundleReference(ProviderOntology, Version, ProviderArtifactSha256()),
            Configuration)
    ];

    public bool ProviderPrepared { get; private set; }
    public bool Loaded { get; private set; }

    public void Prepare(IMicroBundlePreparationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var reference = new MicroBundleProviderReference(
            RaWWarPortableProviderBundle.BundleId,
            Version,
            ProviderId,
            ProviderContractVersion);
        if (context is not IConsumerScopedMicroBundlePreparationContext scoped ||
            scoped.Requester != new MicroBundleRequesterReference(Id, Version) ||
            !context.TryGetProvider(reference, out RaWWarContractProvider? provider) ||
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

    private static string ProviderArtifactSha256()
    {
        var bytes = File.ReadAllBytes(typeof(RaWWarContractProvider).Assembly.Location);
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }
}