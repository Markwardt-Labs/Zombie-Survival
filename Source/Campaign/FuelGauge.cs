namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a car shows of its fuel: a dash gauge in four stages, a spare can in the bed and a coughing exhaust when the tank runs low. The stage and the spare can ride in unused bits of the tells word, so peers draw the same car.</summary>
public static class FuelGauge
{
    /// <summary>The highest gauge stage: a full tank.</summary>
    public static readonly int MaxStage = 3;

    /// <summary>The first wire bit of the two bit gauge stage.</summary>
    public static readonly int StageShift = 29;

    /// <summary>The wire bit that says a spare fuel can rides in the bed.</summary>
    public static readonly uint SpareBit = 1u << 27;

    /// <summary>Every wire bit the gauge uses.</summary>
    public static readonly uint WireBits = (3u << StageShift) | SpareBit;

    private static readonly bool[] cough = [true, true, false, false, false, true, false, false, false];

    /// <summary>Returns the gauge stage for the seconds of fuel left in the tank: 0 is the empty mark, 1 the red zone, 2 about half and 3 a full tank.</summary>
    public static int Stage(float fuelLeft)
        => fuelLeft <= 0f ? 0 : Math.Clamp((int)MathF.Ceiling(fuelLeft / VehicleRules.FuelSeconds * MaxStage), 1, MaxStage);

    /// <summary>Returns the seconds of fuel taken to be in a tank the host only knows the gauge stage of, which reads back as that stage.</summary>
    public static float Seconds(int stage)
        => Math.Clamp(stage, 0, MaxStage) * VehicleRules.FuelSeconds / MaxStage;

    /// <summary>Returns whether a car with this gauge stage and spare can coughs: the tank is in the red or empty and nothing waits in the bed.</summary>
    public static bool Sputters(int stage, bool spare)
        => stage <= 1 && !spare;

    /// <summary>Returns whether the exhaust of a coughing car gives a puff on the given 200 ms tick: two quick coughs, a gap, one more and a long gap.</summary>
    public static bool CoughAt(long tick)
        => cough[(int)(((tick % cough.Length) + cough.Length) % cough.Length)];

    /// <summary>Returns whether a driver has nothing left to burn: an empty tank and no spare can, so there is no car under them.</summary>
    public static bool Dry(int stage, bool spare)
        => stage <= 0 && !spare;

    /// <summary>Returns the ride to draw under a driver: none when they are dry on a ride that burns fuel, so every machine sees them walk.</summary>
    public static RideKind Shown(RideKind ride, int stage, bool spare)
        => VehicleRules.BurnsFuel(ride) && Dry(stage, spare) ? RideKind.None : ride;

    /// <summary>Packs the gauge into the bits of the tells word. The stage is stored as the amount missing, so a full tank is zero and an empty one is still told apart from it.</summary>
    public static uint ToWire(int stage, bool spare)
        => ((uint)(MaxStage - Math.Clamp(stage, 0, MaxStage)) << StageShift) | (spare ? SpareBit : 0u);

    /// <summary>Returns the gauge stage of a tells word; a word without gauge bits reads as a full tank.</summary>
    public static int StageOf(uint wire)
        => MaxStage - (int)((wire >> StageShift) & 3u);

    /// <summary>Returns whether a tells word carries a spare can.</summary>
    public static bool SpareOf(uint wire)
        => (wire & SpareBit) != 0u;
}
