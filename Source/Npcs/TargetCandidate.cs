namespace Markwardt.ZombieSurvival;

/// <summary>A human a zombie has noticed and could go after.</summary>
/// <param name="Key">The hunt key (<see cref="NpcKeys"/>).</param>
/// <param name="Distance">How far away, with the vertical distance stretched and a bias for loud players.</param>
/// <param name="InReach">Whether the zombie can hit them without moving.</param>
/// <param name="Hunters">How many other zombies already go after them.</param>
public readonly record struct TargetCandidate(int Key, float Distance, bool InReach, int Hunters);
