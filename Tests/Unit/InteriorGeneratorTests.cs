namespace Markwardt.ZombieSurvival;

public class InteriorGeneratorTests(Node testScene) : TestClass(testScene)
{
    private static string Describe(CityMap map, BuildingInfo building)
        => string.Join("|", building.Rooms.Select(id => $"{map.Zones[id].RoomType}:{map.Zones[id].Width}:" + string.Join(",", map.Zones[id].Props.Select(p => $"{p.Def.Id}@{p.X:0}"))));

    [Test]
    public void EveryKindOfBuildingGetsConnectedRoomsWithLoot()
    {
        HashSet<BuildingType> seen = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                seen.Add(building.Type);
                building.Rooms.Count.ShouldBe(building.Floors);
                building.Rooms.Sum(id => map.Zones[id].Containers.Count).ShouldBeGreaterThanOrEqualTo(3, $"{building.Type} {building.Name}");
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

                reached.Count.ShouldBe(building.Rooms.Count + (building.HasRoof && building.RoofAccess == RoofAccess.Stairs ? 1 : 0));
            }
        }

        seen.Count.ShouldBeGreaterThan(14);
    }

    [Test]
    public void RoomsAreSizedAndFurnished()
    {
        CityMap map = TestCities.Get(15);
        foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
        {
            room.Width.ShouldBeGreaterThanOrEqualTo(InteriorGenerator.MinFootprint);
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
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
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
        CityMap map = TestCities.Get(15);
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
        CityMap map = TestCities.Get(4);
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

    [Test]
    public void EveryLayoutPropExistsAndHasItsOwnPainter()
    {
        foreach (string id in InteriorGenerator.LayoutIds())
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Width.ShouldBeGreaterThan(0);
        }

        foreach (PropDef def in PropCatalog.All.Where(d => !d.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            InteriorArt.HasPainter(def.Id).ShouldBeTrue(def.Id);
        }
    }

    [Test]
    public void MostFurnitureIsScenerySoOnlyAFewThingsCanBeSearched()
    {
        int props = 0;
        int searchable = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                props += floor.Props.Count(p => p.Def.Placement != PropPlacement.Flat);
                searchable += floor.Containers.Count;
                floor.Containers.Count.ShouldBeLessThanOrEqualTo(5, $"{floor.Name}");
                foreach (ContainerInfo container in floor.Containers)
                {
                    floor.Props[container.PropIndex].ContainerId.ShouldBe(container.Id);
                    floor.Props[container.PropIndex].Def.Container.ShouldBe(container.Kind);
                }
            }
        }

        props.ShouldBeGreaterThan(searchable * 8);
        searchable.ShouldBeGreaterThan(20);
    }

    [Test]
    public void EverySearchableGivesSomething()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(k => k != ContainerKind.None))
        {
            foreach (BuildingType building in Enum.GetValues<BuildingType>())
            {
                for (int i = 0; i < 60; i++)
                {
                    LootTable.Roll(new SeededRandom(i), kind, building).ShouldNotBeEmpty($"{kind} in {building}");
                }
            }
        }
    }

    [Test]
    public void BoxesOnlyAppearWhereStockIsKept()
    {
        string[] boxes = ["boxes", "crate_stack", "pallet_boxes", "cardboard_stack", "barrels"];
        int buildings = 0;
        int withBoxes = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                buildings++;
                bool any = false;
                foreach (ZoneInfo floor in building.Rooms.Select(id => map.Zones[id]))
                {
                    foreach (RoomSection section in floor.Sections)
                    {
                        bool has = floor.Props.Any(p => boxes.Contains(p.Def.Id) && p.X >= section.X0 && p.X < section.X1 && p.FootY >= section.Y0 && p.FootY <= section.Y1 + 2f);
                        if (has)
                        {
                            section.Type.ShouldBeOneOf(RoomType.Storage, RoomType.Garage, RoomType.Workshop);
                            any = true;
                        }
                    }
                }

                withBoxes += any ? 1 : 0;
            }
        }

        withBoxes.ShouldBeLessThan(buildings / 3);
    }

    [Test]
    public void RoomsOfOneKindAreFurnishedInDifferentWays()
    {
        Dictionary<RoomType, List<string>> layouts = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                foreach (RoomSection section in floor.Sections)
                {
                    string layout = string.Join(",", floor.Props.Where(p => p.X >= section.X0 && p.X < section.X1 && p.FootY >= section.Y0 && p.FootY <= section.Y1 + 2f).OrderBy(p => p.X).Select(p => p.Def.Id));
                    if (!layouts.TryAdd(section.Type, [layout]))
                    {
                        layouts[section.Type].Add(layout);
                    }
                }
            }
        }

        foreach ((RoomType type, List<string> list) in layouts.Where(l => l.Value.Count >= 8))
        {
            list.Distinct().Count().ShouldBeGreaterThan(list.Count * 2 / 3, $"{type}");
        }

        layouts[RoomType.Living].Distinct().Count().ShouldBeGreaterThan(3);
        PropCatalog.All.Count.ShouldBeGreaterThan(150);
    }
}
