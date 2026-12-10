namespace Markwardt.ZombieSurvival;

/// <summary>The planter boxes: sowing, watering, growing, harvesting, saving and their art.</summary>
public class GardenTests(Node testScene) : TestClass(testScene)
{
    private static GardenState Sown(GardenCrop crop)
    {
        GardenState garden = new();
        Planter box = garden.Place(2, new Vector2(300f, 250f), "Ann")!;
        garden.Sow(box.Id, crop).ShouldBeTrue();
        return garden;
    }

    [Test]
    public void ACropOnlyGrowsInDampSoilAndRipensByStages()
    {
        GardenState garden = Sown(GardenCrop.Tomato);
        Planter box = garden.Planters[0];
        garden.Tick(1000f, false);
        box.Grown.ShouldBe(0f);

        List<int> stages = [box.Stage];
        for (int pour = 0; pour < 2; pour++)
        {
            garden.Water(box.Id).ShouldBeTrue();
            garden.Water(box.Id).ShouldBeFalse("soaked soil takes no more");
            for (int second = 0; second < GardenRules.WaterSeconds; second++)
            {
                garden.Tick(1f, false);
                if (box.Stage != stages[^1])
                {
                    stages.Add(box.Stage);
                }
            }
        }

        stages.ShouldBe([0, 1, 2, 3, GardenRules.RipeStage]);
        box.Wet.ShouldBeFalse();
        box.Ripe.ShouldBeTrue();
        garden.Reap(box.Id).ShouldBe(GardenCrop.Tomato);
        box.Crop.ShouldBe(GardenCrop.None);
        garden.Reap(box.Id).ShouldBe(GardenCrop.None);
        box.Harvests.ShouldBe(1);
    }

    [Test]
    public void RainWatersEveryBoxAndOnlyRipeBoxesAreReaped()
    {
        GardenState garden = Sown(GardenCrop.Herbs);
        garden.Tick(1f, true);
        garden.Planters[0].Wet.ShouldBeTrue();
        garden.Reap(garden.Planters[0].Id).ShouldBe(GardenCrop.None);
        for (int second = 0; second < GardenRules.GrowSeconds(GardenCrop.Herbs); second++)
        {
            garden.Tick(1f, true);
        }

        garden.Planters[0].Ripe.ShouldBeTrue();
    }

    [Test]
    public void APlayerKeepsAFewBoxesApartFromEachOther()
    {
        GardenState garden = new();
        for (int i = 0; i < GardenRules.MaxPerPlayer; i++)
        {
            garden.Place(1, new Vector2(100f + (i * 60f), 250f), "Ann").ShouldNotBeNull();
        }

        garden.Place(1, new Vector2(900f, 250f), "Ann").ShouldBeNull();
        garden.Place(1, new Vector2(105f, 250f), "Ben").ShouldBeNull("too close to a box that stands");
        garden.Place(1, new Vector2(900f, 250f), "Ben").ShouldNotBeNull();
        garden.Remove(1).ShouldBeTrue();
        garden.Place(1, new Vector2(1000f, 250f), "Ann").ShouldNotBeNull();
    }

    [Test]
    public void TheBoxesAreSavedAndAnUnknownCropComesBackAsBareSoil()
    {
        GardenState garden = Sown(GardenCrop.Pumpkin);
        garden.Water(garden.Planters[0].Id);
        garden.Tick(40f, false);
        string json = JsonSerializer.Serialize(garden.ToData());
        GardenState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<GardenData>(json)!, 10);
        Planter box = loaded.Planters.ShouldHaveSingleItem();
        box.Crop.ShouldBe(GardenCrop.Pumpkin);
        box.Grown.ShouldBe(40f);
        box.Water.ShouldBe(GardenRules.WaterSeconds - 40f);
        box.Owner.ShouldBe("Ann");
        loaded.Place(2, new Vector2(900f, 250f), "Ann")!.Id.ShouldNotBe(box.Id);

        loaded.Load(new GardenData { Planters = [new PlanterSave { Id = 1, Zone = 0, Crop = 99 }, new PlanterSave { Id = 2, Zone = 50 }] }, 10);
        loaded.Planters.ShouldHaveSingleItem().Crop.ShouldBe(GardenCrop.None);
        new SaveData().Garden.Planters.ShouldBeEmpty();
    }

    [Test]
    public void EveryCropHasSeedProduceAndALookOfItsOwnAtEveryStage()
    {
        HashSet<string> pictures = [];
        foreach (GardenCrop crop in GardenRules.Crops)
        {
            ItemCatalog.Exists(GardenRules.SeedOf(crop)).ShouldBeTrue(crop.ToString());
            ItemCatalog.Exists(GardenRules.ProduceOf(crop)).ShouldBeTrue(crop.ToString());
            GardenRules.CropOf(GardenRules.SeedOf(crop)).ShouldBe(crop);
            List<(string Id, int Count)> loot = GardenRules.Harvest(new SeededRandom(3), crop, 0);
            loot.ShouldContain(l => l.Id == GardenRules.ProduceOf(crop) && l.Count >= 2);
            loot.ShouldContain(l => l.Id == GardenRules.SeedOf(crop) && l.Count >= 1);
            for (int stage = 1; stage <= GardenRules.RipeStage; stage++)
            {
                pictures.Add(Convert.ToBase64String(PlanterArt.Paint(crop, stage, true).Image.GetData())).ShouldBeTrue($"{crop} {stage}");
            }

            PlanterArt.Paint(crop, 2, false).Image.GetData().ShouldNotBe(PlanterArt.Paint(crop, 2, true).Image.GetData());
        }
    }

    [Test]
    public void ABoxAndSeedCanBeFoundOrMadeAndNeedsTheSky()
    {
        ItemCatalog.Exists(ItemCatalogGarden.Box).ShouldBeTrue();
        Recipes.All.ShouldContain(r => r.Output == ItemCatalogGarden.Box);
        LootTable.Entries(ContainerKind.Tools).ShouldContain(e => e.Id == ItemCatalogGarden.Box);
        GardenRules.CanSetIn(ZoneKind.Street).ShouldBeTrue();
        GardenRules.CanSetIn(ZoneKind.Roof).ShouldBeTrue();
        GardenRules.CanSetIn(ZoneKind.Room).ShouldBeFalse();
        GardenRules.CanSetIn(ZoneKind.Tunnel).ShouldBeFalse();
    }

    [Test]
    public void ABoxKickedOverLosesAStageAndGrowsNothingUntilStoodUp()
    {
        GardenState garden = Sown(GardenCrop.Pumpkin);
        Planter box = garden.Planters[0];
        box.Grown = GardenRules.GrowSeconds(GardenCrop.Pumpkin);
        box.Water = 100f;
        int standing = box.Look;

        garden.Knock(box.Id).ShouldBeTrue();
        garden.Knock(box.Id).ShouldBeFalse("it lies already");
        box.Look.ShouldNotBe(standing);
        box.Stage.ShouldBe(GardenRules.RipeStage - 1);
        box.Wet.ShouldBeFalse();
        box.Ripe.ShouldBeFalse();
        box.Thirsty.ShouldBeFalse();
        garden.Water(box.Id).ShouldBeFalse();
        float grown = box.Grown;
        garden.Tick(500f, true);
        box.Wet.ShouldBeFalse("rain does not soak a box on its side");
        box.Grown.ShouldBe(grown);

        GardenState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<GardenData>(JsonSerializer.Serialize(garden.ToData()))!, 10);
        loaded.Planters[0].Knocked.ShouldBeTrue();

        garden.Right(box.Id).ShouldBeTrue();
        garden.Right(box.Id).ShouldBeFalse();
        garden.Water(box.Id).ShouldBeTrue();

        foreach (GardenCrop crop in GardenRules.Crops)
        {
            float rest = GardenRules.GrowSeconds(crop);
            for (int stage = GardenRules.RipeStage - 1; stage >= 0; stage--)
            {
                rest = GardenRules.TrampledGrowth(crop, rest);
                GardenRules.Stage(crop, rest).ShouldBe(stage, crop.ToString());
            }
        }

        PlanterArt.PaintKnocked(GardenCrop.Pumpkin).Image.GetData().ShouldNotBe(PlanterArt.Paint(GardenCrop.Pumpkin, 3, false).Image.GetData());
        PlanterArt.PaintKnocked(GardenCrop.None).Image.GetData().ShouldNotBe(PlanterArt.PaintKnocked(GardenCrop.Pumpkin).Image.GetData());
    }

    [Test]
    public void OnlyTheDeadAfterSomebodyOrWithAHordeKickABoxOver()
    {
        Vector2 box = new(300f, 250f);
        GardenRules.Tramples(box, box, ZombieState.Chase, false).ShouldBeTrue();
        GardenRules.Tramples(box, box, ZombieState.Wander, true).ShouldBeTrue();
        GardenRules.Tramples(box, box, ZombieState.Wander, false).ShouldBeFalse();
        GardenRules.Tramples(box, box, ZombieState.Dead, true).ShouldBeFalse();
        GardenRules.Tramples(box, box + new Vector2(40f, 0f), ZombieState.Chase, false).ShouldBeFalse();
        GardenRules.Tramples(box, box + new Vector2(0f, 20f), ZombieState.Chase, false).ShouldBeFalse();
    }

    [Test]
    public void HarvestsAndSupplyCallsHaveAchievementsWithTheirOwnPictures()
    {
        AchievementsGarden.All.Select(a => a.Stat).Distinct().ShouldBe([PlayStat.GardenHarvests, PlayStat.SupplyCalls]);
        AchievementsGarden.All.ShouldAllBe(a => AchievementCatalog.Find(a.Id) == a);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => AchievementIcons.Spec(a.Id)).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
    }
}
