namespace Markwardt.ZombieSurvival;

public class DifficultyTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void NormalChangesNothing()
    {
        DifficultyRules normal = DifficultyRules.Normal;
        normal.ZombieHealth.ShouldBe(1f);
        normal.ZombieDensity.ShouldBe(1f);
        normal.DetectRange.ShouldBe(1f);
        normal.DamageTaken.ShouldBe(1f);
        normal.LootAmount.ShouldBe(1f);
        normal.RaidSize.ShouldBe(1f);
        normal.RaidFrequency.ShouldBe(1f);
        normal.EventFrequency.ShouldBe(1f);
        normal.HostileFrequency.ShouldBe(1f);
        normal.InfectionChance.ShouldBe(1f);
        foreach (int count in new[] { 0, 1, 2, 7, 36 })
        {
            normal.Zombies(count).ShouldBe(count);
            normal.Raiders(count).ShouldBe(count);
        }

        normal.RaidInterval(612f).ShouldBe(612f);
        normal.EventCooldown(333f).ShouldBe(333f);
        normal.ScoutInterval(410f).ShouldBe(410f);
        normal.Damage(17.5f).ShouldBe(17.5f);
        normal.Infection(0.12f).ShouldBe(0.12f);
        SeededRandom random = SeededRandom.From(5, 6);
        List<(string Id, int Count)> loot = [("beans", 2), ("scrap", 3)];
        normal.Loot(loot, random).ShouldBeSameAs(loot);
        DifficultyRules.For(DifficultyLevel.Normal).ShouldBeSameAs(normal);
    }

    [Test]
    public void EveryLevelHasRulesAndTheHarderOnesAreHarder()
    {
        DifficultyRules.All.Select(d => d.Level).ShouldBe([DifficultyLevel.Easy, DifficultyLevel.Normal, DifficultyLevel.Hard, DifficultyLevel.Nightmare]);
        DifficultyRules.All.ShouldAllBe(d => d.Name.Length > 0 && d.Description.Length > 0);
        for (int i = 1; i < DifficultyRules.All.Count; i++)
        {
            DifficultyRules easier = DifficultyRules.All[i - 1];
            DifficultyRules harder = DifficultyRules.All[i];
            harder.ZombieHealth.ShouldBeGreaterThan(easier.ZombieHealth);
            harder.ZombieDensity.ShouldBeGreaterThan(easier.ZombieDensity);
            harder.DetectRange.ShouldBeGreaterThan(easier.DetectRange);
            harder.DamageTaken.ShouldBeGreaterThan(easier.DamageTaken);
            harder.LootAmount.ShouldBeLessThan(easier.LootAmount);
            harder.RaidSize.ShouldBeGreaterThan(easier.RaidSize);
            harder.RaidFrequency.ShouldBeGreaterThan(easier.RaidFrequency);
            harder.EventFrequency.ShouldBeGreaterThan(easier.EventFrequency);
            harder.HostileFrequency.ShouldBeGreaterThan(easier.HostileFrequency);
            harder.InfectionChance.ShouldBeGreaterThan(easier.InfectionChance);
            harder.RaidInterval(600f).ShouldBeLessThan(easier.RaidInterval(600f));
        }
    }

    [Test]
    public void ScalingKeepsAtLeastOneAndCapsInfection()
    {
        DifficultyRules easy = DifficultyRules.For(DifficultyLevel.Easy);
        easy.Zombies(1).ShouldBe(1);
        easy.Zombies(0).ShouldBe(0);
        easy.Zombies(10).ShouldBe(8);
        DifficultyRules.For(DifficultyLevel.Nightmare).Zombies(10).ShouldBe(14);
        DifficultyRules.For(DifficultyLevel.Nightmare).Infection(0.6f).ShouldBe(1f);
        DifficultyRules.For(99).ShouldBeSameAs(DifficultyRules.Normal);
        DifficultyRules.For((int)DifficultyLevel.Hard).Level.ShouldBe(DifficultyLevel.Hard);
    }

    [Test]
    public void LootIsScaledButASearchNeverComesUpEmpty()
    {
        DifficultyRules nightmare = DifficultyRules.For(DifficultyLevel.Nightmare);
        for (int seed = 1; seed <= 40; seed++)
        {
            List<(string Id, int Count)> result = nightmare.Loot([("beans", 1)], SeededRandom.From(seed, 3));
            result.Count.ShouldBe(1);
            result[0].Count.ShouldBeGreaterThanOrEqualTo(1);
        }

        int plenty = 0;
        int scarce = 0;
        for (int seed = 1; seed <= 200; seed++)
        {
            plenty += DifficultyRules.For(DifficultyLevel.Easy).Loot([("scrap", 10)], SeededRandom.From(seed, 4)).Sum(l => l.Count);
            scarce += nightmare.Loot([("scrap", 10)], SeededRandom.From(seed, 4)).Sum(l => l.Count);
        }

        plenty.ShouldBeInRange(2590, 2620);
        scarce.ShouldBeInRange(1190, 1215);
    }

    [Test]
    public void DifficultyRoundTripsThroughTheSave()
    {
        SaveData save = new() { Difficulty = DifficultyLevel.Hard, Achievements = ["first_blood"], Progress = new ProgressData { Nights = 3 } };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        back.Difficulty.ShouldBe(DifficultyLevel.Hard);
        back.Achievements.ShouldBe(["first_blood"]);
        back.Progress.Nights.ShouldBe(3);
        new SaveData().Difficulty.ShouldBe(DifficultyLevel.Normal);
        JsonSerializer.Deserialize<SaveData>("{}")!.Difficulty.ShouldBe(DifficultyLevel.Normal);
    }
}
