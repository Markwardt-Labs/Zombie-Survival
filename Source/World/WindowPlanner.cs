namespace Markwardt.ZombieSurvival;

/// <summary>Decides which windows each room of a building has: only outside walls get any, and the number and shape follow the kind of room and building.</summary>
public static class WindowPlanner
{
    /// <summary>Returns the window a facade window becomes inside, placed at an x in the room.</summary>
    public static WindowInfo FromFacade(FacadeOpening opening, float x, SeededRandom random)
        => new()
        {
            Side = GateSide.South,
            Position = MathF.Round(x),
            Kind = KindOf(opening),
            Boarded = opening.Boarded,
            Barred = opening.Barred,
            Stained = opening.Stained,
            Seed = random.Int(1, 100000),
        };

    /// <summary>Returns the room window shape that matches a painted window.</summary>
    public static WindowKind KindOf(FacadeOpening opening)
    {
        if (opening.Shop)
        {
            return WindowKind.Shopfront;
        }

        if (opening.Stained || opening.Height >= opening.Width * 1.8f)
        {
            return WindowKind.Tall;
        }

        if (opening.Height <= 10)
        {
            return WindowKind.Slit;
        }

        if (opening.Width >= 24)
        {
            return WindowKind.Wide;
        }

        return opening.Width <= 12 ? WindowKind.Small : WindowKind.Medium;
    }

    /// <summary>Adds windows to the outside walls of a floor. The front wall takes the given windows, which copy the facade; the back wall gets windows per room by its profile and the end rooms also get side windows.</summary>
    public static void Plan(ZoneInfo floor, BuildingType building, int ruin, SeededRandom random, IReadOnlyList<WindowInfo> front)
    {
        foreach (WindowInfo window in front)
        {
            AddFront(floor, window);
        }

        float boardedChance = Math.Clamp(ruin * 0.07f, 0f, 0.5f);
        for (int i = 0; i < floor.Sections.Count; i++)
        {
            RoomSection section = floor.Sections[i];
            WindowProfile profile = Profile(building, section.Type);
            if (profile.Back > 0f)
            {
                PlaceAlong(floor, section, GateSide.North, profile.BackKind, profile.Back, boardedChance, profile, random);
            }

            if (i == 0 || i == floor.Sections.Count - 1)
            {
                GateSide side = i == 0 ? GateSide.West : GateSide.East;
                if (profile.Side > 0f && random.Chance(profile.Side))
                {
                    PlaceSide(floor, side, profile.SideKind, boardedChance, profile, random);
                }
            }
        }
    }

    private static void AddFront(ZoneInfo floor, WindowInfo window)
    {
        // A window painted above a door ends up beside it: slide it clear rather than lose it.
        foreach (float step in new float[] { 0f, 8f, -8f, 16f, -16f, 24f, -24f, 40f, -40f, 60f, -60f, 90f, -90f })
        {
            float x = window.Position + step;
            float half = window.Width / 2f;
            if (x - half < 24f || x + half > floor.Width - 24f)
            {
                continue;
            }

            bool blocked = floor.Gates.Any(g => g.Side == GateSide.South && Math.Abs(g.Position - x) < g.HalfWidth + half + 6f)
                || floor.Doorways.Any(d => Math.Abs(d.X - x) < half + 12f)
                || floor.Windows.Any(w => w.Side == GateSide.South && Math.Abs(w.Position - x) < ((w.Width + window.Width) / 2f) + 4f);
            if (!blocked)
            {
                floor.Windows.Add(window with { Position = x });
                return;
            }
        }
    }

    /// <summary>Returns the window habits of a room type in a kind of building.</summary>
    public static WindowProfile Profile(BuildingType building, RoomType room)
    {
        bool shopBuilding = building is BuildingType.CornerShop or BuildingType.Supermarket or BuildingType.Pharmacy or BuildingType.Bakery or BuildingType.Laundromat;
        switch (room)
        {
            case RoomType.Vault:
                return new WindowProfile();
            case RoomType.Cell:
                return new WindowProfile { Back = 0.6f, BackKind = WindowKind.Slit, Barred = true };
            case RoomType.Bathroom:
                return new WindowProfile { Back = 0.7f, BackKind = WindowKind.Small, Side = 0.5f, SideKind = WindowKind.Small };
            case RoomType.Storage:
                return building == BuildingType.Warehouse
                    ? new WindowProfile { Back = 0.9f, BackKind = WindowKind.Slit, Side = 0.3f, SideKind = WindowKind.Slit, Front = 0.3f, FrontKind = WindowKind.Slit }
                    : new WindowProfile { Back = 0.5f, BackKind = WindowKind.Small, Side = 0.2f, SideKind = WindowKind.Small };
            case RoomType.Garage:
                return new WindowProfile { Back = 0.8f, BackKind = WindowKind.Wide, Front = 0.6f, FrontKind = WindowKind.Wide, Side = 0.3f, SideKind = WindowKind.Medium };
            case RoomType.Workshop:
                return new WindowProfile { Back = 0.7f, BackKind = WindowKind.Medium, Side = 0.4f, SideKind = WindowKind.Small };
            case RoomType.Sanctuary:
                return new WindowProfile { Back = 1f, BackKind = WindowKind.Tall, Side = 0.9f, SideKind = WindowKind.Tall, Stained = true };
            case RoomType.Shop:
            case RoomType.Laundry:
                return new WindowProfile { Front = 1f, FrontKind = WindowKind.Shopfront, Back = 0.3f, BackKind = WindowKind.Small, Side = 0.3f, SideKind = WindowKind.Medium };
            case RoomType.Dining:
                return building == BuildingType.Diner
                    ? new WindowProfile { Front = 1f, FrontKind = WindowKind.Wide, Back = 0.6f, BackKind = WindowKind.Medium, Side = 0.7f, SideKind = WindowKind.Medium }
                    : House();
            case RoomType.Bar:
                return new WindowProfile { Front = 0.5f, FrontKind = WindowKind.Small, Back = 0.3f, BackKind = WindowKind.Small, Side = 0.2f, SideKind = WindowKind.Small };
            case RoomType.Lobby:
                return new WindowProfile { Front = 0.9f, FrontKind = building == BuildingType.PoliceStation ? WindowKind.Small : WindowKind.Wide, Back = 0.7f, BackKind = WindowKind.Medium, Side = 0.5f, SideKind = WindowKind.Medium };
            case RoomType.Office:
                return new WindowProfile { Back = 1f, BackKind = WindowKind.Medium, Front = 0.5f, FrontKind = WindowKind.Medium, Side = 0.6f, SideKind = WindowKind.Medium };
            case RoomType.Classroom:
                return new WindowProfile { Back = 1f, BackKind = WindowKind.Wide, Front = 0.4f, FrontKind = WindowKind.Wide, Side = 0.5f, SideKind = WindowKind.Wide };
            case RoomType.Library:
                return new WindowProfile { Back = 0.9f, BackKind = WindowKind.Tall, Side = 0.6f, SideKind = WindowKind.Tall, Front = 0.3f, FrontKind = WindowKind.Medium };
            case RoomType.Medical:
                return new WindowProfile { Back = 0.8f, BackKind = WindowKind.Medium, Side = 0.5f, SideKind = WindowKind.Medium };
            case RoomType.Hall:
                return new WindowProfile { Back = 0.4f, BackKind = WindowKind.Small, Side = 0.4f, SideKind = WindowKind.Small, Front = 0.3f, FrontKind = WindowKind.Small };
            default:
                return shopBuilding ? new WindowProfile { Back = 0.5f, BackKind = WindowKind.Small, Side = 0.3f, SideKind = WindowKind.Small } : House();
        }
    }

    private static WindowProfile House()
        => new() { Back = 1f, BackKind = WindowKind.Medium, Front = 0.8f, FrontKind = WindowKind.Medium, Side = 0.7f, SideKind = WindowKind.Medium };

    private static void PlaceAlong(ZoneInfo floor, RoomSection section, GateSide side, WindowKind kind, float density, float boardedChance, WindowProfile profile, SeededRandom random)
    {
        WindowInfo probe = new() { Side = side, Position = 0f, Kind = kind };
        int count = Math.Clamp((int)MathF.Floor((section.Width / 190f * density) + (random.Float() * 0.7f)), 0, 3);
        if (count == 0 && density >= 0.8f)
        {
            count = 1;
        }

        for (int i = 0; i < count; i++)
        {
            for (int attempt = 0; attempt < 16; attempt++)
            {
                float x = MathF.Round(random.Range(section.X0 + 36f + (probe.Width / 2f), section.X1 - 36f - (probe.Width / 2f)));
                bool blocked = floor.Gates.Any(g => g.Side == side && Math.Abs(g.Position - x) < g.HalfWidth + (probe.Width / 2f) + 12f)
                    || floor.Doorways.Any(d => Math.Abs(d.X - x) < (probe.Width / 2f) + 16f)
                    || floor.Windows.Any(w => w.Side == side && Math.Abs(w.Position - x) < ((w.Width + probe.Width) / 2f) + 16f);
                if (blocked)
                {
                    continue;
                }

                floor.Windows.Add(Make(side, x, kind, boardedChance, profile, random));
                break;
            }
        }
    }

    private static void PlaceSide(ZoneInfo room, GateSide side, WindowKind kind, float boardedChance, WindowProfile profile, SeededRandom random)
    {
        float low = ZoneInfo.FloorTop + 44f;
        float high = room.Height - 38f;
        for (int attempt = 0; attempt < 16; attempt++)
        {
            float y = MathF.Round(random.Range(low, high));
            if (room.Gates.Any(g => g.Side == side && Math.Abs(g.Position - y) < 44f))
            {
                continue;
            }

            room.Windows.Add(Make(side, y, kind, boardedChance, profile, random));
            return;
        }
    }

    private static WindowInfo Make(GateSide side, float position, WindowKind kind, float boardedChance, WindowProfile profile, SeededRandom random)
        => new()
        {
            Side = side,
            Position = position,
            Kind = kind,
            Boarded = random.Chance(boardedChance),
            Stained = profile.Stained,
            Barred = profile.Barred,
            Seed = random.Int(1, 100000),
        };
}
