namespace Markwardt.ZombieSurvival;

public class HarvestTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly PlantKind[] wild = [PlantKind.Onions, PlantKind.Apples, PlantKind.Nettles];

    [Test]
    public void TheWildPlantsGrowInEveryCityAfterTheOlderSitesAndStandClear()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<ForageSite> sites = ForagePlan.Plan(city, seed).Where(s => !s.Flooded).ToList();
            List<ForageSite> grown = sites.Where(s => s.Kind == ForageKind.Plant && wild.Contains(s.Plant)).ToList();
            wild.ShouldAllBe(k => grown.Any(s => s.Plant == k), $"seed {seed}");
            grown.Min(s => s.Id).ShouldBeGreaterThan(sites.Except(grown).Where(s => s.Kind != ForageKind.Plant || s.Plant < PlantKind.Pumpkins).Max(s => s.Id), "no older id moves");
            foreach (ForageSite site in grown)
            {
                ZoneInfo zone = city.Zones[site.Zone];
                zone.CanStand(site.Position + new Vector2(0f, 16f)).ShouldBeTrue($"seed {seed} {site.Plant} {site.Id}");
                IEnumerable<EncounterPlan> encounters = city.PlannedEncounters.Where(p => p.Zone == site.Zone);
                ForagePlan.Hidden(ForagePlan.Fronts(zone, encounters), ForageKind.Plant, site.Position).ShouldBeFalse($"seed {seed} {site.Id}");
                zone.Gates.Where(g => g.Side == GateSide.North).ShouldAllBe(g => Math.Abs(g.Position - site.Position.X) >= g.HalfWidth);
            }
        }
    }

    [Test]
    public void TheWaterGivesEveryCatchAtTheRightTime()
    {
        HashSet<CatchLook> day = [];
        HashSet<CatchLook> night = [];
        int junk = 0;
        int lured = 0;
        for (int i = 0; i < 3000; i++)
        {
            FishCatch plain = ForageRules.RollCatch(SeededRandom.From(2, 8400, i), District.Waterfront, 0);
            day.Add(plain.Look);
            night.Add(ForageRules.RollCatch(SeededRandom.From(2, 8400, i), District.Waterfront, 0, true).Look);
            junk += plain.IsFish ? 0 : 1;
            lured += ForageRules.RollCatch(SeededRandom.From(2, 8400, i), District.Waterfront, 0, lure: true).IsFish ? 0 : 1;
            ItemCatalog.Exists(plain.Item).ShouldBeTrue(plain.Item);
        }

        day.ShouldNotContain(CatchLook.Eel);
        night.ShouldBe(Enum.GetValues<CatchLook>(), ignoreOrder: true);
        lured.ShouldBeLessThan(junk);
        ForageRules.BiteWait(SeededRandom.From(1, 1), true, true).ShouldBeLessThan(ForageRules.BiteWait(SeededRandom.From(1, 1)));
    }

    [Test]
    public void SnaresCatchFourAnimalsAndAPigeonLeavesFeathers()
    {
        HashSet<SnareGame> caught = [];
        for (int i = 0; i < 400; i++)
        {
            if (ForageRules.SnareCatch(SeededRandom.From(1, 8500, i), 900f) is { } found)
            {
                caught.Add(found.Game);
                ForageRules.SnareLoot(SeededRandom.From(1, 8550, i), found.Game, found.Count).ShouldAllBe(l => ItemCatalog.Exists(l.Id) && l.Count > 0);
            }
        }

        caught.ShouldBe(Enum.GetValues<SnareGame>(), ignoreOrder: true);
        ForageRules.SnareLoot(new SeededRandom(1), SnareGame.Pigeon, 1).Select(l => l.Id).ShouldBe(["pigeon", "feathers"]);
    }

    [Test]
    public void EveryHarvestItemCanBeHadAndCookedAndHasAPicture()
    {
        HashSet<string> pictures = [];
        foreach (ItemDef def in ItemCatalogHarvest.All)
        {
            ItemCatalog.Get(def.Id).ShouldBeSameAs(def);
            ReachabilityAudit.Obtainable.ShouldContain(def.Id);
            ItemValues.Of(def.Id).ShouldBeInRange(ItemValues.Min, ItemValues.Max);
            pictures.Add(Convert.ToHexString(ItemIcons.Icon(def.Id).Image.GetData())).ShouldBeTrue(def.Id);
        }

        foreach (Recipe recipe in ItemCatalogHarvest.Made)
        {
            Recipes.Find(recipe.Id).ShouldBe(recipe);
        }

        foreach (string dish in ItemCatalogHarvest.HotFood)
        {
            ForageRules.SicknessChance(dish).ShouldBe(0f);
            GearRules.IsHot(dish).ShouldBeTrue(dish);
            FieldUseLook.Using(dish, ItemKind.Food).ShouldBe(CrewTool.Plate);
        }

        foreach (CatchLook look in Enum.GetValues<CatchLook>())
        {
            ForageArt.Catch(look, false).GetWidth().ShouldBe(ForageArt.CatchWidth);
        }

        foreach (PlantKind plant in wild)
        {
            ForageArt.Plant(plant, 0, ForageLook.PlantRipe).ShouldNotBeSameAs(ForageArt.Plant(plant, 0, ForageLook.PlantBare));
        }
    }
}
