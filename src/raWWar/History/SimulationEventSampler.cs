namespace TheSingularityWorkshop.raWWar.History;

/// <summary>
/// Stateless deterministic samples keyed to one logical simulation event occurrence.
/// </summary>
/// <remarks>
/// V1 folds the complete SHA-256 event identity into the SquirrelNoise3 seed,
/// then combines a 64-bit sample ordinal across the signed position and seed.
/// The event identity already binds world seed, model version, canonical address,
/// event domain, event ordinal, and domain-defined logical time. This sampler
/// adds only the within-event sample ordinal; it does not define event ordering,
/// probability models, state transitions, or persistence.
/// </remarks>
public static class SimulationEventSampler
{
    private const double UInt32Range = 4_294_967_296d;

    /// <summary>Returns a deterministic unsigned 32-bit sample for one event and sample ordinal.</summary>
    public static uint SampleUInt32V1(SimulationEventId eventId, ulong sampleOrdinal)
    {
        var digest = DecodeIdentity(eventId);
        uint foldedSeed = 0;
        for (var offset = 0; offset < digest.Length; offset += sizeof(uint))
            foldedSeed ^= System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(
                digest.AsSpan(offset, sizeof(uint)));

        var lowOrdinal = unchecked((int)(uint)sampleOrdinal);
        var highOrdinal = (uint)(sampleOrdinal >> 32);
        return TheSingularityWorkshop.raWWar.Spatiotemporal.SquirrelNoise3.Hash(
            lowOrdinal, foldedSeed ^ highOrdinal);
    }

    /// <summary>Maps the V1 UInt32 sample to the half-open interval [0, 1).</summary>
    public static double SampleUnitIntervalV1(SimulationEventId eventId, ulong sampleOrdinal) =>
        SampleUInt32V1(eventId, sampleOrdinal) / UInt32Range;

    private static byte[] DecodeIdentity(SimulationEventId eventId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventId.Value);
        if (eventId.Value.Length != 64)
            throw new ArgumentException(
                "A simulation event identity must contain exactly 64 hexadecimal characters.",
                nameof(eventId));

        try
        {
            return Convert.FromHexString(eventId.Value);
        }
        catch (FormatException exception)
        {
            throw new ArgumentException(
                "A simulation event identity must be valid hexadecimal.",
                nameof(eventId), exception);
        }
    }
}
