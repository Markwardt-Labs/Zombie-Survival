namespace Markwardt.ZombieSurvival;

/// <summary>
/// The pure, seeded plan of what is fixed to the back walls of a floor: fittings that tell one kind of place from another and, in ruined buildings, damage to the wall.
/// It draws from a stream of its own for each room, so nothing in the generation of the city depends on it, and a fitting only takes wall that no window, door, hung decoration, lamp or standing furniture covers.
/// </summary>
public static class RoomFittings
{
    /// <summary>The number of looks each fitting is painted in.</summary>
    public static readonly int Looks = 3;

    private static readonly float margin = 3f;

    private static readonly RoomFittingKind[] homeSet = [RoomFittingKind.Photos, RoomFittingKind.CoatHooks, RoomFittingKind.KnickShelf, RoomFittingKind.Mirror, RoomFittingKind.Radiator];

    private static readonly RoomFittingKind[] hallSet = [RoomFittingKind.Mailboxes, RoomFittingKind.FuseBox, RoomFittingKind.HoseReel, RoomFittingKind.CoatHooks, RoomFittingKind.Radiator];

    /// <summary>Returns the size of a fitting and how far its bottom edge sits above the floor.</summary>
    public static (int Width, int Height, int Lift) Size(RoomFittingKind kind)
        => kind switch
        {
            RoomFittingKind.Photos => (30, 24, 40),
            RoomFittingKind.CoatHooks => (30, 32, 26),
            RoomFittingKind.KnickShelf => (30, 16, 46),
            RoomFittingKind.Mirror => (18, 28, 34),
            RoomFittingKind.Radiator => (30, 18, 3),
            RoomFittingKind.UtensilRail => (32, 20, 46),
            RoomFittingKind.SpiceShelf => (28, 18, 50),
            RoomFittingKind.TowelRail => (24, 24, 32),
            RoomFittingKind.PipeValve => (18, 90, 3),
            RoomFittingKind.EyeChart => (18, 30, 36),
            RoomFittingKind.Dispenser => (10, 16, 38),
            RoomFittingKind.Lightbox => (30, 22, 38),
            RoomFittingKind.GreenCross => (18, 18, 56),
            RoomFittingKind.ChildDrawings => (40, 24, 40),
            RoomFittingKind.ClassPegs => (44, 22, 28),
            RoomFittingKind.LetterStrip => (56, 12, 66),
            RoomFittingKind.WantedBoard => (36, 28, 36),
            RoomFittingKind.KeyCabinet => (22, 22, 40),
            RoomFittingKind.HeightChart => (16, 62, 16),
            RoomFittingKind.Tallies => (28, 18, 34),
            RoomFittingKind.ClockRow => (48, 16, 62),
            RoomFittingKind.Corkboard => (34, 24, 40),
            RoomFittingKind.Whiteboard => (44, 28, 36),
            RoomFittingKind.PipeRun => (64, 18, 62),
            RoomFittingKind.HazardPlacard => (18, 18, 48),
            RoomFittingKind.ChainHoist => (16, 60, 28),
            RoomFittingKind.HoseReel => (22, 24, 28),
            RoomFittingKind.ToolShadow => (42, 28, 40),
            RoomFittingKind.Hubcaps => (40, 14, 54),
            RoomFittingKind.MenuSlate => (36, 24, 48),
            RoomFittingKind.TicketRail => (36, 14, 42),
            RoomFittingKind.Dartboard => (18, 18, 44),
            RoomFittingKind.BarMirror => (48, 28, 40),
            RoomFittingKind.BreadPeel => (28, 50, 24),
            RoomFittingKind.PriceBoard => (28, 32, 38),
            RoomFittingKind.PriceCards => (34, 14, 60),
            RoomFittingKind.GoodsShelf => (40, 22, 42),
            RoomFittingKind.Cross => (18, 30, 50),
            RoomFittingKind.HymnBoard => (18, 28, 38),
            RoomFittingKind.Sconce => (10, 22, 44),
            RoomFittingKind.Portrait => (24, 30, 42),
            RoomFittingKind.PosterCase => (26, 36, 32),
            RoomFittingKind.Masks => (30, 16, 56),
            RoomFittingKind.Mailboxes => (40, 28, 30),
            RoomFittingKind.FuseBox => (16, 22, 40),
            RoomFittingKind.VentGrille => (18, 10, 70),
            RoomFittingKind.Extinguisher => (10, 24, 16),
            RoomFittingKind.LifeRing => (22, 22, 40),
            RoomFittingKind.PinMap => (40, 28, 38),
            RoomFittingKind.Crack => (18, 44, 30),
            RoomFittingKind.Hole => (24, 20, 24),
            RoomFittingKind.Peel => (20, 34, 40),
            _ => (28, 52, 38),
        };

    /// <summary>Returns whether a fitting is damage to the wall, which furniture may stand in front of.</summary>
    public static bool IsDamage(RoomFittingKind kind)
        => kind >= RoomFittingKind.Crack;

    /// <summary>Returns the fittings that belong to a room of a building, the ones that tell the place first.</summary>
    public static IReadOnlyList<RoomFittingKind> Choices(BuildingType building, RoomType room, District district)
    {
        List<RoomFittingKind> set = [];
        switch (room)
        {
            case RoomType.Kitchen:
                set.AddRange([RoomFittingKind.UtensilRail, RoomFittingKind.SpiceShelf, RoomFittingKind.PipeValve]);
                break;
            case RoomType.Bathroom:
                set.AddRange([RoomFittingKind.Mirror, RoomFittingKind.TowelRail, RoomFittingKind.PipeValve]);
                break;
            case RoomType.Laundry:
                set.AddRange([RoomFittingKind.PriceBoard, RoomFittingKind.PipeValve, RoomFittingKind.VentGrille]);
                break;
            case RoomType.Cell:
                set.AddRange([RoomFittingKind.Tallies, RoomFittingKind.HeightChart]);
                break;
        }

        // Rooms with a use of their own keep to it; the rest take after the building.
        if (set.Count == 0)
        {
            set.AddRange(BuildingTypes.InteriorOf(building) switch
            {
                BuildingType.Clinic => [RoomFittingKind.EyeChart, RoomFittingKind.Lightbox, RoomFittingKind.Dispenser],
                BuildingType.Pharmacy => [RoomFittingKind.GreenCross, RoomFittingKind.GoodsShelf, RoomFittingKind.Dispenser],
                BuildingType.School => [RoomFittingKind.ChildDrawings, RoomFittingKind.ClassPegs, RoomFittingKind.LetterStrip],
                BuildingType.PoliceStation => [RoomFittingKind.WantedBoard, RoomFittingKind.KeyCabinet, RoomFittingKind.HeightChart],
                BuildingType.Bank => [RoomFittingKind.ClockRow, RoomFittingKind.Portrait, RoomFittingKind.KeyCabinet],
                BuildingType.Office or BuildingType.Highrise => [RoomFittingKind.Whiteboard, RoomFittingKind.Corkboard, RoomFittingKind.Extinguisher],
                BuildingType.Warehouse => [RoomFittingKind.ChainHoist, RoomFittingKind.PipeRun, RoomFittingKind.HazardPlacard, RoomFittingKind.HoseReel],
                BuildingType.Garage => [RoomFittingKind.ToolShadow, RoomFittingKind.Hubcaps, RoomFittingKind.Extinguisher],
                BuildingType.Hardware => [RoomFittingKind.ToolShadow, RoomFittingKind.ChainHoist, RoomFittingKind.PriceCards],
                BuildingType.Diner => [RoomFittingKind.MenuSlate, RoomFittingKind.TicketRail, RoomFittingKind.PriceCards],
                BuildingType.Bar => [RoomFittingKind.Dartboard, RoomFittingKind.BarMirror, RoomFittingKind.MenuSlate],
                BuildingType.Bakery => [RoomFittingKind.BreadPeel, RoomFittingKind.MenuSlate, RoomFittingKind.GoodsShelf],
                BuildingType.Laundromat => [RoomFittingKind.PriceBoard, RoomFittingKind.VentGrille, RoomFittingKind.PipeValve],
                BuildingType.CornerShop or BuildingType.Supermarket => [RoomFittingKind.PriceCards, RoomFittingKind.GoodsShelf, RoomFittingKind.Extinguisher],
                BuildingType.Church => [RoomFittingKind.Cross, RoomFittingKind.HymnBoard, RoomFittingKind.Sconce],
                BuildingType.Library => [RoomFittingKind.Portrait, RoomFittingKind.Sconce, RoomFittingKind.Corkboard],
                BuildingType.Theater => [RoomFittingKind.PosterCase, RoomFittingKind.Masks, RoomFittingKind.Sconce],
                _ => room == RoomType.Hall || room == RoomType.Lobby ? hallSet : homeSet,
            });
        }

        switch (district)
        {
            case District.Waterfront:
                set.Add(RoomFittingKind.LifeRing);
                break;
            case District.Military:
                set.Add(RoomFittingKind.PinMap);
                break;
            case District.Industrial:
                set.Add(RoomFittingKind.PipeRun);
                break;
            case District.OldTown:
                set.Add(RoomFittingKind.Sconce);
                break;
            case District.Medical:
                set.Add(RoomFittingKind.Dispenser);
                break;
            case District.Downtown or District.Midtown:
                set.Add(RoomFittingKind.VentGrille);
                break;
            default:
                set.Add(RoomFittingKind.Radiator);
                break;
        }

        return set;
    }

    /// <summary>Returns the parts of the back wall that something already covers: windows with their dressing, doors and stairs, hung decorations where they are drawn, wall lamps and, unless only damage is planned, standing furniture.</summary>
    public static List<Rect2> Taken(ZoneInfo room, IReadOnlyDictionary<int, Vector2> hung, IReadOnlyList<float> lamps, bool furniture)
    {
        List<Rect2> taken = [];
        foreach (WindowInfo window in room.Windows.Where(w => w.Side == GateSide.North))
        {
            taken.Add(new Rect2(window.Position - (window.Width / 2f) - 8f, ZoneInfo.FloorTop - window.Sill - window.Height - 6f, window.Width + 16f, window.Height + 14f));
        }

        foreach (GateInfo gate in room.Gates.Where(g => g.Side == GateSide.North))
        {
            float half = gate.IsStairs ? Math.Max(34f, gate.HalfWidth + 8f) : 22f;
            taken.Add(new Rect2(gate.Position - half, 0f, half * 2f, ZoneInfo.FloorTop));
        }

        foreach (float x in lamps)
        {
            taken.Add(new Rect2(x - 22f, 0f, 44f, ZoneInfo.FloorTop));
        }

        foreach (PlacedProp prop in room.Props)
        {
            if (prop.Def.Placement == PropPlacement.Wall)
            {
                Rect2 rect = WallDecorRules.HungRect(prop);
                taken.Add(new Rect2(rect.Position + hung.GetValueOrDefault(prop.Index), rect.Size));
            }
            else if (furniture && prop.Def.Placement != PropPlacement.Flat)
            {
                taken.Add(WallDecorRules.StandingRect(prop));
            }
        }

        return taken;
    }

    /// <summary>Returns the fittings and damage of a floor. <paramref name="hung"/> are the offsets decorations are drawn at, <paramref name="lamps"/> where lamps hang on the back wall and <paramref name="ruin"/> how ruined the building is, from 0 to 3.</summary>
    public static IReadOnlyList<RoomFitting> Plan(ZoneInfo floor, BuildingType building, int ruin, IReadOnlyDictionary<int, Vector2> hung, IReadOnlyList<float> lamps)
    {
        List<RoomFitting> fittings = [];
        if (!floor.IsRoom || building == BuildingType.Manor)
        {
            return fittings;
        }

        List<Rect2> openings = Taken(floor, hung, lamps, false);
        List<Rect2> taken = Taken(floor, hung, lamps, true);
        for (int index = 0; index < floor.Sections.Count; index++)
        {
            RoomSection section = floor.Sections[index];
            if (section.Row != 0 || section.Type == RoomType.Manor)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(section.Seed, 9801);
            float left = section.X0 + ZoneInfo.SideWall + 2f;
            float right = section.X1 - ZoneInfo.SideWall - 2f;
            List<RoomFittingKind> choices = [.. Choices(building, section.Type, floor.District)];
            int wanted = Math.Clamp((int)(section.Width / 76f), 1, 5);

            // The first two choices tell the place, so one of them goes up before anything else is considered.
            for (int i = choices.Count - 1; i > 1; i--)
            {
                int other = random.Int(1, i + 1);
                (choices[i], choices[other]) = (choices[other], choices[i]);
            }

            if (choices.Count > 1 && random.Chance(0.5f))
            {
                (choices[0], choices[1]) = (choices[1], choices[0]);
            }

            int placed = 0;
            foreach (RoomFittingKind kind in choices)
            {
                if (placed >= wanted)
                {
                    break;
                }

                if (Place(taken, left, right, index, kind, random) is RoomFitting fitting)
                {
                    fittings.Add(fitting);
                    taken.Add(fitting.Area);
                    openings.Add(fitting.Area);
                    placed++;
                }
            }

            int damage = ruin >= 3 ? 1 + (random.Chance(0.5f) ? 1 : 0) : ruin == 2 ? 1 : random.Chance(ruin == 1 ? 0.45f : 0.1f) ? 1 : 0;
            int firstDamage = random.Int(0, 4);
            for (int i = 0; i < damage; i++)
            {
                // Two patches in one room are never of the same sort.
                RoomFittingKind kind = floor.District == District.Waterfront && i == 0 ? RoomFittingKind.Leak : RoomFittingKind.Crack + ((firstDamage + i) % 4);
                if (Place(openings, left, right, index, kind, random) is RoomFitting fitting)
                {
                    fittings.Add(fitting);
                    openings.Add(fitting.Area);
                }
            }
        }

        return fittings;
    }

    private static RoomFitting? Place(List<Rect2> taken, float left, float right, int section, RoomFittingKind kind, SeededRandom random)
    {
        (int width, int height, int lift) = Size(kind);
        float room = right - left - width;
        float start = random.Float();
        int look = random.Int(0, Looks);
        if (room < 0f)
        {
            return null;
        }

        // Spots are tried a step apart from a random start, so a gap that exists is nearly always found.
        int steps = (int)(room / 6f) + 1;
        int first = (int)(start * steps);
        for (int i = 0; i < steps; i++)
        {
            float x = MathF.Floor(left + (((first + i) % steps) * 6f));
            Rect2 area = new(x, ZoneInfo.FloorTop - lift - height, width, height);
            if (!taken.Any(t => t.Intersects(area.Grow(margin))))
            {
                return new RoomFitting(section, kind, area, look);
            }
        }

        return null;
    }
}
