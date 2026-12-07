namespace Markwardt.ZombieSurvival;

/// <summary>What one shot does to one target.</summary>
/// <param name="Id">The id of the target given in the <see cref="ShotTarget"/>.</param>
/// <param name="Damage">The total damage dealt after falloff.</param>
/// <param name="Pellets">How many pellets or bullets landed.</param>
/// <param name="Ahead">How far ahead of the shooter the target stands.</param>
public readonly record struct ShotHit(int Id, float Damage, int Pellets, float Ahead);
