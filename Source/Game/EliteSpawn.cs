namespace Markwardt.ZombieSurvival;

/// <summary>One elite zombie of the plan: the source it guards, the building it waits in and what it is.</summary>
public sealed record EliteSpawn(SourceKind Source, int Building, ZombieKind Kind, District District);
