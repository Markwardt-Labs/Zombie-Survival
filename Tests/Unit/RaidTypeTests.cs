namespace Markwardt.ZombieSurvival;

public class RaidTypeTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryTypeHasAValidCompositionThatAddsUpToItsCount()
    {
        foreach (RaidType type in Enum.GetValues<RaidType>())
        {
            Enum.IsDefined(type).ShouldBeTrue();
            foreach (int group in Enumerable.Range(1, 5))
            {
                foreach (int total in new[] { 1, 4, 8, 23, 36, 90 })
                {
                    IReadOnlyList<(ZombieKind? Kind, int Count)> parts = RaidTypeRules.Compose(type, total, group);
                    parts.Sum(p => p.Count).ShouldBe(total, $"{type} {group} {total}");
                    parts.ShouldAllBe(p => p.Count > 0 && (p.Kind == null || Enum.IsDefined(p.Kind.Value)));
                }
            }

            RaidTypeRules.Waves(type).Sum(w => w.Share).ShouldBe(1f, 0.001f);
            RaidTypeRules.Telegraph(type).ShouldAllBe(t => SoundBank.Has(t.Sound));
        }
    }

    [Test]
    public void ACompositionIsMadeOfWhatTheTypeSays()
    {
        RaidTypeRules.Compose(RaidType.CrawlerTide, 20, 3).Single(p => p.Kind == ZombieKind.Crawler).Count.ShouldBeGreaterThanOrEqualTo(13);
        RaidTypeRules.Compose(RaidType.ArmoredPush, 20, 4).Where(p => p.Kind is ZombieKind.Riot or ZombieKind.Soldier).Sum(p => p.Count).ShouldBeGreaterThanOrEqualTo(13);
        RaidTypeRules.Compose(RaidType.RunnerSwarm, 20, 2).Single(p => p.Kind == ZombieKind.Runner).Count.ShouldBeGreaterThanOrEqualTo(13);
        RaidTypeRules.Compose(RaidType.ScreamerHorde, 10, 3).Single(p => p.Kind == ZombieKind.Screamer).Count.ShouldBe(1);
        RaidTypeRules.Compose(RaidType.ScreamerHorde, 30, 3).Single(p => p.Kind == ZombieKind.Screamer).Count.ShouldBe(2);
        RaidTypeRules.Compose(RaidType.Standard, 9, 1).ShouldBe([((ZombieKind?)null, 9)]);
    }

    [Test]
    public void TheCountOfATypeStaysCloseToTheBaseFormulaAndNeverHardensTheDefenseByMuch()
    {
        foreach (RaidType type in Enum.GetValues<RaidType>())
        {
            foreach (int baseCount in new[] { 6, 12, 24, 36 })
            {
                int count = RaidTypeRules.Count(type, baseCount);
                count.ShouldBeInRange((int)MathF.Floor(baseCount * 0.65f), (int)MathF.Ceiling(baseCount * 1.35f), $"{type} {baseCount}");
            }

            RaidTypeRules.Load(type).ShouldBeInRange(0.85f, 1.1f, type.ToString());
        }

        RaidTypeRules.Count(RaidType.CrawlerTide, 0).ShouldBe(0);
        RaidTypeRules.Kills(0, RaidType.ArmoredPush).ShouldBe(0);
        RaidTypeRules.Kills(1, RaidType.ArmoredPush).ShouldBe(1);
    }

    [Test]
    public void ATypeIsPickedByGroupHourWeatherAndTheStreet()
    {
        float noon = 12f;
        float night = 23f;
        RaidTypeRules.Weights(1, noon, WorldEventKind.None, true).Select(w => w.Type).ShouldBe([RaidType.Standard]);
        RaidTypeRules.Weights(2, noon, WorldEventKind.None, true).Select(w => w.Type).ShouldNotContain(RaidType.NightRaid);
        RaidTypeRules.Weights(2, night, WorldEventKind.None, true).Select(w => w.Type).ShouldContain(RaidType.NightRaid);
        RaidTypeRules.Weights(3, noon, WorldEventKind.None, false).Select(w => w.Type).ShouldNotContain(RaidType.TunnelSiege);
        RaidTypeRules.Weights(3, noon, WorldEventKind.None, true).Select(w => w.Type).ShouldContain(RaidType.TunnelSiege);
        RaidTypeRules.Weights(5, noon, WorldEventKind.None, true).Select(w => w.Type).ShouldBe([RaidType.Standard, .. RaidTypeRules.Special.Where(t => t != RaidType.NightRaid)]);
        float dry = RaidTypeRules.Weights(2, noon, WorldEventKind.None, true).Single(w => w.Type == RaidType.CrawlerTide).Weight;
        float wet = RaidTypeRules.Weights(2, noon, WorldEventKind.Fog, true).Single(w => w.Type == RaidType.CrawlerTide).Weight;
        wet.ShouldBeGreaterThan(dry);
        RaidTypeRules.IsNight(23f).ShouldBeTrue();
        RaidTypeRules.IsNight(3f).ShouldBeTrue();
        RaidTypeRules.IsNight(12f).ShouldBeFalse();
    }

    [Test]
    public void ChoosingIsDeterministicAndOnlyEverReturnsWhatCanCome()
    {
        foreach (int group in Enumerable.Range(1, 5))
        {
            foreach (float hour in new[] { 3f, 12f, 22f })
            {
                for (int i = 0; i < 40; i++)
                {
                    float roll = i / 40f;
                    RaidType first = RaidTypeRules.Choose(group, hour, WorldEventKind.None, true, RaidType.Standard, roll);
                    RaidTypeRules.Choose(group, hour, WorldEventKind.None, true, RaidType.Standard, roll).ShouldBe(first);
                    RaidTypeRules.Eligible(first, group, hour, true).ShouldBeTrue($"{first} {group} {hour}");
                }
            }
        }

        RaidTypeRules.Choose(5, 23f, WorldEventKind.None, true, RaidType.Standard, 0f).ShouldBe(RaidType.Standard);
        RaidTypeRules.Choose(5, 23f, WorldEventKind.None, true, RaidType.Standard, 0.999f).ShouldNotBe(RaidType.Standard);
    }

    [Test]
    public void EveryTypeAppearsAcrossTheRollsAtItsGroup()
    {
        HashSet<RaidType> seen = [];
        for (int i = 0; i < 400; i++)
        {
            float hour = i % 2 == 0 ? 23f : 12f;
            seen.Add(RaidTypeRules.Choose(5, hour, i % 3 == 0 ? WorldEventKind.Fog : WorldEventKind.None, true, RaidType.Standard, i / 400f));
        }

        seen.Count.ShouldBe(Enum.GetValues<RaidType>().Length);
    }

    [Test]
    public void ARepeatOfTheLastTypeIsLessLikely()
    {
        float fresh = RaidTypeRules.Weights(5, 12f, WorldEventKind.None, true).Single(w => w.Type == RaidType.ArmoredPush).Weight;
        float repeat = RaidTypeRules.Weights(5, 12f, WorldEventKind.None, true, RaidType.ArmoredPush).Single(w => w.Type == RaidType.ArmoredPush).Weight;
        repeat.ShouldBeLessThan(fresh);
    }

    [Test]
    public void TheApproachAndWavesFollowTheType()
    {
        RaidTypeRules.Approach(RaidType.RunnerSwarm).ShouldBe(RaidApproach.BothEnds);
        RaidTypeRules.Approach(RaidType.TunnelSiege).ShouldBe(RaidApproach.Gates);
        RaidTypeRules.Approach(RaidType.Standard).ShouldBe(RaidApproach.Front);
        RaidTypeRules.Waves(RaidType.ScreamerHorde).Count.ShouldBe(3);
        RaidTypeRules.Waves(RaidType.Standard).Count.ShouldBe(1);
        RaidTypeRules.Leaders(RaidType.ScreamerHorde, 10).ShouldBe([ZombieKind.Screamer]);
    }

    [Test]
    public void AReasonableBaseHoldsEveryTypeFromTheGroupItCanComeAt()
    {
        foreach (RaidType type in RaidTypeRules.Special)
        {
            foreach (int group in Enumerable.Range(1, SourceCatalog.GroupCount).Where(g => RaidTypeRules.Eligible(type, g, 23f, true)))
            {
                BaseBuild modest = RaidModel.Reasonable(group);
                RaidModel.Raid(modest, false, type).Held.ShouldBeTrue($"{type} {modest.Name} nobody");
                RaidModel.Raid(modest, true, type).Held.ShouldBeTrue($"{type} {modest.Name} players");
                RaidModel.Spare(modest, false, type).ShouldBeGreaterThanOrEqualTo(RaidPlan.Duration * 0.1f, $"{type} {modest.Name}");
                RaidModel.Raid(RaidModel.Bare(group), false, type).Held.ShouldBeFalse($"{type} bare {group}");
            }
        }
    }

    [Test]
    public void TheTypeOfTheRaidChangesTheCountThroughThePlan()
    {
        RaidPlan.Count(4, 3, 1, RaidType.CrawlerTide).ShouldBeGreaterThan(RaidPlan.Count(4, 3, 1, RaidType.ArmoredPush));
        RaidPlan.Count(4, 3, 1, RaidType.Standard).ShouldBe(RaidPlan.Count(4, 3, 1));
        RaidPlan.Count(0, 3, 1, RaidType.CrawlerTide).ShouldBe(0);
    }
}
