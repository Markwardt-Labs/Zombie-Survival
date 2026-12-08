namespace Markwardt.ZombieSurvival;

/// <summary>Places the scenery and the searchable pieces of a roof from its seed: air conditioners, vents, tanks and masts, a locker by the stair hut, and now and then a last stand of sandbags or the camp of a survivor. Props are outdoor street props, so a roof shares the colliders, containers, loot and locks of the streets.</summary>
public static class RoofLayout
{
    /// <summary>The y where the walkable roof starts; the parapet and the sky are above it.</summary>
    public static readonly float Top = 112f;

    /// <summary>The width of the parapet along each side, which the floor stops short of.</summary>
    public static readonly float SideMargin = 16f;

    /// <summary>The height of the front parapet strip below the floor.</summary>
    public static readonly float FrontStrip = 36f;

    /// <summary>How far below the foot of the back parapet the walkable roof begins, so a body (half its depth above its foot) never overlaps the wall face.</summary>
    public static readonly float BackGap = 6f;

    /// <summary>Returns the walkable rectangle of a roof of a width and a depth below <see cref="Top"/>: a foot stays <see cref="ZoneInfo.FootInset"/> from the side parapets and <see cref="BackGap"/> from the back one, as in a room.</summary>
    public static Rect2 FloorOf(float width, float depth)
        => new(SideMargin + ZoneInfo.FootInset, Top + BackGap, width - (2f * (SideMargin + ZoneInfo.FootInset)), depth - BackGap);

    /// <summary>The share of roofs that hold a last stand of sandbags and a stash.</summary>
    public static readonly float LastStandChance = 0.15f;

    /// <summary>The share of roofs that hold the camp of a survivor.</summary>
    public static readonly float CampChance = 0.12f;

    private static readonly string[] containerIds = ["roof_ac", "roof_ac", "roof_crate", "roof_locker", "toolbox_st"];

    private static readonly (string Id, float Weight)[] decor =
    [
        ("roof_ac", 3f), ("roof_vent", 3f), ("roof_skylight", 2f), ("roof_water_tank", 1.2f), ("roof_antenna", 1.5f),
        ("roof_dish", 1.2f), ("roof_chimney", 1.5f), ("roof_cables", 2f), ("roof_tarp", 1f), ("planter", 0.8f), ("roof_chair", 0.7f),
    ];

    /// <summary>Fills a roof zone with props and containers. Deterministic for the random it is given.</summary>
    public static void Furnish(ZoneInfo roof, SeededRandom random, RoofAccess access, BuildingType type)
    {
        Rect2 floor = roof.Floor;
        List<Rect2> keep = [];
        foreach (GateInfo gate in roof.Gates)
        {
            keep.Add(gate.Side == GateSide.North
                ? new Rect2(gate.Position - 64f, floor.Position.Y, 128f, 74f)
                : new Rect2(gate.Position - 56f, floor.End.Y - 72f, 112f, 74f));
        }

        float lane = floor.Position.Y + (floor.Size.Y * 0.5f);
        Rect2 band = new(floor.Position.X, lane - 18f, floor.Size.X, 36f);
        Placer placer = new(roof, random, keep, band);
        List<int> candidates = [];
        GateInfo? stairs = roof.Gates.FirstOrDefault(g => g.IsStairs);
        int wanted = random.Int(1, InteriorGenerator.IsLarge(type) ? 5 : 4);
        if (stairs != null && random.Chance(0.6f))
        {
            AddIf(candidates, placer.PlaceNear("roof_locker", stairs.Position + (random.Chance(0.5f) ? 96f : -96f), floor.Position.Y + 62f));
            wanted--;
        }

        for (int i = 0; i < wanted; i++)
        {
            AddIf(candidates, placer.Place(random.Pick(containerIds)));
        }

        if (random.Chance(LastStandChance))
        {
            PlaceCamp(placer, random, candidates, true);
        }
        else if (random.Chance(CampChance))
        {
            PlaceCamp(placer, random, candidates, false);
        }

        int pieces = 3 + (int)(floor.Size.X * floor.Size.Y / 70000f) + random.Int(0, 4);
        for (int i = 0; i < pieces; i++)
        {
            placer.Place(PickDecor(random));
        }

        Register(roof, candidates);
    }

    /// <summary>Returns the use point of a prop, a standable spot beside it that can be walked to, or null.</summary>
    public static Vector2? UsePoint(ZoneInfo roof, StreetProp prop)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        float side = (def.FootWidth / 2f) + 8f;
        Vector2[] spots =
        [
            new(prop.Position.X, prop.Position.Y + 10f),
            new(prop.Position.X, prop.Position.Y - def.FootDepth - (def.Blocks ? 8f : 4f)),
            new(prop.Position.X - side, prop.Position.Y - 2f),
            new(prop.Position.X + side, prop.Position.Y - 2f),
        ];
        foreach (Vector2 spot in spots)
        {
            Vector2 point = new(MathF.Round(spot.X), MathF.Round(spot.Y));
            if (Clear(roof, point))
            {
                return point;
            }
        }

        return null;
    }

    private static string PickDecor(SeededRandom random)
        => decor[random.Weighted(decor.Select(d => d.Weight).ToList())].Id;

    private static void AddIf(List<int> candidates, int? index)
    {
        if (index != null)
        {
            candidates.Add(index.Value);
        }
    }

    private static bool Clear(ZoneInfo roof, Vector2 point)
        => roof.CanStandBody(point, true);

    /// <summary>Lays out a small camp: a bedroll, a stash and a chair, behind a row of sandbags for a last stand.</summary>
    private static void PlaceCamp(Placer placer, SeededRandom random, List<int> candidates, bool sandbags)
    {
        Rect2 floor = placer.Roof.Floor;
        float cx = MathF.Round(random.Range(floor.Position.X + 170f, floor.End.X - 170f));
        float front = random.Chance(0.5f) ? floor.Position.Y + 96f : floor.End.Y - 22f;
        if (!placer.CanPlaceAt("roof_bedroll", new Vector2(cx, front - 18f)))
        {
            return;
        }

        if (sandbags)
        {
            placer.PlaceAt("barricade_sandbags", new Vector2(cx - 34f, front), false);
            placer.PlaceAt("barricade_sandbags", new Vector2(cx + 34f, front), true);
        }

        placer.PlaceAt("roof_bedroll", new Vector2(cx, front - 18f), false);
        AddIf(candidates, placer.PlaceAt("duffel_st", new Vector2(cx + 54f, front - 22f), false));
        if (!sandbags)
        {
            placer.PlaceAt("roof_chair", new Vector2(cx - 56f, front - 12f), false);
            placer.PlaceAt("roof_tarp", new Vector2(cx - 4f, front - 40f), false);
            AddIf(candidates, placer.PlaceAt("toolbox_st", new Vector2(cx + 30f, front - 8f), false));
        }
    }

    /// <summary>Makes the pieces that can be reached searchable. A piece nobody can walk up to stays scenery.</summary>
    private static void Register(ZoneInfo roof, List<int> candidates)
    {
        Vector2 anchor = roof.Gates.Count > 0 ? roof.Standing(roof.Gates[0]) + (roof.Gates[0].Side.Inward * 6f) : roof.Floor.GetCenter();
        NavGrid grid = new(roof);
        int main = grid.Region(anchor);
        foreach (int index in candidates.Distinct().OrderBy(i => roof.StreetProps[i].Position.X))
        {
            StreetProp prop = roof.StreetProps[index];
            StreetContainerDef? def = StreetContainers.Of(prop.Id);
            if (def == null || UsePoint(roof, prop) is not { } use || grid.Region(use) != main)
            {
                continue;
            }

            roof.Containers.Add(new ContainerInfo { Id = roof.Containers.Count, PropIndex = index, Kind = def.Kind, Name = StreetContainers.NameOf(def, prop), UsePoint = use });
        }
    }

    private sealed class Placer(ZoneInfo roof, SeededRandom random, List<Rect2> keep, Rect2 band)
    {
        public ZoneInfo Roof { get; } = roof;

        /// <summary>Places a prop on a random free spot of the roof and returns its index, or null when nothing fit.</summary>
        public int? Place(string id)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            Rect2 floor = Roof.Floor;
            for (int attempt = 0; attempt < 40; attempt++)
            {
                bool back = random.Chance(0.55f);
                float x = MathF.Round(random.Range(floor.Position.X + 30f, floor.End.X - 30f));
                float low = back ? floor.Position.Y + def.FootDepth + 8f : band.End.Y + def.FootDepth + 4f;
                float high = back ? band.Position.Y - 4f : floor.End.Y - 8f;
                if (high <= low)
                {
                    continue;
                }

                float y = MathF.Round(random.Range(low, high));
                if (CanPlaceAt(id, new Vector2(x, y)))
                {
                    return PlaceAt(id, new Vector2(x, y), random.Chance(0.5f));
                }
            }

            return null;
        }

        /// <summary>Places a prop as near an x as it fits, at a foot y, and returns its index, or null.</summary>
        public int? PlaceNear(string id, float x, float y)
        {
            for (float shift = 0f; shift <= 60f; shift += 12f)
            {
                foreach (float candidate in new[] { x + shift, x - shift })
                {
                    Vector2 foot = new(MathF.Round(candidate), MathF.Round(y));
                    if (CanPlaceAt(id, foot))
                    {
                        return PlaceAt(id, foot, false);
                    }
                }
            }

            return null;
        }

        /// <summary>Adds a prop with its foot at a point when it fits there, and returns its index, or null.</summary>
        public int? PlaceAt(string id, Vector2 foot, bool flip)
        {
            if (!CanPlaceAt(id, foot))
            {
                return null;
            }

            StreetPropDef def = StreetPropCatalog.Get(id);
            Roof.StreetProps.Add(new StreetProp { Id = id, Position = foot, Seed = random.Int(1, 1000000), Flip = flip });
            if (def.Blocks)
            {
                Roof.Blockers.Add(Colliders.Of(def, foot));
            }

            return Roof.StreetProps.Count - 1;
        }

        /// <summary>Returns whether a prop fits with its foot at a point: on the floor, clear of the gates and the walking band, and clear of other props.</summary>
        public bool CanPlaceAt(string id, Vector2 foot)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            Rect2 floor = Roof.Floor;
            float half = def.Width / 2f;
            if (foot.X - half < floor.Position.X + 6f || foot.X + half > floor.End.X - 6f || foot.Y > floor.End.Y - 6f || foot.Y - Math.Max(def.FootDepth, 4) < floor.Position.Y + 4f)
            {
                return false;
            }

            Rect2 ground = new(foot.X - (def.FootWidth / 2f), foot.Y - Math.Max(def.FootDepth, 6), def.FootWidth, Math.Max(def.FootDepth, 6) + Colliders.FrontMargin);
            if (keep.Any(k => k.Intersects(ground)))
            {
                return false;
            }

            if (!def.Blocks)
            {
                return true;
            }

            if (band.Intersects(ground) || Roof.Blockers.Any(b => b.Grow(10f).Intersects(Colliders.Of(def, foot))))
            {
                return false;
            }

            foreach (StreetProp other in Roof.StreetProps)
            {
                StreetPropDef otherDef = StreetPropCatalog.Get(other.Id);
                if (otherDef.Blocks && Math.Abs(other.Position.X - foot.X) < half + (otherDef.Width / 2f) + 4f && Math.Abs(other.Position.Y - foot.Y) < 14f)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
