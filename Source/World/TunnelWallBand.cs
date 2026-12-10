namespace Markwardt.ZombieSurvival;

/// <summary>The height a wall piece takes up in a bay of a tunnel: up under the ceiling, across the middle of the wall or down to the floor. A bay holds at most one piece of each, so pieces never cover one another.</summary>
public enum TunnelWallBand
{
    High,
    Middle,
    Low,

    /// <summary>A tall piece that takes the whole bay.</summary>
    Full,
}
