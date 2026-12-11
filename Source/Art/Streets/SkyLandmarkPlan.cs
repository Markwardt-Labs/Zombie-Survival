namespace Markwardt.ZombieSurvival;

/// <summary>The far shapes a skyline is told apart by.</summary>
public enum SkyLandmarkKind
{
    WaterTower,
    RadioMast,
    Windmill,
    BrokenTower,
    Cathedral,
    SpireTower,
    Chimney,
    RadarDome,
    CoolingTowers,
    Gantry,
    Lighthouse,
}

/// <summary>One far shape on a skyline.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="X">Where its middle stands in the layer.</param>
/// <param name="Flip">Whether it is mirrored.</param>
public readonly record struct SkyLandmark(SkyLandmarkKind Kind, float X, bool Flip);

/// <summary>The pure plan of the far shapes of a district's skyline. The painted ranks repeat every 640 px; these repeat only every <see cref="Period"/>, so the same view does not come round with every screen. The same for every player.</summary>
public static class SkyLandmarkPlan
{
    /// <summary>The distance in the layer between two shapes.</summary>
    public static readonly int Spacing = 430;

    /// <summary>The number of places before the shapes come round again.</summary>
    public static readonly int Slots = 7;

    /// <summary>The length of the layer after which the shapes repeat.</summary>
    public static readonly int Period = 7 * 430;

    /// <summary>Returns how far the shapes of a district are raised so their heads clear its roofs: the tall districts need more.</summary>
    public static int Lift(District district)
        => district switch
        {
            District.Downtown or District.Midtown => 18,
            District.Medical => 12,
            _ => 0,
        };

    /// <summary>Returns the kinds a district has.</summary>
    public static IReadOnlyList<SkyLandmarkKind> KindsOf(District district)
        => district switch
        {
            District.Suburbs => [SkyLandmarkKind.WaterTower, SkyLandmarkKind.RadioMast, SkyLandmarkKind.Windmill],
            District.Midtown => [SkyLandmarkKind.BrokenTower, SkyLandmarkKind.Cathedral, SkyLandmarkKind.RadioMast, SkyLandmarkKind.WaterTower],
            District.Downtown => [SkyLandmarkKind.BrokenTower, SkyLandmarkKind.SpireTower, SkyLandmarkKind.RadioMast],
            District.Medical => [SkyLandmarkKind.SpireTower, SkyLandmarkKind.WaterTower, SkyLandmarkKind.Chimney],
            District.Military => [SkyLandmarkKind.RadarDome, SkyLandmarkKind.RadioMast, SkyLandmarkKind.WaterTower],
            District.Industrial => [SkyLandmarkKind.CoolingTowers, SkyLandmarkKind.Chimney, SkyLandmarkKind.Gantry],
            District.Waterfront => [SkyLandmarkKind.Gantry, SkyLandmarkKind.Lighthouse, SkyLandmarkKind.Chimney],
            _ => [SkyLandmarkKind.Cathedral, SkyLandmarkKind.Windmill, SkyLandmarkKind.SpireTower],
        };

    /// <summary>Returns the shapes of a district whose places lie between two x of the layer, left to right.</summary>
    public static IReadOnlyList<SkyLandmark> Between(District district, float left, float right)
    {
        IReadOnlyList<SkyLandmarkKind> kinds = KindsOf(district);
        List<SkyLandmark> landmarks = [];
        for (int place = (int)MathF.Floor(left / Spacing); place * Spacing <= right; place++)
        {
            int slot = ((place % Slots) + Slots) % Slots;
            SeededRandom random = SeededRandom.From((int)district, 9818, slot);

            // Each slot takes the next kind, so two beside each other differ where the district has more than one.
            SkyLandmarkKind kind = kinds[slot % kinds.Count];
            landmarks.Add(new SkyLandmark(kind, (place * Spacing) + random.Int(40, Spacing - 130), random.Chance(0.5f)));
        }

        return landmarks;
    }
}
