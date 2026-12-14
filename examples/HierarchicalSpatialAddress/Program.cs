using TheSingularityWorkshop.raWWar.Spatiotemporal;

// One root galaxy cell, then two nested 10x10x10 child coordinates.
var root = HierarchicalSpatialAddress.At(GalaxyCellAddress.FromOrdinal(42));
var region = root.Child(3, 4, 5);
var localCell = region.Child(9, 0, 1);

Console.WriteLine($"Root:      {root}");
Console.WriteLine($"Region:    {region}");
Console.WriteLine($"Local cell:{localCell}");
Console.WriteLine($"Depth:     {localCell.Depth}");
Console.WriteLine($"Parent:    {localCell.Parent}");

if (localCell.Parent is not { } parent || !parent.Equals(region))
    return Fail("Immediate parent lookup failed.");

if (!localCell.AtDepth(0).Equals(root)
    || !localCell.AtDepth(1).Equals(region)
    || !localCell.AtDepth(localCell.Depth).Equals(localCell))
    return Fail("Root-to-leaf prefix selection failed.");

if (!root.IsAncestorOf(localCell)
    || !region.IsAncestorOf(localCell)
    || localCell.IsAncestorOf(region)
    || localCell.IsAncestorOf(localCell))
    return Fail("Strict ancestor semantics failed.");

if (!root.Contains(localCell)
    || !region.Contains(localCell)
    || !localCell.Contains(localCell)
    || localCell.Contains(region))
    return Fail("Inclusive containment semantics failed.");

var sibling = region.Child(9, 0, 2);
if (localCell.IsAncestorOf(sibling)
    || localCell.Contains(sibling)
    || sibling.Contains(localCell))
    return Fail("Sibling addresses must remain separate.");

var encoded = HierarchicalSpatialAddressCodec.EncodeV1(localCell);
var decoded = HierarchicalSpatialAddressCodec.Decode(encoded);
var stableDigest = HierarchicalSpatialAddressHasher.ComputeV1(localCell);

if (!decoded.Equals(localCell)
    || !HierarchicalSpatialAddressHasher.ComputeV1(decoded).SequenceEqual(stableDigest))
    return Fail("Canonical V1 round-trip or stable digest check failed.");

Console.WriteLine($"Canonical V1 bytes: {Convert.ToHexString(encoded)}");
Console.WriteLine($"SHA-256 V1:         {Convert.ToHexString(stableDigest)}");

var featureId = GeneratedFeatureId.CreateV1(123, "v1", localCell, "star.system", 7);
if (featureId.Value != "3EE368ECA9D603996F33DACCB9F206278EF569BAE5747ED55FB3D91EBE071730")
    return Fail("Generated feature identity V1 reference vector failed.");
Console.WriteLine($"Feature identity V1: {featureId.Value}");

var firstSample = GeneratedFeatureSampler.SampleUInt32V1(featureId, 0);
var nextSample = GeneratedFeatureSampler.SampleUInt32V1(featureId, 1);
var unitSample = GeneratedFeatureSampler.SampleUnitIntervalV1(featureId, 0);
if (firstSample != 0x439A60E4 || nextSample != 0xF4B00FDA
    || unitSample < 0d || unitSample >= 1d)
    return Fail("Generated feature sampler V1 reference vectors failed.");
Console.WriteLine($"Feature sample V1 [0]: 0x{firstSample:X8}");
Console.WriteLine($"Feature sample V1 [1]: 0x{nextSample:X8}");
Console.WriteLine($"Unit sample V1 [0]:    {unitSample:R}");


// Diagnostic ToString/GetHashCode are not the wire format or cross-process identity.
var malformed = encoded.Concat(new byte[] { 0xFF }).ToArray();
try
{
    _ = HierarchicalSpatialAddressCodec.Decode(malformed);
    return Fail("Expected trailing bytes to be rejected.");
}
catch (FormatException)
{
    Console.WriteLine("Boundary passed: trailing bytes rejected.");
}

try
{
    _ = localCell.AtDepth(localCell.Depth + 1);
    return Fail("Expected an out-of-range depth to be rejected.");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Boundary passed: invalid depth rejected.");
}

try
{
    _ = localCell.Child(10, 0, 0);
    return Fail("Expected child coordinate 10 to be rejected.");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Boundary passed: child coordinates constrained to [0, 9].");
}

Console.WriteLine("Hierarchical spatial-address example passed.");
return 0;

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}
