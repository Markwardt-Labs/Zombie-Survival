namespace Markwardt.ZombieSurvival;

/// <summary>A building a map fragment might point at: how many containers in it are still unsearched and how far it is from the reader.</summary>
public readonly record struct MapCandidate(int Building, int Unsearched, float Distance);
