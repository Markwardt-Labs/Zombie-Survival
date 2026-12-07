namespace Markwardt.ZombieSurvival;

/// <summary>What a trap does to a zombie that sets it off.</summary>
public readonly record struct TrapEffect(float Damage, float RootSeconds, bool Breaks);
