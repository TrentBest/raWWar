#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// Portable lifecycle for the real raWWar Experience root. The host must authorize
/// the declared world capability before this root is permitted to load.
/// </summary>
public sealed partial class RaWWarMicroBundle : IPortableMicroBundle, IMicroBundlePreparable
{
    private static readonly byte[] WorldCapabilityConfiguration = [1, 0, 0];

    public PortableMicroBundleReference PortableIdentity { get; } =
        new("rawwar/experience", "1.0.0");

    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies =>
    [
        new(
            new PortableMicroBundleReference(
                RaWWarWorldCapabilityBundle.Ontology,
                RaWWarWorldCapabilityBundle.Version,
                ProviderArtifactSha256()),
            WorldCapabilityConfiguration)
    ];

    public bool ProviderPrepared { get; private set; }
    public bool Loaded { get; private set; }
    public IRaWWarWorldCapability? World { get; private set; }

    public void Prepare(IMicroBundlePreparationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var providerReference = new MicroBundleProviderReference(
            RaWWarWorldCapabilityBundle.BundleId,
            RaWWarWorldCapabilityBundle.Version,
            RaWWarWorldCapabilityBundle.ProviderId,
            RaWWarWorldCapabilityBundle.ContractVersion);

        if (context is not IConsumerScopedMicroBundlePreparationContext scoped)
            throw new InvalidOperationException($"The raWWar preparation context is not consumer-scoped ({context.GetType().FullName}).");

        var expectedRequester = new MicroBundleRequesterReference(BundleId, Descriptor.Version);
        if (scoped.Requester != expectedRequester)
            throw new InvalidOperationException($"The raWWar provider requester was {scoped.Requester}; expected {expectedRequester}.");

        if (!context.TryGetProvider(providerReference, out IRaWWarWorldCapability? world) || world is null)
            throw new InvalidOperationException($"The raWWar world provider was not authorized or could not be resolved: {providerReference}.");

        if (world.RuntimeId != RuntimeId)
            throw new InvalidOperationException($"The raWWar world provider runtime was {world.RuntimeId}; expected {RuntimeId}.");

        if (world.WorldId != RaWWarWorldCapabilityBundle.WorldId)
            throw new InvalidOperationException($"The raWWar world provider identity was {world.WorldId}; expected {RaWWarWorldCapabilityBundle.WorldId}.");

        World = world;
        ProviderPrepared = true;
    }

    private static string ProviderArtifactSha256()
    {
        var assemblyPath = typeof(RaWWarWorldCapabilityBundle).Assembly.Location;
        if (string.IsNullOrWhiteSpace(assemblyPath) || !File.Exists(assemblyPath))
            throw new InvalidOperationException("The raWWar world-capability artifact path is unavailable for portable dependency pinning.");
        return Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assemblyPath))).ToLowerInvariant();
    }
}
#endif
