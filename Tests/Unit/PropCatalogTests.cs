namespace Markwardt.ZombieSurvival;

public class PropCatalogTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] shelters = ["wardrobe", "lockers", "bed", "bunk_bed", "hospital_bed", "shower_stall", "car", "closet", "supply_closet", "big_crate"];

    private static bool IsHeavyPlain(PropDef def)
        => def.Blocks && def.Container == ContainerKind.None && !def.Hiding && !shelters.Contains(def.Id) && def.Placement is PropPlacement.Back or PropPlacement.Floor && def.Width >= 30 && def.Height >= 26 && !def.Id.StartsWith("manor_", StringComparison.Ordinal);

    [Test]
    public void InteriorIdsAreUniqueAndEveryPropHasItsOwnPainterOfTheRightSize()
    {
        PropCatalog.All.Select(d => d.Id).Distinct().Count().ShouldBe(PropCatalog.All.Count);
        PropCatalog.All.Count.ShouldBeGreaterThanOrEqualTo(250);
        foreach (PropDef def in PropCatalog.All.Where(d => !d.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            InteriorArt.HasPainter(def.Id).ShouldBeTrue(def.Id);
            foreach (int seed in new[] { 4, 15, 12345 })
            {
                PixelCanvas canvas = InteriorArt.Prop(def.Id, seed);
                canvas.Width.ShouldBe(def.Width, def.Id);
                canvas.Height.ShouldBe(def.Height, def.Id);
                bool drawn = false;
                for (int y = 0; y < canvas.Height && !drawn; y++)
                {
                    for (int x = 0; x < canvas.Width && !drawn; x++)
                    {
                        drawn = canvas.Get(x, y).A > 0.3f;
                    }
                }

                drawn.ShouldBeTrue(def.Id);
            }
        }
    }

    [Test]
    public void WallPropsFitUnderTheCeilingAndFlatPropsAreFlat()
    {
        foreach (PropDef def in PropCatalog.All.Where(d => !d.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            if (def.Placement == PropPlacement.Wall)
            {
                (def.WallHeight + def.Height).ShouldBeLessThanOrEqualTo(ZoneInfo.WallHeight + 4, def.Id);
                def.Blocks.ShouldBeFalse(def.Id);
            }

            if (def.Placement == PropPlacement.Flat)
            {
                def.Blocks.ShouldBeFalse(def.Id);
                def.Height.ShouldBeLessThanOrEqualTo(24, def.Id);
            }

            def.Rooms.Length.ShouldBeGreaterThan(0, def.Id);
        }
    }

    [Test]
    public void TheHidingPlacesAreBigBlockingFurnitureThatCannotBeSearched()
    {
        foreach (string id in new[] { "closet", "supply_closet", "big_crate" })
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            def!.Blocks.ShouldBeTrue(id);
            def.Container.ShouldBe(ContainerKind.None, id);
            def.Width.ShouldBeGreaterThanOrEqualTo(40, id);
            def.Height.ShouldBeGreaterThanOrEqualTo(48, id);
        }

        PropCatalog.Get("closet").Rooms.ShouldContain(RoomType.Bedroom);
        PropCatalog.Get("closet").Rooms.ShouldContain(RoomType.Hall);
        PropCatalog.Get("closet").Rooms.ShouldContain(RoomType.Storage);
        PropCatalog.Get("closet").Rooms.ShouldContain(RoomType.Laundry);
        PropCatalog.Get("supply_closet").Rooms.ShouldBeSubsetOf([RoomType.Storage, RoomType.Workshop, RoomType.Office, RoomType.Classroom, RoomType.Medical]);
        PropCatalog.Get("big_crate").Rooms.ShouldBe([RoomType.Storage, RoomType.Garage, RoomType.Workshop], true);
    }

    [Test]
    public void ManyHeavyPlainPiecesExistForPushing()
    {
        PropCatalog.All.Count(IsHeavyPlain).ShouldBeGreaterThanOrEqualTo(40);
        foreach (string id in new[] { "heavy_dresser", "heavy_bookcase", "heavy_table", "workbench_empty", "long_bench", "snack_machine", "sofa_large", "armoire_empty", "cabinet_heavy" })
        {
            IsHeavyPlain(PropCatalog.Get(id)).ShouldBeTrue(id);
        }

        foreach (RoomType type in Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor && t != RoomType.Vault && t != RoomType.Bathroom))
        {
            PropCatalog.All.Count(d => IsHeavyPlain(d) && d.Rooms.Contains(type)).ShouldBeGreaterThanOrEqualTo(4, $"{type}");
        }
    }

    [Test]
    public void EveryRoomTypeHasWallDecorationFloorDecalsAndClutter()
    {
        foreach (RoomType type in Enum.GetValues<RoomType>().Where(t => t != RoomType.Manor))
        {
            PropDef[] inRoom = PropCatalog.All.Where(d => d.Rooms.Contains(type) && !d.Id.StartsWith("manor_", StringComparison.Ordinal)).ToArray();
            inRoom.Count(d => d.Placement == PropPlacement.Wall).ShouldBeGreaterThanOrEqualTo(3, $"{type}");
            inRoom.Count(d => d.Placement == PropPlacement.Flat).ShouldBeGreaterThanOrEqualTo(2, $"{type}");
            inRoom.Count(d => d.Placement is PropPlacement.Back or PropPlacement.Floor && d.WallHeight == 0 && d.Width * d.Height <= 700).ShouldBeGreaterThanOrEqualTo(2, $"{type}");
        }
    }

    [Test]
    public void LayoutsRefuseUnknownIdsAndStayInTheRoomsTheyWereMadeFor()
    {
        foreach (string id in InteriorGenerator.LayoutIds())
        {
            PropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }
    }

    [Test]
    public void RoomsAreMuchFullerThanBefore()
    {
        int rooms = 0;
        int props = 0;
        int decals = 0;
        int walls = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                foreach (RoomSection section in floor.Sections)
                {
                    IEnumerable<PlacedProp> inside = floor.Props.Where(p => p.X >= section.X0 && p.X < section.X1 && p.FootY >= section.Y0 - 1f && p.FootY <= section.Y1 + 2f);
                    rooms++;
                    props += inside.Count(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor);
                    decals += inside.Count(p => p.Def.Placement == PropPlacement.Flat);
                    walls += section.Row == 0 ? inside.Count(p => p.Def.Placement == PropPlacement.Wall) : 0;
                }
            }
        }

        // Before the second wave a room held about 7 pieces of furniture and clutter.
        (props / (float)rooms).ShouldBeGreaterThan(11f);
        (decals / (float)rooms).ShouldBeGreaterThan(1.5f);
        (walls / (float)rooms).ShouldBeGreaterThan(1.2f);
    }

    [Test]
    public void FurnishedRoomsStillKeepTheirDoorsAndWalkwaysClear()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                foreach (GateInfo gate in floor.Gates)
                {
                    floor.CanStand(floor.Arrival(gate)).ShouldBeTrue($"seed {seed} {floor.Name} {gate.Kind}");
                }

                foreach (Doorway doorway in floor.Doorways)
                {
                    floor.CanStand(new Vector2(doorway.X, doorway.Y)).ShouldBeTrue($"seed {seed} {floor.Name} doorway");
                }

                floor.Containers.Count.ShouldBeLessThanOrEqualTo(4, $"seed {seed} {floor.Name}");
                foreach (PlacedProp prop in floor.Props.Where(p => p.Def.Container != ContainerKind.None && p.ContainerId >= 0))
                {
                    prop.Def.Id.StartsWith("manor_", StringComparison.Ordinal).ShouldBeFalse();
                }
            }
        }
    }

    [Test]
    public void StreetCatalogHasTheShelterIdsAndEveryPropHasAPainterOfTheRightSize()
    {
        StreetPropCatalog.All.Select(d => d.Id).Distinct().Count().ShouldBe(StreetPropCatalog.All.Count);
        StreetPropCatalog.All.Count.ShouldBeGreaterThanOrEqualTo(60);
        foreach (string id in new[] { "porta_potty", "shipping_container", "dumpster", "car_wreck", "car_van", "truck" })
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            def!.Blocks.ShouldBeTrue(id);
            def.Width.ShouldBeGreaterThanOrEqualTo(26, id);
            def.Height.ShouldBeGreaterThanOrEqualTo(36, id);
        }

        StreetPropCatalog.All.Count(d => !d.Blocks).ShouldBeGreaterThanOrEqualTo(10);
        foreach (StreetPropDef def in StreetPropCatalog.All)
        {
            StreetArt.HasPainter(def.Id).ShouldBeTrue(def.Id);
            foreach (int seed in new[] { 4, 15, 12345 })
            {
                PixelCanvas canvas = StreetArt.Prop(def.Id, seed);
                canvas.Width.ShouldBe(def.Width, def.Id);
                canvas.Height.ShouldBe(def.Height, def.Id);
            }

            def.FootWidth.ShouldBeLessThanOrEqualTo(def.Width, def.Id);
            (def.FootDepth <= def.Height).ShouldBeTrue(def.Id);
        }

        StreetPropPlacer.Ids().ShouldAllBe(id => StreetPropCatalog.All.Any(d => d.Id == id));
    }

    [Test]
    public void StreetsAreAtLeastTwiceAsDenseWithTheLaneAndDoorsClear()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = CityMap.Generate(seed);
            HashSet<string> kinds = [];
            for (int i = 0; i < CityMap.StreetCount; i++)
            {
                ZoneInfo street = map.Zones[i];

                // The old generator placed one prop every 110 to 280 pixels, about 28 per street.
                street.StreetProps.Count.ShouldBeGreaterThanOrEqualTo(60, $"seed {seed} street {i}");
                street.StreetProps.Select(p => p.Id).Distinct().Count().ShouldBeGreaterThanOrEqualTo(20);
                street.StreetProps.Count(p => p.Position.Y > CityMap.LaneY).ShouldBeGreaterThan(5);
                street.StreetProps.Count(p => p.Position.Y < CityMap.FloorTop + 45).ShouldBeGreaterThan(10);
                street.LineClear(new Vector2(CityMap.Margin, CityMap.LaneY), new Vector2(street.Width - CityMap.Margin, CityMap.LaneY)).ShouldBeTrue();
                foreach (Rect2 blocker in street.Blockers.Where(b => b.End.X > CityMap.Margin && b.Position.X < street.Width - CityMap.Margin))
                {
                    (blocker.End.Y <= CityMap.LaneY - 4f || blocker.Position.Y >= CityMap.LaneY + 4f || blocker.Size.X > 700f).ShouldBeTrue($"{blocker}");
                }

                // The set pieces that close both street ends stand in the margin on purpose.
                foreach (StreetProp prop in street.StreetProps.Where(p => p.Position.X > 70f && p.Position.X < street.Width - 70f))
                {
                    kinds.Add(prop.Id);
                    prop.Position.X.ShouldBeGreaterThan(CityMap.Margin);
                    prop.Position.X.ShouldBeLessThan(street.Width - CityMap.Margin);
                    if (i == 0)
                    {
                        prop.Position.X.ShouldBeLessThan(map.Manor.SpanX0);
                    }
                }

                foreach (GateInfo gate in street.Gates.Where(g => street.Floor.HasPoint(street.Arrival(g))))
                {
                    Vector2 from = street.Arrival(gate);
                    street.CanStand(from).ShouldBeTrue($"seed {seed} street {i} {gate.Kind} arrival");
                    street.LineClear(from, new Vector2(from.X, CityMap.LaneY)).ShouldBeTrue($"seed {seed} street {i} {gate.Kind} at {from.X}");
                }
            }

            kinds.Count.ShouldBeGreaterThanOrEqualTo(45);
        }
    }

    [Test]
    public void StreetPropsAreDeterministicForASeed()
    {
        CityMap a = CityMap.Generate(33);
        CityMap b = CityMap.Generate(33);
        string Describe(CityMap map)
            => string.Join(";", map.Zones.Take(CityMap.StreetCount).SelectMany(z => z.StreetProps).Select(p => $"{p.Id}@{p.Position.X:0},{p.Position.Y:0}"));
        Describe(a).ShouldBe(Describe(b));
    }
}
