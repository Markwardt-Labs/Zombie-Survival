namespace Markwardt.ZombieSurvival;

/// <summary>Whether a waiting survivor is known to the players, and for how long every player has been far from them.</summary>
/// <param name="Active">Whether a player has seen the survivor and not lost them since.</param>
/// <param name="LostSeconds">The seconds every player has been beyond <see cref="SurvivorDefenseRules.LoseDistance"/>.</param>
public readonly record struct SurvivorDiscovery(bool Active, float LostSeconds);
