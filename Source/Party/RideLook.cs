namespace Markwardt.ZombieSurvival;

/// <summary>How one handcar, boat or car looks now. Every part follows from state all machines share, so each draws the same.</summary>
/// <param name="Paint">Which paint it wears, by who drives it.</param>
/// <param name="Wear">From zero, kept up, to two, patched and rusty, as the days pass.</param>
/// <param name="Mud">Zero when clean, one when splashed by wet roads, two with snow lying on it.</param>
/// <param name="Load">From zero, empty, to three, packed, as more sources are connected.</param>
public readonly record struct RideLook(int Paint, int Wear, int Mud, int Load);

/// <summary>The pure rules that pick the look of a ride.</summary>
public static class RideLookRules
{
    /// <summary>The paints each kind of ride comes in.</summary>
    public static int Paints(RideKind ride)
        => ride == RideKind.Car ? 5 : 3;

    /// <summary>Returns the look of a ride. The first owner, the host or a lone player, keeps the first paint.</summary>
    public static RideLook For(RideKind ride, int owner, int day, bool wet, bool snow, int sources)
    {
        int paint = (int)((uint)(owner - 1) % (uint)Paints(ride));
        int wear = day >= 20 ? 2 : day >= 8 ? 1 : 0;
        int mud = snow ? 2 : wet ? 1 : 0;
        int load = sources >= 8 ? 3 : sources >= 4 ? 2 : sources >= 1 ? 1 : 0;
        return new RideLook(paint, wear, mud, load);
    }

    /// <summary>The looks of a car parked at home: bare or upgraded, with or without spare fuel, and every wear, mud and load.</summary>
    public static int ParkedCarStages { get; } = 4 * 3 * 3 * 4;

    /// <summary>The looks of a boat or handcar waiting at home: every wear and load.</summary>
    public static int ParkedCraftStages { get; } = 3 * 4;

    /// <summary>Packs how a parked car looks into the stage of its base prop.</summary>
    public static int ParkedCar(bool upgraded, bool fueled, RideLook look)
        => (upgraded ? 1 : 0) + (fueled ? 2 : 0) + (4 * (look.Wear + (3 * (look.Mud + (3 * look.Load)))));

    /// <summary>Reads the look of a parked car back from a stage; it wears the paint of the first driver.</summary>
    public static RideLook CarOf(int stage)
        => new(0, stage / 4 % 3, stage / 12 % 3, stage / 36 % 4);

    /// <summary>Packs how a parked boat or handcar looks into the stage of its base prop.</summary>
    public static int ParkedCraft(RideLook look)
        => look.Wear + (3 * look.Load);

    /// <summary>Reads the look of a parked boat or handcar back from a stage.</summary>
    public static RideLook CraftOf(int stage)
        => new(0, stage % 3, 0, stage / 3 % 4);
}
