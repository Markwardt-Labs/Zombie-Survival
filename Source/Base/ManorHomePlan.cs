namespace Markwardt.ZombieSurvival;

/// <summary>A room of the manor and what already covers its back wall and its floor.</summary>
/// <param name="Zone">The floor of the house.</param>
/// <param name="Room">Which room: kitchen 0, hall 1, dining room 2, study 3, bedroom 4, workshop 5.</param>
/// <param name="X0">The left edge.</param>
/// <param name="X1">The right edge.</param>
/// <param name="Wall">What covers the back wall.</param>
/// <param name="Floor">What stands or lies on the floor.</param>
public sealed record ManorRoomSpace(int Zone, int Room, float X0, float X1, IReadOnlyList<Rect2> Wall, IReadOnlyList<Rect2> Floor);

/// <summary>The yard of the manor and what already stands in it.</summary>
/// <param name="Zone">The yard.</param>
/// <param name="HouseX">The middle of the house.</param>
/// <param name="HouseBaseY">The foot of the house.</param>
/// <param name="GateX">The middle of the gate and its path.</param>
/// <param name="FenceY">The line of the fence.</param>
/// <param name="Width">The width of the yard.</param>
/// <param name="Taken">What already stands there.</param>
public sealed record ManorYardSpace(int Zone, float HouseX, float HouseBaseY, float GateX, float FenceY, float Width, IReadOnlyList<Rect2> Taken);

/// <summary>
/// The pure plan of the keepsakes of the manor: the same on every machine from the shared state, the seed and what already stands there.
/// A keepsake only takes wall or floor that nothing covers and is left out when there is none, so no station, prompt, prop or door is ever hidden.
/// Nothing here blocks the way: what stands up is on the wall, on the house or on ground nobody can walk on.
/// </summary>
public static class ManorHomePlan
{
    private static readonly float margin = 4f;

    private static readonly float hiddenShare = 0.25f;

    private static readonly int[] kitchen = [0];

    private static readonly int[] study = [3];

    private static readonly int[] bedroom = [4];

    private static readonly int[] workshop = [5];

    /// <summary>The windows of the house that carry boxes: the x and bottom of each opening in the pixels of the painted front, and its width.</summary>
    private static readonly (int X, int Bottom, int Width)[] boxWindows = [(64, 255, 22), (124, 255, 22), (172, 253, 14), (348, 253, 14)];

    /// <summary>Returns the step of the days the look of the house follows: 0 the first day, then 1 from day 2, 2 from day 4, 3 from day 7, 4 from day 14 and 5 from day 25.</summary>
    public static int DayStep(int day)
        => day >= 25 ? 5 : day >= 14 ? 4 : day >= 7 ? 3 : day >= 4 ? 2 : day >= 2 ? 1 : 0;

    /// <summary>Returns the size of a keepsake.</summary>
    public static Vector2I Size(ManorKeepsakeKind kind)
        => kind switch
        {
            ManorKeepsakeKind.PotRack => new(46, 26),
            ManorKeepsakeKind.JarShelf => new(40, 16),
            ManorKeepsakeKind.Calendar => new(18, 22),
            ManorKeepsakeKind.HerbBundles => new(34, 18),
            ManorKeepsakeKind.CoatRack => new(46, 32),
            ManorKeepsakeKind.Crest => new(20, 26),
            ManorKeepsakeKind.PlateRail => new(46, 16),
            ManorKeepsakeKind.Antlers => new(34, 18),
            ManorKeepsakeKind.Sconce => new(10, 20),
            ManorKeepsakeKind.Certificates => new(34, 18),
            ManorKeepsakeKind.Mirror => new(18, 26),
            ManorKeepsakeKind.Sampler => new(28, 18),
            ManorKeepsakeKind.Pegboard => new(46, 28),
            ManorKeepsakeKind.RopeCoil => new(18, 22),
            ManorKeepsakeKind.ChildDrawings => new(44, 22),
            ManorKeepsakeKind.PatchedBoards => new(30, 20),
            ManorKeepsakeKind.Washing => new(52, 18),
            ManorKeepsakeKind.OutpostMap => new(48, 32),
            ManorKeepsakeKind.RaiderTrophy => new(34, 30),
            ManorKeepsakeKind.CampFlags => new(40, 24),
            ManorKeepsakeKind.JobBoard => new(34, 28),
            ManorKeepsakeKind.Remembrance => new(44, 24),
            ManorKeepsakeKind.EliteTrophy => new(22, 24),
            ManorKeepsakeKind.MountedFish => new(34, 18),
            ManorKeepsakeKind.AnatomyChart => new(24, 32),
            ManorKeepsakeKind.Laurel => new(30, 24),
            ManorKeepsakeKind.KeepsakeShelf => new(28, 50),
            ManorKeepsakeKind.KeepsakeLedge => new(26, 26),
            ManorKeepsakeKind.DoorMat => new(40, 12),
            ManorKeepsakeKind.MudPrints => new(48, 24),
            ManorKeepsakeKind.RagRug => new(44, 16),
            ManorKeepsakeKind.FlourSpill => new(24, 12),
            ManorKeepsakeKind.PeelBasket => new(24, 14),
            ManorKeepsakeKind.Cards => new(26, 14),
            ManorKeepsakeKind.Papers => new(36, 18),
            ManorKeepsakeKind.Slippers => new(18, 12),
            ManorKeepsakeKind.Toys => new(32, 16),
            ManorKeepsakeKind.Shavings => new(38, 16),
            ManorKeepsakeKind.OilStain => new(24, 12),
            ManorKeepsakeKind.PetBed => new(36, 18),
            ManorKeepsakeKind.FlowerBox => new(26, 12),
            ManorKeepsakeKind.CampBanner => new(14, 22),
            ManorKeepsakeKind.WindowBoards => new(30, 32),
            ManorKeepsakeKind.GateHelmet => new(16, 14),
            ManorKeepsakeKind.Woodpile => new(42, 28),
            ManorKeepsakeKind.Handcart => new(42, 28),
            ManorKeepsakeKind.Signpost => new(34, 44),
            ManorKeepsakeKind.BootBench => new(46, 22),
            ManorKeepsakeKind.Hopscotch => new(26, 60),
            _ => new(40, 16),
        };

    // How far above the floor the bottom of a hung thing likes to be.
    private static int Lift(ManorKeepsakeKind kind)
        => kind switch
        {
            ManorKeepsakeKind.PotRack or ManorKeepsakeKind.JarShelf or ManorKeepsakeKind.Crest or ManorKeepsakeKind.Sconce or ManorKeepsakeKind.RopeCoil or ManorKeepsakeKind.EliteTrophy => 46,
            ManorKeepsakeKind.PlateRail or ManorKeepsakeKind.Certificates => 48,
            ManorKeepsakeKind.Calendar or ManorKeepsakeKind.RaiderTrophy => 44,
            ManorKeepsakeKind.HerbBundles or ManorKeepsakeKind.Washing => 64,
            ManorKeepsakeKind.Antlers => 62,
            ManorKeepsakeKind.Sampler or ManorKeepsakeKind.CampFlags => 52,
            ManorKeepsakeKind.MountedFish or ManorKeepsakeKind.Laurel => 56,
            ManorKeepsakeKind.CoatRack => 30,
            ManorKeepsakeKind.KeepsakeShelf => 28,
            ManorKeepsakeKind.KeepsakeLedge => 44,
            ManorKeepsakeKind.Mirror or ManorKeepsakeKind.AnatomyChart or ManorKeepsakeKind.PatchedBoards => 38,
            _ => 40,
        };

    /// <summary>Lays out the keepsakes of the rooms: what was won first, then the things of the people, then what each room has anyway and last what the days add.</summary>
    public static IReadOnlyList<ManorKeepsake> Rooms(IReadOnlyList<ManorRoomSpace> rooms, ManorHomeState state, int seed)
    {
        List<ManorKeepsake> placed = [];
        Dictionary<(int Zone, bool Wall), List<Rect2>> taken = [];
        // The rooms of one floor share what covers it.
        foreach (ManorRoomSpace room in rooms.DistinctBy(r => r.Zone))
        {
            Of(room.Zone, true).AddRange(room.Wall);
            Of(room.Zone, false).AddRange(room.Floor);
        }

        int step = DayStep(state.Day);
        int people = state.Residents.Count;
        if (state.Won)
        {
            Hang(ManorKeepsakeKind.Laurel, [2, 1, 0]);
        }

        if (state.Outposts > 0 || state.Districts >= 2)
        {
            Hang(ManorKeepsakeKind.OutpostMap, [3, 1, 2, 5], Math.Min(state.Outposts, 12), Math.Min(state.Districts, 8));
        }

        if (state.Raids > 0)
        {
            Hang(ManorKeepsakeKind.RaiderTrophy, [1, 2, 5], state.Raids >= 6 ? 3 : state.Raids >= 3 ? 2 : 1);
        }

        if (state.CampsFreed > 0)
        {
            Hang(ManorKeepsakeKind.CampFlags, [2, 1, 3], Math.Min(state.CampsFreed, 3));
        }

        if (state.Jobs > 0)
        {
            Hang(ManorKeepsakeKind.JobBoard, [1, 2, 3, 5], Math.Min(state.Jobs, 12), state.Jobs >= 10 ? 1 : 0);
        }

        if (state.Fallen > 0)
        {
            Hang(ManorKeepsakeKind.Remembrance, [1, 4, 3, 2], Math.Min(state.Fallen, 4));
        }

        if (state.Elites > 0)
        {
            Hang(ManorKeepsakeKind.EliteTrophy, [2, 5, 1]);
        }

        if (state.Fish > 0)
        {
            Hang(ManorKeepsakeKind.MountedFish, [0, 2, 1], state.Fish >= 10 ? 2 : 1);
        }

        if (state.Powers > 0)
        {
            Hang(ManorKeepsakeKind.AnatomyChart, [3, 5, 4]);
        }

        // The beds are upstairs, so the people keep their things there first; the rest spread through the house.
        int[] order = [4, 1, 3, 5, 2, 0];
        int index = 0;
        foreach (ManorResident resident in state.Residents.OrderBy(r => r.Id).Take(ManorHomeState.MostResidents))
        {
            int[] rooms2 = [.. Enumerable.Range(0, order.Length).Select(i => order[(i + (index / 2)) % order.Length])];
            int look = (int)resident.Trade + (resident.Away ? 100 : 0);
            if (!Hang(ManorKeepsakeKind.KeepsakeShelf, rooms2, (int)resident.Thing, look, resident.Id))
            {
                Hang(ManorKeepsakeKind.KeepsakeLedge, rooms2, (int)resident.Thing, look, resident.Id);
            }

            index++;
        }

        Hang(ManorKeepsakeKind.PotRack, kitchen);
        Hang(ManorKeepsakeKind.JarShelf, kitchen, step >= 4 ? 3 : step >= 2 ? 2 : 1);
        Hang(ManorKeepsakeKind.Calendar, [0, 1], state.Day % 28);
        Hang(ManorKeepsakeKind.CoatRack, [1, 0, 2], Math.Min(1 + state.Residents.Count(r => !r.Away), 4));
        Hang(ManorKeepsakeKind.Crest, [1, 2]);
        Hang(ManorKeepsakeKind.PlateRail, [2, 0]);
        Hang(ManorKeepsakeKind.Antlers, [2, 1]);
        Hang(ManorKeepsakeKind.Certificates, study);
        Hang(ManorKeepsakeKind.Mirror, bedroom);
        Hang(ManorKeepsakeKind.Sampler, [4, 3]);
        Hang(ManorKeepsakeKind.Pegboard, workshop);
        Hang(ManorKeepsakeKind.RopeCoil, workshop);
        foreach (int room in new[] { 1, 2, 3 })
        {
            Hang(ManorKeepsakeKind.Sconce, [room], 0, 0, room);
        }

        if (step >= 2)
        {
            Hang(ManorKeepsakeKind.HerbBundles, [0, 2], Math.Min(step - 1, 3));
        }

        if (people > 0 && step >= 2)
        {
            Hang(ManorKeepsakeKind.ChildDrawings, [4, 1, 0], Math.Min(step - 1, 4));
        }

        if (people >= 2 && step >= 2)
        {
            Hang(ManorKeepsakeKind.Washing, [4, 0, 5]);
        }

        if (step >= 3)
        {
            Hang(ManorKeepsakeKind.PatchedBoards, [3, 5, 1]);
        }

        // The floor: flat things only, which are walked over.
        Lay(ManorKeepsakeKind.DoorMat, 1, 0.5f, 0.95f);
        if (step >= 1)
        {
            Lay(ManorKeepsakeKind.MudPrints, 1, 0.5f, 0.8f, Math.Min(step, 3));
        }

        Lay(ManorKeepsakeKind.RagRug, 0, 0.25f, 0.34f);
        Lay(ManorKeepsakeKind.FlourSpill, 0, 0.18f, 0.2f);
        Lay(ManorKeepsakeKind.PeelBasket, 0, 0.62f, 0.4f);
        if (people > 0)
        {
            Lay(ManorKeepsakeKind.Cards, 2, 0.74f, 0.66f);
            Lay(ManorKeepsakeKind.Slippers, 4, 0.2f, 0.3f);
        }

        Lay(ManorKeepsakeKind.Papers, 3, 0.4f, 0.4f, step >= 3 ? 3 : step >= 1 ? 2 : 1);
        if (people > 0 && step >= 2)
        {
            Lay(ManorKeepsakeKind.Toys, 4, 0.7f, 0.62f, Math.Min(step - 1, 3));
        }

        Lay(ManorKeepsakeKind.Shavings, 5, 0.58f, 0.3f, step >= 4 ? 3 : step >= 2 ? 2 : 1);
        Lay(ManorKeepsakeKind.OilStain, 5, 0.3f, 0.55f);
        if (state.Pets > 0)
        {
            Lay(ManorKeepsakeKind.PetBed, 2, 0.72f, 0.32f, Math.Min(state.Pets, 2));
        }

        return placed;

        List<Rect2> Of(int zone, bool wall)
        {
            if (!taken.TryGetValue((zone, wall), out List<Rect2>? list))
            {
                list = [];
                taken[(zone, wall)] = list;
            }

            return list;
        }

        // Rooms are tried in order, and in each the liked height before the higher ones.
        bool Hang(ManorKeepsakeKind kind, int[] wanted, int amount = 0, int look = 0, int salt = 0)
        {
            Vector2I size = Size(kind);
            SeededRandom random = SeededRandom.From(seed, 9931, ((int)kind * 1000) + salt);
            float start = random.Float();
            foreach (int number in wanted)
            {
                if (rooms.FirstOrDefault(r => r.Room == number) is not { } room)
                {
                    continue;
                }

                float left = room.X0 + ZoneInfo.SideWall + 2f;
                float free = room.X1 - ZoneInfo.SideWall - 2f - left - size.X;
                if (free < 0f)
                {
                    continue;
                }

                List<Rect2> wall = Of(room.Zone, true);
                int highest = ZoneInfo.FloorTop - size.Y - 8;
                // Boards patch the wall where it is within reach, never up by the ceiling.
                foreach (int lift in kind == ManorKeepsakeKind.PatchedBoards ? new[] { Lift(kind), 30 } : [Lift(kind), 62, 70, highest])
                {
                    if (lift > highest)
                    {
                        continue;
                    }

                    int steps = (int)(free / 4f) + 1;
                    for (int i = 0; i < steps; i++)
                    {
                        float x = MathF.Floor(left + ((((int)(start * steps) + i) % steps) * 4f));
                        Rect2 area = new(x, ZoneInfo.FloorTop - lift - size.Y, size.X, size.Y);
                        if (!wall.Any(t => t.Intersects(area.Grow(margin))))
                        {
                            wall.Add(area);
                            placed.Add(new ManorKeepsake(room.Zone, kind, ManorMount.Wall, area, amount, look));
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // The nearest clear place to the liked one, so a thing stays by what it belongs to.
        void Lay(ManorKeepsakeKind kind, int number, float across, float deep, int amount = 0)
        {
            if (rooms.FirstOrDefault(r => r.Room == number) is not { } room)
            {
                return;
            }

            Vector2I size = Size(kind);
            float left = room.X0 + ZoneInfo.SideWall + 2f;
            float right = room.X1 - ZoneInfo.SideWall - 2f - size.X;
            float top = ZoneInfo.FloorTop + 4f;
            float bottom = ZoneInfo.FloorTop + ManorInteriorPlan.ManorDepth - size.Y - 4f;
            Vector2 liked = new(Math.Clamp(left + ((right - left) * across), left, right), Math.Clamp(top + ((bottom - top) * deep), top, bottom));
            List<Rect2> floor = Of(room.Zone, false);
            foreach (Vector2 offset in Near())
            {
                Vector2 at = (liked + offset).Floor();
                if (at.X < left || at.X > right || at.Y < top || at.Y > bottom)
                {
                    continue;
                }

                Rect2 area = new(at, size);
                if (!floor.Any(t => t.Intersects(area.Grow(margin))))
                {
                    floor.Add(area);
                    placed.Add(new ManorKeepsake(room.Zone, kind, ManorMount.Floor, area, amount, 0));
                    return;
                }
            }
        }
    }

    private readonly record struct Row(float Bottom, float West0, float West1, float East0, float East1, bool Back);

    // Offsets from nothing outward, nearest first.
    private static IEnumerable<Vector2> Near()
        => from x in Enumerable.Range(-8, 17)
           from y in Enumerable.Range(-6, 13)
           let offset = new Vector2(x * 8f, y * 8f)
           orderby offset.LengthSquared(), x, y
           select offset;

    /// <summary>Lays out the keepsakes of the yard: on the front of the house, on the gate posts, flat on the ground and standing on the strip behind the hedges where nobody walks.</summary>
    public static IReadOnlyList<ManorKeepsake> Yard(ManorYardSpace yard, ManorHomeState state, int seed)
    {
        List<ManorKeepsake> placed = [];
        List<Rect2> taken = [.. yard.Taken];
        int step = DayStep(state.Day);
        float houseLeft = yard.HouseX - (ManorHouse.Width / 2f);
        float houseTop = yard.HouseBaseY - ManorHouse.Height;
        int boarded = state.Raids >= 5 ? 2 : state.Raids >= 2 ? 1 : 0;
        for (int i = 0; i < boxWindows.Length; i++)
        {
            (int x, int bottom, int width) = boxWindows[i];
            if (i < boarded)
            {
                // Boarded windows, the outer one first.
                Fix(ManorKeepsakeKind.WindowBoards, ManorMount.House, houseLeft + x, houseTop + bottom - 1f, i, 0);
            }
            else if (step >= 1)
            {
                Fix(ManorKeepsakeKind.FlowerBox, ManorMount.House, houseLeft + x, houseTop + bottom + 9f, Math.Min((step + 1) / 2, 3), width < 18 ? 1 : 0);
            }
        }

        int[] hung = [222, 298, 244, 276];
        for (int i = 0; i < Math.Min(state.CampsFreed, hung.Length); i++)
        {
            Fix(ManorKeepsakeKind.CampBanner, ManorMount.House, houseLeft + hung[i], houseTop + 213f, 0, i);
        }

        for (int i = 0; i < (state.Raids >= 3 ? 2 : state.Raids >= 1 ? 1 : 0); i++)
        {
            Fix(ManorKeepsakeKind.GateHelmet, ManorMount.Post, yard.GateX + (i == 0 ? -54f : 54f), yard.FenceY - 56f, 0, i);
        }

        // Standing things go where nobody walks: the strip behind the hedges beyond either end of the house, and the one along the inside of the fence.
        Row house = new(yard.HouseBaseY + 16f, 36f, houseLeft - 4f, houseLeft + ManorHouse.Width + 4f, yard.Width - 36f, true);
        Row fence = new(yard.FenceY - 3f, 36f, yard.GateX - 74f, yard.GateX + 74f, yard.Width - 36f, false);
        List<Rect2> standing = [];
        if (state.Outposts > 0)
        {
            Stand(ManorKeepsakeKind.Signpost, [fence, house], true, Math.Min(state.Outposts, 4));
            Stand(ManorKeepsakeKind.Handcart, [fence, house], false, state.Outposts >= 6 ? 3 : state.Outposts >= 3 ? 2 : 1);
        }

        // The woodpile and the bench are there from the first day: somebody lives here.
        Stand(ManorKeepsakeKind.Woodpile, [house, fence], false, Math.Clamp((step + 1) / 2, 1, 3));
        Stand(ManorKeepsakeKind.BootBench, [house, fence], true, Math.Min(1 + state.Residents.Count(r => !r.Away), 5));

        if (state.Residents.Count >= 3)
        {
            Fix(ManorKeepsakeKind.Hopscotch, ManorMount.Floor, yard.GateX, yard.HouseBaseY + 116f, 0, 0);
        }

        if (state.Raids > 0)
        {
            Fix(ManorKeepsakeKind.RaidDebris, ManorMount.Floor, yard.GateX - 96f, yard.FenceY - 12f, Math.Min(state.Raids, 3), 0);
        }

        return placed;

        // A thing with one place: its bottom middle.
        void Fix(ManorKeepsakeKind kind, ManorMount mount, float x, float bottom, int amount, int look)
        {
            Vector2I size = Size(kind);
            placed.Add(new ManorKeepsake(yard.Zone, kind, mount, new Rect2(MathF.Floor(x - (size.X / 2f)), MathF.Floor(bottom - size.Y), size.X, size.Y), amount, look));
        }

        // Along a row, from the end nearest the middle of the yard outward, on one side of the middle and then the other.
        void Stand(ManorKeepsakeKind kind, Row[] rows, bool east, int amount)
        {
            Vector2I size = Size(kind);
            foreach (Row row in rows)
            {
                foreach (bool side in new[] { east, !east })
                {
                    float left = side ? row.East0 : row.West0;
                    float right = (side ? row.East1 : row.West1) - size.X;
                    int steps = (int)((right - left) / 6f);
                    for (int i = 0; i <= steps; i++)
                    {
                        float x = MathF.Floor(side ? left + (i * 6f) : right - (i * 6f));
                        Rect2 area = new(x, row.Bottom - size.Y, size.X, size.Y);
                        // At the back whatever else stands there is nearer the viewer and drawn in front, so a little of the thing may be behind it; at the front nothing may be.
                        bool free = row.Back
                            ? taken.Sum(t => t.Intersection(area).Area) <= area.Area * hiddenShare
                            : !taken.Any(t => t.Intersects(area.Grow(margin)));
                        if (free && !standing.Any(t => t.Intersects(area.Grow(margin))))
                        {
                            standing.Add(area);
                            placed.Add(new ManorKeepsake(yard.Zone, kind, ManorMount.Stand, area, amount, 0));
                            return;
                        }
                    }
                }
            }
        }
    }
}
