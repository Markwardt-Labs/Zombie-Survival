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
}
