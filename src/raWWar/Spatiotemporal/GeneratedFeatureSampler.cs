using System.Buffers.Binary;

namespace TheSingularityWorkshop.raWWar.Spatiotemporal;

/// <summary>
/// Stateless deterministic samples derived from a semantic generated-feature identity.
/// </summary>
/// <remarks>
/// V1 folds the complete 256-bit feature identity into the SquirrelNoise3 seed,
/// then combines the 64-bit sample ordinal across the signed position and seed
/// inputs. The output is a 32-bit deterministic sample; it is not a unique ID,
/// cryptographic value, physical law, or proof of statistical quality.
/// </remarks>
public static class GeneratedFeatureSampler
{
    private const double UInt32Range = 4_294_967_296d;

    /// <summary>
    /// Returns a deterministic unsigned 32-bit sample for one feature and sample ordinal.
    /// </summary>
    /// <remarks>
    /// The feature identity is decoded as 32 bytes and XOR-folded as eight
    /// big-endian UInt32 words. The low sample-ordinal word is interpreted as
    /// the SquirrelNoise3 position; the high word is XORed into the folded seed.
    /// This is an explicit V1 mapping and must not change in place.
    /// </remarks>
    public static uint SampleUInt32V1(GeneratedFeatureId featureId, ulong sampleOrdinal)
    {
        var digest = DecodeIdentity(featureId);
        uint foldedSeed = 0;
        for (var offset = 0; offset < digest.Length; offset += sizeof(uint))
            foldedSeed ^= BinaryPrimitives.ReadUInt32BigEndian(digest.AsSpan(offset, sizeof(uint)));

        var lowOrdinal = unchecked((int)(uint)sampleOrdinal);
        var highOrdinal = (uint)(sampleOrdinal >> 32);
        return SquirrelNoise3.Hash(lowOrdinal, foldedSeed ^ highOrdinal);
    }

    /// <summary>
    /// Returns the V1 sample mapped to the half-open interval [0, 1).
    /// </summary>
    /// <remarks>The mapping is the exact UInt32 value divided by 2^32.</remarks>
    public static double SampleUnitIntervalV1(GeneratedFeatureId featureId, ulong sampleOrdinal) =>
        SampleUInt32V1(featureId, sampleOrdinal) / UInt32Range;

    private static byte[] DecodeIdentity(GeneratedFeatureId featureId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(featureId.Value);
        if (featureId.Value.Length != 64)
            throw new ArgumentException("A generated feature identity must contain exactly 64 hexadecimal characters.", nameof(featureId));

        try
        {
            return Convert.FromHexString(featureId.Value);
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("A generated feature identity must be valid hexadecimal.", nameof(featureId), exception);
        }
    }
}
