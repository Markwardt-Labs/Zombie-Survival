namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of water a survivor can walk up to and drink from. Each one is a piece the city already places.</summary>
public enum WaterSourceKind
{
    /// <summary>A kitchen or bathroom tap: what is left in the pipes.</summary>
    Tap,

    /// <summary>An office water cooler with a jug that visibly empties.</summary>
    Cooler,

    /// <summary>A fire hydrant with water standing in the main.</summary>
    Hydrant,

    /// <summary>A public drinking fountain.</summary>
    Fountain,

    /// <summary>The basin of an ornamental fountain: standing rain water.</summary>
    Pool,

    /// <summary>A stone water trough for animals.</summary>
    Trough,

    /// <summary>A well, deep and clean.</summary>
    Well,
}
