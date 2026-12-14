# UML — `HierarchicalSpatialAddress.cs`

**Source:** [`HierarchicalSpatialAddress.cs`](../../src/raWWar/Spatiotemporal/HierarchicalSpatialAddress.cs)

## Responsibility

Models a top-level `GalaxyCellAddress` followed by zero or more subdivision coordinates in a 10×10×10 child grid. It represents hierarchy and in-process value equality, not a globally unique flattened cell ordinal or canonical wire format.

## Class diagram

```mermaid
classDiagram
    class ChildCellCoordinate {
      <<record struct>>
      +int X
      +int Y
      +int Z
      +ToString() string
    }
    class HierarchicalSpatialAddress {
      +GalaxyCellAddress Root
      +int Depth
      +IReadOnlyList~ChildCellCoordinate~ Children
      +HierarchicalSpatialAddress Parent
      +AtDepth(depth) HierarchicalSpatialAddress
      +IsAncestorOf(other) bool
      +Contains(other) bool
      +At(root) HierarchicalSpatialAddress
      +Child(x,y,z) HierarchicalSpatialAddress
      +Equals(other) bool
      +GetHashCode() int
      +ToString() string
    }
    HierarchicalSpatialAddress *-- "0..*" ChildCellCoordinate
    HierarchicalSpatialAddress --> GalaxyCellAddress : root
```

## Observed behavior

- Each child coordinate validates each axis against the dimension constants on `GalaxyCellAddress`.
- `At(root)` creates a depth-zero address; `Child(x,y,z)` returns a new address and does not mutate the parent.
- `Parent` returns the immediate prefix or `null` at the root; `AtDepth(n)` returns a root-to-leaf prefix and rejects depths outside the current path.
- `IsAncestorOf(other)` is strict (self is not an ancestor); `Contains(other)` is inclusive (self and descendants).
- The child sequence is exposed through a read-only wrapper around the private array.
- Equality compares root, depth, and ordered child coordinates.
- `GetHashCode()` is process-local hash behavior only; the source explicitly warns not to use it as persistent or cross-process identity.
- `ToString()` is diagnostic display, not canonical serialization.

## Open contract boundary

The wire encoding, byte order, canonical address serialization, stable hashing, and physical-coordinate mapping are separate concerns and are not defined by this type. Parent/child traversal is now implemented and covered by executable positive and negative contract checks; no Physics surface-cell or voxel mapping is implied.
