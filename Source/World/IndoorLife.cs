namespace Markwardt.ZombieSurvival;

/// <summary>The small creatures that live inside buildings.</summary>
public enum IndoorKind : byte
{
    /// <summary>A mouse that lives in a hole at the foot of the back wall.</summary>
    Mouse,

    /// <summary>A cockroach about a kitchen or a bathroom floor.</summary>
    Roach,

    /// <summary>A rat among the stores.</summary>
    Rat,

    /// <summary>A pigeon that got in and roosts there.</summary>
    Pigeon,

    /// <summary>A spider on its thread under a web in a corner.</summary>
    Spider,

    /// <summary>Flies over something that has gone bad.</summary>
    Flies,
}

/// <summary>Where one creature lives.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Section">The room.</param>
/// <param name="At">Its home on the floor: the mouth of the hole of a mouse, the corner under the web of a spider, the thing the flies are over.</param>
/// <param name="Seed">The seed of its looks and ways.</param>
/// <param name="Mirrored">For a web, whether it hangs in the right hand corner.</param>
public readonly record struct IndoorSpot(IndoorKind Kind, int Section, Vector2 At, int Seed, bool Mirrored = false);

/// <summary>
/// The pure, seeded plan of the animals of a floor: mice with holes in homes, bakeries, schools and chapels, cockroaches in kitchens and bathrooms, rats in stores and garages, pigeons in big and broken rooms,
/// spiders in neglected corners and flies over what has spoiled. Cosmetic only (nothing to hit, take or hunt, and no noise the dead hear), from its own stream of each room's seed, so nothing in the generation of the city depends on it.
/// A building somebody keeps (a fortified home or the base) has none of the vermin but a mouse now and then.
/// </summary>
public static class IndoorLife
{
    /// <summary>The things lying about that draw flies.</summary>
    public static readonly string[] Spoiled = ["sheeted_body", "trash_bag", "slop_bucket", "scene_dinner", "scene_surgery", "scene_sickbed"];

    /// <summary>Returns the creatures of a floor of a building with a ruin from 0 to 3.</summary>
    public static IReadOnlyList<IndoorSpot> Plan(ZoneInfo floor, BuildingType building, int ruin, bool kept)
    {
        List<IndoorSpot> spots = [];
        if (!floor.IsRoom || building == BuildingType.Manor)
        {
            return spots;
        }

        BuildingType kind = BuildingTypes.InteriorOf(building);
        for (int index = 0; index < floor.Sections.Count; index++)
        {
            RoomSection section = floor.Sections[index];
            if (section.Type == RoomType.Manor)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(section.Seed, 9841);
            float left = section.X0 + ZoneInfo.SideWall + 16f;
            float right = section.X1 - ZoneInfo.SideWall - 16f;
            if (right - left < 60f)
            {
                continue;
            }

            if (MouseRoom(kind, section.Type) && section.Row == 0 && random.Chance(kept ? 0.08f : 0.34f) && WallSpot(floor, left, right, random) is { } hole)
            {
                spots.Add(new IndoorSpot(IndoorKind.Mouse, index, hole, random.Int(1, 1000000)));
            }

            if (kept)
            {
                continue;
            }

            bool food = kind is BuildingType.Diner or BuildingType.Bar or BuildingType.Bakery or BuildingType.Supermarket or BuildingType.CornerShop;
            bool damp = section.Type is RoomType.Kitchen or RoomType.Bathroom or RoomType.Laundry || (food && section.Type is RoomType.Dining or RoomType.Storage);
            if (damp && random.Chance(0.35f + (0.1f * ruin)) && FloorSpot(floor, section, random) is { } crawl)
            {
                int count = random.Int(2, 4);
                for (int i = 0; i < count; i++)
                {
                    Vector2 at = crawl + new Vector2((i * 11) - 11, random.Int(-4, 5));
                    spots.Add(new IndoorSpot(IndoorKind.Roach, index, floor.CanStand(at) ? at : crawl, random.Int(1, 1000000)));
                }
            }

            bool stores = section.Type is RoomType.Storage or RoomType.Garage or RoomType.Vault or RoomType.Workshop;
            if (stores && random.Chance(0.3f + (0.08f * ruin)) && FloorSpot(floor, section, random) is { } rat)
            {
                spots.Add(new IndoorSpot(IndoorKind.Rat, index, rat, random.Int(1, 1000000)));
            }

            bool lofty = section.Type is RoomType.Sanctuary || (kind is BuildingType.Warehouse or BuildingType.Church or BuildingType.Theater or BuildingType.Library && section.Type is not (RoomType.Office or RoomType.Bathroom));
            float roost = lofty ? 0.25f + (0.08f * ruin) : ruin >= 2 ? 0.1f : 0f;
            if (random.Chance(roost) && FloorSpot(floor, section, random) is { } perch)
            {
                int count = random.Int(1, 3);
                for (int i = 0; i < count; i++)
                {
                    Vector2 at = perch + new Vector2((i * 15) - 12, random.Int(-6, 7));
                    if (floor.CanStandBody(at))
                    {
                        spots.Add(new IndoorSpot(IndoorKind.Pigeon, index, at, random.Int(1, 1000000)));
                    }
                }
            }

            bool neglected = ruin >= 1 || section.Type is RoomType.Storage or RoomType.Vault or RoomType.Library or RoomType.Sanctuary or RoomType.Cell;
            if (neglected && section.Row == 0 && random.Chance(0.2f + (0.1f * ruin)))
            {
                bool mirrored = random.Chance(0.5f);
                float x = mirrored ? section.X1 - ZoneInfo.SideWall : section.X0 + ZoneInfo.SideWall;
                spots.Add(new IndoorSpot(IndoorKind.Spider, index, new Vector2(x, ZoneInfo.FloorTop), random.Int(1, 1000000), mirrored));
            }
        }

        if (!kept)
        {
            Flies(floor, spots);
        }

        return spots;
    }

    /// <summary>Returns whether a room of a kind of building is one a mouse would move into.</summary>
    public static bool MouseRoom(BuildingType building, RoomType room)
        => room is RoomType.Kitchen or RoomType.Dining
            || (building is BuildingType.House or BuildingType.Cottage or BuildingType.Apartments or BuildingType.Tenement or BuildingType.Brownstone && room is RoomType.Living or RoomType.Bedroom or RoomType.Storage or RoomType.Hall)
            || (building is BuildingType.Bakery or BuildingType.CornerShop or BuildingType.Supermarket && room is RoomType.Shop or RoomType.Storage)
            || (building is BuildingType.Library or BuildingType.School or BuildingType.Church && room is RoomType.Library or RoomType.Classroom or RoomType.Sanctuary or RoomType.Storage);

    private static void Flies(ZoneInfo floor, List<IndoorSpot> spots)
    {
        int found = 0;
        foreach (PlacedProp prop in floor.Props.Where(p => Spoiled.Contains(p.Def.Id)))
        {
            SeededRandom random = SeededRandom.From(prop.Seed, 9842);
            if (found >= 2 || !random.Chance(prop.Def.Id == "trash_bag" ? 0.15f : 0.6f))
            {
                continue;
            }

            int section = 0;
            for (int i = 0; i < floor.Sections.Count; i++)
            {
                RoomSection s = floor.Sections[i];
                if (prop.X >= s.X0 && prop.X < s.X1 && prop.FootY >= s.Y0 && prop.FootY < s.Y1)
                {
                    section = i;
                }
            }

            found++;
            spots.Add(new IndoorSpot(IndoorKind.Flies, section, new Vector2(prop.X, prop.FootY + 1f), random.Int(1, 1000000)));
        }
    }

    // A stretch of the foot of the back wall that no furniture, door or stairs stands against.
    private static Vector2? WallSpot(ZoneInfo floor, float left, float right, SeededRandom random)
    {
        for (int attempt = 0; attempt < 14; attempt++)
        {
            float x = MathF.Round(random.Range(left, right));
            bool covered = floor.Props.Any(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && p.FootY < ZoneInfo.FloorTop + 40f && Math.Abs(p.X - x) < (p.Def.Width / 2f) + 8f)
                || floor.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < g.HalfWidth + 12f)
                || floor.Doorways.Any(d => !d.Horizontal && Math.Abs(d.X - x) < 26f);
            if (!covered)
            {
                return new Vector2(x, ZoneInfo.FloorTop + 1f);
            }
        }

        return null;
    }

    private static Vector2? FloorSpot(ZoneInfo floor, RoomSection section, SeededRandom random)
    {
        float top = Math.Max(section.Y0, ZoneInfo.FloorTop) + 16f;
        float bottom = Math.Min(section.Y1, floor.Floor.End.Y) - 16f;
        if (bottom <= top)
        {
            return null;
        }

        for (int attempt = 0; attempt < 14; attempt++)
        {
            Vector2 at = new(MathF.Round(random.Range(section.X0 + 40f, section.X1 - 40f)), MathF.Round(random.Range(top, bottom)));
            if (floor.CanStandBody(at))
            {
                return at;
            }
        }

        return null;
    }
}
