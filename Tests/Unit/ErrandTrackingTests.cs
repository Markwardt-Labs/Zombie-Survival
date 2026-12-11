namespace Markwardt.ZombieSurvival;

/// <summary>Following an errand with the compass, what finishing one earns, and the dead who cannot see.</summary>
public class ErrandTrackingTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheCompassTakesTheNearestSpotStillToDo()
    {
        List<ContractSpot> spots = [new() { X = 100f }, new() { X = 400f }, new() { X = 900f }];
        ErrandRules.Nearest(spots, s => Math.Abs(s.X - 350f))!.X.ShouldBe(400f);
        spots[1].Done = true;
        ErrandRules.Nearest(spots, s => Math.Abs(s.X - 350f))!.X.ShouldBe(100f);
        spots.ForEach(s => s.Done = true);
        ErrandRules.Nearest(spots, s => s.X).ShouldBeNull();
        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            ErrandRules.CompassName(kind, "Noor").ShouldNotBeEmpty();
        }
    }

    [Test]
    public void ASingleBatteryIsSaidAsOne()
    {
        ErrandRules.CostText(RequestKind.Lantern).ShouldBe("1 battery and 2 scrap metal");
        SocialVisualRules.Counted("batteries", 2).ShouldBe("batteries");
    }

    [Test]
    public void TheTrackedErrandStaysWithThePlayerAndOldSavesLoad()
    {
        PlayerSave save = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(new PlayerSave { Errand = 7 }))!;
        save.Errand.ShouldBe(7);
        PlayerSave.Departed(save, null, [], [], 50f, 0, Vector2.Zero, -1).Errand.ShouldBe(7);
        JsonSerializer.Deserialize<PlayerSave>("{}")!.Errand.ShouldBe(0);
    }

    [Test]
    public void ErrandsHaveAHintAndAchievements()
    {
        Hint hint = HintPlan.All.Single(h => h.Id == "errands");
        HintContext none = new(1.0, false, false, new Dictionary<PlayStat, int>());
        hint.When(none).ShouldBeFalse();
        hint.When(none with { ErrandOpen = true }).ShouldBeTrue();
        AchievementCatalog.All.Count(a => a.Stat == PlayStat.Errands).ShouldBe(2);
    }

    [Test]
    public void SmokeHidesOnlyWhoStandsInItAndShowsOnTheDead()
    {
        GadgetRules.InSmoke(new Vector2(GadgetRules.SmokeRadius - 1f, 0f), Vector2.Zero).ShouldBeTrue();
        GadgetRules.InSmoke(new Vector2(GadgetRules.SmokeRadius + 1f, 0f), Vector2.Zero).ShouldBeFalse();
        FigurePosture posture = FigureTellRules.Posture(FigureTell.Blinded);
        posture.Lean.ShouldBeLessThan(0f);
        posture.Rate.ShouldBeLessThan(1f);
    }
}
