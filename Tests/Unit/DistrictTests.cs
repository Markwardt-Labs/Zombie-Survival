namespace Markwardt.ZombieSurvival;

public class DistrictTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [7, 123];

    private static readonly Dictionary<int, CityMap> cache = [];

    private static CityMap City(int seed)
    {
        if (!cache.TryGetValue(seed, out CityMap? map))
        {
            map = CityMap.Generate(seed);
            cache[seed] = map;
        }

        return map;
    }

    private static District[] Planned => [District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown];

    private static string Describe(CityMap map)
        => string.Join(";", map.Buildings.Where(b => map.DistrictOf(b.Street) >= District.Downtown).Select(b => $"{b.Type}{b.Name}{b.Width}{b.CenterX}"))
            + "|" + string.Join(";", map.Gates.Where(g => map.Zones[g.ZoneId].District >= District.Downtown).Select(g => $"{g.ZoneId}{g.Side}{g.Position}{g.Kind}"))
            + "|" + string.Join(";", map.Rubble.Select(r => $"{r.Zone}{r.X}"))
            + "|" + string.Join(";", map.Zones.Where(z => z.District >= District.Downtown && z.Kind != ZoneKind.Room).Select(z => string.Join(",", z.StreetProps.Select(p => $"{p.Id}{p.Position}"))));

    [Test]
    public void TheDistrictsAreBuiltFromTheSeedAlone()
    {
        Describe(TestCities.Get(9)).ShouldBe(Describe(TestCities.Get(9)));
        Describe(TestCities.Get(9)).ShouldNotBe(Describe(TestCities.Get(10)));
    }

    [Test]
    public void EveryDistrictIsBuiltWithTheAccessTypeOfTheDesign()
    {
        AccessType[] expected = [AccessType.Street, AccessType.Street, AccessType.Subway, AccessType.Rubble, AccessType.Sewer, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb];
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            map.Districts.Count.ShouldBe(8);
            for (int i = 0; i < 8; i++)
            {
                DistrictInfo info = map.Districts[i];
                info.District.ShouldBe((District)i);
                info.Access.ShouldBe(expected[i]);
                info.Streets.ShouldNotBeEmpty();
                foreach (int zone in info.Streets.Concat(info.AccessZones))
                {
                    map.Zones[zone].District.ShouldBe(info.District);
                    map.Zones[zone].Access.ShouldBe(info.Access);
                }
            }

            foreach (District district in Planned)
            {
                DistrictInfo info = map.Info(district)!;
                info.Streets.Count.ShouldBe(1);
                ZoneInfo street = map.Zones[info.Streets[0]];
                street.Kind.ShouldBe(ZoneKind.Street);
                street.Width.ShouldBe(CityMap.DistrictStreetWidth);
                int buildings = map.Buildings.Count(b => b.Street == street.Id);
                buildings.ShouldBeInRange(8, 17, $"seed {seed} {district}");
                info.Entrances.Count.ShouldBe(1);
                if (info.Access is AccessType.Subway or AccessType.Sewer or AccessType.LargeSewer or AccessType.Catacomb)
                {
                    info.AccessZones.ShouldAllBe(z => map.Zones[z].Kind == ZoneKind.Tunnel);
                }
            }

            map.Buildings.Count(b => map.DistrictOf(b.Street) >= District.Downtown).ShouldBeInRange(50, 100);
        }
    }

    [Test]
    public void EveryDistrictIsEnteredFromThePreviousOneByItsOwnKindOfGate()
    {
        GateKind[] kinds = [GateKind.SubwayEntrance, GateKind.RubbleEdge, GateKind.Manhole, GateKind.Manhole, GateKind.LargeSewer, GateKind.Catacomb];
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            for (int i = 0; i < Planned.Length; i++)
            {
                District district = Planned[i];
                GateInfo gate = map.Gates[map.Info(district)!.Entrances[0]];
                gate.Kind.ShouldBe(kinds[i]);
                gate.Side.ShouldBe(GateSide.North);
                map.Zones[gate.ZoneId].District.ShouldBe(district - 1);
                map.Zones[gate.ZoneId].Kind.ShouldBe(ZoneKind.Street);
                map.Zones[map.Other(gate).ZoneId].Kind.ShouldBe(i is 1 ? ZoneKind.Street : ZoneKind.Tunnel);
            }

            ZoneInfo subway = map.Zones[map.TunnelInto(District.Downtown)];
            List<GateInfo> stations = subway.Gates.Where(g => g.Kind == GateKind.StationStairs).ToList();
            stations.Count.ShouldBeInRange(2, 3);
            stations.ShouldAllBe(g => g.Side == GateSide.North && map.Zones[map.Other(g).ZoneId].District == District.Downtown && map.Zones[map.Other(g).ZoneId].Kind == ZoneKind.Street);
            map.Zones[StreetZoneOf(map, District.Downtown)].Gates.Where(g => g.Kind == GateKind.StationStairs).ShouldAllBe(g => g.Side == GateSide.South);
        }
    }

    private static int StreetZoneOf(CityMap map, District district)
        => map.Info(district)!.Streets[0];

    [Test]
    public void EveryDistrictIsReachableFromTheStartThroughGatesInOrder()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            int previous = 0;
            foreach (District district in Planned)
            {
                int distance = map.Distance(map.StartZone, StreetZoneOf(map, district));
                distance.ShouldBeGreaterThan(previous, $"seed {seed} {district}");
                previous = distance;
            }

            foreach (ZoneInfo zone in map.Zones)
            {
                map.Distance(map.StartZone, zone.Id).ShouldBeGreaterThanOrEqualTo(0, $"zone {zone.Id} {zone.Kind}");
            }

            foreach (GateInfo gate in map.Gates.Where(g => !g.IsStairs && (map.Zones[g.ZoneId].Kind == ZoneKind.Tunnel || map.Zones[g.ZoneId].District >= District.Downtown)))
            {
                GateInfo other = map.Other(gate);
                other.Target.ShouldBe(gate.Id);
                other.Side.ShouldBe(gate.Side.Opposite);
                other.Kind.ShouldBe(gate.Kind);
                ZoneInfo zone = map.Zones[gate.ZoneId];
                zone.CanStand(zone.Arrival(gate)).ShouldBeTrue($"seed {seed} gate {gate.Id} {gate.Kind} in {zone.Name}");
            }
        }
    }

    [Test]
    public void AllGatesOfAZoneCanBeWalkedBetweenExceptWhereRubbleBlocks()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.Kind == ZoneKind.Tunnel || (z.Kind == ZoneKind.Street && z.District >= District.Downtown)))
            {
                List<Rect2> heaps = map.Rubble.Where(r => r.Zone == zone.Id).Select(r => r.Block).ToList();
                bool blocked = heaps.Count > 0;
                List<Vector2> points = zone.Gates.Select(g => zone.Standing(g) + (g.Side.Inward * 8f)).ToList();
                NavGrid grid = map.Navigation(zone.Id);
                // The reachability of every pair comes from the connected areas of the grid, which gives the answer a search with no limit gives; the routes themselves are searched for the pairs at the two ends.
                foreach (Vector2 from in points)
                {
                    foreach (Vector2 to in points)
                    {
                        if (!blocked)
                        {
                            grid.CanReach(from, to).ShouldBeTrue($"seed {seed} {zone.Name} {from} to {to}");
                        }
                    }
                }

                if (!blocked && points.Count > 1)
                {
                    grid.FindPath(points[0], points[^1], 40000).ShouldNotBeNull($"seed {seed} {zone.Name} first to last");
                    grid.FindPath(points[^1], points[0], 40000).ShouldNotBeNull($"seed {seed} {zone.Name} last to first");
                }

                if (blocked)
                {
                    GateInfo entry = zone.Gates.First(g => g.Side == GateSide.South);
                    GateInfo exit = zone.Gates.First(g => g.Side == GateSide.North);
                    grid.FindPath(zone.Arrival(entry), zone.Standing(exit) + new Vector2(0, 8), 40000).ShouldBeNull($"seed {seed}: the rubble must block the street");
                    foreach (Rect2 heap in heaps)
                    {
                        zone.Blockers.Remove(heap);
                    }

                    CityMap fresh = CityMap.Generate(seed);
                    ZoneInfo cleared = fresh.Zones[zone.Id];
                    foreach (Rect2 heap in fresh.Rubble.Select(r => r.Block))
                    {
                        cleared.Blockers.Remove(heap);
                    }

                    fresh.Navigation(zone.Id).FindPath(cleared.Arrival(cleared.Gates.First(g => g.Side == GateSide.South)), cleared.Standing(cleared.Gates.First(g => g.Side == GateSide.North)) + new Vector2(0, 8), 40000).ShouldNotBeNull($"seed {seed}: cleared rubble opens the street");
                    zone.Blockers.AddRange(heaps);
                }
            }
        }
    }

    [Test]
    public void TheMedicalStreetHasSeveralHeapsThatBlockItsWholeDepthAndTheOtherStreetsDoNot()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            int medical = StreetZoneOf(map, District.Medical);
            map.Rubble.Count.ShouldBeGreaterThanOrEqualTo(3);
            map.Rubble.ShouldAllBe(r => r.Zone == medical);
            map.Rubble.Select(r => r.Id).ShouldBe(Enumerable.Range(0, map.Rubble.Count));
            foreach (RubbleSite site in map.Rubble)
            {
                site.Block.Position.Y.ShouldBeLessThanOrEqualTo(map.Zones[medical].Floor.Position.Y);
                site.Block.End.Y.ShouldBeGreaterThanOrEqualTo(map.Zones[medical].Floor.End.Y);
                map.Zones[medical].Blockers.ShouldContain(site.Block);
            }
        }
    }

    [Test]
    public void DowntownIsJammedWithWrecksYetKeepsABackSidewalkOpenAndHasNoExitToOtherStreets()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            ZoneInfo downtown = map.Zones[StreetZoneOf(map, District.Downtown)];
            downtown.Gates.All(g => g.Kind is GateKind.FrontDoor or GateKind.StationStairs or GateKind.RubbleEdge or GateKind.RoofLadder).ShouldBeTrue();
            downtown.StreetProps.Count(p => p.Id is "car_wreck" or "car_sedan" or "car_van" or "truck" or "burned_car").ShouldBeGreaterThan(30);
            downtown.LineClear(new Vector2(120, CityMap.FloorTop + 14), new Vector2(downtown.Width - 120, CityMap.FloorTop + 14)).ShouldBeTrue("the back sidewalk is open");
            downtown.CanStand(new Vector2(downtown.Width / 2f + 5, CityMap.LaneY)).ShouldBeFalse("the lane is jammed");
        }
    }

    [Test]
    public void SourcesOfAllFiveGroupsAreInTheirDistrictsAndMostlyInTheKindOfBuildingTheyPrefer()
    {
        int preferred = 0;
        int total = 0;
        foreach (int seed in seeds.Append(5))
        {
            CityMap map = City(seed);
            map.Sources.Count.ShouldBe(SourceCatalog.All.Count);
            foreach (SourceDef def in SourceCatalog.All)
            {
                map.Sources.ShouldContainKey(def.Kind);
                BuildingInfo building = map.Buildings[map.Sources[def.Kind]];
                map.DistrictOf(building.Street).ShouldBe(def.District, $"seed {seed} {def.Kind}");
                total++;
                preferred += def.Buildings.Contains(building.Type) ? 1 : 0;
            }

            map.Sources.Values.Distinct().Count().ShouldBe(map.Sources.Count);
        }

        preferred.ShouldBeGreaterThanOrEqualTo(total * 9 / 10);
    }

    [Test]
    public void TheBuildingsOfADistrictCarryItsOwnSignNames()
    {
        CityMap map = City(7);
        BuildingInfo lab = map.Buildings.First(b => map.DistrictOf(b.Street) == District.Medical && b.Type == BuildingType.Clinic);
        lab.CustomName.ShouldNotBeNull();
        lab.Name.ShouldBe(lab.CustomName);
        map.Buildings.Count(b => map.DistrictOf(b.Street) == District.Military && b.Type == BuildingType.Warehouse && b.Name.Contains("Harrow")).ShouldBeGreaterThanOrEqualTo(2);
        map.Buildings.Count(b => map.DistrictOf(b.Street) == District.Industrial && b.Type == BuildingType.Warehouse && (b.Name.Contains("Greywater") || b.Name.Contains("Ironside"))).ShouldBeGreaterThanOrEqualTo(2);
        map.Buildings.Where(b => b.CustomName != null).All(b => b.Name == b.CustomName).ShouldBeTrue();
    }

    [Test]
    public void EveryDistrictSitsWithinOneOutpostReachOfTheEntranceToItAndNoDistrictSkipsAhead()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            for (int i = 0; i < Planned.Length; i++)
            {
                District district = Planned[i];
                List<int> inside = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == district).Select(b => b.Id).ToList();
                List<int> before = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == district - 1).Select(b => b.Id).ToList();
                GateInfo entrance = map.Gates[map.Info(district)!.Entrances[0]];
                Vector2 gate = map.ZonePoint(entrance.ZoneId, entrance.Position);
                float nearEntrance = inside.Min(b => map.BuildingPoint(b).DistanceTo(gate));
                nearEntrance.ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange, $"seed {seed} {district}");
                float closest = before.Min(a => inside.Min(b => map.BuildingPoint(a).DistanceTo(map.BuildingPoint(b))));
                closest.ShouldBeLessThanOrEqualTo(CampaignState.OutpostRange, $"seed {seed} {district}");
                if (i >= 1)
                {
                    List<int> earlier = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == district - 2).Select(b => b.Id).ToList();
                    earlier.Min(a => inside.Min(b => map.BuildingPoint(a).DistanceTo(map.BuildingPoint(b)))).ShouldBeGreaterThan(CampaignState.OutpostRange);
                }
            }
        }
    }

    [Test]
    public void AChainOfOutpostsReachesEverySourceThroughAllFiveGroups()
    {
        CityMap map = City(7);
        BuildingInfo start = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == District.Suburbs).OrderBy(b => map.BuildingPoint(b.Id).DistanceTo(map.BuildingPoint(map.Sources[SourceKind.Food]))).First();
        CampaignState state = new(map.Sources, map.BuildingPoint);
        state.SetBase(start.Id);
        foreach (District district in new[] { District.Suburbs, District.Midtown }.Concat(Planned))
        {
            int next = state.Network().Count;
            int added = 0;
            while (SourceCatalog.All.Where(d => d.District == district).Any(d => !state.IsConnected(d.Kind)) && added < 12)
            {
                BuildingInfo? hop = map.Buildings
                    .Where(b => !b.IsManor && !state.IsNode(b.Id) && map.DistrictOf(b.Street) >= district - 1 && map.DistrictOf(b.Street) <= district)
                    .Where(b => state.Network().Any(n => map.BuildingPoint(n).DistanceTo(map.BuildingPoint(b.Id)) <= CampaignState.OutpostRange))
                    .OrderBy(b => SourceCatalog.All.Where(d => d.District == district && !state.IsConnected(d.Kind)).Min(d => map.BuildingPoint(b.Id).DistanceTo(map.BuildingPoint(map.Sources[d.Kind]))))
                    .FirstOrDefault();
                hop.ShouldNotBeNull($"{district} cannot be reached");
                state.AddOutpost(hop.Id);
                added++;
            }

            added.ShouldBeLessThan(12, $"{district}");
            state.Network().Count.ShouldBeGreaterThanOrEqualTo(next);
        }

        SourceCatalog.All.ShouldAllBe(d => state.IsConnected(d.Kind));
        state.RevealedGroups().ShouldBe(SourceCatalog.GroupCount);
    }

    [Test]
    public void TunnelsAreDarkStripsWithLaneAndGatesKeptOpenAndTheirOwnProps()
    {
        foreach (int seed in seeds)
        {
            CityMap map = City(seed);
            foreach (ZoneInfo tunnel in map.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
            {
                tunnel.IsStreetLike.ShouldBeTrue();
                tunnel.IsRoom.ShouldBeFalse();
                tunnel.Gates.All(g => g.Side is GateSide.North or GateSide.South).ShouldBeTrue();
                tunnel.LineClear(new Vector2(60, CityMap.LaneY), new Vector2(tunnel.Width - 60, CityMap.LaneY)).ShouldBeTrue($"seed {seed} {tunnel.Name}");
                tunnel.StreetProps.ShouldNotBeEmpty();
                tunnel.StreetProps.All(p => StreetPropCatalog.All.Any(d => d.Id == p.Id) && StreetArt.HasPainter(p.Id)).ShouldBeTrue();
            }

            map.Zones[map.TunnelInto(District.Military)].StreetProps.ShouldContain(p => p.Id == "sewer_nest");
            map.Zones[map.TunnelInto(District.Downtown)].StreetProps.ShouldContain(p => p.Id == "train_wreck");
            map.Zones[map.TunnelInto(District.OldTown)].StreetProps.ShouldContain(p => p.Id == "bone_pile");
            map.Zones[map.TunnelInto(District.Waterfront)].StreetProps.ShouldContain(p => p.Id == "boat_hull");
        }
    }

    [Test]
    public void TheMainCityKeepsItsFourStreetsAndTheNewZonesFollowThem()
    {
        CityMap map = City(7);
        for (int i = 0; i < CityMap.StreetCount; i++)
        {
            map.Zones[i].District.ShouldBe(i >= 2 ? District.Suburbs : District.Midtown);
        }

        map.Zones.Take(CityMap.StreetCount + 6).Take(CityMap.StreetCount).ShouldAllBe(z => z.Kind == ZoneKind.Street);
        map.Zones.Skip(CityMap.StreetCount).Take(6).ShouldAllBe(z => z.Kind == ZoneKind.Street && z.Width == CityMap.DistrictStreetWidth);
        map.Zones.Skip(CityMap.StreetCount + 6).Take(5).ShouldAllBe(z => z.Kind == ZoneKind.Tunnel);
        map.Gates.Where(g => g.Kind == GateKind.BackDoor).ShouldAllBe(g => map.Zones[g.ZoneId].IsRoom || map.Zones[g.ZoneId].Id < CityMap.StreetCount);
    }
}
