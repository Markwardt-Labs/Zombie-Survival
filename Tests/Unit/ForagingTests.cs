namespace Markwardt.ZombieSurvival;

public class ForagingTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void AFishTakesSixToFourteenSecondsToBiteAndTheWaitIsSeeded()
    {
        float low = float.MaxValue;
        float high = 0f;
        for (int i = 0; i < 200; i++)
        {
            float wait = ForageRules.BiteWait(SeededRandom.From(7, 8100, i));
            low = Math.Min(low, wait);
            high = Math.Max(high, wait);
            wait.ShouldBeInRange(6f, 14f);
            ForageRules.BiteWait(SeededRandom.From(7, 8100, i)).ShouldBe(wait);
        }

        low.ShouldBeLessThan(7.5f);
        high.ShouldBeGreaterThan(12.5f);
    }

    [Test]
    public void CastsBringUpFourKindsOfFishAndNowAndThenJunkAndTheWaterfrontHoldsMoreCatfish()
    {
        Dictionary<string, int> names = [];
        int junk = 0;
        for (int i = 0; i < 4000; i++)
        {
            FishCatch caught = ForageRules.RollCatch(SeededRandom.From(3, 8400, i), District.Suburbs, 0);
            names[caught.Name] = names.GetValueOrDefault(caught.Name) + 1;
            if (caught.IsFish)
            {
                caught.Item.ShouldBeOneOf("fish", "crayfish");
                caught.Count.ShouldBeInRange(1, 4);
            }
            else
            {
                junk++;
                ItemCatalog.Exists(caught.Item).ShouldBeTrue(caught.Item);
            }
        }

        names.Keys.Count(n => n is "a perch" or "a carp" or "a trout" or "a catfish").ShouldBe(4);
        junk.ShouldBeInRange(500, 1100);
        int suburbCatfish = names["a catfish"];
        int waterCatfish = 0;
        for (int i = 0; i < 4000; i++)
        {
            waterCatfish += ForageRules.RollCatch(SeededRandom.From(3, 8400, i), District.Waterfront, 0).Name == "a catfish" ? 1 : 0;
        }

        waterCatfish.ShouldBeGreaterThan(suburbCatfish);
        ForageRules.RollCatch(SeededRandom.From(9, 9), District.Midtown, 3).Name.ShouldBe(ForageRules.RollCatch(SeededRandom.From(9, 9), District.Midtown, 3).Name);
    }

    [Test]
    public void PlantsGiveTheirOwnFoodAndKeenEyesGiveAnExtraOne()
    {
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            string item = ForageRules.ItemOf(kind);
            ItemCatalog.Exists(item).ShouldBeTrue(item);
            for (int i = 0; i < 60; i++)
            {
                List<(string Id, int Count)> loot = ForageRules.RollPlant(SeededRandom.From(5, 8450, i), kind, 0);
                loot[0].Id.ShouldBe(item);
                loot[0].Count.ShouldBeInRange(1, 4);
                loot.ShouldAllBe(l => ItemCatalog.Exists(l.Id) && l.Count > 0);
            }
        }

        int plain = 0;
        int keen = 0;
        for (int i = 0; i < 100; i++)
        {
            plain += ForageRules.RollPlant(SeededRandom.From(5, 8450, i), PlantKind.Berries, 0)[0].Count;
            keen += ForageRules.RollPlant(SeededRandom.From(5, 8450, i), PlantKind.Berries, 5)[0].Count;
        }

        keen.ShouldBe(plain + 100);
    }

    [Test]
    public void AWreckGivesScrapAndNailsAndACrowbarHalvesTheWork()
    {
        for (int i = 0; i < 80; i++)
        {
            List<(string Id, int Count)> loot = ForageRules.RollWreck(SeededRandom.From(2, 8470, i));
            loot.First(l => l.Id == "scrap").Count.ShouldBeInRange(2, 4);
            loot.First(l => l.Id == "nails").Count.ShouldBeInRange(1, 4);
            loot.Select(l => l.Id).ShouldAllBe(id => new[] { "scrap", "nails", "springs", "gears" }.Contains(id));
        }

        Enumerable.Range(0, 200).Any(i => ForageRules.RollWreck(SeededRandom.From(2, 8470, i)).Any(l => l.Id == "springs")).ShouldBeTrue();
        ForageRules.StripTime(true).ShouldBeLessThan(ForageRules.StripTime(false));
        ForageRules.IsPryTool("crowbar").ShouldBeTrue();
        ForageRules.IsPryTool("bat").ShouldBeFalse();
    }

    [Test]
    public void APickedPlantGrowsBackAfterOneGameDayAndAWreckIsStrippedOnce()
    {
        ForageState state = new();
        state.PlantReady(4, 0.0).ShouldBeTrue();
        state.Pick(4, 100.0).ShouldBeTrue();
        state.Pick(4, 100.0).ShouldBeFalse();
        state.PlantReady(4, 100.0 + DayCycle.DayLength - 1.0).ShouldBeFalse();
        state.PlantWait(4, 200.0).ShouldBe(DayCycle.DayLength - 100.0, 0.001);
        state.PlantReady(4, 100.0 + DayCycle.DayLength).ShouldBeTrue();
        state.Pick(4, 100.0 + DayCycle.DayLength).ShouldBeTrue();
        state.PlantReady(5, 150.0).ShouldBeTrue();
        ForageRules.RegrowSeconds.ShouldBe(720f);
        state.Strip(9).ShouldBeTrue();
        state.Strip(9).ShouldBeFalse();
        state.IsStripped(9).ShouldBeTrue();
        state.IsStripped(8).ShouldBeFalse();
        state.Gathered.ShouldBe(3);
    }

    [Test]
    public void RainBarrelsFillInStormsFasterWithThePurifierAndEmptyWhenCollected()
    {
        ForageRules.BarrelAfter(0, 19f, false).ShouldBe(0);
        ForageRules.BarrelAfter(0, 20f, false).ShouldBe(1);
        ForageRules.BarrelAfter(0, 40f, false).ShouldBe(2);
        ForageRules.BarrelAfter(0, 26f, true).ShouldBe(2);
        ForageRules.BarrelAfter(3, 1000f, true).ShouldBe(4);
        ForageRules.WaterItem(false).ShouldBe("cleanwater");
        ForageRules.WaterItem(true).ShouldBe("purified");
        ForageState state = new();
        state.Rain([1, 2], 1).ShouldBeTrue();
        state.Water(1).ShouldBe(1);
        for (int i = 0; i < 5; i++)
        {
            state.Rain([1], 1);
        }

        state.Water(1).ShouldBe(ForageRules.BarrelCapacity);
        state.Rain([1], 1).ShouldBeFalse();
        state.Draw(1).ShouldBe(4);
        state.Water(1).ShouldBe(0);
        state.Draw(1).ShouldBe(0);
        state.Water(2).ShouldBe(1);
    }

    [Test]
    public void ASnareHoldsThreePerPlayerSitsAtTheEdgeOfAStreetAndOnlyCatchesAfterAWait()
    {
        ForageState state = new();
        for (int i = 0; i < 3; i++)
        {
            state.SetSnare(1, new Vector2(100f + (i * 80f), 230f), "Ann", 0.0).ShouldNotBeNull();
        }

        state.SetSnare(1, new Vector2(500f, 230f), "Ann", 0.0).ShouldBeNull();
        state.SetSnare(1, new Vector2(500f, 230f), "Bob", 0.0).ShouldNotBeNull();
        state.SnaresOf("Ann").ShouldBe(3);
        state.RemoveSnare(state.Snares[0].Id).ShouldBeTrue();
        state.SnaresOf("Ann").ShouldBe(2);
        ForageRules.CanSet(ZoneKind.Street, 230f, [], new Vector2(300f, 230f)).ShouldBeTrue();
        ForageRules.CanSet(ZoneKind.Street, 286f, [], new Vector2(300f, 286f)).ShouldBeFalse();
        ForageRules.CanSet(ZoneKind.Street, 330f, [], new Vector2(300f, 330f)).ShouldBeTrue();
        ForageRules.CanSet(ZoneKind.Room, 230f, [], new Vector2(300f, 230f)).ShouldBeFalse();
        ForageRules.CanSet(ZoneKind.Street, 230f, [new Vector2(320f, 230f)], new Vector2(300f, 230f)).ShouldBeFalse();
        ForageRules.SnareCatch(SeededRandom.From(1, 8500, 0), 60f).ShouldBeNull();
        int caught = 0;
        for (int i = 0; i < 300; i++)
        {
            (SnareGame Game, string Name, int Count)? result = ForageRules.SnareCatch(SeededRandom.From(1, 8500, i), 900f);
            if (result != null)
            {
                caught++;
                result.Value.Name.ShouldBeOneOf("a rabbit", "a fat rat", "a squirrel", "a wood pigeon");
                result.Value.Count.ShouldBeInRange(1, 2);
            }

            if (ForageRules.SnareCatch(SeededRandom.From(1, 8500, i), 400f) != null)
            {
                ForageRules.SnareCatch(SeededRandom.From(1, 8500, i), 700f).ShouldNotBeNull("a catch stays caught");
            }
        }

        caught.ShouldBeGreaterThan(200);
    }

    [Test]
    public void RawMushroomsAreRiskyRawFishAndGameLessSoAndCookedFoodIsSafeAndBetter()
    {
        ForageRules.SicknessChance("mushroom").ShouldBeGreaterThan(ForageRules.SicknessChance("rabbit"));
        ForageRules.SicknessChance("rabbit").ShouldBeGreaterThan(ForageRules.SicknessChance("fish"));
        ForageRules.SicknessChance("fish").ShouldBeGreaterThan(0f);
        foreach (string id in new[] { "cookedfish", "cookedrabbit", "mushroomstew", "berries", "beans", "herbs" })
        {
            ForageRules.SicknessChance(id).ShouldBe(0f, id);
        }

        ItemCatalog.Get("cookedfish").Heal.ShouldBeGreaterThan(ItemCatalog.Get("fish").Heal);
        ItemCatalog.Get("cookedrabbit").Heal.ShouldBeGreaterThan(ItemCatalog.Get("rabbit").Heal);
        ItemCatalog.Get("mushroomstew").Heal.ShouldBeGreaterThan(ItemCatalog.Get("mushroom").Heal);
        IllnessRules.SicknessChance("mushroom", false).ShouldBe(0f);
    }

    [Test]
    public void TheNewItemsAreRecipesValuesAndLootAndTheStewNeedsTheKitchen()
    {
        ItemCatalogForage.All.Count.ShouldBeInRange(6, 10);
        foreach (ItemDef def in ItemCatalogForage.All)
        {
            ItemCatalog.Get(def.Id).ShouldBeSameAs(def);
            ItemValues.Of(def.Id).ShouldBeInRange(ItemValues.Min, ItemValues.Max);
        }

        foreach (Recipe recipe in ItemCatalogForage.Made)
        {
            Recipes.Find(recipe.Id).ShouldBe(recipe);
        }

        Recipes.Find("mushroomstew")!.Station.ShouldBe(BaseProjects.Kitchen);
        Recipes.Find("fishingrod")!.Station.ShouldBeNull();
        Recipes.Find("snare")!.Station.ShouldBeNull();
        Recipes.Find("cookedfish")!.Inputs.ShouldContainKey("fish");
        ItemCatalogForage.Loot(ContainerKind.Tools).Select(l => l.Id).ShouldContain("fishingrod");
        LootTable.Entries(ContainerKind.Tools).Select(e => e.Id).ShouldContain("snare");
        ItemValues.Of("cookedfish").ShouldBeGreaterThan(ItemValues.Of("fish"));
    }

    [Test]
    public void ThePlansAreTheSameEveryTimeAndEverySiteStandsOnFreeGroundAwayFromTheGates()
    {
        foreach (int seed in seeds.Take(1))
        {
            CityMap city = CityMap.Generate(seed);
            List<ForageSite> sites = ForagePlan.Plan(city, seed);
            sites.Select(s => s.Id).Distinct().Count().ShouldBe(sites.Count);
            string again = string.Join(";", ForagePlan.Plan(CityMap.Generate(seed), seed).Select(s => $"{s.Id}:{s.Zone}:{s.Kind}:{s.Position}:{s.Plant}"));
            again.ShouldBe(string.Join(";", sites.Select(s => $"{s.Id}:{s.Zone}:{s.Kind}:{s.Position}:{s.Plant}")));
            foreach (ForageSite site in sites)
            {
                ZoneInfo zone = city.Zones[site.Zone];
                (zone.Kind == ZoneKind.Street || zone.IsRoof && site.Kind == ForageKind.Plant).ShouldBeTrue($"{site.Kind} {site.Id}");
                if (site.Kind != ForageKind.Wreck)
                {
                    zone.CanStand(site.Position + new Vector2(0f, 16f)).ShouldBeTrue($"{site.Kind} {site.Id}");
                    zone.Gates.Where(g => g.Side.IsHorizontalEdge).ShouldAllBe(g => Math.Abs(g.Position - site.Position.X) > 20f);
                }
                else
                {
                    ForagePlan.Plan(city, seed).Count(s => s.Kind == ForageKind.Wreck && s.Zone == site.Zone).ShouldBeLessThanOrEqualTo(ForagePlan.MaxWrecks);
                    new[] { "car_sedan", "car_van", "car_wreck", "truck" }.ShouldContain(zone.StreetProps[site.PropIndex].Id);
                }

                site.Reaches(site.Position + new Vector2(0f, 8f)).ShouldBeTrue();
            }

            sites.Count(s => s.Kind == ForageKind.Pond && city.Zones[s.Zone].District == District.Waterfront).ShouldBe(3);
            sites.Any(s => s.Kind == ForageKind.Plant).ShouldBeTrue();
            sites.Any(s => s.Kind == ForageKind.Barrel).ShouldBeTrue();
            Enum.GetValues<PlantKind>().ShouldAllBe(k => sites.Any(s => s.Kind == ForageKind.Plant && s.Plant == k));
        }
    }

    [Test]
    public void ForagingStateSurvivesASaveAndLoadAndOldSavesAreEmpty()
    {
        ForageState state = new();
        state.Pick(3, 50.0);
        state.Strip(7);
        state.Rain([4], 2);
        state.SetSnare(2, new Vector2(120f, 232f), "Ann", 10.0)!.Checks = 2;
        state.Fish = 5;
        SaveData save = new() { Forage = state.ToData() };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        ForageState loaded = new();
        loaded.Load(back.Forage);
        loaded.PlantReady(3, 60.0).ShouldBeFalse();
        loaded.PlantReady(3, 50.0 + DayCycle.DayLength).ShouldBeTrue();
        loaded.IsStripped(7).ShouldBeTrue();
        loaded.Water(4).ShouldBe(2);
        loaded.Snares.Count.ShouldBe(1);
        loaded.Snares[0].Owner.ShouldBe("Ann");
        loaded.Snares[0].Checks.ShouldBe(2);
        loaded.Snares[0].Position.ShouldBe(new Vector2(120f, 232f));
        loaded.Fish.ShouldBe(5);
        loaded.SetSnare(2, new Vector2(300f, 232f), "Ann", 0.0)!.Id.ShouldBeGreaterThan(loaded.Snares[0].Id);
        ForageState empty = new();
        empty.Load(JsonSerializer.Deserialize<SaveData>("{}")!.Forage);
        empty.Snares.ShouldBeEmpty();
        empty.PlantReady(1, 0.0).ShouldBeTrue();
    }

    [Test]
    public void TheThreeNewAchievementsFollowTheirCounters()
    {
        Dictionary<PlayStat, int> stats = new() { [PlayStat.FishCaught] = 10, [PlayStat.Gathered] = 24, [PlayStat.DogsBefriended] = 1 };
        AchievementCatalog.Unlockable(new HashSet<string>(), stats).Select(a => a.Id).ShouldBe(["gone_fishing", "mans_best_friend"], ignoreOrder: true);
        stats[PlayStat.Gathered] = 25;
        AchievementCatalog.Unlockable(new HashSet<string>(), stats).Select(a => a.Id).ShouldContain("forager");
    }

    [Test]
    public void PlantBedsAndBarrelsBlockButPondsAndWrecksAddNothingAndNothingIsWalledOff()
    {
        int blocked = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            HashSet<int> split = city.Rubble.Select(r => r.Zone).ToHashSet();
            foreach (IGrouping<int, ForageSite> group in ForagePlan.Plan(city, seed).Where(s => !split.Contains(s.Zone)).GroupBy(s => s.Zone))
            {
                ZoneInfo zone = city.Zones[group.Key];
                List<Rect2> rects = group.Select(ForageRules.Block).OfType<Rect2>().ToList();
                group.Where(s => s.Kind is ForageKind.Pond or ForageKind.Wreck).ShouldAllBe(s => ForageRules.Block(s) == null);
                zone.Blockers.AddRange(rects);
                city.ResetNavigation(zone.Id);
                try
                {
                    NavGrid grid = city.Navigation(zone.Id);
                    int first = grid.Region(zone.Standing(zone.Gates[0]) + (zone.Gates[0].Side.Inward * 6f));
                    foreach (ForageSite site in group.Where(s => ForageRules.Block(s) != null))
                    {
                        rects.Any(r => r.HasPoint(site.Position + new Vector2(0f, 12f))).ShouldBeFalse($"seed {seed} site {site.Id}");
                        grid.Region(site.Position + new Vector2(0f, 12f)).ShouldBe(first, $"seed {seed} site {site.Id} ({site.Kind}) is walled off");
                        blocked++;
                    }
                }
                finally
                {
                    foreach (Rect2 rect in rects)
                    {
                        zone.Blockers.Remove(rect);
                    }

                    city.ResetNavigation(zone.Id);
                }
            }
        }

        blocked.ShouldBeGreaterThan(20);
    }

    [Test]
    public void NoPondPlantOrBarrelHidesBehindAVehicleOrATallProp()
    {
        ZoneInfo zone = TestCities.Get(4).Zones.First(z => z.Kind == ZoneKind.Street);
        Vector2 foot = new(900f, CityMap.FloorTop + 30f);
        StreetProp truck = new() { Id = "truck", Position = foot + new Vector2(0f, 24f), Seed = 1 };
        zone.StreetProps.Add(truck);
        try
        {
            ForagePlan.Hidden(ForagePlan.Fronts(zone, []), ForageKind.Plant, truck.Position - new Vector2(0f, 24f)).ShouldBeTrue();
        }
        finally
        {
            zone.StreetProps.Remove(truck);
        }

        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ForageSite site in ForagePlan.Plan(city, seed).Where(s => s.Kind != ForageKind.Wreck))
            {
                ForagePlan.Hidden(ForagePlan.Fronts(city.Zones[site.Zone], city.PlannedEncounters.Where(p => p.Zone == site.Zone)), site.Kind, site.Position).ShouldBeFalse($"seed {seed} {site.Kind} {site.Id} at {site.Position}");
            }
        }
    }

    [Test]
    public void OnlyTheWaterfrontHasPonds()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            ForagePlan.Ponds(district).ShouldBe(district == District.Waterfront ? 3 : 0, district.ToString());
        }
    }

    [Test]
    public void ThePondsPlantsBarrelsAndSnaresAreAllPainted()
    {
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            ForageArt.Plant(kind, 0).ShouldBeSameAs(ForageArt.Plant(kind, 4));
        }

        ForageArt.Barrel().ShouldBeSameAs(ForageArt.Barrel());
        ForageArt.SnareSet(SnareGame.Rabbit).ShouldNotBeSameAs(ForageArt.SnareSet(null));
        ForageArt.Pond(1).GetWidth().ShouldBe(ForageArt.PondWidth);
    }
}
