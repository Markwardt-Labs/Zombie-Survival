namespace Markwardt.ZombieSurvival;

/// <summary>One mark on a room floor.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Area">The rectangle it fills, in room coordinates.</param>
/// <param name="Seed">The seed of its shape.</param>
public readonly record struct RoomFloorMark(RoomFloorMarkKind Kind, Rect2 Area, int Seed);
