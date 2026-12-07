namespace Markwardt.ZombieSurvival;

/// <summary>A gap in a partition wall between two rooms of a floor that anyone can walk through. There is no door and no zone change.</summary>
public sealed record Doorway(float X, float Y, float HalfWidth);
