namespace Markwardt.ZombieSurvival;

/// <summary>One puff of a painted chimney plume: its center, radius and how far up the plume it is, from 0 to 1.</summary>
internal readonly record struct SmokePuff(int X, int Y, int Radius, float Age);
