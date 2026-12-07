namespace Markwardt.ZombieSurvival;

public class IllnessTests(Node testScene) : TestClass(testScene)
{
    private static SurvivorEncounter Meet(int id)
        => new() { Id = id, Zone = 0, Position = Vector2.Zero, Name = $"Person{id}", Trade = SurvivorTrade.Scout, Personality = "Quiet.", Look = new SurvivorLook(), Cost = [] };

    [Test]
    public void AntisepticAntibioticsAndMedkitsCureSickness()
    {
        IllnessRules.Cures("antiseptic").ShouldBeTrue();
        IllnessRules.Cures("medkit").ShouldBeTrue();
        IllnessRules.Cures("antibiotics").ShouldBeTrue();
        IllnessRules.Cures("bandage").ShouldBeFalse();
        ItemCatalog.Exists("antiseptic").ShouldBeTrue();
        ItemCatalog.Exists("medkit").ShouldBeTrue();
        ItemCatalog.Exists("antibiotics").ShouldBeTrue();
    }

    [Test]
    public void OnlyDirtyWaterAndSodaMakeYouSickAndSafeWaterStopsIt()
    {
        IllnessRules.SicknessChance("water", false).ShouldBe(0.35f);
        IllnessRules.SicknessChance("soda", false).ShouldBe(0.35f);
        IllnessRules.SicknessChance("water", true).ShouldBe(0f);
        foreach (string clean in new[] { "purified", "cleanwater", "tea", "beans", "medkit" })
        {
            IllnessRules.SicknessChance(clean, false).ShouldBe(0f);
            ItemCatalog.Exists(clean).ShouldBeTrue();
        }

        IllnessRules.SafeWater(true, true).ShouldBeTrue();
        IllnessRules.SafeWater(true, false).ShouldBeFalse();
        IllnessRules.SafeWater(false, true).ShouldBeFalse();
        IllnessRules.MealChance(true).ShouldBe(0f);
        IllnessRules.MealChance(false).ShouldBe(0.2f);
    }

    [Test]
    public void IllnessSlowsStaminaWalkingAndHealing()
    {
        IllnessRules.StaminaFactor(false).ShouldBe(1f);
        IllnessRules.StaminaFactor(true).ShouldBeLessThan(1f);
        IllnessRules.SpeedFactor(false).ShouldBe(1f);
        IllnessRules.SpeedFactor(true).ShouldBeLessThan(1f);
        IllnessRules.HealFactor(false).ShouldBe(1f);
        IllnessRules.HealFactor(true).ShouldBe(0.5f);
    }

    [Test]
    public void TheCureEndsSicknessAndItRunsOut()
    {
        IllnessState state = new();
        state.Cure().ShouldBeFalse();
        state.Sicken(IllnessRules.SickSeconds).ShouldBeTrue();
        state.Cure().ShouldBeTrue();
        state.Sick.ShouldBeFalse();
        state.Sicken(IllnessRules.SickSeconds).ShouldBeTrue();
        state.Sick.ShouldBeTrue();
        state.Sicken(30f).ShouldBeFalse();
        state.SpeedFactor.ShouldBeLessThan(1f);
        state.HealFactor.ShouldBe(0.5f);
        state.Tick(59f);
        state.Sick.ShouldBeTrue();
        state.Tick(1.5f);
        state.Sick.ShouldBeFalse();
        state.SpeedFactor.ShouldBe(1f);
    }

    [Test]
    public void TheStateSurvivesASave()
    {
        IllnessState state = new();
        state.Load(25f);
        state.SickLeft.ShouldBe(25f);
        state.Load(-3f);
        state.Sick.ShouldBeFalse();
        PlayerSave save = new() { Sick = 12f };
        JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!.Sick.ShouldBe(12f);
        JsonSerializer.Deserialize<PlayerSave>("{\"Infected\":true}")!.Sick.ShouldBe(0f);
    }

    [Test]
    public void FoulWaterMakesFedSurvivorsMissTheirMeal()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0f));
        SurvivorRoster roster = new(campaign);
        roster.Add(Meet(1)).ShouldBeTrue();
        roster.Add(Meet(2)).ShouldBeTrue();
        Dictionary<string, int> stash = new() { ["beans"] = 3 };
        MealResult safe = roster.Feed(stash, 0f, () => 0f);
        safe.Sick.ShouldBeEmpty();
        safe.Hungry.ShouldBeEmpty();
        MealResult foul = roster.Feed(stash, 0.2f, () => 0.1f);
        foul.Sick.Count.ShouldBe(2);
        roster.Members.ShouldAllBe(m => m.Missed == 1);
        MealResult clean = roster.Feed(stash, 0.2f, () => 0.9f);
        clean.Sick.ShouldBeEmpty();
        roster.Members.ShouldAllBe(m => m.Missed == 0);
    }
}
