namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    private static readonly ConcurrentDictionary<AmbientLoopKind, SpriteFoot> feet = [];

    /// <summary>How far along the roof, in pixels, a roof sprite may slide from its wanted spot to find a level stretch to stand on.</summary>
    public static readonly int RoofReach = 36;

    /// <summary>The loops that stand on a roof: a flag, a vent, a fan, a windsock, chimney smoke, a radar dish, a gas flare, roof steam, a weathervane, a roof beacon and a stack plume.</summary>
    public static bool StandsOnRoof(AmbientLoopKind kind)
        => kind is AmbientLoopKind.Flag or AmbientLoopKind.Vent or AmbientLoopKind.SpinFan or AmbientLoopKind.Windsock or AmbientLoopKind.ChimneySmoke or AmbientLoopKind.RadarSweep or AmbientLoopKind.GasFlare or AmbientLoopKind.RoofSteam or AmbientLoopKind.Weathervane or AmbientLoopKind.RoofBeacon or AmbientLoopKind.StackPlume;

    /// <summary>Returns where a loop touches the ground in its sprite, measured from its painted frames.</summary>
    public static SpriteFoot Foot(AmbientLoopKind kind)
        => feet.GetOrAdd(kind, k => SpriteFoot.Of([.. Enumerable.Range(0, Frames(k)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(k, f)))]));

    /// <summary>Puts a roof loop on the measured roof line of a building: its feet go on the nearest level stretch of roof to the wanted x and its feet row on the roof row. Returns false (the loop is not planned) when the building's roof has no level stretch near enough for its feet, or its roof line is unknown.</summary>
    public static bool OnRoof(BuildingInfo building, AmbientLoopKind kind, float wantedX, bool flip, out Vector2 position)
    {
        position = default;
        if (building.RoofProfile is not { } roof)
        {
            return false;
        }

        SpriteFoot foot = Foot(kind);
        (int first, int last) = foot.Facing(flip);
        int wanted = (int)MathF.Round(wantedX - building.PictureLeft);
        if (!roof.Find(wanted, first - 1, last + 1, RoofReach, out int left, out int row))
        {
            return false;
        }

        position = new Vector2(MathF.Round(building.PictureLeft + left), CityMap.BaseY - roof.Height + row - foot.FeetRow);
        return true;
    }

    private static void AddRoof(List<AmbientLoop> loops, BuildingInfo building, AmbientLoopKind kind, float wantedX, int seed, bool flip)
    {
        if (OnRoof(building, kind, wantedX, flip, out Vector2 position))
        {
            loops.Add(new AmbientLoop(kind, position, seed, flip, 0));
        }
    }
}
