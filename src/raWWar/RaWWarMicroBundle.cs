using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// The raWWar Experience root. In the portable source lane it composes the
/// Experience-owned world capability before the runtime may load the root.
/// </summary>
public sealed partial class RaWWarMicroBundle : IMicroBundle
{
    public const ulong ExperienceId = 3301;
    public const ulong RuntimeId = 3311;
    public const ulong BundleId = 3301;
    public const string ProviderId = "rawwar";

#if WORKSHOP_USE_REPOSITORY_SOURCES
    public MicroBundleDescriptor Descriptor { get; } =
        new(BundleId, "1.0.0", dependencies:
            [MicroBundleDependency.Pinned(RaWWarWorldCapabilityBundle.BundleId, RaWWarWorldCapabilityBundle.Version)]);
#else
    public MicroBundleDescriptor Descriptor { get; } =
        new(BundleId, "1.0.0", providers: [new MicroBundleProvider(ProviderId)]);
#endif

    public ulong Id => Descriptor.Id;

#if WORKSHOP_USE_REPOSITORY_SOURCES
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        [MicroBundleDependencyRequest.Pinned(
            RaWWarWorldCapabilityBundle.BundleId,
            RaWWarWorldCapabilityBundle.Version,
            RaWWarWorldCapabilityBundle.Configuration)];
#else
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];
#endif

    public void Load(IMicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
#if WORKSHOP_USE_REPOSITORY_SOURCES
        if (!ProviderPrepared || context.RuntimeId != RuntimeId)
            throw new InvalidOperationException("The raWWar Experience cannot load before its authorized world capability is prepared.");
        Loaded = true;
#endif
    }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }
}
