namespace Markwardt.ZombieSurvival;

public class WaterTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryPieceExistsAndHasAKind()
    {
        foreach (string id in WaterRules.Pieces)
        {
            WaterRules.KindOf(id).ShouldNotBeNull();
            (PropCatalog.All.Any(p => p.Id == id) || StreetPropCatalog.Get(id).Id == id).ShouldBeTrue(id);
        }

        WaterRules.KindOf("wardrobe").ShouldBeNull();
    }

    [Test]
    public void PipesRunOutUntilTheMainsAreBack()
    {
        int[] taps = [.. Enumerable.Range(1, 200).Select(seed => WaterRules.Capacity(WaterSourceKind.Tap, seed, 0, false))];
        taps.ShouldContain(0);
        taps.ShouldContain(2);
        WaterRules.Capacity(WaterSourceKind.Hydrant, 7, 0, false).ShouldBe(4);
        foreach (WaterSourceKind kind in new[] { WaterSourceKind.Tap, WaterSourceKind.Hydrant, WaterSourceKind.Fountain })
        {
            WaterRules.Capacity(kind, 7, 0, true).ShouldBe(-1);
        }

        foreach (WaterSourceKind kind in new[] { WaterSourceKind.Pool, WaterSourceKind.Trough, WaterSourceKind.Well })
        {
            WaterRules.Capacity(kind, 7, 0, false).ShouldBe(-1);
        }
    }

    [Test]
    public void ACoolerHoldsWhatItsJugShows()
    {
        WaterRules.Capacity(WaterSourceKind.Cooler, 3, 0, true).ShouldBe(3);
        WaterRules.Capacity(WaterSourceKind.Cooler, 3, 1, false).ShouldBe(0);
        WaterRules.Capacity(WaterSourceKind.Cooler, 3, 2, false).ShouldBe(1);
        WaterRules.Left(3, 1).ShouldBe(2);
        WaterRules.Left(3, 9).ShouldBe(0);
        WaterRules.Left(-1, 9).ShouldBe(-1);
    }

    [Test]
    public void FoulWaterSickensAndSafeWaterRunsThePipesClear()
    {
        int rusty = Enumerable.Range(1, 200).First(seed => WaterRules.Foul(WaterSourceKind.Tap, "bath_sink", seed, 0, false));
        int clear = Enumerable.Range(1, 200).First(seed => !WaterRules.Foul(WaterSourceKind.Tap, "bath_sink", seed, 0, false));
        clear.ShouldNotBe(rusty);
        WaterRules.Foul(WaterSourceKind.Tap, "bath_sink", rusty, 0, true).ShouldBeFalse();
        WaterRules.Foul(WaterSourceKind.Pool, "stone_fountain", 1, 0, true).ShouldBeTrue();
        WaterRules.Foul(WaterSourceKind.Pool, "plaza_fountain", 1, 1, false).ShouldBeFalse();
        WaterRules.Foul(WaterSourceKind.Well, "stone_well", rusty, 0, false).ShouldBeFalse();
        WaterRules.SickChance(true).ShouldBeGreaterThan(0f);
        WaterRules.SickChance(false).ShouldBe(0f);
        IllnessRules.SicknessChance(WaterRules.Filled(true), false).ShouldBeGreaterThan(0f);
        IllnessRules.SicknessChance(WaterRules.Filled(false), false).ShouldBe(0f);
        ItemCatalog.Exists("bottle").ShouldBeTrue();
    }

    [Test]
    public void TheManorFountainStagnatesUntilTheBaseHasSafeWaterAndNeverRunsDry()
    {
        WaterRules.Foul(WaterSourceKind.Pool, WaterRules.ManorFountain, 0, 0, false).ShouldBeTrue();
        WaterRules.Foul(WaterSourceKind.Pool, WaterRules.ManorFountain, 0, 0, true).ShouldBeFalse();
        byte[] stagnant = WaterArt.Paint(WaterRules.ManorFountain, 72, 64, 0, -1, -1, true, false, 0).Image.GetData();
        stagnant.SequenceEqual(WaterArt.Paint(WaterRules.ManorFountain, 72, 64, 0, -1, -1, false, false, 0).Image.GetData()).ShouldBeFalse();
        WaterRules.Capacity(WaterSourceKind.Pool, 0, 0, false).ShouldBe(-1);
        CityMap city = TestCities.Get(4);
        city.Manor.Scenery.Count(d => d.Kind == "fountain").ShouldBe(1);
        byte[] first = WaterArt.Paint(WaterRules.ManorFountain, 72, 64, 0, -1, -1, false, false, 0).Image.GetData();
        byte[] second = WaterArt.Paint(WaterRules.ManorFountain, 72, 64, 0, -1, -1, false, false, 1).Image.GetData();
        first.SequenceEqual(second).ShouldBeFalse();
        WaterArt.Animates(WaterRules.ManorFountain, -1, false).ShouldBeTrue();
    }

    [Test]
    public void ASourceThatNeverRunsOutIsOnlyMarkedAsUsed()
    {
        WaterRules.Drawn(-1, 0).ShouldBe(1);
        WaterRules.Drawn(-1, 1).ShouldBe(1);
        WaterRules.Drawn(-1, 3).ShouldBe(3);
        WaterRules.Drawn(4, 1).ShouldBe(2);
    }

    [Test]
    public void AGreenJugDrainsToGreenGlass()
    {
        Color green = WaterArt.Paint("water_cooler", 16, 42, 3, 3, 0, false, true, 0).Image.GetPixel(7, 5);
        Color blue = WaterArt.Paint("water_cooler", 16, 42, 0, 3, 0, false, true, 0).Image.GetPixel(7, 5);
        (green.G - green.B).ShouldBeGreaterThan(blue.G - blue.B);
    }

    [Test]
    public void ADrawnSourceLooksDrawn()
    {
        foreach ((string id, int width, int height) in new[] { ("bath_sink", 24, 36), ("sink_counter", 52, 40), ("water_cooler", 16, 42), ("hydrant", 14, 22), ("water_fountain", 16, 34) })
        {
            byte[] full = WaterArt.Paint(id, width, height, 0, 3, 3, false, false, 0).Image.GetData();
            byte[] dry = WaterArt.Paint(id, width, height, 0, 3, 0, false, true, 0).Image.GetData();
            full.SequenceEqual(dry).ShouldBeFalse(id);
        }

        byte[] green = WaterArt.Paint("water_trough", 50, 28, 0, -1, -1, true, false, 0).Image.GetData();
        green.Any(b => b != 0).ShouldBeTrue();
        WaterArt.Animates("water_trough", -1, false).ShouldBeFalse();
        WaterArt.Animates("bath_sink", 0, false).ShouldBeFalse();
    }

    [Test]
    public void TheActionsHaveIconsAndHands()
    {
        ActionIconArt.Painted.ShouldContain(ActionIcon.Drink);
        ActionIconArt.Painted.ShouldContain(ActionIcon.Fill);
        FieldUseLook.ToMouth(CrewTool.Handful).ShouldBeTrue();
        FieldUseLook.Raised(CrewTool.FillBottle).ShouldBeTrue();
        BaseDetailArt.Paint(BaseDetailArt.Tool(CrewTool.Handful)).Width.ShouldBeGreaterThan(4);
        BaseDetailArt.Paint(BaseDetailArt.Tool(CrewTool.FillBottle)).Width.ShouldBeGreaterThan(4);
    }

    [Test]
    public void DrawnWaterSurvivesTheSaveAndOldSavesHaveNone()
    {
        SaveData saved = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { Name = "water", WaterDrawn = new() { ["3:5"] = 2 } }))!;
        saved.WaterDrawn!["3:5"].ShouldBe(2);
        JsonSerializer.Deserialize<SaveData>("{\"Name\":\"old\"}")!.WaterDrawn.ShouldBeNull();
    }

    [Test]
    public void TheCityHasWaterAndGenerationIsUntouched()
    {
        CityMap city = TestCities.Get(4);
        List<string> placed = [.. city.Zones.SelectMany(z => z.HasStreetProps ? z.StreetProps.Select(p => p.Id) : z.Props.Select(p => p.Def.Id)).Where(id => WaterRules.KindOf(id) != null)];
        foreach (string id in new[] { "bath_sink", "sink_counter", "water_cooler", "hydrant" })
        {
            placed.ShouldContain(id);
        }
    }
}
