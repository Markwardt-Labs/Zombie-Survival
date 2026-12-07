namespace Markwardt.ZombieSurvival;

public class InteriorGeneratorTests(Node testScene) : TestClass(testScene)
{
    private static string Describe(CityMap map, BuildingInfo building)
        => string.Join("|", building.Rooms.Select(id => $"{map.Zones[id].RoomType}:{map.Zones[id].Width}:" + string.Join(",", map.Zones[id].Props.Select(p => $"{p.Def.Id}@{p.X:0}"))));

    [Test]
    public void EveryKindOfBuildingGetsConnectedRoomsWithLoot()
    {
        HashSet<BuildingType> seen = [];
        foreach (int seed in new[] { 2, 3, 4, 5, 6 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                seen.Add(building.Type);
                building.Rooms.Count.ShouldBe(building.Floors);
                building.Rooms.Sum(id => map.Zones[id].Containers.Count).ShouldBeGreaterThanOrEqualTo(4);
                HashSet<int> reached = [building.Rooms[0]];
                Queue<int> queue = new([building.Rooms[0]]);
                while (queue.Count > 0)
                {
                    foreach (GateInfo gate in map.Zones[queue.Dequeue()].Gates.Where(g => g.IsStairs))
                    {
                        int next = map.Other(gate).ZoneId;
                        if (reached.Add(next))
                        {
                            queue.Enqueue(next);
                        }
                    }
                }

                reached.Count.ShouldBe(building.Rooms.Count);
            }
        }

        seen.Count.ShouldBeGreaterThan(14);
    }

    [Test]
    public void RoomsAreSizedAndFurnished()
    {
        CityMap map = CityMap.Generate(9);
        foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
        {
            room.Width.ShouldBeGreaterThanOrEqualTo(200);
            room.Props.Count.ShouldBeGreaterThan(1, $"{room.RoomType} in {room.Name}");
            room.Gates.Count.ShouldBeGreaterThan(0);
            room.Gates.Select(g => (g.Side, g.Position)).Distinct().Count().ShouldBe(room.Gates.Count);
        }
    }

    [Test]
    public void SameSeedGivesSameRoomsAndDifferentSeedsDiffer()
    {
        CityMap a = CityMap.Generate(5);
        CityMap b = CityMap.Generate(5);
        CityMap c = CityMap.Generate(6);
        Describe(a, a.Buildings[3]).ShouldBe(Describe(b, b.Buildings[3]));
        Describe(a, a.Buildings[3]).ShouldNotBe(Describe(c, c.Buildings[3]));
    }

    [Test]
    public void RoomsOfAFloorShareOneZoneAndJoinThroughDoorways()
    {
        int partitions = 0;
        foreach (int seed in new[] { 14, 15 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom))
            {
                int rowCount = floor.Sections.Count == 0 ? 1 : floor.Sections.Max(s => s.Row) + 1;
                int columnCount = floor.Sections.Count / rowCount;
                floor.Doorways.Count.ShouldBe((rowCount * (columnCount - 1)) + (columnCount * (rowCount - 1)));
                foreach (Doorway doorway in floor.Doorways)
                {
                    partitions++;
                    Vector2 along = doorway.Horizontal ? new Vector2(doorway.HalfWidth + 6f, 0f) : new Vector2(0f, doorway.HalfWidth + 6f);
                    Vector2 across = doorway.Horizontal ? new Vector2(0f, 24f) : new Vector2(40f, 0f);
                    floor.CanStand(new Vector2(doorway.X, doorway.Y)).ShouldBeTrue($"{floor.Name} doorway");
                    floor.CanStand(new Vector2(doorway.X, doorway.Y) - along).ShouldBeFalse($"{floor.Name} wall beside the doorway");
                    floor.CanStand(new Vector2(doorway.X, doorway.Y) + along).ShouldBeFalse($"{floor.Name} wall beside the doorway");
                    floor.LineClear(new Vector2(doorway.X, doorway.Y) - across, new Vector2(doorway.X, doorway.Y) + across).ShouldBeTrue();
                }

                foreach (GateInfo gate in floor.Gates)
                {
                    gate.IsStairs.ShouldBe(gate.Kind is GateKind.StairsUp or GateKind.StairsDown);
                }
            }
        }

        partitions.ShouldBeGreaterThan(10);
    }

    [Test]
    public void ZombiesCanFindTheWayThroughDoorways()
    {
        CityMap map = CityMap.Generate(9);
        int routes = 0;
        foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && z.Sections.Count > 1))
        {
            NavGrid grid = map.Navigation(floor.Id);
            Doorway doorway = floor.Doorways[0];
            Vector2 left = new(doorway.X - 60f, doorway.Y - 40f);
            Vector2 right = new(doorway.X + 60f, doorway.Y + 40f);
            if (!floor.CanStand(left) || !floor.CanStand(right))
            {
                continue;
            }

            grid.FindPath(left, right).ShouldNotBeNull($"{floor.Name} route through the doorway");
            routes++;
        }

        routes.ShouldBeGreaterThan(3);
    }

    [Test]
    public void ManorHasEveryFacilityAcrossItsSixRooms()
    {
        CityMap map = CityMap.Generate(3);
        BuildingInfo manor = map.Buildings[map.Manor.BuildingId];
        manor.Rooms.Count.ShouldBe(2);
        manor.Rooms.Sum(id => map.Zones[id].Sections.Count).ShouldBe(6);
        IEnumerable<PlacedProp> props = manor.Rooms.SelectMany(id => map.Zones[id].Props);
        foreach (ManorSpecial special in new[] { ManorSpecial.Stash, ManorSpecial.Ledger, ManorSpecial.Bed, ManorSpecial.Workbench, ManorSpecial.Kitchen })
        {
            props.Any(p => p.Special == (int)special).ShouldBeTrue();
        }

        map.Gates[map.Manor.HouseGate].Kind.ShouldBe(GateKind.HouseDoor);
        map.Other(map.Gates[map.Manor.HouseGate]).ZoneId.ShouldBe(manor.Rooms[0]);
    }
}
