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
                building.Rooms.Count.ShouldBeGreaterThanOrEqualTo(2);
                building.Rooms.Sum(id => map.Zones[id].Containers.Count).ShouldBeGreaterThanOrEqualTo(4);
                HashSet<int> reached = [building.Rooms[0]];
                Queue<int> queue = new([building.Rooms[0]]);
                while (queue.Count > 0)
                {
                    foreach (GateInfo gate in map.Zones[queue.Dequeue()].Gates.Where(g => g.Kind == GateKind.RoomDoor || g.IsStairs))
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
    public void RoomDoorsCanBeOpenedBetweenNeighbours()
    {
        CityMap map = CityMap.Generate(14);
        foreach (GateInfo gate in map.Gates.Where(g => g.Kind == GateKind.RoomDoor))
        {
            gate.HasDoor.ShouldBeTrue();
            map.Zones[gate.ZoneId].BuildingId.ShouldBe(map.Zones[map.Other(gate).ZoneId].BuildingId);
            if (gate.Side.IsHorizontalEdge)
            {
                map.Other(gate).Position.ShouldBe(gate.Position);
            }
            else
            {
                map.Other(gate).Position.ShouldBe(gate.Position);
            }
        }
    }

    [Test]
    public void ManorHasEveryFacilityAcrossItsSixRooms()
    {
        CityMap map = CityMap.Generate(3);
        BuildingInfo manor = map.Buildings[map.Manor.BuildingId];
        manor.Rooms.Count.ShouldBe(6);
        IEnumerable<PlacedProp> props = manor.Rooms.SelectMany(id => map.Zones[id].Props);
        foreach (ManorSpecial special in new[] { ManorSpecial.Stash, ManorSpecial.Ledger, ManorSpecial.Bed, ManorSpecial.Workbench, ManorSpecial.Kitchen })
        {
            props.Any(p => p.Special == (int)special).ShouldBeTrue();
        }

        map.Gates[map.Manor.HouseGate].Kind.ShouldBe(GateKind.HouseDoor);
        map.Other(map.Gates[map.Manor.HouseGate]).ZoneId.ShouldBe(manor.Rooms[0]);
    }
}
