namespace Markwardt.ZombieSurvival;

public class SafehouseTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static HashSet<int> Excluded(CityMap city)
        => [.. city.Sources.Values, .. SurvivorPlanner.Plan(city.Buildings, city.Zones, city.Seed).Select(e => e.Id)];

    private static List<SafehousePlan> Plan(CityMap city)
        => SafehousePlanner.Plan(city.Buildings, city.Zones, city.Seed, city.DistrictOf, Excluded(city));

    [Test]
    public void OneBuildingInTwelveInTheSurfaceDistrictsAndOneInEightLater()
    {
        SafehouseRules.OneIn(District.Suburbs).ShouldBe(12);
        SafehouseRules.OneIn(District.Midtown).ShouldBe(12);
        foreach (District district in Enum.GetValues<District>().Where(d => d >= District.Downtown))
        {
            SafehouseRules.OneIn(district).ShouldBe(8);
        }

        SafehouseRules.CountFor(District.Midtown, 48).ShouldBe(4);
        SafehouseRules.CountFor(District.Military, 16).ShouldBe(2);
    }

    [Test]
    public void PlansAreTheSameEveryTimeAndNeverTheManorASourceOrASurvivor()
    {
        foreach (int seed in seeds.Take(1))
        {
            CityMap city = CityMap.Generate(seed);
            string first = string.Join(";", Plan(city).Select(p => $"{p.Building}:{p.Zone}:{p.Bed}:{p.Cache}"));
            string again = string.Join(";", Plan(CityMap.Generate(seed)).Select(p => $"{p.Building}:{p.Zone}:{p.Bed}:{p.Cache}"));
            again.ShouldBe(first);
            HashSet<int> excluded = Excluded(city);
            foreach (SafehousePlan plan in Plan(city))
            {
                city.Buildings[plan.Building].IsManor.ShouldBeFalse();
                excluded.ShouldNotContain(plan.Building);
            }
        }
    }

    [Test]
    public void EachDistrictHoldsAboutItsShareOfSafehouses()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<SafehousePlan> plans = Plan(city);
            foreach (IGrouping<District, BuildingInfo> group in city.Buildings.Where(b => !b.IsManor).GroupBy(b => city.DistrictOf(b.Street)))
            {
                int wanted = SafehouseRules.CountFor(group.Key, group.Count());
                int found = plans.Count(p => city.DistrictOf(city.Buildings[p.Building].Street) == group.Key);
                found.ShouldBeInRange(Math.Max(0, wanted - 1), wanted, $"{group.Key} seed {seed}");
            }

            plans.Count.ShouldBeGreaterThan(5);
        }
    }

    [Test]
    public void TheBedAndTheCacheStandOnFreeFloorAwayFromDoorsAndEachOther()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (SafehousePlan plan in Plan(city))
            {
                ZoneInfo room = city.Zones[plan.Zone];
                room.IsRoom.ShouldBeTrue();
                room.Level.ShouldBe(0);
                room.BuildingId.ShouldBe(plan.Building);
                room.CanStand(plan.Bed).ShouldBeTrue($"bed {plan.Building}");
                room.CanStand(plan.SpawnPoint).ShouldBeTrue($"spawn {plan.Building}");
                room.CanStand(plan.Cache + new Vector2(0f, 3f)).ShouldBeTrue($"in front of the cache {plan.Building}");
                plan.Bed.DistanceTo(plan.Cache).ShouldBeGreaterThan(60f);
                room.Gates.ShouldAllBe(g => room.Arrival(g).DistanceTo(plan.Bed) > 90f);
                plan.Container.ShouldBe(room.Containers.Count);
            }
        }
    }

    [Test]
    public void ApplyingAPlanAddsABedAndASearchableCacheOnlyToItsRoom()
    {
        CityMap city = TestCities.Get(15);
        List<SafehousePlan> plans = Plan(city);
        plans.ShouldNotBeEmpty();
        Dictionary<int, (int Props, int Containers, int Blockers)> before = city.Zones.ToDictionary(z => z.Id, z => (z.Props.Count, z.Containers.Count, z.Blockers.Count));
        SafehousePlanner.Apply(city.Zones, plans);
        foreach (ZoneInfo zone in city.Zones)
        {
            bool safe = plans.Any(p => p.Zone == zone.Id);
            (zone.Props.Count - before[zone.Id].Props).ShouldBe(safe ? 2 : 0);
            (zone.Containers.Count - before[zone.Id].Containers).ShouldBe(safe ? 1 : 0);
            (zone.Blockers.Count - before[zone.Id].Blockers).ShouldBe(safe ? 1 : 0);
        }

        foreach (SafehousePlan plan in plans)
        {
            ZoneInfo room = city.Zones[plan.Zone];
            ContainerInfo cache = room.Containers[plan.Container];
            cache.Id.ShouldBe(plan.Container);
            cache.Name.ShouldBe("Supply Cache");
            room.Props[cache.PropIndex].Def.Id.ShouldBe(SafehouseRules.CacheProp);
            room.Props[cache.PropIndex].ContainerId.ShouldBe(plan.Container);
            room.Props[cache.PropIndex].Index.ShouldBe(cache.PropIndex);
            room.Props[cache.PropIndex - 1].Def.Id.ShouldBe(SafehouseRules.BedProp);
            room.Props[cache.PropIndex - 1].Def.Blocks.ShouldBeFalse();
            room.Props[cache.PropIndex].Def.Blocks.ShouldBeTrue();
            room.Props.All(p => p.Def.Id != SafehouseRules.BedProp || p.Index == cache.PropIndex - 1).ShouldBeTrue();
        }
    }

    [Test]
    public void FurnishingIsUntouchedBecauseSafehousesAreAddedAfterwards()
    {
        CityMap city = TestCities.Get(12345);
        city.Zones.Where(z => z.IsRoom).SelectMany(z => z.Props).ShouldAllBe(p => p.Def.Id != SafehouseRules.BedProp && p.Def.Id != SafehouseRules.CacheProp);
        PropCatalog.Get(SafehouseRules.BedProp).Placement.ShouldBe(PropPlacement.Flat);
        PropCatalog.Get(SafehouseRules.CacheProp).Container.ShouldBe(ContainerKind.Crate);
        PropCatalog.IsDistrict(SafehouseRules.CacheProp).ShouldBeFalse();
    }

    [Test]
    public void ThePropsArePaintedAtTheirCatalogSize()
    {
        foreach (string id in new[] { SafehouseRules.BedProp, SafehouseRules.CacheProp })
        {
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            PropDef def = PropCatalog.Get(id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width);
            canvas.Height.ShouldBe(def.Height);
        }
    }

    [Test]
    public void TheBedMustBeStoodNextToAndTheCacheRefillsWithBandagesAndFood()
    {
        SafehouseRules.NearBed(new Vector2(110f, 200f), new Vector2(100f, 195f)).ShouldBeTrue();
        SafehouseRules.NearBed(new Vector2(160f, 200f), new Vector2(100f, 195f)).ShouldBeFalse();
        SafehouseRules.NearBed(new Vector2(100f, 230f), new Vector2(100f, 195f)).ShouldBeFalse();
        SafehouseRules.CacheRefillSeconds.ShouldBe(1200f);
        foreach (int seed in Enumerable.Range(1, 30))
        {
            List<(string Id, int Count)> loot = SafehouseRules.CacheLoot(SeededRandom.From(seed, 741));
            loot.ShouldContain(l => l.Id == "bandage");
            loot.Count.ShouldBeInRange(2, 4);
            loot.ShouldAllBe(l => ItemCatalog.Exists(l.Id) && l.Count > 0 && l.Count <= 3);
            loot.Sum(l => l.Count).ShouldBeLessThanOrEqualTo(10);
        }
    }

    [Test]
    public void CampfiresBurnSixMinutesOnlyInOpenStreetsAtNight()
    {
        CampfireRules.BurnSeconds.ShouldBe(360f);
        CampfireRules.IsNight(22f).ShouldBeTrue();
        CampfireRules.IsNight(2f).ShouldBeTrue();
        CampfireRules.IsNight(12f).ShouldBeFalse();
        CampfireRules.IsNight(7f).ShouldBeFalse();
        Vector2 spot = new(500f, 286f);
        CampfireRules.PlaceBlocker(ZoneKind.Street, 22f, spot, [], 0).ShouldBeNull();
        CampfireRules.PlaceBlocker(ZoneKind.Room, 22f, spot, [], 0).ShouldNotBeNull();
        CampfireRules.PlaceBlocker(ZoneKind.Tunnel, 22f, spot, [], 0).ShouldNotBeNull();
        CampfireRules.PlaceBlocker(ZoneKind.Yard, 22f, spot, [], 0).ShouldNotBeNull();
        CampfireRules.PlaceBlocker(ZoneKind.Street, 12f, spot, [], 0).ShouldBe("It is too bright to light a campfire");
        CampfireRules.PlaceBlocker(ZoneKind.Street, 22f, spot, [new Vector2(560f, 286f)], 1).ShouldBe("There is a fire here already");
        CampfireRules.PlaceBlocker(ZoneKind.Street, 22f, spot, [new Vector2(700f, 286f)], 1).ShouldBeNull();
        CampfireRules.PlaceBlocker(ZoneKind.Street, 22f, spot, [], CampfireRules.MaxFires).ShouldNotBeNull();
    }

    [Test]
    public void ACampfireHealsWithinEightyPixelsAndSeatsWithinSixty()
    {
        Vector2 fire = new(500f, 286f);
        CampfireRules.Heals(new Vector2(570f, 290f), fire).ShouldBeTrue();
        CampfireRules.Heals(new Vector2(590f, 286f), fire).ShouldBeFalse();
        CampfireRules.CanSit(new Vector2(550f, 286f), fire).ShouldBeTrue();
        CampfireRules.CanSit(new Vector2(575f, 286f), fire).ShouldBeFalse();
        CampfireRules.HealRadius.ShouldBe(80f);
        CampfireRules.HealInterval.ShouldBe(2f);
    }

    [Test]
    public void WanderingZombiesTurnAwayFromTheGlareOfAFire()
    {
        Vector2 fire = new(1000f, 286f);
        Vector2 heading = Vector2.Right;
        CampfireRules.Deflect(new Vector2(500f, 286f), heading, [fire]).ShouldBe(heading);
        CampfireRules.Deflect(new Vector2(1100f, 286f), heading, [fire]).ShouldBe(Vector2.Right);
        CampfireRules.Deflect(new Vector2(1100f, 286f), Vector2.Left, [fire]).X.ShouldBeGreaterThan(0.99f);
        CampfireRules.Deflect(new Vector2(900f, 286f), Vector2.Right, [fire]).X.ShouldBeLessThan(-0.99f);
        Vector2 slide = CampfireRules.Deflect(new Vector2(1000f - CampfireRules.KeepOutRadius - 5f, 250f), new Vector2(1f, 0.2f).Normalized(), [fire]);
        slide.X.ShouldBeLessThan(0.2f);
        CampfireRules.Deflect(new Vector2(900f, 286f), Vector2.Zero, [fire]).X.ShouldBeLessThan(0f);
        CampfireRules.Deflect(new Vector2(500f, 286f), Vector2.Zero, []).ShouldBe(Vector2.Zero);
    }

    [Test]
    public void CampfiresTravelAsJsonAndTheKitIsAnItemWithAnIcon()
    {
        List<Campfire> fires = [new() { Id = 3, Zone = 1, X = 400.5f, Y = 286f, Left = 100f }, new() { Id = 4, Zone = 2, X = 90f, Y = 280f, Left = 360f }];
        List<Campfire> back = Campfire.FromJson(Campfire.ToJson(fires));
        back.Count.ShouldBe(2);
        back[0].Position.ShouldBe(new Vector2(400.5f, 286f));
        back[1].Zone.ShouldBe(2);
        Campfire.FromJson("nonsense").ShouldBeEmpty();
        ItemCatalog.Get(ItemCatalogTrade.CampfireKit).Name.ShouldBe("Campfire Kit");
        PixelCanvas icon = ItemIcons.Icon(ItemCatalogTrade.CampfireKit);
        int opaque = 0;
        for (int y = 0; y < icon.Height; y++)
        {
            for (int x = 0; x < icon.Width; x++)
            {
                opaque += icon.Get(x, y).A > 0f ? 1 : 0;
            }
        }

        opaque.ShouldBeGreaterThan(60);
        CampfireArt.Paint().Width.ShouldBe(CampfireArt.Width);
    }

    [Test]
    public void ACampfireIsPutAheadOnClearGroundAndElsewhereWhenSomethingWouldCoverIt()
    {
        Vector2 player = new(500f, 260f);
        CampfireRules.PlaceSpot(player, true, _ => true, []).ShouldBe(player + new Vector2(34f, 0f));
        CampfireRules.PlaceSpot(player, false, _ => true, []).ShouldBe(player + new Vector2(-34f, 0f));
        List<(Vector2 Foot, float Width, float Height)> table = [(new Vector2(550f, 268f), 50f, 24f)];
        Vector2 spot = CampfireRules.PlaceSpot(player, true, _ => true, table);
        CampfireRules.Crowding(spot, table).ShouldBe(0f);
        CampfireRules.CanSit(player, spot).ShouldBeTrue();
        CampfireRules.Crowding(player + new Vector2(34f, 0f), [(new Vector2(550f, 230f), 50f, 24f)]).ShouldBe(0f);

        // A cart well in front is tall enough to reach the pit, a low thing at the same foot is not.
        CampfireRules.Crowding(player, [(new Vector2(500f, 296f), 50f, 40f)]).ShouldBeGreaterThan(0f);
        CampfireRules.Crowding(player, [(new Vector2(500f, 296f), 50f, 20f)]).ShouldBe(0f);
        CampfireRules.PlaceSpot(player, true, p => p == player, table).ShouldBe(player);
    }

}
