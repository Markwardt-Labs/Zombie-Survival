namespace Markwardt.ZombieSurvival;

/// <summary>What the far sky of a district holds beyond its towers: the shape of the horizon, how many smoke columns rise from burning blocks and which cloud forms drift. Pure data, so the painters and the tests read the same plan.</summary>
public static class SkyDetail
{
    /// <summary>The kinds of horizon behind the skyline ranks.</summary>
    public enum Horizon
    {
        /// <summary>Rolling wooded hills.</summary>
        Hills,

        /// <summary>A faint cluster of very distant narrow towers.</summary>
        FarCity,

        /// <summary>A jagged ridge with a mast.</summary>
        Ridge,

        /// <summary>A flat sprawl of low sheds and thin stacks.</summary>
        Sprawl,

        /// <summary>A sea line with sails, an island and a lighthouse.</summary>
        Sea,

        /// <summary>A low hill crowned by walls, towers and a spire.</summary>
        Citadel,
    }

    /// <summary>The cloud forms, in the order of <see cref="CloudWeights"/>.</summary>
    public enum CloudForm
    {
        /// <summary>Long flat streaks.</summary>
        Streak,

        /// <summary>Round topped heaps with a flat base.</summary>
        Cumulus,

        /// <summary>Thin high wisps.</summary>
        Cirrus,

        /// <summary>A wide low bank with a ragged top.</summary>
        Stratus,

        /// <summary>A tall storm tower spreading into a flat anvil.</summary>
        Anvil,
    }

    private static readonly float[][] cloudWeights =
    [
        // Streak, Cumulus, Cirrus, Stratus, Anvil
        [0.5f, 4f, 1f, 0.5f, 0],
        [1.5f, 2f, 1f, 1f, 0],
        [1.5f, 0.5f, 0.5f, 3f, 0.5f],
        [0.5f, 2f, 3f, 0.5f, 0],
        [2f, 0.5f, 2.5f, 1f, 0.5f],
        [0.5f, 0, 0.5f, 3.5f, 2f],
        [0.5f, 1.5f, 0.5f, 3f, 0],
        [1.5f, 3f, 0.5f, 1f, 0],
    ];

    /// <summary>Returns the horizon of a district.</summary>
    public static Horizon HorizonOf(District district)
        => district switch
        {
            District.Suburbs => Horizon.Hills,
            District.Midtown or District.Downtown or District.Medical => Horizon.FarCity,
            District.Military => Horizon.Ridge,
            District.Industrial => Horizon.Sprawl,
            District.Waterfront => Horizon.Sea,
            _ => Horizon.Citadel,
        };

    /// <summary>Returns how many columns of smoke climb from far fires in a district: none in the Medical District, which is kept clean, and most in the Industrial Zone and Downtown.</summary>
    public static int SmokeColumns(District district)
        => district switch
        {
            District.Industrial => 3,
            District.Downtown => 2,
            District.Medical => 0,
            _ => 1,
        };

    /// <summary>Returns how many flocks of small birds cross the day sky of a district: many over the water and the quiet old streets and suburbs, few over factories and the base.</summary>
    public static int BirdFlocks(District district)
        => district switch
        {
            District.Waterfront => 4,
            District.Suburbs or District.OldTown => 3,
            District.Midtown => 2,
            _ => 1,
        };

    /// <summary>Returns the share of the day birds fly in a phase of the sky: all of the day, a little at dawn and dusk and none at night.</summary>
    public static float BirdLight(SkyPhase phase)
        => phase switch
        {
            SkyPhase.Day => 1f,
            SkyPhase.Dawn or SkyPhase.Dusk => 0.3f,
            _ => 0f,
        };

    /// <summary>Returns the weights of every <see cref="CloudForm"/> in a district, in enum order.</summary>
    public static float[] CloudWeights(District district)
        => cloudWeights[(int)district];

    /// <summary>Returns how much darker the shade of the clouds of a district is than the clear sky makes it: smog under the Industrial Zone and Downtown.</summary>
    public static float Smog(District district)
        => district switch
        {
            District.Industrial => 0.3f,
            District.Downtown => 0.15f,
            District.Midtown => 0.1f,
            _ => 0f,
        };

    /// <summary>Returns the row where the far horizon of a district stands, which is set so it shows above the lowest roofs of the nearest skyline rank.</summary>
    public static int HorizonTop(District district)
        => district switch
        {
            District.Suburbs => 44,
            District.Military => 36,
            District.OldTown => 44,
            District.Industrial => 50,
            District.Waterfront => 48,
            District.Medical => 30,
            _ => 28,
        };
}
