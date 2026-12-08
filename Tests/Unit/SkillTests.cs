namespace Markwardt.ZombieSurvival;

public class SkillTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ExperienceTableIsMonotonicAndGrowsHarder()
    {
        SkillRules.XpFor(0).ShouldBe(0);
        for (int level = 1; level <= SkillRules.MaxLevel; level++)
        {
            SkillRules.XpFor(level).ShouldBeGreaterThan(SkillRules.XpFor(level - 1));
            if (level >= 2)
            {
                (SkillRules.XpFor(level) - SkillRules.XpFor(level - 1)).ShouldBeGreaterThan(SkillRules.XpFor(level - 1) - SkillRules.XpFor(level - 2));
            }

            SkillRules.LevelOf(SkillRules.XpFor(level)).ShouldBe(level);
            SkillRules.LevelOf(SkillRules.XpFor(level) - 1).ShouldBe(level - 1);
        }

        SkillRules.LevelOf(int.MaxValue).ShouldBe(SkillRules.MaxLevel);
        SkillRules.Progress(SkillRules.XpFor(SkillRules.MaxLevel)).ShouldBe((0, 0));
        SkillRules.Progress(50).ShouldBe((10, 60));
    }

    [Test]
    public void BonusesNeverFallAsLevelsRise()
    {
        for (int level = 1; level <= SkillRules.MaxLevel; level++)
        {
            SkillRules.MeleeDamage(level).ShouldBeGreaterThanOrEqualTo(SkillRules.MeleeDamage(level - 1));
            SkillRules.SwingTime(level).ShouldBeLessThanOrEqualTo(SkillRules.SwingTime(level - 1));
            SkillRules.SearchTime(level).ShouldBeLessThanOrEqualTo(SkillRules.SearchTime(level - 1));
            SkillRules.ExtraItemChance(level).ShouldBeGreaterThanOrEqualTo(SkillRules.ExtraItemChance(level - 1));
            SkillRules.Noise(level).ShouldBeLessThanOrEqualTo(SkillRules.Noise(level - 1));
            SkillRules.HideDistance(level).ShouldBeLessThanOrEqualTo(SkillRules.HideDistance(level - 1));
            SkillRules.Heal(level).ShouldBeGreaterThanOrEqualTo(SkillRules.Heal(level - 1));
            SkillRules.DamageOverTime(level).ShouldBeLessThanOrEqualTo(SkillRules.DamageOverTime(level - 1));
            SkillRules.SaveChance(level).ShouldBeGreaterThanOrEqualTo(SkillRules.SaveChance(level - 1));
        }

        SkillRules.MeleeDamage(0).ShouldBe(1f);
        SkillRules.Noise(0).ShouldBe(1f);
        SkillRules.SwingTime(SkillRules.MaxLevel).ShouldBeGreaterThan(0.5f);
        SkillRules.SaveChance(SkillRules.MaxLevel).ShouldBeLessThan(0.6f);
        SkillRules.Noise(SkillRules.MaxLevel).ShouldBeGreaterThan(0.3f);
    }

    [Test]
    public void EverySkillHasFourPerksAtLevelsThreeFiveEightAndTenAndThreeHaveASixth()
    {
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            IReadOnlyList<SkillPerk> perks = SkillRules.Perks(kind);
            perks.Select(p => p.Level).ShouldBe(kind is SkillKind.Scavenging or SkillKind.Medicine or SkillKind.Crafting ? [3, 5, 6, 8, 10] : [3, 5, 8, 10]);
            perks.ShouldAllBe(p => p.Name.Length > 0 && p.Description.Length > 0);
            SkillRules.PerkAt(kind, 3)!.Name.ShouldBe(perks[0].Name);
            SkillRules.PerkAt(kind, 4).ShouldBeNull();
            SkillRules.Summary(kind, 3).ShouldNotBeEmpty();
            SkillRules.Blurb(kind).ShouldNotBeEmpty();
        }

        SkillRules.Perks(SkillKind.Melee).Select(p => p.Name).ShouldBe(["Sure Grip", "Heavy Swing", "Practiced Form", "Whirlwind"]);
        SkillRules.ExtraTargets(4).ShouldBe(0);
        SkillRules.ExtraTargets(5).ShouldBe(1);
        SkillRules.Whirlwind(9).ShouldBeFalse();
        SkillRules.Whirlwind(10).ShouldBeTrue();
        SkillRules.Perks(SkillKind.Melee).Concat(SkillRules.Perks(SkillKind.Stealth)).Select(p => p.Name).Distinct().Count().ShouldBe(8);
    }

    [Test]
    public void SkillSetAddsExperienceAndReportsLevelUps()
    {
        SkillSet set = new();
        set.Level(SkillKind.Melee).ShouldBe(0);
        set.Add(SkillKind.Melee, 39).ShouldBe(0);
        set.Add(SkillKind.Melee, 1).ShouldBe(1);
        set.Add(SkillKind.Melee, 0).ShouldBe(0);
        set.Add(SkillKind.Melee, -5).ShouldBe(0);
        set.Xp(SkillKind.Melee).ShouldBe(40);
        set.Level(SkillKind.Stealth).ShouldBe(0);
        set.Add(SkillKind.Melee, 100000);
        set.Level(SkillKind.Melee).ShouldBe(SkillRules.MaxLevel);
        set.Xp(SkillKind.Melee).ShouldBe(SkillRules.XpFor(SkillRules.MaxLevel));
        set.Add(SkillKind.Melee, 5).ShouldBe(0);
    }

    [Test]
    public void SkillSetSavesAndLoadsThroughJson()
    {
        SkillSet set = new();
        set.Add(SkillKind.Scavenging, 150);
        set.Add(SkillKind.Crafting, 7);
        PlayerSave save = new() { Skills = set.ToData() };
        PlayerSave back = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!;
        SkillSet loaded = new();
        loaded.Load(back.Skills);
        loaded.Xp(SkillKind.Scavenging).ShouldBe(150);
        loaded.Xp(SkillKind.Crafting).ShouldBe(7);
        loaded.Level(SkillKind.Scavenging).ShouldBe(2);
        loaded.Xp(SkillKind.Melee).ShouldBe(0);

        loaded.Load(new Dictionary<string, int> { ["Nonsense"] = 5, ["Melee"] = -9, ["Stealth"] = int.MaxValue });
        loaded.Xp(SkillKind.Melee).ShouldBe(0);
        loaded.Level(SkillKind.Stealth).ShouldBe(SkillRules.MaxLevel);
        loaded.Load(null);
        loaded.Xp(SkillKind.Stealth).ShouldBe(0);
        new PlayerSave().Skills.ShouldBeEmpty();
    }

    [Test]
    public void ImproveLootAddsItemsAndBiggerStacksWithLevel()
    {
        List<(string Id, int Count)> none = [("beans", 2)];
        SkillRules.ImproveLoot(none, 0, new SeededRandom(1), () => ("scrap", 1));
        none.ShouldBe([("beans", 2)]);

        List<(string Id, int Count)> keen = [("beans", 2), ("knife", 1)];
        SkillRules.ImproveLoot(keen, 5, new SeededRandom(1), () => null);
        keen.ShouldBe([("beans", 3), ("knife", 1)]);

        List<(string Id, int Count)> hunter = [("beans", 6)];
        SkillRules.ImproveLoot(hunter, 10, new SeededRandom(3), () => ("scrap", 2));
        hunter.Count.ShouldBe(2);
        hunter[0].Count.ShouldBe(6);

        int extras = 0;
        for (int i = 0; i < 400; i++)
        {
            List<(string Id, int Count)> loot = [("beans", 1), ("water", 1)];
            SkillRules.ImproveLoot(loot, 2, new SeededRandom(i), () => ("scrap", 1));
            extras += loot.Count - 2;
        }

        extras.ShouldBeInRange(20, 70);
    }
}
