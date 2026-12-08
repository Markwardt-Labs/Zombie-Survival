namespace Markwardt.ZombieSurvival;

public class RoomSightTests(Node testScene) : TestClass(testScene)
{
    // Two columns and two rows: 0 1 over 2 3. Doors 100 and 101 are in the wall between the columns (back row, front row), 102 and 103 in the wall between the rows (left column, right column).
    private static readonly RoomSection[] grid =
    [
        new(0, 400, RoomType.Hall, 1, 96, 300, 0),
        new(400, 800, RoomType.Hall, 2, 96, 300, 0),
        new(0, 400, RoomType.Hall, 3, 300, 560, 1),
        new(400, 800, RoomType.Hall, 4, 300, 560, 1),
    ];

    private static readonly Doorway[] gridDoors =
    [
        new(400, 200, 28, false, 102, 295) { DoorId = 100 },
        new(400, 430, 28, false, 305, 555) { DoorId = 101 },
        new(200, 300, 28, true, 14, 400) { DoorId = 102 },
        new(600, 300, 28, true, 400, 786) { DoorId = 103 },
    ];

    private static readonly Vector2[] centers = [new(200, 150), new(600, 150), new(200, 430), new(600, 430)];

    private static RoomSight Grid()
        => new(grid, gridDoors);

    private static bool[] Seen(RoomSight sight, Vector2 at, params int[] open)
    {
        bool[] visible = new bool[sight.SectionCount];
        sight.Compute(at, id => open.Contains(id), visible);
        return visible;
    }

    private static int[] Indices(bool[] visible)
        => Enumerable.Range(0, visible.Length).Where(i => visible[i]).ToArray();

    [Test]
    public void ShutDoorsShowOnlyTheCurrentRoom()
    {
        RoomSight sight = Grid();
        for (int room = 0; room < 4; room++)
        {
            Indices(Seen(sight, centers[room])).ShouldBe([room]);
        }
    }

    [Test]
    public void AnOpenDoorShowsTheRoomBeyondFromBothSides()
    {
        RoomSight sight = Grid();
        Indices(Seen(sight, centers[0], 100)).ShouldBe([0, 1]);
        Indices(Seen(sight, centers[1], 100)).ShouldBe([0, 1]);
        Indices(Seen(sight, centers[2], 100)).ShouldBe([2]);
        Indices(Seen(sight, centers[0], 102)).ShouldBe([0, 2]);
        Indices(Seen(sight, centers[3], 103)).ShouldBe([1, 3]);
    }

    [Test]
    public void OnlyRoomsJoinedDirectlyAreSeen()
    {
        RoomSight sight = Grid();
        Indices(Seen(sight, centers[0], 100, 103)).ShouldBe([0, 1]);
        Indices(Seen(sight, centers[1], 100, 103)).ShouldBe([0, 1, 3]);
        Indices(Seen(sight, centers[0], 100, 101, 102, 103)).ShouldBe([0, 1, 2]);
    }

    [Test]
    public void StandingInADoorwayCountsAsBothRooms()
    {
        RoomSight sight = Grid();
        Vector2 sideGap = new(400, 200);
        Indices(Seen(sight, sideGap, 100)).ShouldBe([0, 1]);
        Indices(Seen(sight, new Vector2(396, 200), 100)).ShouldBe([0, 1]);
        Indices(Seen(sight, new Vector2(404, 200), 100)).ShouldBe([0, 1]);
        Vector2 crossGap = new(200, 301);
        Indices(Seen(sight, crossGap, 102)).ShouldBe([0, 2]);

        // Both rooms are current, so what their other open doors lead to is seen too.
        Indices(Seen(sight, sideGap, 100, 103)).ShouldBe([0, 1, 3]);

        // Beside the wall away from the gap it is one room only, so a door elsewhere in the wall does not matter.
        Indices(Seen(sight, new Vector2(396, 270), 103)).ShouldBe([0]);
        Indices(Seen(sight, new Vector2(404, 270), 103)).ShouldBe([1, 3]);
    }

    [Test]
    public void StandingFlushAgainstAShutDoorNeverShowsTheRoomBeyond()
    {
        RoomSight sight = Grid();
        float flush = ZoneInfo.PartitionHalf + 0.5f;

        // Wall running front to back at x 400 with the door 100 at y 200: pressed against it from either side, in line with the gap or at its ends.
        foreach (float y in new[] { 200f, 175f, 225f, 172.5f, 227.5f })
        {
            Indices(Seen(sight, new Vector2(400 - flush, y))).ShouldBe([0], $"left of the shut door at y {y}");
            Indices(Seen(sight, new Vector2(400 + flush, y))).ShouldBe([1], $"right of the shut door at y {y}");
            Indices(Seen(sight, new Vector2(400 - flush, y), 100)).ShouldBe([0, 1], $"left of the open door at y {y}");
            Indices(Seen(sight, new Vector2(400 + flush, y), 100)).ShouldBe([0, 1], $"right of the open door at y {y}");
        }

        // Wall running side to side at y 300 with the door 102 at x 200: pressed against it from behind and from the front.
        foreach (float x in new[] { 200f, 175f, 225f })
        {
            Indices(Seen(sight, new Vector2(x, 300 - 6f))).ShouldBe([0], $"behind the shut door at x {x}");
            Indices(Seen(sight, new Vector2(x, 300 + 9f))).ShouldBe([2], $"in front of the shut door at x {x}");
            Indices(Seen(sight, new Vector2(x, 300 - 6f), 102)).ShouldBe([0, 2]);
            Indices(Seen(sight, new Vector2(x, 300 + 9f), 102)).ShouldBe([0, 2]);
        }
    }

    [Test]
    public void SlidingToExactlyThePartitionXKeepsOneRoomWhileTheDoorIsShut()
    {
        RoomSight sight = Grid();
        for (float x = 399f; x <= 401f; x += 0.25f)
        {
            int expected = x < 400f ? 0 : 1;
            Indices(Seen(sight, new Vector2(x, 200))).ShouldBe([expected], $"x {x}");
            Indices(Seen(sight, new Vector2(x, 450))).ShouldBe([expected + 2], $"x {x} in the front row");
        }

        Indices(Seen(sight, new Vector2(400, 200), 100)).ShouldBe([0, 1]);
    }

    [Test]
    public void ShutBarricadedAndBracedDoorsHideAndOpenOrBrokenOnesShow()
    {
        RoomSight sight = Grid();
        DoorState shut = new(70f);
        DoorState open = new(70f) { Open = true };
        DoorState barricaded = new(70f);
        barricaded.AddBarricade();
        DoorState braced = new(70f);
        braced.AddBrace(5, 1);
        DoorState broken = new(70f);
        broken.Hit(500f);
        DoorState[] states = [shut, open, barricaded, braced, broken];
        bool[] shows = [false, true, false, false, true];
        for (int i = 0; i < states.Length; i++)
        {
            bool[] visible = new bool[4];
            DoorState state = states[i];
            sight.Compute(centers[0], id => id == 100 && state.Passable, visible);
            visible[1].ShouldBe(shows[i], $"door state {i}");
            visible[0].ShouldBeTrue();
        }
    }

    [Test]
    public void ADoorwayWithoutADoorIsAlwaysOpen()
    {
        Doorway[] archway = [new(400, 200, 28, false, 102, 295)];
        RoomSight sight = new(grid.Take(2).ToArray(), archway);
        bool[] visible = new bool[2];
        sight.Compute(centers[0], _ => false, visible);
        visible.ShouldBe([true, true]);
    }

    [Test]
    public void ThreeRowsFormAChain()
    {
        RoomSection[] rows =
        [
            new(0, 400, RoomType.Hall, 1, 96, 250, 0),
            new(400, 800, RoomType.Hall, 2, 96, 250, 0),
            new(0, 400, RoomType.Hall, 3, 250, 420, 1),
            new(400, 800, RoomType.Hall, 4, 250, 420, 1),
            new(0, 400, RoomType.Hall, 5, 420, 600, 2),
            new(400, 800, RoomType.Hall, 6, 420, 600, 2),
        ];
        Doorway[] doors =
        [
            new(400, 170, 28, false, 102, 245) { DoorId = 1 },
            new(400, 330, 28, false, 255, 415) { DoorId = 2 },
            new(400, 510, 28, false, 425, 595) { DoorId = 3 },
            new(200, 250, 28, true, 14, 400) { DoorId = 4 },
            new(600, 250, 28, true, 400, 786) { DoorId = 5 },
            new(200, 420, 28, true, 14, 400) { DoorId = 6 },
            new(600, 420, 28, true, 400, 786) { DoorId = 7 },
        ];
        RoomSight sight = new(rows, doors);
        sight.FirstSide(3).ShouldBe(0);
        sight.SecondSide(3).ShouldBe(2);
        sight.FirstSide(6).ShouldBe(3);
        sight.SecondSide(6).ShouldBe(5);

        // The middle row sees the rows above and below only through their own doors.
        Vector2 middle = new(200, 330);
        Indices(Seen(sight, middle)).ShouldBe([2]);
        Indices(Seen(sight, middle, 4)).ShouldBe([0, 2]);
        Indices(Seen(sight, middle, 4, 6)).ShouldBe([0, 2, 4]);
        Indices(Seen(sight, middle, 2, 7)).ShouldBe([2, 3]);

        // The back row does not see the front row through the middle one.
        Indices(Seen(sight, new Vector2(200, 150), 4, 6)).ShouldBe([0, 2]);
        Indices(Seen(sight, new Vector2(200, 500), 4, 6)).ShouldBe([2, 4]);
    }

    [Test]
    public void AFloorWithOneRoomShowsEverything()
    {
        RoomSight sight = new(grid.Take(1).ToArray(), []);
        bool[] visible = new bool[1];
        sight.Compute(new Vector2(10, 10), _ => false, visible);
        visible[0].ShouldBeTrue();
    }

    [Test]
    public void PointsInWallsAndOutsideTheFloorFallBackToTheNearestRoom()
    {
        RoomSight sight = Grid();
        sight.SectionAt(200, 150).ShouldBe(0);
        sight.SectionAt(200, 40).ShouldBe(0);
        sight.SectionAt(-30, 150).ShouldBe(0);
        sight.SectionAt(900, 150).ShouldBe(1);
        sight.SectionAt(600, 700).ShouldBe(3);
        sight.SectionAt(400, 300).ShouldBe(3);
        sight.SectionAt(399.9f, 299.9f).ShouldBe(0);
    }

    [Test]
    public void EveryInteriorFloorOfTheSharedCitiesHasAWorkingRoomGraph()
    {
        int floors = 0;
        int multiRow = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.IsRoom && z.Sections.Count > 1))
            {
                floors++;
                multiRow += zone.Sections.Any(s => s.Row > 0) ? 1 : 0;
                RoomSight sight = new(zone.Sections, zone.Doorways);
                string where = $"seed {seed} {zone.Name}";
                for (int i = 0; i < sight.DoorwayCount; i++)
                {
                    sight.DoorwayAt(i).DoorId.ShouldBeGreaterThanOrEqualTo(0, where);
                    sight.FirstSide(i).ShouldBeGreaterThanOrEqualTo(0, where);
                    sight.SecondSide(i).ShouldBeGreaterThanOrEqualTo(0, where);
                    sight.FirstSide(i).ShouldNotBe(sight.SecondSide(i), where);
                }

                AllRoomsConnect(sight, where);
                CheckPoints(zone, sight, where);
            }
        }

        floors.ShouldBeGreaterThan(50);
        multiRow.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ShutDoorsOfTheSharedCitiesNeverShowTheRoomBeyondWhenPressedAgainstThem()
    {
        int checkedDoors = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.IsRoom && z.Sections.Count > 1))
            {
                RoomSight sight = new(zone.Sections, zone.Doorways);
                bool[] visible = new bool[sight.SectionCount];
                for (int i = 0; i < sight.DoorwayCount; i++)
                {
                    Doorway door = sight.DoorwayAt(i);
                    (Vector2 first, Vector2 second) = door.Horizontal
                        ? (new Vector2(door.X, door.Y - 6f), new Vector2(door.X, door.Y + Colliders.FrontMargin + 6f))
                        : (new Vector2(door.X - ZoneInfo.PartitionHalf - 0.5f, door.Y), new Vector2(door.X + ZoneInfo.PartitionHalf + 0.5f, door.Y));
                    string where = $"seed {seed} {zone.Name} door {door.DoorId}";
                    sight.Compute(first, static _ => false, visible);
                    Indices(visible).ShouldBe([sight.FirstSide(i)], where);
                    sight.Compute(second, static _ => false, visible);
                    Indices(visible).ShouldBe([sight.SecondSide(i)], where);
                    sight.Compute(first, static _ => true, visible);
                    visible[sight.SecondSide(i)].ShouldBeTrue(where);
                    checkedDoors++;
                }
            }
        }

        checkedDoors.ShouldBeGreaterThan(100);
    }

    private static void AllRoomsConnect(RoomSight sight, string where)
    {
        bool[] reached = new bool[sight.SectionCount];
        reached[0] = true;
        for (int pass = 0; pass < sight.SectionCount; pass++)
        {
            for (int i = 0; i < sight.DoorwayCount; i++)
            {
                reached[sight.FirstSide(i)] |= reached[sight.SecondSide(i)];
                reached[sight.SecondSide(i)] |= reached[sight.FirstSide(i)];
            }
        }

        reached.ShouldAllBe(r => r, where);
    }

    private static void CheckPoints(ZoneInfo zone, RoomSight sight, string where)
    {
        bool[] shut = new bool[sight.SectionCount];
        bool[] open = new bool[sight.SectionCount];
        int checkedPoints = 0;
        for (float x = zone.Floor.Position.X; x < zone.Floor.End.X; x += 40f)
        {
            for (float y = zone.Floor.Position.Y; y < zone.Floor.End.Y; y += 40f)
            {
                int section = sight.SectionAt(x, y);
                section.ShouldBeGreaterThanOrEqualTo(0, where);
                zone.Sections[section].ShouldBeSameAs(zone.SectionAt(x, y), where);
                sight.Compute(new Vector2(x, y), static _ => false, shut);
                sight.Compute(new Vector2(x, y), static _ => true, open);
                shut[section].ShouldBeTrue(where);
                open[section].ShouldBeTrue(where);
                shut.Count(v => v).ShouldBeLessThanOrEqualTo(3, where);
                open.Count(v => v).ShouldBeGreaterThanOrEqualTo(shut.Count(v => v), where);
                checkedPoints++;
            }
        }

        checkedPoints.ShouldBeGreaterThan(0, where);
    }
}
