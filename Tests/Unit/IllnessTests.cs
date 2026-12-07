namespace Markwardt.ZombieSurvival;

public class IllnessTests(Node testScene) : TestClass(testScene)
{
    private static SurvivorEncounter Meet(int id)
        => new() { Id = id, Zone = 0, Position = Vector2.Zero, Name = $"Person{id}", Trade = SurvivorTrade.Scout, Personality = "Quiet.", Look = new SurvivorLook(), Cost = [] };

    [Test]
    public void ZombieHitsInfectAtTwelvePercentAndFoulOnesMore()
    {
        IllnessRules.InfectionChance(ZombieKind.Walker).ShouldBe(0.12f);
        IllnessRules.InfectionChance(ZombieKind.Brute).ShouldBe(0.12f);
        IllnessRules.InfectionChance(ZombieKind.Bloater).ShouldBeGreaterThan(0.12f);
        IllnessRules.InfectionChance(ZombieKind.Drowned).ShouldBeGreaterThan(0.12f);
    }

    [Test]
    public void AntisepticAntibioticsAndMedkitsCure()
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
        IllnessRules.StaminaFactor(false, false).ShouldBe(1f);
        IllnessRules.StaminaFactor(true, false).ShouldBeLessThan(1f);
        IllnessRules.StaminaFactor(false, true).ShouldBeLessThan(1f);
        IllnessRules.StaminaFactor(true, true).ShouldBeLessThan(IllnessRules.StaminaFactor(true, false));
        IllnessRules.SpeedFactor(false).ShouldBe(1f);
        IllnessRules.SpeedFactor(true).ShouldBeLessThan(1f);
        IllnessRules.HealFactor(false).ShouldBe(1f);
        IllnessRules.HealFactor(true).ShouldBe(0.5f);
    }

    [Test]
    public void AnInfectionTakesOneHealthEveryFourSecondsAndNeverBelowTen()
    {
        IllnessState state = new();
        state.Tick(100f, 100f).ShouldBe(0f);
        state.Infect().ShouldBeTrue();
        state.Infect().ShouldBeFalse();
        state.Tick(3.9f, 100f).ShouldBe(0f);
        state.Tick(0.2f, 100f).ShouldBe(1f);
        state.Tick(8f, 100f).ShouldBe(2f);
        state.Tick(40f, 11f).ShouldBe(1f);
        state.Tick(40f, 10f).ShouldBe(0f);
        state.Tick(40f, 5f).ShouldBe(0f);
        state.StaminaFactor.ShouldBeLessThan(1f);
    }

    [Test]
    public void TheCureEndsTheDrainAndSicknessRunsOut()
    {
        IllnessState state = new();
        state.Infect();
        state.Cure().ShouldBeTrue();
        state.Cure().ShouldBeFalse();
        state.Infected.ShouldBeFalse();
        state.Tick(100f, 100f).ShouldBe(0f);
        state.Sicken(IllnessRules.SickSeconds).ShouldBeTrue();
        state.Sick.ShouldBeTrue();
        state.Sicken(30f).ShouldBeFalse();
        state.SpeedFactor.ShouldBeLessThan(1f);
        state.HealFactor.ShouldBe(0.5f);
        state.Tick(59f, 100f);
        state.Sick.ShouldBeTrue();
        state.Tick(1.5f, 100f);
        state.Sick.ShouldBeFalse();
        state.SpeedFactor.ShouldBe(1f);
    }

    [Test]
    public void TheStateSurvivesASave()
    {
        IllnessState state = new();
        state.Load(true, 25f);
        state.Infected.ShouldBeTrue();
        state.SickLeft.ShouldBe(25f);
        state.Load(false, -3f);
        state.Infected.ShouldBeFalse();
        state.Sick.ShouldBeFalse();
        PlayerSave save = new() { Infected = true, Sick = 12f };
        JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!.Infected.ShouldBeTrue();
        JsonSerializer.Deserialize<PlayerSave>("{}")!.Infected.ShouldBeFalse();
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
