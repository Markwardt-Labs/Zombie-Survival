namespace Markwardt.ZombieSurvival;

public class SecretRoomTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static HashSet<int> Excluded(CityMap city)
    {
        HashSet<int> excluded = [.. city.Sources.Values, .. SurvivorPlanner.Plan(city.Buildings, city.Zones, city.Seed).Select(e => e.Id)];
        excluded.UnionWith(SafehousePlanner.Plan(city.Buildings, city.Zones, city.Seed, city.DistrictOf, excluded).Select(p => p.Building));
        return excluded;
    }

    private static List<SecretPlan> Plan(CityMap city)
        => SecretRooms.Plan(city.Buildings, city.Zones, city.Seed, city.DistrictOf, Excluded(city));

    private static string PropsOf(CityMap city, IEnumerable<int> buildings)
        => string.Join("|", buildings.SelectMany(b => city.Buildings[b].Rooms).SelectMany(r => city.Zones[r].Props.Select(p => $"{r}:{p.Index}:{p.Def.Id}:{p.X}:{p.FootY}:{p.Seed}:{p.ContainerId}")));

    [Test]
    public void PlansAreTheSameEveryTimeAndNeverTheManorOrAnExcludedBuilding()
    {
        foreach (int seed in seeds)
        {
            CityMap city = CityMap.Generate(seed);
            HashSet<int> excluded = Excluded(city);
            List<SecretPlan> plans = Plan(city);
            plans.ShouldNotBeEmpty();
            string again = string.Join(";", Plan(CityMap.Generate(seed)).Select(p => $"{p.Building}:{p.Zone}:{p.PropIndex}:{p.Kind}:{p.Use}"));
            again.ShouldBe(string.Join(";", plans.Select(p => $"{p.Building}:{p.Zone}:{p.PropIndex}:{p.Kind}:{p.Use}")));
            foreach (SecretPlan plan in plans)
            {
                city.Buildings[plan.Building].IsManor.ShouldBeFalse();
                excluded.ShouldNotContain(plan.Building);
                plans.Count(p => p.Building == plan.Building).ShouldBe(1);
            }
        }
    }

    [Test]
    public void AboutOneBuildingInFourteenHidesAStash()
    {
        int eligible = 0;
        int hidden = 0;
        foreach (int seed in seeds)
        {
            CityMap city = CityMap.Generate(seed);
            HashSet<int> excluded = Excluded(city);
            eligible += city.Buildings.Count(b => !b.IsManor && b.Rooms.Count > 0 && !excluded.Contains(b.Id));
            hidden += Plan(city).Count;
        }

        SecretRooms.OneIn.ShouldBe(14);
        (hidden / (float)eligible).ShouldBeInRange(1f / 24f, 1f / 8f);
    }

    [Test]
    public void EverySpotIsOnPlainGroundFloorFurnitureThatCanBeStoodAt()
    {
        foreach (int seed in seeds)
        {
            CityMap city = CityMap.Generate(seed);
            foreach (SecretPlan plan in Plan(city))
            {
                BuildingInfo building = city.Buildings[plan.Building];
                plan.Zone.ShouldBe(building.Rooms[0]);
                ZoneInfo room = city.Zones[plan.Zone];
                room.Level.ShouldBe(0);
                PlacedProp prop = room.Props[plan.PropIndex];
                prop.Def.Hiding.ShouldBeFalse();
                prop.Def.Shelter.ShouldBeFalse();
                prop.Def.Pushable.ShouldBeFalse();
                room.Containers.ShouldNotContain(c => c.PropIndex == prop.Index);
                room.CanStand(plan.Use).ShouldBeTrue($"seed {seed} building {plan.Building} {prop.Def.Id} at {plan.Use}");
                SecretRooms.Reaches(plan, prop, plan.Use).ShouldBeTrue();
                plan.District.ShouldBe(city.DistrictOf(building.Street));
            }
        }
    }

    [Test]
    public void DistrictsUseTheirOwnKindOrTheOrdinaryOnes()
    {
        Dictionary<District, SecretKind> own = SecretRooms.Variants.Where(v => v.District != null).ToDictionary(v => v.District!.Value, v => v.Kind);
        HashSet<SecretKind> seen = [];
        foreach (int seed in new[] { 4, 15, 12345, 7, 99, 2024 })
        {
            CityMap city = CityMap.Generate(seed);
            foreach (SecretPlan plan in Plan(city))
            {
                seen.Add(plan.Kind);
                if (plan.Kind is not (SecretKind.Bookcase or SecretKind.Rug or SecretKind.Panel))
                {
                    own[plan.District].ShouldBe(plan.Kind);
                }
            }
        }

        seen.ShouldContain(SecretKind.Panel);
        seen.Count.ShouldBeGreaterThanOrEqualTo(5);
        own.Count.ShouldBe(6);
    }

    [Test]
    public void EveryVariantNamesFurnitureThatExistsAndHasAPrompt()
    {
        foreach (SecretVariant variant in SecretRooms.Variants)
        {
            variant.Prompt.ShouldStartWith("E  ");
            variant.Props.ShouldNotBeEmpty();
            foreach (string id in variant.Props)
            {
                PropCatalog.TryGet(id, out _).ShouldBeTrue($"{variant.Kind} {id}");
            }

            SecretRooms.VariantOf(variant.Kind).ShouldBe(variant);
        }

        SecretRooms.VariantOf(SecretKind.Bookcase).Prompt.ShouldBe("E  Search the wall");
        SecretRooms.VariantOf(SecretKind.Rug).Prompt.ShouldBe("E  Check under the rug");
        SecretRooms.Key(12).ShouldBe("secret:12");
        SecretRooms.SearchSeconds.ShouldBe(4f);
    }

    [Test]
    public void TheSecretPassChangesNoFurnitureAnywhere()
    {
        CityMap off = CityMap.Generate(12345);
        CityMap on = CityMap.Generate(12345);
        bool before = SecretRooms.Enabled;
        try
        {
            SecretRooms.Enabled = false;
            Plan(off).ShouldBeEmpty();
            SecretRooms.Enabled = true;
            List<SecretPlan> plans = Plan(on);
            plans.ShouldNotBeEmpty();
            HashSet<int> secret = plans.Select(p => p.Building).ToHashSet();
            int[] others = on.Buildings.Where(b => !secret.Contains(b.Id) && b.Rooms.Count > 0).Select(b => b.Id).ToArray();
            PropsOf(on, others).ShouldBe(PropsOf(off, others));
            PropsOf(on, secret).ShouldBe(PropsOf(off, secret));
            on.Zones.Sum(z => z.Blockers.Count).ShouldBe(off.Zones.Sum(z => z.Blockers.Count));
        }
        finally
        {
            SecretRooms.Enabled = before;
        }
    }

    [Test]
    public void AStashIsRicherThanAContainerAndBetterInTheLaterDistricts()
    {
        SeededRandom random = new(11);
        double Average(Func<List<(string Id, int Count)>> roll)
            => Enumerable.Range(0, 300).Average(_ => roll().Sum(l => l.Count));

        double container = Average(() => LootTable.Roll(random, ContainerKind.Cabinet, BuildingType.Manor, District.Suburbs));
        double early = Average(() => LootTable.Stash(random, District.Suburbs, ContainerKind.Cabinet));
        double late = Average(() => LootTable.Stash(random, District.OldTown, ContainerKind.Safe));
        early.ShouldBeGreaterThan(container * 1.8);
        late.ShouldBeGreaterThan(early);
        foreach (District district in Enum.GetValues<District>())
        {
            LootTable.StashUniques(district).ShouldAllBe(u => ItemCatalog.Exists(u.Id), district.ToString());
            LootTable.StashUniqueChance(district).ShouldBeInRange(0.2f, 0.6f);
            foreach (SecretVariant variant in SecretRooms.Variants)
            {
                LootTable.Stash(random, district, variant.Loot).ShouldAllBe(l => ItemCatalog.Exists(l.Id) || NoteCatalog.IsNote(l.Id));
            }
        }

        Enumerable.Range(0, 300).Count(_ => LootTable.Stash(random, District.Military, ContainerKind.Armory).Any(l => LootTable.StashUniques(District.Military).Any(u => u.Id == l.Id))).ShouldBeGreaterThan(30);
    }

    [Test]
    public void TheOverlayHintsAreSmallAndTheOpenedStashShowsACompartment()
    {
        foreach ((string prop, SecretKind kind) in new[] { ("bookcase", SecretKind.Bookcase), ("rug", SecretKind.Rug), ("picture", SecretKind.Panel), ("specimen_fridge", SecretKind.Morgue), ("poster", SecretKind.Locker), ("breaker_cabinet", SecretKind.Safe), ("doormat", SecretKind.Hatch), ("altar", SecretKind.Reliquary), ("server_rack", SecretKind.Server) })
        {
            PropDef def = PropCatalog.Get(prop);
            int hint = Opaque(SecretArt.Paint(def, 1, kind, false));
            int open = Opaque(SecretArt.Paint(def, 1, kind, true));
            hint.ShouldBeGreaterThanOrEqualTo(2, prop);
            hint.ShouldBeLessThanOrEqualTo(26, prop);
            open.ShouldBeGreaterThan(hint, prop);
            Opaque(SecretArt.Paint(def, 1, kind, false)).ShouldBe(hint);
        }
    }

    private static int Opaque(PixelCanvas canvas)
    {
        int count = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.1f)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
