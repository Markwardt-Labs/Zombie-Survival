namespace Markwardt.ZombieSurvival;

/// <summary>What burns in a room.</summary>
public enum RoomLightKind : byte
{
    /// <summary>Candles: on a stand, an altar or a table, or stuck on the floor.</summary>
    Candle,

    /// <summary>An oil lantern.</summary>
    Lantern,

    /// <summary>A shaded floor lamp.</summary>
    Lamp,

    /// <summary>A fluorescent tube on the back wall, that stutters now and then.</summary>
    Tube,

    /// <summary>The green glow of a computer or a vital sign monitor.</summary>
    Screen,

    /// <summary>The blue flickering light of a television.</summary>
    Television,

    /// <summary>A neon sign.</summary>
    Neon,

    /// <summary>A red emergency lamp on its own battery.</summary>
    Emergency,
}

/// <summary>One light of a floor: where it stands, what burns there and the piece of furniture it belongs to.</summary>
/// <param name="Section">The room of the floor.</param>
/// <param name="Kind">What burns.</param>
/// <param name="X">The x of the light.</param>
/// <param name="Y">The y of the floor under it, which it sorts by.</param>
/// <param name="PropIndex">The prop it shines from, or -1 for a light of its own.</param>
/// <param name="Seed">The seed of its colour and flicker.</param>
/// <param name="Wall">Whether it is a fixture of its own on the back wall.</param>
public readonly record struct RoomFixture(int Section, RoomLightKind Kind, float X, float Y, int PropIndex, int Seed, bool Wall);

/// <summary>
/// The pure, seeded plan of the lights inside a floor: which rooms still have something burning at night and what it is, by the kind of room (candles in a sanctuary, tubes and monitors in a clinic, screens in an office, lamps and televisions at home, neon in a bar), taken from the furniture of the room where one fits.
/// It draws from its own stream of the room's seed, so nothing in the generation of the city depends on it, and every peer gets the same lights.
/// </summary>
public static class RoomLights
{
    /// <summary>The most lights one floor has.</summary>
    public static readonly int MaxPerFloor = 8;

    private static readonly float manorFirstLamp = 90f;

    private static readonly float manorLampSpacing = 150f;

    /// <summary>Returns whether a light runs on the mains, so it goes out in a blackout. Candles, lanterns and emergency lamps keep burning.</summary>
    public static bool Electric(RoomLightKind kind)
        => kind is RoomLightKind.Lamp or RoomLightKind.Tube or RoomLightKind.Screen or RoomLightKind.Television or RoomLightKind.Neon;

    /// <summary>Returns the share of rooms of a kind that still have a light burning in a building nobody holds.</summary>
    public static float Chance(RoomType type)
        => type switch
        {
            RoomType.Sanctuary => 0.8f,
            RoomType.Bar => 0.6f,
            RoomType.Medical => 0.5f,
            RoomType.Living or RoomType.Office => 0.4f,
            RoomType.Lobby or RoomType.Library or RoomType.Vault => 0.35f,
            RoomType.Bedroom or RoomType.Kitchen or RoomType.Dining or RoomType.Workshop or RoomType.Cell => 0.3f,
            RoomType.Shop or RoomType.Hall => 0.25f,
            RoomType.Manor => 0f,
            _ => 0.18f,
        };

    // The furniture each kind of room lights from, best first.
    private static (string Prop, RoomLightKind Kind)[] Preferred(RoomType type)
        => type switch
        {
            RoomType.Sanctuary => [("votive_stand", RoomLightKind.Candle), ("candle_stand", RoomLightKind.Candle), ("altar", RoomLightKind.Candle), ("candle_stand_hall", RoomLightKind.Candle), ("lantern", RoomLightKind.Lantern)],
            RoomType.Medical => [("vital_monitor", RoomLightKind.Screen), ("monitor_wall", RoomLightKind.Screen)],
            RoomType.Office or RoomType.Classroom => [("monitor_wall", RoomLightKind.Screen), ("computer_desk", RoomLightKind.Screen)],
            RoomType.Library => [("computer_desk", RoomLightKind.Screen), ("floor_lamp", RoomLightKind.Lamp)],
            RoomType.Living or RoomType.Bedroom => [("floor_lamp", RoomLightKind.Lamp), ("crt_television", RoomLightKind.Television), ("tv_stand", RoomLightKind.Television), ("lantern", RoomLightKind.Lantern)],
            RoomType.Bar or RoomType.Dining or RoomType.Shop => [("neon_sign", RoomLightKind.Neon), ("lantern", RoomLightKind.Lantern)],
            RoomType.Hall => [("candle_stand_hall", RoomLightKind.Candle), ("floor_lamp", RoomLightKind.Lamp), ("lantern", RoomLightKind.Lantern)],
            RoomType.Lobby => [("floor_lamp", RoomLightKind.Lamp), ("crt_television", RoomLightKind.Television), ("monitor_wall", RoomLightKind.Screen)],
            _ => [("lantern", RoomLightKind.Lantern), ("monitor_wall", RoomLightKind.Screen)],
        };

    // What a room without such furniture lights up with.
    private static RoomLightKind Fallback(RoomType type, District district, SeededRandom random)
    {
        float roll = random.Float();
        bool powered = district is District.Medical or District.Military;
        return type switch
        {
            RoomType.Medical or RoomType.Classroom or RoomType.Laundry or RoomType.Shop => roll < 0.8f ? RoomLightKind.Tube : RoomLightKind.Emergency,
            RoomType.Office => roll < 0.7f ? RoomLightKind.Tube : RoomLightKind.Lantern,
            RoomType.Vault or RoomType.Cell => roll < 0.6f ? RoomLightKind.Emergency : RoomLightKind.Lantern,
            RoomType.Bar => roll < 0.6f ? RoomLightKind.Neon : RoomLightKind.Candle,
            RoomType.Living or RoomType.Bedroom or RoomType.Dining or RoomType.Kitchen or RoomType.Sanctuary or RoomType.Bathroom => roll < 0.75f ? RoomLightKind.Candle : RoomLightKind.Lantern,
            _ => powered && roll < 0.5f ? RoomLightKind.Emergency : roll < 0.8f ? RoomLightKind.Lantern : RoomLightKind.Candle,
        };
    }

    /// <summary>Returns the lights of a floor. An occupied building (a fortified home or the base) has something burning in nearly every room; a ruined one only rarely.</summary>
    public static IReadOnlyList<RoomFixture> Plan(ZoneInfo floor, District district, bool occupied, int ruin)
    {
        List<RoomFixture> lights = [];
        if (!floor.IsRoom)
        {
            return lights;
        }

        for (int index = 0; index < floor.Sections.Count && lights.Count < MaxPerFloor; index++)
        {
            RoomSection section = floor.Sections[index];
            // Nobody lights the manor but those who live there.
            if (section.Type == RoomType.Manor && !occupied)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(section.Seed, 9721);
            float chance = occupied ? 0.9f : Chance(section.Type) * (ruin switch { <= 0 => 1f, 1 => 0.8f, 2 => 0.5f, _ => 0.25f });
            if (!random.Chance(chance))
            {
                continue;
            }

            RoomFixture? fixture = FromFurniture(floor, index, section, random) ?? OfItsOwn(floor, index, section, district, random);
            if (fixture != null)
            {
                lights.Add(fixture.Value);
            }

            // The halls of the manor are too wide and dark for one flame: a lantern stands wherever a stretch of floor has no light.
            for (float x = section.X0 + manorFirstLamp; section.Type == RoomType.Manor && x < section.X1 - 60f && lights.Count < MaxPerFloor; x += manorLampSpacing)
            {
                if (!lights.Any(l => l.Section == index && Math.Abs(l.X - x) < manorLampSpacing * 0.6f) && LanternAt(floor, index, section, x, random) is { } lantern)
                {
                    lights.Add(lantern);
                }
            }
        }

        return lights;
    }

    private static RoomFixture? FromFurniture(ZoneInfo floor, int index, RoomSection section, SeededRandom random)
    {
        foreach ((string id, RoomLightKind kind) in Preferred(section.Type))
        {
            foreach (PlacedProp prop in floor.Props)
            {
                if (prop.Def.Id == id && Inside(section, prop.X, prop.Def.Placement == PropPlacement.Wall ? section.Y0 + 1f : prop.FootY) && (section.Row == 0 || prop.Def.Placement != PropPlacement.Wall))
                {
                    return new RoomFixture(index, kind, prop.X, prop.FootY, prop.Index, random.Int(1, 1000000), false);
                }
            }
        }

        return null;
    }

    private static RoomFixture? OfItsOwn(ZoneInfo floor, int index, RoomSection section, District district, SeededRandom random)
    {
        RoomLightKind kind = Fallback(section.Type, district, random);
        int seed = random.Int(1, 1000000);
        float left = section.X0 + 30f;
        float right = Math.Max(left + 1f, section.X1 - 30f);
        if (section.Row == 0 && kind is RoomLightKind.Tube or RoomLightKind.Emergency or RoomLightKind.Neon)
        {
            for (int attempt = 0; attempt < 8; attempt++)
            {
                float x = MathF.Round(random.Range(left, right));
                if (WallFree(floor, x))
                {
                    return new RoomFixture(index, kind, x, ZoneInfo.FloorTop, -1, seed, true);
                }
            }
        }

        // A tube or a neon sign that found no wall becomes a candle on the floor.
        RoomLightKind standing = kind is RoomLightKind.Tube or RoomLightKind.Neon ? RoomLightKind.Lantern : kind;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            float x = MathF.Round(random.Range(left, right));
            float y = MathF.Round(random.Range(section.Y0 + 14f, Math.Max(section.Y0 + 15f, section.Y1 - 18f)));
            if (FloorFree(floor, x, y))
            {
                return new RoomFixture(index, standing, x, y, -1, seed, false);
            }
        }

        return null;
    }

    private static RoomFixture? LanternAt(ZoneInfo floor, int index, RoomSection section, float x, SeededRandom random)
    {
        int seed = random.Int(1, 1000000);
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float at = MathF.Round(x + random.Range(-30f, 30f));
            float y = MathF.Round(random.Range(section.Y0 + 14f, Math.Max(section.Y0 + 15f, section.Y1 - 18f)));
            if (FloorFree(floor, at, y))
            {
                return new RoomFixture(index, RoomLightKind.Lantern, at, y, -1, seed, false);
            }
        }

        return null;
    }

    private static bool Inside(RoomSection section, float x, float y)
        => x >= section.X0 && x <= section.X1 && y >= section.Y0 - 1f && y <= section.Y1 + 1f;

    private static bool WallFree(ZoneInfo floor, float x)
        => !floor.Windows.Any(w => w.Side == GateSide.North && Math.Abs(w.Position - x) < (w.Width / 2f) + 22f)
            && !floor.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < g.HalfWidth + 24f)
            && !floor.Props.Any(p => p.Def.Placement is PropPlacement.Wall or PropPlacement.Back && p.FootY < ZoneInfo.FloorTop + 40f && Math.Abs(p.X - x) < (p.Def.Width / 2f) + 20f);

    private static bool FloorFree(ZoneInfo floor, float x, float y)
        => !floor.Props.Any(p => p.Def.Placement is not (PropPlacement.Wall or PropPlacement.Flat) && Math.Abs(p.X - x) < (p.Def.Width / 2f) + 10f && y > p.FootY - p.Def.Height - 4f && y < p.FootY + 22f)
            && !floor.Gates.Any(g => g.Side == GateSide.South && y > floor.Height - 60f && Math.Abs(g.Position - x) < g.HalfWidth + 16f)
            && !floor.Doorways.Any(d => Math.Abs(d.X - x) < 34f && Math.Abs(d.Y - y) < 34f);
}
