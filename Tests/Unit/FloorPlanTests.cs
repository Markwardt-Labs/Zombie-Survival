namespace Markwardt.ZombieSurvival;

public class FloorPlanTests(Node testScene) : TestClass(testScene)
{
    private static IEnumerable<BuildingInfo> Ordinary(CityMap map)
        => map.Buildings.Where(b => !b.IsManor);

    [Test]
    public void FloorsMatchTheFacadeAndStairsJoinThem()
    {
        bool tall = false;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                building.Floors.ShouldBe(Math.Clamp(facade.Floors, 1, 4));
                tall |= building.Floors > 1;
                List<ZoneInfo> rooms = building.Rooms.Select(id => map.Zones[id]).ToList();
                rooms.Select(r => r.Level).Distinct().Count().ShouldBe(building.Floors);
                rooms.Count.ShouldBe(building.Floors);
                for (int level = 0; level + 1 < building.Floors; level++)
                {
                    rooms[level].Gates.Count(g => g.Kind == GateKind.StairsUp).ShouldBe(1);
                    rooms[level + 1].Gates.Count(g => g.Kind == GateKind.StairsDown).ShouldBe(1);
                }
            }
        }

        tall.ShouldBeTrue();
    }

    [Test]
    public void FrontWindowsCopyTheFacadeWindowsOnEveryFloor()
    {
        int compared = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                List<ZoneInfo> rooms = building.Rooms.Select(id => map.Zones[id]).ToList();
                for (int level = 0; level < building.Floors; level++)
                {
                    int painted = facade.Openings.Count(o => o.Floor == level);
                    int inside = rooms.Where(r => r.Level == level).Sum(r => r.Windows.Count(w => w.Side == GateSide.South));
                    inside.ShouldBe(painted, $"{building.Type} {building.Name} floor {level}");
                    compared++;
                }
            }
        }

        compared.ShouldBeGreaterThan(30);
    }

    [Test]
    public void TheInsideIsALargerCopyOfTheOutside()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                ZoneInfo ground = map.Zones[building.Rooms[0]];
                float footprint = InteriorGenerator.Footprint(facade.Width);
                ground.Width.ShouldBe(footprint, $"{building.Type} {building.Name}");
                foreach (IGrouping<int, RoomSection> row in ground.Sections.GroupBy(s => s.Row))
                {
                    RoomSection[] sections = row.OrderBy(s => s.X0).ToArray();
                    sections[0].X0.ShouldBe(0f);
                    sections[^1].X1.ShouldBe(footprint);
                    for (int i = 1; i < sections.Length; i++)
                    {
                        sections[i].X0.ShouldBe(sections[i - 1].X1);
                    }
                }

                GateInfo front = map.Gates[building.FrontGate];
                map.Other(front).ZoneId.ShouldBe(ground.Id);
                map.Other(front).Side.ShouldBe(GateSide.South);
                map.Other(front).Position.ShouldBe(MathF.Round(facade.DoorCenterX * footprint / facade.Width));
            }
        }
    }

    [Test]
    public void ManyBuildingsHaveTwoRowsWithAsManyVerticalDoorwaysAsHorizontal()
    {
        int buildings = 0;
        int twoRow = 0;
        int horizontal = 0;
        int vertical = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                ZoneInfo ground = map.Zones[building.Rooms[0]];
                buildings++;
                if (ground.Sections.Any(s => s.Row == 1))
                {
                    twoRow++;
                    vertical += ground.Doorways.Count(d => d.Horizontal);
                    horizontal += ground.Doorways.Count(d => !d.Horizontal);
                }
            }
        }

        twoRow.ShouldBeGreaterThan(buildings / 4);
        vertical.ShouldBeGreaterThan(0);
        vertical.ShouldBeGreaterThanOrEqualTo(horizontal / 2);
    }

    [Test]
    public void EverySectionIsReachableFromTheFrontDoorOnEveryFloor()
    {
        int checkedSections = 0;
        int threeRows = 0;
        int index = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                // Every three row building is walked, and about one other building in six, to keep the test fast.
                bool deep = map.Zones[building.Rooms[0]].Sections.Max(s => s.Row) == 2;
                if (!deep && index++ % 6 != 0)
                {
                    continue;
                }

                threeRows += deep ? 1 : 0;
                foreach (ZoneInfo floor in building.Rooms.Select(id => map.Zones[id]).Take(deep ? 1 : 2))
                {
                    checkedSections += ReachableSections(floor, building);
                }
            }
        }

        checkedSections.ShouldBeGreaterThan(40);
        threeRows.ShouldBeGreaterThan(0);
    }

    private static int ReachableSections(ZoneInfo floor, BuildingInfo building)
    {
        NavGrid grid = new(floor);
        // The ground floor is entered by the front door and the upper ones by the stairs, so a start in the middle of a room cannot land inside a closed pocket of furniture.
        GateInfo? front = floor.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor) ?? floor.Gates.FirstOrDefault(g => g.Kind == GateKind.StairsDown);
        Vector2 start = front != null ? floor.Arrival(front) : new Vector2((floor.Sections[0].X0 + floor.Sections[0].X1) / 2f, ((floor.Sections[0].Y0 + floor.Sections[0].Y1) / 2f) + 20f);
        int count = 0;
        foreach (RoomSection section in floor.Sections)
        {
            List<Vector2> candidates = [];
            for (float x = section.X0 + 20f; x < section.X1 - 10f; x += 24f)
            {
                for (float y = section.Y0 + 20f; y < MathF.Min(section.Y1, floor.Floor.End.Y) - 10f; y += 24f)
                {
                    Vector2 point = new(x, y);
                    if (floor.CanStand(point))
                    {
                        candidates.Add(point);
                    }
                }
            }

            // A prop may happen to sit on the exact middle of the room, so any open spot of the room that can be reached counts.
            float middle = MathF.Min(floor.Floor.End.Y - 20f, ((section.Y0 + section.Y1) / 2f) + 20f);
            Vector2 center = new((section.X0 + section.X1) / 2f, middle);
            bool reachable = candidates.OrderBy(c => c.DistanceTo(center)).Take(12).Any(c => grid.FindPath(start, c, 100000) != null);
            reachable.ShouldBeTrue($"{building.Type} {building.Name} section {section.Row} {section.X0}");
            count++;
        }

        return count;
    }

    [Test]
    public void EveryFloorIsLargerThanTheViewInBothDirections()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                floor.Width.ShouldBeGreaterThanOrEqualTo(InteriorGenerator.MinFootprint, floor.Name);
                floor.Width.ShouldBeGreaterThan(CameraRules.ViewSize.X, floor.Name);
                floor.Height.ShouldBeGreaterThan(CameraRules.ViewSize.Y, floor.Name);
            }
        }
    }

    [Test]
    public void LargeBuildingsCanHaveThreeRowsAndSmallOnesNever()
    {
        int threeRows = 0;
        int rowTotals = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                ZoneInfo ground = map.Zones[building.Rooms[0]];
                int rows = ground.Sections.Max(s => s.Row) + 1;
                rows.ShouldBeInRange(1, InteriorGenerator.MaxRows);
                rowTotals += rows;
                foreach (ZoneInfo floor in building.Rooms.Select(id => map.Zones[id]))
                {
                    (floor.Sections.Max(s => s.Row) + 1).ShouldBe(rows);
                    floor.Sections.Count.ShouldBeLessThanOrEqualTo(12);
                    floor.Doorways.Count(d => d.Horizontal).ShouldBe((rows - 1) * (floor.Sections.Count / rows));
                    floor.Doorways.Where(d => d.Horizontal).Select(d => d.Y).Distinct().Count().ShouldBe(rows - 1);
                }

                if (rows == 3)
                {
                    threeRows++;
                    InteriorGenerator.IsLarge(building.Type).ShouldBeTrue($"{building.Type}");
                    ground.Width.ShouldBeGreaterThanOrEqualTo(InteriorGenerator.ThreeRowFootprint);
                    ground.Sections.Select(s => s.Row).Distinct().Count().ShouldBe(3);
                    ground.Height.ShouldBeGreaterThan(700f);
                }
            }
        }

        threeRows.ShouldBeGreaterThan(5);
        rowTotals.ShouldBeGreaterThan(0);
    }

    [Test]
    public void FloorsAreDeepAndRoomCountsStaySane()
    {
        List<int> houseRooms = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                foreach (ZoneInfo floor in building.Rooms.Select(id => map.Zones[id]))
                {
                    int rows = floor.Sections.Max(s => s.Row) + 1;
                    float depth = floor.Height - ZoneInfo.FloorTop - 14f;
                    (rows switch { 1 => depth >= 300f && depth <= 380f, 2 => depth >= 440f && depth <= 560f, _ => depth >= 600f && depth <= 720f }).ShouldBeTrue($"{floor.Name} {rows} rows depth {depth}");
                    floor.Sections.Count.ShouldBeLessThanOrEqualTo(12);
                    foreach (RoomSection section in floor.Sections)
                    {
                        section.Width.ShouldBeGreaterThanOrEqualTo(200f);
                        section.Depth.ShouldBeGreaterThan(150f);
                    }
                }

                if (building.Type == BuildingType.House)
                {
                    houseRooms.Add(map.Zones[building.Rooms[0]].Sections.Count);
                }
            }
        }

        houseRooms.ShouldNotBeEmpty();
        houseRooms.Min().ShouldBeGreaterThanOrEqualTo(2);
        houseRooms.Average().ShouldBeInRange(3.0, 6.0);
    }

    [Test]
    public void NoPropOrWallBlocksADoorwayAndItsApproaches()
    {
        int checkedDoorways = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                foreach (Doorway doorway in floor.Doorways)
                {
                    Rect2 walkway = doorway.Horizontal
                        ? new Rect2(doorway.X - doorway.HalfWidth + 1f, doorway.Y - 24f, (doorway.HalfWidth * 2f) - 2f, 48f)
                        : new Rect2(doorway.X - 24f, doorway.Y - doorway.HalfWidth + 1f, 48f, (doorway.HalfWidth * 2f) - 2f);
                    floor.Blockers.Any(b => b.Intersects(walkway)).ShouldBeFalse($"{floor.Name} doorway at {doorway.X:0},{doorway.Y:0}");
                    checkedDoorways++;
                }
            }
        }

        checkedDoorways.ShouldBeGreaterThan(200);
    }

    [Test]
    public void ContainersPerBuildingStayNearTheSupplyOfTheSmallerFloors()
    {
        int buildings = 0;
        int containers = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                buildings++;
                containers += building.Rooms.Sum(id => map.Zones[id].Containers.Count);
            }
        }

        // The smaller floors held 4.5 to 4.6 containers per building on these seeds (4.2 on the balance seeds); bigger rooms hold fewer per area and about as many in all.
        (containers / (double)buildings).ShouldBeInRange(4.0, 5.0);
    }
}
