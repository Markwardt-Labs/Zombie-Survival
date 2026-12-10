namespace Markwardt.ZombieSurvival;

/// <summary>One kind of set piece set into or hung on a tunnel wall. <see cref="Bottom"/> is how far above the walking floor its lower edge sits.</summary>
public sealed record TunnelWallDef(string Id, AccessType Access, int Width, int Height, int Bottom, TunnelWallBand Band);
