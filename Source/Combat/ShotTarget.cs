namespace Markwardt.ZombieSurvival;

/// <summary>Something a shot may hit, placed relative to the shooter: how far ahead along the facing and how far off the lane.</summary>
/// <param name="Id">The caller's id for the target.</param>
/// <param name="Ahead">Pixels in front of the shooter along the facing; negative is behind.</param>
/// <param name="Off">Pixels between the target and the shooter's lane, positive toward the bottom of the screen.</param>
public readonly record struct ShotTarget(int Id, float Ahead, float Off);
