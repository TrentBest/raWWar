#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Runtime.CompilerServices;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Compile-and-start guard for the source-only portable Repository → FSM_COS contracts.
/// This is deliberately not an end-to-end composition claim.
/// </summary>
internal static class PortableSourceIntegrationContract
{
    [ModuleInitializer]
    internal static void Verify()
    {
        if (typeof(IPortableFsmCos).GetMethod("ExecutePortable") is null ||
            typeof(IPortableFsmCos).GetMethod("ExecutePortableWithConsumerScopedProviderResolver") is null)
        {
            throw new InvalidOperationException(
                "The pinned FSM_COS source does not expose the expected portable composition contracts.");
        }

        if (typeof(RestPortableMicroBundleCatalog).GetMethod("PreloadClosureAsync") is null ||
            typeof(RestPortableMicroBundleCatalog).GetProperty("Bindings") is null)
        {
            throw new InvalidOperationException(
                "The pinned MicroBundleRepository source does not expose the expected portable preload/catalog contracts.");
        }
    }
}
#endif
