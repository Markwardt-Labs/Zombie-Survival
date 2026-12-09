namespace Markwardt.ZombieSurvival;

public class BloodStainTests(Node testScene) : TestClass(testScene)
{
    private static BurstEffect Settle(int seed)
    {
        BurstEffect burst = new(FxKind.Blood, new SeededRandom(seed));
        for (int i = 0; i < 60 && !burst.Settled; i++)
        {
            burst._Process(0.05);
        }

        return burst;
    }

    [Test]
    public void BloodDropletsFallToTheGroundAndStayAsStainsUnderTheFigures()
    {
        BurstEffect burst = Settle(3);
        burst.Settled.ShouldBeTrue();
        burst.ZIndex.ShouldBeLessThan(0);
        burst.Free();
    }

    [Test]
    public void OtherBurstsStillFadeOutInsteadOfStaining()
    {
        BurstEffect spark = new(FxKind.Spark, new SeededRandom(5));
        for (int i = 0; i < 30; i++)
        {
            spark._Process(0.05);
        }

        spark.Settled.ShouldBeFalse();
        spark.ZIndex.ShouldBeGreaterThan(0);
        spark.Free();
    }

    [Test]
    public void OnlyTheNewestBurstsKeepTheirStains()
    {
        List<BurstEffect> bursts = [];
        for (int i = 0; i < BloodStainRules.MaxStains + 20; i++)
        {
            bursts.Add(Settle(i + 1));
        }

        BurstEffect.StainedCount.ShouldBeLessThanOrEqualTo(BloodStainRules.MaxStains);
        foreach (BurstEffect burst in bursts.Where(GodotObject.IsInstanceValid))
        {
            burst.Free();
        }
    }

    [Test]
    public void AStainLiesThenFadesAndBrowns()
    {
        BloodStainRules.Alpha(0f).ShouldBe(1f);
        BloodStainRules.Alpha(BloodStainRules.StainSeconds).ShouldBe(1f);
        BloodStainRules.Alpha(BloodStainRules.StainSeconds + (BloodStainRules.FadeSeconds / 2f)).ShouldBeInRange(0.4f, 0.6f);
        BloodStainRules.Alpha(BloodStainRules.StainSeconds + BloodStainRules.FadeSeconds + 1f).ShouldBe(0f);
        BloodStainRules.Dryness(0f).ShouldBe(0f);
        BloodStainRules.Dryness(1000f).ShouldBe(1f);
        BloodStainRules.Landed(10f, 22f).ShouldBeFalse();
        BloodStainRules.Landed(22f, 22f).ShouldBeTrue();
        BloodStainRules.StainWidth(2).ShouldBeGreaterThan(2);
    }
}
