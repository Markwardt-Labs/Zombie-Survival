namespace Markwardt.ZombieSurvival;

/// <summary>A thing in the world that makes a small sound now and then.</summary>
/// <param name="Name">The sound.</param>
/// <param name="At">Where the thing is, in zone coordinates.</param>
public readonly record struct PlaceSound(string Name, Vector2 At);
