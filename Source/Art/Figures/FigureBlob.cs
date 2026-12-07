namespace Markwardt.ZombieSurvival;

/// <summary>A decal on a body part, in part local coordinates (along the part and across it).</summary>
internal readonly record struct FigureBlob(float T, float W, float R, int Kind);
