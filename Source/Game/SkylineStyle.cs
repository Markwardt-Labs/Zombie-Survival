namespace Markwardt.ZombieSurvival;

/// <summary>What the skyline behind a street is made of, by district: low houses in the Suburbs, mid-rise in Midtown, towers Downtown, hospital blocks in the Medical District, hangars and water towers in the Military Reserve, smokestacks and cranes in the Industrial Zone, dock cranes and ship masts on the Waterfront and spires and domes in Old Town. Pure data.</summary>
public static class SkylineStyle
{
    private static readonly float[][] weights =
    [
        // Slab, Setback, Deco, Tank, Mast, Billboard, Ruin, Factory, Clock, House, Spire, Crane, Masts, Hangar, Hospital, Dome, Stack
        [0.3f, 0, 0, 0.6f, 0.3f, 0.3f, 0, 0, 0.4f, 6f, 0.6f, 0, 0, 0, 0, 0, 0],
        [3f, 2f, 1f, 1f, 1f, 1f, 0.2f, 0, 0.5f, 0.4f, 0, 0, 0, 0, 0, 0, 0],
        [3f, 2.5f, 2f, 0.6f, 1.2f, 1f, 0.6f, 0, 0.5f, 0, 0, 0, 0, 0, 0, 0, 0],
        [2f, 1f, 0, 0.6f, 0.6f, 0.3f, 0, 0, 0, 0, 0, 0, 0, 0, 2.5f, 0.3f, 0],
        [1f, 0, 0, 1.6f, 1.6f, 0, 0.4f, 0, 0, 0, 0, 0, 0, 2.5f, 0, 0, 0],
        [1f, 0, 0, 1f, 0, 0, 0.5f, 2.5f, 0, 0, 0, 1.2f, 0, 0, 0, 0, 3f],
        [1f, 0, 0, 0.8f, 0, 0.4f, 0, 0.6f, 0, 0, 0, 3f, 3f, 0, 0, 0, 0],
        [0.6f, 0, 0, 0, 0, 0, 1f, 0, 1.5f, 3f, 2.5f, 0, 0, 0, 0, 1.5f, 0],
    ];

    /// <summary>Returns the weight of every <see cref="TowerKind"/> in a district, in enum order.</summary>
    public static float[] Weights(District district)
        => weights[(int)district];

    /// <summary>Returns how tall the towers of a district stand compared to the Downtown ones.</summary>
    public static float HeightScale(District district)
        => district switch
        {
            District.Suburbs => 0.6f,
            District.Military => 0.75f,
            District.OldTown => 0.85f,
            _ => 1f,
        };

    /// <summary>Returns the share of windows, in percent, that are lit at night.</summary>
    public static int LitPercent(District district)
        => district switch
        {
            District.Downtown => 22,
            District.Midtown => 16,
            District.Suburbs => 12,
            District.Medical => 14,
            District.Military => 6,
            District.Industrial => 5,
            District.Waterfront => 8,
            _ => 10,
        };
}
