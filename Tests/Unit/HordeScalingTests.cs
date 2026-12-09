namespace Markwardt.ZombieSurvival;

public class HordeScalingTests(Node testScene) : TestClass(testScene)
{
    private static double MeanLoad(int tier, int samples = 200)
    {
        HordeProfile profile = HordeScaling.For(tier, 5);
        PlayerPower power = HordePower.PlayerAt(tier);
        return Enumerable.Range(0, samples).Average(i =>
        {
            HordeSpec spec = HordeSpecs.Roll(12345, i, i * 17, profile, (District)tier, 1, false, false, DifficultyRules.Normal);
            return HordePower.Load(spec.Kinds, 5, power, spec.ActiveShare);
        });
    }

    private static double MeanRaw(int tier, int samples = 200)
    {
        HordeProfile profile = HordeScaling.For(tier, 5);
        return Enumerable.Range(0, samples).Average(i =>
        {
            HordeSpec spec = HordeSpecs.Roll(12345, i, i * 17, profile, (District)tier, 1, false, false, DifficultyRules.Normal);
            return spec.Kinds.Sum(k => ZombieStats.For(k, 5).Health * ZombieStats.For(k).Damage / ZombieStats.For(k).Cooldown);
        });
    }

    [Test]
    public void TheTierIsTheDistrictAndTheGroupLimitsIt()
    {
        HordeScaling.TierOf(District.Suburbs).ShouldBe(0);
        HordeScaling.TierOf(District.OldTown).ShouldBe(7);
        HordeScaling.For(District.Waterfront, 5).Tier.ShouldBe(6);
        HordeScaling.For(7, 1).Tier.ShouldBe(HordeScaling.GroupCeiling(1));
        HordeScaling.For(7, 3).Tier.ShouldBe(5);
        HordeScaling.For(7, 99).Tier.ShouldBe(7);
        HordeScaling.For(0, 5).Tier.ShouldBe(0);
        HordeScaling.For(-2, 0).Tier.ShouldBe(0);
    }

    [Test]
    public void FrequencyRisesWithEveryTier()
    {
        for (int tier = 1; tier < HordeScaling.Tiers; tier++)
        {
            HordeProfile before = HordeScaling.For(tier - 1, 5);
            HordeProfile after = HordeScaling.For(tier, 5);
            after.ChancePerCycle.ShouldBeGreaterThan(before.ChancePerCycle);
            after.MeanInterval.ShouldBeLessThan(before.MeanInterval);
            after.FirstHordeSeconds.ShouldBeLessThan(before.FirstHordeSeconds);
            after.ForceAfterSeconds.ShouldBeLessThan(before.ForceAfterSeconds);
            after.MinCount.ShouldBeGreaterThan(before.MinCount);
            after.MaxCount.ShouldBeGreaterThan(before.MaxCount);
        }
    }

    [Test]
    public void TheFirstDistrictHasFewSmallHordesAndNoneEarly()
    {
        HordeProfile first = HordeScaling.For(0, 1);
        first.MeanInterval.ShouldBeInRange(10f * 60f, 16f * 60f);
        first.FirstHordeSeconds.ShouldBeGreaterThanOrEqualTo(15f * 60f);
        first.MaxCount.ShouldBeLessThanOrEqualTo(12);
        first.MinCount.ShouldBeGreaterThanOrEqualTo(5);
        HordeScaling.For(5, 5).MeanInterval.ShouldBeInRange(3f * 60f, 5f * 60f);
        HordeScaling.For(7, 5).MeanInterval.ShouldBeInRange(3f * 60f, 5f * 60f);
        HordeScaling.For(7, 5).MaxCount.ShouldBeLessThanOrEqualTo(HordeScaling.MaxAlive);
    }

    [Test]
    public void TheFirstDistrictIsWeakerThanTheOldSmallHorde()
    {
        // The old small horde had 8 + 2 a cycle (12 from the second cycle), scaled up by the group.
        double mean = Enumerable.Range(0, 200).Average(i => HordeSpecs.Roll(1, i, i, HordeScaling.For(0, 1), District.Suburbs, 1, false, false, DifficultyRules.Normal).Count);
        mean.ShouldBeLessThan(9.0);
    }

    [Test]
    public void TheThreatOfAHordeRisesWithTheTier()
    {
        double previous = 0;
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            double raw = MeanRaw(tier);
            raw.ShouldBeGreaterThan(previous);
            previous = raw;
        }
    }

    [Test]
    public void TheLoadOnTheExpectedPlayerStaysInTheBandOfEachTierAndGrowsSlowly()
    {
        double previous = 0;
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            HordeProfile profile = HordeScaling.For(tier, 5);
            double load = MeanLoad(tier);
            load.ShouldBeInRange(profile.MinLoad, profile.MaxLoad);
            load.ShouldBeGreaterThan(previous - 0.03);
            previous = load;
        }

        MeanLoad(7).ShouldBeGreaterThan(MeanLoad(0));
    }

    [Test]
    public void NoRolledHordeGoesPastTheLoadLimitOfItsTier()
    {
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            HordeProfile profile = HordeScaling.For(tier, 5);
            foreach (int players in new[] { 1, 3 })
            {
                for (int i = 0; i < 60; i++)
                {
                    HordeSpec spec = HordeSpecs.Roll(99, i, i * 7, profile, (District)tier, players, true, false, DifficultyRules.For(DifficultyLevel.Hard));
                    float load = HordePower.Load(spec.Kinds, 5, HordePower.PlayerAt(tier), spec.ActiveShare);
                    // The night and the difficulty come on top of the limit.
                    load.ShouldBeLessThanOrEqualTo((profile.MaxLoad * CoopRules.ZombieFactor(players) * 1.15f * DifficultyRules.For(DifficultyLevel.Hard).ZombieDensity) + 0.0001f);
                }
            }
        }
    }

    [Test]
    public void ALateHordeCostsMoreThanAStartingSurvivorCanTake()
    {
        // The same horde without the armor and weapons of the tier is far too much.
        HordeProfile profile = HordeScaling.For(6, 5);
        HordeSpec spec = HordeSpecs.Roll(5, 3, 300, profile, District.Waterfront, 1, false, false, DifficultyRules.Normal);
        float ready = HordePower.Load(spec.Kinds, 5, HordePower.PlayerAt(6), spec.ActiveShare);
        float starting = HordePower.Load(spec.Kinds, 5, HordePower.PlayerAt(0), spec.ActiveShare);
        starting.ShouldBeGreaterThan(ready * 2.5f);
        starting.ShouldBeGreaterThan(1f);
    }

    [Test]
    public void ThreeWavesWeightsFavourWavesInLaterTiers()
    {
        IReadOnlyList<float> first = HordeScaling.WaveWeights(0);
        IReadOnlyList<float> last = HordeScaling.WaveWeights(7);
        first.Sum().ShouldBe(1f, 0.001f);
        last.Sum().ShouldBe(1f, 0.001f);
        first[0].ShouldBeGreaterThan(last[0]);
        last[3].ShouldBeGreaterThan(first[3]);
    }
}
