namespace Markwardt.ZombieSurvival;

public class CityMapTests(Node testScene) : TestClass(testScene)
{
    private static string Describe(CityMap map)
        => string.Join(";", map.Buildings.Select(b => $"{b.Type}{b.Width}{b.CenterX}{b.Infestation}")) + "|" + string.Join(";", map.Gates.Select(g => $"{g.ZoneId}{g.Side}{g.Position}{g.Kind}"));

    [Test]
    public void SameSeedGivesSameCity()
        => Describe(CityMap.Generate(42)).ShouldBe(Describe(CityMap.Generate(42)));

    [Test]
    public void ACityGeneratedOnAWorkerThreadIsTheSameCity()
    {
        LoadProgress progress = new();
        CityMap worker = Task.Run(() => CityMap.Generate(4, progress)).GetAwaiter().GetResult();
        CityMap shared = TestCities.Get(4);
        Describe(worker).ShouldBe(Describe(shared));
        worker.Zones.Count.ShouldBe(shared.Zones.Count);
        worker.Zones.SelectMany(z => z.StreetProps).Select(p => $"{p.Id}{p.Position}{p.Seed}").ShouldBe(shared.Zones.SelectMany(z => z.StreetProps).Select(p => $"{p.Id}{p.Position}{p.Seed}"));
        worker.Zones.SelectMany(z => z.Containers).Select(c => $"{c.Id}{c.PropIndex}{c.Kind}{c.UsePoint}").ShouldBe(shared.Zones.SelectMany(z => z.Containers).Select(c => $"{c.Id}{c.PropIndex}{c.Kind}{c.UsePoint}"));
        worker.Buildings.Select(b => $"{b.DoorX}{b.Height}{b.Floors}{b.Name}").ShouldBe(shared.Buildings.Select(b => $"{b.DoorX}{b.Height}{b.Floors}{b.Name}"));
        progress.Fraction.ShouldBeGreaterThan(0.5f);
    }

    [Test]
    public void DifferentSeedsGiveDifferentCities()
        => Describe(CityMap.Generate(1)).ShouldNotBe(Describe(CityMap.Generate(2)));

    [Test]
    public void StreetsAreStripsThatOnlyLeadOutNorthOrSouth()
    {
        CityMap map = TestCities.Get(4);
        for (int i = 0; i < CityMap.StreetCount; i++)
        {
            ZoneInfo street = map.Zones[i];
            street.Kind.ShouldBe(ZoneKind.Street);
            street.Gates.ShouldAllBe(g => g.Side == GateSide.North || g.Side == GateSide.South);
            street.Gates.ShouldAllBe(g => g.Kind == GateKind.FrontDoor || g.Kind == GateKind.BackDoor || g.Kind == GateKind.Alley || g.Kind == GateKind.ManorGate || g.Kind == GateKind.SubwayEntrance || g.Kind == GateKind.RoofLadder || g.Kind == GateKind.BackLadder);
            street.LineClear(new Vector2(CityMap.Margin, CityMap.LaneY), new Vector2(street.Width - CityMap.Margin, CityMap.LaneY)).ShouldBeTrue();
        }
    }

    [Test]
    public void StreetsLinkOnlyToTheStreetAboveAndBelowThroughAlleys()
    {
        CityMap map = TestCities.Get(15);
        foreach (GateInfo gate in map.Gates.Where(g => g.Kind == GateKind.Alley))
        {
            GateInfo other = map.Other(gate);
            Math.Abs(map.Zones[gate.ZoneId].StreetIndex - map.Zones[other.ZoneId].StreetIndex).ShouldBe(1);
            other.Position.ShouldBe(gate.Position);
            (gate.Side == GateSide.North ? map.Zones[gate.ZoneId].StreetIndex > map.Zones[other.ZoneId].StreetIndex : map.Zones[gate.ZoneId].StreetIndex < map.Zones[other.ZoneId].StreetIndex).ShouldBeTrue();
        }

        map.Gates.Count(g => g.Kind == GateKind.Alley && g.Side == GateSide.North).ShouldBe((CityMap.StreetCount - 1) * 2);
    }

    [Test]
    public void GatesAreAlwaysPairedOnOppositeSides()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (GateInfo gate in map.Gates)
            {
                GateInfo other = map.Gates[gate.Target];
                other.Target.ShouldBe(gate.Id);
                other.DoorId.ShouldBe(gate.DoorId);
                if (gate.IsStairs)
                {
                    other.Side.ShouldBe(gate.Side);
                    other.Kind.ShouldBe(gate.Kind == GateKind.StairsUp ? GateKind.StairsDown : GateKind.StairsUp);
                    map.Zones[other.ZoneId].Level.ShouldBe(map.Zones[gate.ZoneId].Level + (gate.Kind == GateKind.StairsUp ? 1 : -1));
                    continue;
                }

                other.Side.ShouldBe(gate.Side.Opposite);
                other.Kind.ShouldBe(gate.Kind);
                other.ZoneId.ShouldNotBe(gate.ZoneId);
            }
        }
    }

    [Test]
    public void EveryStairsPairSharesOneStairwellDoor()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            List<GateInfo> stairs = map.Gates.Where(g => g.IsStairs).ToList();
            stairs.Count.ShouldBeGreaterThan(0);
            foreach (GateInfo gate in stairs)
            {
                GateInfo other = map.Other(gate);
                gate.HasDoor.ShouldBeTrue();
                map.HasDoor(gate.DoorId).ShouldBeTrue();
                other.DoorId.ShouldBe(gate.DoorId);
                gate.DoorId.ShouldBe(Math.Min(gate.Id, other.Id));
                map.Gates[gate.DoorId].Kind.ShouldBe(GateKind.StairsUp);
            }
        }
    }

    [Test]
    public void ShutStairwellDoorsDoNotCutTheRouteBetweenFloors()
    {
        CityMap map = TestCities.Get(4);
        BuildingInfo building = map.Buildings.First(b => !b.IsManor && b.Floors >= 2);
        ZoneInfo ground = map.Zones[building.Rooms[0]];
        ZoneInfo top = map.Zones[building.Rooms[^1]];
        map.Distance(ground.Id, top.Id).ShouldBeGreaterThan(0);
        map.NextGate(ground.Id, top.Id).ShouldNotBeNull();
    }

    [Test]
    public void EveryoneArrivesOnWalkableGround()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (GateInfo gate in map.Gates)
            {
                ZoneInfo zone = map.Zones[gate.ZoneId];
                zone.CanStand(zone.Arrival(gate)).ShouldBeTrue($"seed {seed} gate {gate.Id} in zone {gate.ZoneId} ({zone.Kind}, {gate.Side}, {gate.Kind})");
            }
        }
    }

    [Test]
    public void FrontDoorsEnterThroughTheFrontWallAndBackDoorsLeaveThroughTheBack()
    {
        CityMap map = TestCities.Get(12345);
        foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
        {
            GateInfo front = map.Gates[building.FrontGate];
            front.Side.ShouldBe(GateSide.North);
            map.Zones[front.ZoneId].Kind.ShouldBe(ZoneKind.Street);
            GateInfo inside = map.Other(front);
            inside.Side.ShouldBe(GateSide.South);
            inside.ZoneId.ShouldBe(building.Rooms[0]);
        }

        foreach (GateInfo gate in map.Gates.Where(g => g.Kind == GateKind.BackDoor))
        {
            ZoneInfo zone = map.Zones[gate.ZoneId];
            (zone.IsRoom ? gate.Side == GateSide.North : gate.Side == GateSide.South).ShouldBeTrue();
        }

        int backDoors = map.Gates.Count(g => g.Kind == GateKind.BackDoor) / 2;
        backDoors.ShouldBeGreaterThan(0);
        backDoors.ShouldBeLessThan(13);
    }

    [Test]
    public void BuildingsOnAStreetDoNotOverlap()
    {
        CityMap map = TestCities.Get(4);
        foreach (IGrouping<int, BuildingInfo> street in map.Buildings.Where(b => !b.IsManor).GroupBy(b => b.Street))
        {
            BuildingInfo[] sorted = street.OrderBy(b => b.CenterX).ToArray();
            for (int i = 1; i < sorted.Length; i++)
            {
                float gap = (sorted[i].CenterX - (sorted[i].WallWidth / 2f)) - (sorted[i - 1].CenterX + (sorted[i - 1].WallWidth / 2f));
                gap.ShouldBeGreaterThanOrEqualTo(-1f);
            }
        }
    }

    [Test]
    public void BuildingsStandWallToWallExceptWhereAnAlleyRunsBetweenThem()
    {
        CityMap map = TestCities.Get(4);
        foreach (IGrouping<int, BuildingInfo> street in map.Buildings.Where(b => !b.IsManor).GroupBy(b => b.Street))
        {
            float[] alleys = map.Zones[street.Key].Gates.Where(g => g.OpensBuildingLine).Select(g => g.Position).ToArray();
            BuildingInfo[] sorted = street.OrderBy(b => b.CenterX).ToArray();
            for (int i = 1; i < sorted.Length; i++)
            {
                float left = sorted[i - 1].CenterX + (sorted[i - 1].WallWidth / 2f);
                float right = sorted[i].CenterX - (sorted[i].WallWidth / 2f);
                float gap = right - left;
                if (gap > 1.5f)
                {
                    gap.ShouldBe(CityMap.AlleyWidth, 1.5f);
                    alleys.ShouldContain(x => Math.Abs(x - ((left + right) / 2f)) < 1.5f);
                }
            }

            foreach (float alley in alleys)
            {
                sorted.ShouldContain(b => Math.Abs((b.CenterX + (b.WallWidth / 2f)) - (alley - (CityMap.AlleyWidth / 2f))) < 1.5f);
                sorted.ShouldContain(b => Math.Abs((b.CenterX - (b.WallWidth / 2f)) - (alley + (CityMap.AlleyWidth / 2f))) < 1.5f);
            }
        }
    }

    [Test]
    public void CityHasPlentyOfVariedBuildings()
    {
        CityMap map = TestCities.Get(12345);
        map.Buildings.Count.ShouldBeGreaterThan(60);
        map.Buildings.Select(b => b.Type).Distinct().Count().ShouldBeGreaterThan(12);
        map.Buildings.Select(b => b.Width).Distinct().Count().ShouldBeGreaterThan(30);
        map.Buildings.Select(b => b.Infestation).Distinct().Count().ShouldBe(4);
    }

    [Test]
    public void BlocksMixTallAndLowBuildingsAndRarelyRepeatANeighbour()
    {
        int pairs = 0;
        int repeats = 0;
        int tall = 0;
        int total = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (IGrouping<int, BuildingInfo> street in map.Buildings.Where(b => !b.IsManor).GroupBy(b => b.Street))
            {
                BuildingInfo[] row = street.OrderBy(b => b.CenterX).ToArray();
                for (int i = 1; i < row.Length; i++)
                {
                    pairs++;
                    repeats += row[i].Type == row[i - 1].Type ? 1 : 0;
                }
            }

            tall += map.Buildings.Count(b => !b.IsManor && b.Height >= 175);
            total += map.Buildings.Count(b => !b.IsManor);
        }

        repeats.ShouldBeLessThan(pairs / 8);
        tall.ShouldBeGreaterThan(total / 6);
        tall.ShouldBeLessThan(total * 3 / 4);
    }

    [Test]
    public void TallTowersReachHigherThanAnyOldBuilding()
    {
        Vector2I range = FacadePainter.WidthRange(BuildingKind.Highrise);
        int tallest = 0;
        for (int seed = 1; seed <= 12; seed++)
        {
            tallest = Math.Max(tallest, FacadePainter.HeightFor(BuildingKind.Highrise, range.X, seed));
        }

        tallest.ShouldBeGreaterThan(200);
        tallest.ShouldBeLessThanOrEqualTo(224);
    }

    [Test]
    public void AlleysDoNotAllLookTheSame()
    {
        foreach (int seed in new[] { 4, 15 })
        {
            CityMap map = TestCities.Get(seed);
            int[] keys = map.Gates.Where(g => g.Kind == GateKind.Alley && g.Side == GateSide.North).Select(g => AlleyStyle.Of((seed * 31) + (g.Id / 2)).Key).ToArray();
            keys.Length.ShouldBeGreaterThanOrEqualTo(4);
            keys.Distinct().Count().ShouldBe(keys.Length);
            keys.Select(k => AlleyStyle.FromKey(k).Left).Distinct().Count().ShouldBeGreaterThan(1);
        }

        for (int key = 0; key < AlleyStyle.Count; key += 97)
        {
            AlleyStyle.FromKey(key).Key.ShouldBe(key);
        }
    }

    [Test]
    public void EveryPlaceCanBeReachedFromTheStartAndTheManorIsAtTheTopRight()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones)
            {
                map.Distance(map.StartZone, zone.Id).ShouldBeGreaterThanOrEqualTo(0, $"zone {zone.Id} unreachable");
            }

            map.Distance(map.StartZone, map.Manor.YardZone).ShouldBeGreaterThanOrEqualTo(4);
            GateInfo? last = map.NextGate(0, map.Manor.YardZone);
            last.ShouldNotBeNull();
            last.Kind.ShouldBe(GateKind.ManorGate);
            map.Zones[map.StartZone].CanStand(map.Start).ShouldBeTrue();
        }
    }

    [Test]
    public void RoutesWalkAwayFromTheStartTowardTheManor()
    {
        CityMap map = TestCities.Get(4);
        int zone = map.StartZone;
        int steps = 0;
        while (zone != map.Manor.YardZone && steps < 50)
        {
            GateInfo gate = map.NextGate(zone, map.Manor.YardZone)!;
            int next = map.Other(gate).ZoneId;
            map.Distance(next, map.Manor.YardZone).ShouldBe(map.Distance(zone, map.Manor.YardZone) - 1);
            zone = next;
            steps++;
        }

        zone.ShouldBe(map.Manor.YardZone);
    }

    [Test]
    public void EveryPlacedSourceSitsInABuildingOfItsDistrictAndNoTwoShareOne()
    {
        CityMap city = CityMap.Generate(7);
        foreach (SourceDef def in SourceCatalog.All)
        {
            city.Sources.ShouldContainKey(def.Kind);
            city.DistrictOf(city.Buildings[city.Sources[def.Kind]].Street).ShouldBe(def.District);
        }

        city.Sources.Values.Distinct().Count().ShouldBe(city.Sources.Count);
        SourceCatalog.All.Where(d => d.Group >= 3).ShouldAllBe(d => city.Sources.ContainsKey(d.Kind) && city.DistrictOf(city.Buildings[city.Sources[d.Kind]].Street) == d.District);
        CityMap.Generate(7).Sources.ShouldBe(city.Sources);
    }
}
