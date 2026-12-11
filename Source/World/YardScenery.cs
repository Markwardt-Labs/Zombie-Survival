namespace Markwardt.ZombieSurvival;

/// <summary>The ground the scenery of the manor takes: the street lamps of the frontage, the pieces of the yard and the buildings of its upgrades. Widths are at least the painted base (the widest opaque span of the lowest rows) of the sprite, checked by `MoveIntoAuditTests`.</summary>
public static class YardScenery
{
    /// <summary>How far, along the street, the lamp posts of the frontage stand from the manor gate.</summary>
    public static readonly float StreetLampSpacing = 90f;

    /// <summary>The y of the foot of the lamp posts of the frontage.</summary>
    public static readonly float StreetLampY = CityMap.FloorTop + 14f;

    private static readonly int[] treeWidths = [42, 20, 42];

    private static readonly float[] treeCrowns = [116f, 48f, 92f];

    /// <summary>Returns the blocker of a piece of the yard whose sprite stands with its foot at a point, or null when it is walked over (the path).</summary>
    public static Rect2? Blocker(string kind, int variant, Vector2 foot)
        => kind switch
        {
            "fountain" => Colliders.Foot(foot.X, foot.Y, 70f, 14f),
            "statue" => Colliders.Foot(foot.X, foot.Y, 30f, 8f),
            "tree" => Colliders.Foot(foot.X, foot.Y, treeWidths[variant % treeWidths.Length], 8f),
            "lamp" => Colliders.Foot(foot.X, foot.Y, 18f, 6f),
            "hedge" => Colliders.Foot(foot.X, foot.Y, 48f, 8f),
            _ => null,
        };

    /// <summary>Returns what the sprite of a piece of the yard covers on screen, or null for the path. The empty rim of a tree crown is left out.</summary>
    public static Rect2? Picture(string kind, int variant, Vector2 foot)
        => kind switch
        {
            "fountain" => Stood(foot, 72f, 64f),
            "statue" => Stood(foot, 32f, 74f),
            "tree" => Stood(foot, treeCrowns[variant % treeCrowns.Length], 156f),
            "lamp" => Stood(foot, 20f, 96f),
            "hedge" => Stood(foot, 48f, 34f),
            _ => null,
        };

    private static Rect2 Stood(Vector2 foot, float width, float height)
        => new(foot.X - (width / 2f), foot.Y - height, width, height);

    /// <summary>Returns the feet of the two lamp posts either side of the manor gate on the street.</summary>
    public static Vector2[] StreetLamps(float gateX)
        => [new(gateX - StreetLampSpacing, StreetLampY), new(gateX + StreetLampSpacing, StreetLampY)];

    /// <summary>Returns where the sprite of the watchtower upgrade stands in the yard.</summary>
    public static Vector2 Tower(float yardWidth, ManorGrounds manor)
        => new(yardWidth - 120f, manor.HouseBaseY + 90f);

    /// <summary>Returns where the sprite of the workshop upgrade stands in the yard.</summary>
    public static Vector2 Workshop(ManorGrounds manor)
        => new(205f, manor.HouseBaseY + 110f);

    /// <summary>Returns where the sprite of the garden upgrade stands in the yard.</summary>
    public static Vector2 Garden(float yardWidth, ManorGrounds manor)
        => new(yardWidth - 225f, manor.HouseBaseY + 240f);

    /// <summary>Returns where the braziers of the yard stand.</summary>
    public static Vector2[] Braziers(ManorGrounds manor)
        =>
        [
            new(manor.HouseX - 150f, manor.HouseBaseY + 70f),
            new(manor.HouseX + 150f, manor.HouseBaseY + 70f),
            new(manor.YardGateX - 70f, manor.FenceY - 130f),
            new(manor.YardGateX + 70f, manor.FenceY - 130f),
        ];

    /// <summary>Returns the blockers of the yard upgrades that are built, so the buildings they draw are solid exactly while they show.</summary>
    public static List<Rect2> UpgradeBlockers(ManorGrounds manor, float yardWidth, IReadOnlyCollection<ManorUpgrade> upgrades)
    {
        List<Rect2> rects = [];
        if (upgrades.Contains(ManorUpgrade.Watchtower))
        {
            Vector2 tower = Tower(yardWidth, manor);
            rects.Add(Colliders.Foot(tower.X, tower.Y, 48f, 8f));
        }

        if (upgrades.Contains(ManorUpgrade.Workshop))
        {
            Vector2 workshop = Workshop(manor);
            rects.Add(Colliders.Foot(workshop.X, workshop.Y, 116f, 8f));
        }

        if (upgrades.Contains(ManorUpgrade.Garden))
        {
            Vector2 garden = Garden(yardWidth, manor);
            rects.Add(Colliders.Foot(garden.X, garden.Y, 128f, 8f));
        }

        if (upgrades.Contains(ManorUpgrade.Braziers))
        {
            rects.AddRange(Braziers(manor).Select(b => Colliders.Foot(b.X, b.Y, 14f, 6f)));
        }

        return rects;
    }
}
