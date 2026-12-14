using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace TheSingularityWorkshop.raWWar.Spatiotemporal;

/// <summary>
/// Stable semantic identity for one seed-generated world feature.
/// </summary>
/// <remarks>
/// V1 hashes an explicit binary encoding of the world seed, generator version,
/// canonical hierarchical spatial-address V1 bytes, feature domain, and feature
/// ordinal. The identifier is independent of discovery order, generation request
/// order, random-call order, camera state, and physical or presentation topology.
/// It is not a random value, physical coordinate, or cryptographic authenticator.
/// </remarks>
public readonly record struct GeneratedFeatureId(string Value)
{
    public const byte CurrentVersion = 1;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    /// <summary>Creates the stable SHA-256 V1 identity for a generated feature.</summary>
    public static GeneratedFeatureId CreateV1(
        ulong worldSeed,
        string generatorVersion,
        HierarchicalSpatialAddress canonicalSpatialAddress,
        string featureDomain,
        ulong featureOrdinal)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(generatorVersion);
        ArgumentNullException.ThrowIfNull(canonicalSpatialAddress);
        ArgumentException.ThrowIfNullOrWhiteSpace(featureDomain);

        var addressBytes = HierarchicalSpatialAddressCodec.EncodeV1(canonicalSpatialAddress);
        using var stream = new MemoryStream();
        stream.Write("RWFI"u8);
        stream.WriteByte(CurrentVersion);
        WriteUInt64(stream, worldSeed);
        WriteUtf8(stream, generatorVersion);
        WriteBytes(stream, addressBytes);
        WriteUtf8(stream, featureDomain);
        WriteUInt64(stream, featureOrdinal);

        return new GeneratedFeatureId(Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    private static void WriteUtf8(Stream stream, string value) =>
        WriteBytes(stream, StrictUtf8.GetBytes(value));

    private static void WriteBytes(Stream stream, ReadOnlySpan<byte> value)
    {
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(length, checked((uint)value.Length));
        stream.Write(length);
        stream.Write(value);
    }

    private static void WriteUInt64(Stream stream, ulong value)
    {
        Span<byte> bytes = stackalloc byte[8];
        BinaryPrimitives.WriteUInt64BigEndian(bytes, value);
        stream.Write(bytes);
    }
}
