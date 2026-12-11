namespace Markwardt.ZombieSurvival;

/// <summary>A fishing line as everyone sees it.</summary>
/// <param name="Phase">What the line is doing.</param>
/// <param name="Look">What is on the hook, once it is struck.</param>
/// <param name="Size">The size class of what is on the hook, 0 to 2.</param>
/// <param name="Offset">Where the end of the line is, from where it was cast.</param>
/// <param name="Strain">The strain on the line, 0 to 1.</param>
public readonly record struct FishLine(FishPhase Phase, CatchLook Look, int Size, Vector2 Offset, float Strain);
