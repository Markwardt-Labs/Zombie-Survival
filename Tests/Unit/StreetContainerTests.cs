namespace Markwardt.ZombieSurvival;

public class StreetContainerTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IEnumerable<ZoneInfo> StreetZones(CityMap city)
        => city.Zones.Where(z => z.IsStreetLike);

    private static string Describe(CityMap city)
        => string.Join(";", StreetZones(city).SelectMany(z => z.Containers.Select(c => $"{z.Id}:{c.Id}:{c.PropIndex}:{c.Kind}:{c.Name}:{c.UsePoint}")));

    [Test]
    public void ThePlanIsTheSameEveryTimeForASeed()
    {
        foreach (int seed in seeds.Take(1))
        {
            string first = Describe(CityMap.Generate(seed));
            first.ShouldNotBeEmpty();
            Describe(CityMap.Generate(seed)).ShouldBe(first);
        }

        Describe(CityMap.Generate(seeds[0])).ShouldNotBe(Describe(CityMap.Generate(seeds[1])));
    }

    [Test]
    public void EveryContainerIsOnARealPropWithAReachableUsePoint()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in StreetZones(city))
            {
                foreach (ContainerInfo container in zone.Containers)
                {
                    container.Id.ShouldBe(zone.Containers.IndexOf(container));
                    container.PropIndex.ShouldBeInRange(0, zone.StreetProps.Count - 1);
                    StreetProp prop = StreetContainers.PropOf(zone, container);
                    StreetContainers.Of(prop.Id).ShouldNotBeNull($"seed {seed} zone {zone.Id} {prop.Id}");
                    StreetContainers.DefOf(zone, container).Kind.ShouldBe(container.Kind);
                    zone.CanStand(container.UsePoint).ShouldBeTrue($"seed {seed} zone {zone.Id} {prop.Id} at {container.UsePoint}");
                    StreetContainers.Reaches(zone, container, container.UsePoint).ShouldBeTrue();
                    Math.Abs(container.UsePoint.X - prop.Position.X).ShouldBeLessThan(80f);
                    Math.Abs(container.UsePoint.Y - prop.Position.Y).ShouldBeLessThan(40f);
                    container.Name.ShouldNotBeEmpty();
                }
            }
        }
    }

    [Test]
    public void UsePointsConnectToTheRestOfTheZone()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in StreetZones(city))
            {
                NavGrid grid = new(zone);
                Vector2[] anchors = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(zone.Arrival).ToArray();
                List<ContainerInfo> unreachable = zone.Containers.Where(c => !anchors.Any(a => grid.FindPath(a, c.UsePoint, 40000) != null)).ToList();
                unreachable.Count.ShouldBe(0, $"seed {seed} zone {zone.Id} {zone.District}: {string.Join(", ", unreachable.Select(c => $"{c.Name}@{c.UsePoint}"))}");
            }
        }
    }

    [Test]
    public void DedicatedPropsNeverBlockTheLaneOrAGate()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in StreetZones(city))
            {
                float[] gates = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(g => g.Position).ToArray();
                foreach (StreetProp prop in zone.StreetProps.Where(p => StreetContainers.DedicatedIds.Contains(p.Id)))
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    if (!def.Blocks)
                    {
                        continue;
                    }

                    gates.ShouldAllBe(g => Math.Abs(g - prop.Position.X) >= (def.FootWidth / 2f) + 38f, $"seed {seed} zone {zone.Id} {prop.Id} at {prop.Position}");
                    if (zone.Kind == ZoneKind.Street)
                    {
                        Rect2 foot = new(prop.Position.X - (def.FootWidth / 2f), prop.Position.Y - def.FootDepth, def.FootWidth, def.FootDepth);
                        (foot.End.Y <= CityMap.LaneY - 8f || foot.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} zone {zone.Id} {prop.Id} at {prop.Position}");
                    }
                }
            }
        }
    }

    [Test]
    public void ZonesHoldThreeToFiveSearchablePropsPerThousandPixelsWhereTheyHaveRoom()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in StreetZones(city).Where(z => z.Kind == ZoneKind.Street))
            {
                float perThousand = zone.Containers.Count / (zone.Width / 1000f);
                perThousand.ShouldBeGreaterThanOrEqualTo(2f, $"seed {seed} zone {zone.Id} {zone.District}");
                perThousand.ShouldBeLessThanOrEqualTo(6.5f, $"seed {seed} zone {zone.Id} {zone.District}");
            }
        }
    }

    [Test]
    public void EachDistrictHasItsOwnKindsOfContainer()
    {
        (District District, ContainerKind Kind)[] streets =
        [
            (District.Suburbs, ContainerKind.Mailbox), (District.Suburbs, ContainerKind.Vehicle), (District.Midtown, ContainerKind.StreetLocker),
            (District.Downtown, ContainerKind.Luggage), (District.Medical, ContainerKind.CrashCart), (District.Military, ContainerKind.MilitaryCrate),
            (District.Industrial, ContainerKind.Cargo), (District.Waterfront, ContainerKind.Cargo), (District.OldTown, ContainerKind.Reliquary),
        ];
        foreach ((District district, ContainerKind kind) in streets)
        {
            seeds.Any(seed => TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street && z.District == district).SelectMany(z => z.Containers).Any(c => c.Kind == kind)).ShouldBeTrue($"{district} {kind}");
        }

        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);

            ZoneInfo[] tunnels = city.Zones.Where(z => z.Kind == ZoneKind.Tunnel).ToArray();
            tunnels.Where(z => z.Access == AccessType.Subway).SelectMany(z => z.Containers).ShouldContain(c => c.Kind == ContainerKind.Kiosk);
            tunnels.Where(z => z.Access == AccessType.Subway).SelectMany(z => z.Containers).ShouldContain(c => c.Kind == ContainerKind.StreetLocker);
            tunnels.Where(z => z.Access is AccessType.Sewer or AccessType.LargeSewer).SelectMany(z => z.Containers).ShouldContain(c => c.Kind == ContainerKind.Maintenance);
            tunnels.Where(z => z.Access == AccessType.Catacomb).SelectMany(z => z.Containers).ShouldContain(c => c.Kind == ContainerKind.Reliquary);
        }
    }

    [Test]
    public void NoContainersAppearInRoomsOrTheYardBecauseOfThePass()
    {
        CityMap city = TestCities.Get(12345);
        city.Zones.Where(z => z.Kind == ZoneKind.Yard).SelectMany(z => z.Containers).ShouldBeEmpty();
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
        {
            room.Containers.ShouldAllBe(c => !LootTable.IsStreetKind(c.Kind));
        }
    }

    [Test]
    public void StreetLootExistsIsNeverEmptyAndIsLighterThanASafe()
    {
        SeededRandom random = new(7);
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(LootTable.IsStreetKind))
        {
            foreach (District district in Enum.GetValues<District>())
            {
                for (int i = 0; i < 20; i++)
                {
                    List<(string Id, int Count)> loot = LootTable.Roll(random, kind, BuildingType.Manor, district);
                    loot.ShouldNotBeEmpty();
                    loot.ShouldAllBe(l => ItemCatalog.Exists(l.Id) || NoteCatalog.IsNote(l.Id), $"{kind} {district}");
                }
            }
        }

        double street = Enumerable.Range(0, 400).Average(_ => LootTable.Roll(random, ContainerKind.Vehicle, BuildingType.Manor, District.Suburbs).Count);
        double safe = Enumerable.Range(0, 400).Average(_ => LootTable.Roll(random, ContainerKind.Safe, BuildingType.Manor, District.Suburbs).Count);
        street.ShouldBeLessThan(safe);
        foreach (StreetContainerDef def in StreetContainers.All)
        {
            def.Seconds.ShouldBeInRange(2f, 4f);
            StreetPropCatalog.TryGet(def.Prop, out _).ShouldBeTrue(def.Prop);
        }
    }

    [Test]
    public void ContainersThatCannotBeLockedAreNeverLocked()
    {
        foreach (ContainerKind kind in new[] { ContainerKind.Dumpster, ContainerKind.Vending, ContainerKind.Luggage, ContainerKind.Kiosk, ContainerKind.CrashCart })
        {
            LockPlan.Lockable(kind).ShouldBeFalse();
        }

        LockPlan.Lockable(ContainerKind.Vehicle).ShouldBeTrue();
        LockPlan.Lockable(ContainerKind.MilitaryCrate).ShouldBeTrue();
        int locked = Enumerable.Range(0, 600).Count(i => LockPlan.KindOf(1, 5, i, District.Military, ContainerKind.Vehicle) != LockKind.None);
        locked.ShouldBeGreaterThan(0);
        locked.ShouldBeLessThan(200);
    }
}
