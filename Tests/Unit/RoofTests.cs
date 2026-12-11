namespace Markwardt.ZombieSurvival;

public class RoofTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IEnumerable<BuildingInfo> Roofed(CityMap map)
        => map.Buildings.Where(b => b.HasRoof);

    [Test]
    public void TallBuildingsAlwaysGetStairsAndChurchesNeverGetARoof()
    {
        foreach (BuildingType type in new[] { BuildingType.Apartments, BuildingType.Tenement, BuildingType.Office, BuildingType.Highrise, BuildingType.Hotel, BuildingType.Clinic, BuildingType.School, BuildingType.PoliceStation, BuildingType.Bank, BuildingType.Library, BuildingType.Hospital })
        {
            for (int floors = 2; floors <= 4; floors++)
            {
                for (float roll = 0f; roll < 1f; roll += 0.05f)
                {
                    RoofPlan.Choose(type, floors, roll).ShouldBe(RoofAccess.Stairs, $"{type} {floors} floors");
                }
            }
        }

        foreach (BuildingType type in new[] { BuildingType.Church, BuildingType.Cathedral, BuildingType.Manor })
        {
            for (float roll = 0f; roll < 1f; roll += 0.05f)
            {
                RoofPlan.Choose(type, 2, roll).ShouldBe(RoofAccess.None, $"{type}");
            }
        }
    }

    [Test]
    public void LowBuildingsOnlyEverGetALadderAndMostGetNoRoof()
    {
        BuildingType[] low = [BuildingType.House, BuildingType.Cottage, BuildingType.CornerShop, BuildingType.Bakery, BuildingType.Bar, BuildingType.Diner, BuildingType.Pharmacy, BuildingType.Laundromat, BuildingType.Hardware, BuildingType.Garage];
        foreach (BuildingType type in low)
        {
            RoofPlan.IsLow(type).ShouldBeTrue($"{type}");
            int ladders = 0;
            for (int i = 0; i < 1000; i++)
            {
                RoofAccess access = RoofPlan.Choose(type, 1 + (i % 3), i / 1000f);
                access.ShouldNotBe(RoofAccess.Stairs, $"{type}");
                ladders += access == RoofAccess.Ladder ? 1 : 0;
            }

            ladders.ShouldBeGreaterThan(40, $"{type}");
            ladders.ShouldBeLessThan(260, $"{type}");
        }

        float average = low.Average(t => RoofPlan.RuleOf(t, 1).Ladder);
        average.ShouldBeInRange(0.1f, 0.2f);
        RoofPlan.IsLow(BuildingType.Warehouse).ShouldBeFalse();
        RoofPlan.RuleOf(BuildingType.Warehouse, 1).Ladder.ShouldBeGreaterThan(0f);
        RoofPlan.RuleOf(BuildingType.Foundry, 1).ShouldBe(RoofPlan.RuleOf(BuildingType.Warehouse, 1));
    }

    [Test]
    public void ChoiceIsPureAndRoofDepthFollowsTheSizeOfTheKind()
    {
        for (float roll = 0f; roll < 1f; roll += 0.01f)
        {
            RoofPlan.Choose(BuildingType.Warehouse, 1, roll).ShouldBe(RoofPlan.Choose(BuildingType.Warehouse, 1, roll));
            RoofPlan.Depth(BuildingType.House, roll).ShouldBeInRange(220, 300);
            RoofPlan.Depth(BuildingType.Highrise, roll).ShouldBeInRange(280, 380);
            RoofPlan.ZombieCount(roll).ShouldBeInRange(0, 3);
        }

        Enumerable.Range(0, 100).Count(i => RoofPlan.HasExtraLadder(i / 100f)).ShouldBe(13);
        Enumerable.Range(0, 100).Count(i => RoofPlan.ZombieCount(i / 100f) == 0).ShouldBeGreaterThan(50);
    }

    [Test]
    public void EveryRoofBelongsToItsBuildingAndIsJoinedToTheTopFloorOrTheStreet()
    {
        int roofs = 0;
        int ladderOnly = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Roofed(map))
            {
                ZoneInfo roof = map.Zones[building.Roof];
                roof.Kind.ShouldBe(ZoneKind.Roof);
                roof.IsRoom.ShouldBeFalse();
                roof.IsOutdoors.ShouldBeTrue();
                roof.IsStreetLike.ShouldBeFalse();
                roof.BuildingId.ShouldBe(building.Id);
                roof.Level.ShouldBe(building.Floors);
                roof.Name.ShouldBe($"{building.Name} Roof");
                roof.Width.ShouldBe(map.Zones[building.Rooms[0]].Width);
                building.Rooms.ShouldNotContain(roof.Id);
                building.Rooms.Count.ShouldBe(building.Floors);
                roof.District.ShouldBe(map.Zones[building.Street].District);
                GateInfo[] stairs = roof.Gates.Where(g => g.IsStairs).ToArray();
                GateInfo[] ladders = roof.Gates.Where(g => g.IsLadder).ToArray();
                if (building.RoofAccess == RoofAccess.Stairs)
                {
                    stairs.Length.ShouldBe(1);
                    GateInfo down = stairs[0];
                    down.Kind.ShouldBe(GateKind.StairsDown);
                    GateInfo up = map.Other(down);
                    up.Kind.ShouldBe(GateKind.StairsUp);
                    map.Zones[up.ZoneId].Level.ShouldBe(building.Floors - 1);
                    map.Zones[up.ZoneId].BuildingId.ShouldBe(building.Id);
                    up.DoorId.ShouldBe(down.DoorId);
                    map.HasDoor(up.DoorId).ShouldBeTrue();
                    ladders.Length.ShouldBeLessThanOrEqualTo(1);
                }
                else
                {
                    ladderOnly++;
                    building.RoofAccess.ShouldBe(RoofAccess.Ladder);
                    stairs.ShouldBeEmpty();
                    ladders.Length.ShouldBe(1);
                    RoofPlan.RuleOf(building.Type, building.Floors).Ladder.ShouldBeGreaterThan(0f, $"{building.Type}");
                }

                foreach (GateInfo ladder in ladders)
                {
                    ladder.Side.ShouldBe(GateSide.South);
                    ladder.HasDoor.ShouldBeFalse();
                    GateInfo street = map.Other(ladder);
                    street.Kind.ShouldBe(GateKind.RoofLadder);
                    street.Side.ShouldBe(GateSide.North);
                    street.ZoneId.ShouldBe(building.Street);
                    street.HasDoor.ShouldBeFalse();
                    street.Position.ShouldBeInRange(building.CenterX - (building.WallWidth / 2f), building.CenterX + (building.WallWidth / 2f));
                    Math.Abs(street.Position - building.DoorX).ShouldBeGreaterThan(building.DoorWidth / 2f + 40f);
                    map.Zones[street.ZoneId].Gates.Where(g => g.Id != street.Id && g.Side == GateSide.North).ShouldAllBe(g => Math.Abs(g.Position - street.Position) >= 36f);
                }

                roofs++;
            }
        }

        roofs.ShouldBeGreaterThan(60);
        ladderOnly.ShouldBeGreaterThan(2);
        ladderOnly.ShouldBeLessThan(roofs / 3);
    }

    [Test]
    public void BackLaddersJoinARoofToTheStreetBehindTheBuilding()
    {
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            int ladders = 0;
            foreach (GateInfo foot in map.Gates.Where(g => g.IsBackLadder && g.Side == GateSide.South))
            {
                GateInfo top = map.Other(foot);
                BuildingInfo building = map.Buildings[foot.BuildingId];
                ZoneInfo street = map.Zones[foot.ZoneId];
                ZoneInfo roof = map.Zones[top.ZoneId];
                top.Kind.ShouldBe(GateKind.BackLadder);
                top.Side.ShouldBe(GateSide.North);
                roof.Id.ShouldBe(building.Roof);
                street.Id.ShouldBe(building.Street - 1);
                foot.HasDoor.ShouldBeFalse();
                top.HasDoor.ShouldBeFalse();
                foot.Position.ShouldBeInRange(building.CenterX - (building.WallWidth / 2f), building.CenterX + (building.WallWidth / 2f));
                street.Gates.Where(g => g.Id != foot.Id && g.Side == GateSide.South).ShouldAllBe(g => Math.Abs(g.Position - foot.Position) > 100f, $"seed {seed} gate {foot.Id}");
                roof.Gates.Where(g => g.Id != top.Id && g.Side == GateSide.North).ShouldAllBe(g => Math.Abs(g.Position - top.Position) >= 96f, $"seed {seed} gate {top.Id}");
                street.CanStandBody(street.Arrival(foot), true).ShouldBeTrue($"seed {seed} foot {foot.Id}");
                roof.CanStandBody(roof.Arrival(top), true).ShouldBeTrue($"seed {seed} top {top.Id}");
                map.Distance(street.Id, roof.Id).ShouldBe(1);
                map.Distance(roof.Id, street.Id).ShouldBe(1);
                ladders++;
            }

            ladders.ShouldBeGreaterThanOrEqualTo(4, $"seed {seed}");
        }
    }

    [Test]
    public void RoofsAreReachableByRouteAndEveryGateAndContainerIsConnected()
    {
        int containers = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Roofed(map))
            {
                ZoneInfo roof = map.Zones[building.Roof];
                map.Distance(building.Street, roof.Id).ShouldBeGreaterThan(0, $"seed {seed} {building.Name}");
                map.Distance(roof.Id, building.Street).ShouldBeGreaterThan(0);
                GateInfo? first = map.NextGate(building.Street, roof.Id);
                first.ShouldNotBeNull();
                if (building.RoofAccess == RoofAccess.Ladder)
                {
                    first.Kind.ShouldBe(GateKind.RoofLadder);
                    map.Distance(building.Street, roof.Id).ShouldBe(1);
                }

                NavGrid grid = map.Navigation(roof.Id);
                int region = grid.Region(roof.Standing(roof.Gates[0]) + (roof.Gates[0].Side.Inward * 6f));
                region.ShouldBeGreaterThan(0);
                foreach (GateInfo gate in roof.Gates)
                {
                    grid.Region(roof.Standing(gate) + (gate.Side.Inward * 6f)).ShouldBe(region, $"seed {seed} gate {gate.Id}");
                    grid.Region(roof.Arrival(gate)).ShouldBe(region);
                }

                foreach (ContainerInfo container in roof.Containers)
                {
                    grid.Region(container.UsePoint).ShouldBe(region, $"seed {seed} {building.Name} {container.Name}");
                    StreetContainers.PropOf(roof, container).ShouldNotBeNull();
                    LootTable.IsStreetKind(container.Kind).ShouldBeTrue();
                    containers++;
                }
            }
        }

        containers.ShouldBeGreaterThan(60);
    }

    [Test]
    public void RoofBlockersStayOnTheFloorAndKeepTheGatesClear()
    {
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in Roofed(map))
            {
                ZoneInfo roof = map.Zones[building.Roof];
                Rect2 bounds = new(0f, 0f, roof.Width, roof.Height);
                foreach (Rect2 blocker in roof.Blockers)
                {
                    bounds.Encloses(blocker).ShouldBeTrue($"seed {seed} zone {roof.Id} blocker {blocker}");
                    blocker.End.Y.ShouldBeLessThanOrEqualTo(roof.Floor.End.Y + Colliders.FrontMargin + 0.01f);
                }

                foreach (GateInfo gate in roof.Gates)
                {
                    roof.CanStand(roof.Arrival(gate)).ShouldBeTrue($"seed {seed} gate {gate.Id} arrival blocked");
                    roof.CanStand(roof.Standing(gate) + (gate.Side.Inward * 6f)).ShouldBeTrue();
                }

                foreach (StreetProp prop in roof.StreetProps)
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    roof.Floor.Grow(2f).HasPoint(prop.Position).ShouldBeTrue($"{prop.Id} at {prop.Position}");
                    if (def.Blocks)
                    {
                        roof.Blockers.Any(b => b.HasPoint(new Vector2(prop.Position.X, prop.Position.Y - 1f))).ShouldBeTrue($"{prop.Id} is not blocked");
                    }
                }
            }
        }
    }

    [Test]
    public void RoofsAreTheSameWhenTheCityIsBuiltAgain()
    {
        CityMap again = CityMap.Generate(15);
        CityMap shared = TestCities.Get(15);
        Signature(again).ShouldBe(Signature(shared));
        Signature(again).Length.ShouldBeGreaterThan(200);
    }

    [Test]
    public void RoofContentIsModestAndUsesTheRoofCatalog()
    {
        foreach (string id in StreetPropCatalog.RoofIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            StreetArt.Prop(id, 1).Width.ShouldBe(def!.Width);
        }

        int dressed = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo roof in map.Zones.Where(z => z.IsRoof))
            {
                roof.StreetProps.Count.ShouldBeGreaterThan(2);
                roof.Containers.Count.ShouldBeLessThanOrEqualTo(6);
                dressed += roof.StreetProps.Any(p => p.Id == "roof_water_tank" || p.Id == "roof_antenna" || p.Id == "roof_skylight") ? 1 : 0;
            }
        }

        dressed.ShouldBeGreaterThan(10);
        RoofArt.Surface(0).Width.ShouldBe(RoofArt.SurfaceSize);
        RoofArt.Hut(1).Height.ShouldBe(RoofArt.HutSize.Y);
        RoofArt.Ladder(52, true).Height.ShouldBe(52);
    }

    private static string Signature(CityMap map)
        => string.Join("|", map.Buildings.Where(b => b.HasRoof).Select(b => $"{b.Id}:{b.Roof}:{b.RoofAccess}:{string.Join(",", map.Zones[b.Roof].StreetProps.Select(p => $"{p.Id}@{p.Position.X:0},{p.Position.Y:0}"))}:{string.Join(",", map.Zones[b.Roof].Gates.Select(g => $"{g.Kind}{g.Position:0}"))}"));

    [Test]
    public void NoFacadeIsTallerThanTheZoneShowsAboveTheBuildingLine()
    {
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Landmarks.Is(k) && (FacadeVariety.RoofShapesOf(k).Length > 0 || k is BuildingKind.Highrise or BuildingKind.Tenement)))
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                FacadePainter.Render(new FacadeSpec { Kind = kind, Seed = seed * 977, Width = FacadePainter.WidthRange(kind).Y, Ruin = seed % 4 }).H.ShouldBeLessThanOrEqualTo(CityMap.BaseY, $"{kind} {seed}");
            }
        }
    }
}
