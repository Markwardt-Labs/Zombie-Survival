namespace Markwardt.ZombieSurvival;

public class ZombieTypeTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FirstGroupOnlyHasTheOriginalKinds()
    {
        IReadOnlyList<ZombieKind> pool = ZombieRoster.Pool(1);
        pool.ShouldBe([ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute], ignoreOrder: true);
        for (float roll = 0f; roll < 1f; roll += 0.01f)
        {
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                ZombieRoster.Roll(setting, 1, roll).ShouldBeOneOf(ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute);
            }
        }
    }

    [Test]
    public void EachGroupUnlocksItsKinds()
    {
        ZombieRoster.Pool(2).ShouldContain(ZombieKind.Riot);
        ZombieRoster.Pool(2).ShouldNotContain(ZombieKind.Screamer);
        ZombieRoster.Pool(3).ShouldContain(ZombieKind.Screamer);
        ZombieRoster.Pool(3).ShouldContain(ZombieKind.Bloater);
        ZombieRoster.Pool(3).ShouldNotContain(ZombieKind.Crawler);
        ZombieRoster.Pool(4).ShouldContain(ZombieKind.Crawler);
        ZombieRoster.Pool(4).ShouldContain(ZombieKind.Burned);
        ZombieRoster.Pool(5).Count.ShouldBe(Enum.GetValues<ZombieKind>().Length);
        ZombieRoster.Pool(99).Count.ShouldBe(ZombieRoster.Pool(5).Count);
    }

    [Test]
    public void RollsNeverGiveAKindThatIsNotUnlockedAndEventuallyGiveAll()
    {
        for (int group = 1; group <= 5; group++)
        {
            HashSet<ZombieKind> seen = [];
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                for (float roll = 0f; roll < 1f; roll += 0.002f)
                {
                    ZombieKind kind = ZombieRoster.Roll(setting, group, roll);
                    ZombieRoster.UnlockGroup(kind).ShouldBeLessThanOrEqualTo(group);
                    seen.Add(kind);
                }
            }

            seen.ShouldBe(ZombieRoster.Pool(group), ignoreOrder: true);
        }
    }

    [Test]
    public void SpecialShareGrowsWithTheGroupAndHordesAreMostVaried()
    {
        ZombieRoster.SpecialShare(ZombieSetting.Street, 1).ShouldBe(0f);
        for (int group = 2; group <= 5; group++)
        {
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                ZombieRoster.SpecialShare(setting, group).ShouldBeGreaterThan(ZombieRoster.SpecialShare(setting, group - 1) - 0.0001f);
            }

            ZombieRoster.SpecialShare(ZombieSetting.Horde, group).ShouldBeGreaterThan(ZombieRoster.SpecialShare(ZombieSetting.Building, group));
        }
    }

    [Test]
    public void ScalingIsSmallAndStartsAtOne()
    {
        ZombieRoster.HealthFactor(1).ShouldBe(1f);
        ZombieRoster.SpeedFactor(1).ShouldBe(1f);
        ZombieRoster.DensityFactor(1).ShouldBe(1f);
        ZombieRoster.HealthFactor(2).ShouldBe(1.06f, 0.0001f);
        ZombieRoster.SpeedFactor(2).ShouldBe(1.03f, 0.0001f);
        ZombieRoster.HealthFactor(5).ShouldBe(1.24f, 0.0001f);
        ZombieRoster.SpeedFactor(5).ShouldBe(1.12f, 0.0001f);
        ZombieRoster.HealthFactor(40).ShouldBe(ZombieRoster.HealthFactor(5));
    }

    [Test]
    public void CountsScaleUpToTheCap()
    {
        ZombieRoster.Scale(4, 1, 7).ShouldBe(4);
        ZombieRoster.Scale(5, 5, 7).ShouldBe(7);
        ZombieRoster.Scale(20, 5, 24).ShouldBe(24);
        ZombieRoster.Scale(20, 5, 22).ShouldBe(22);
        ZombieRoster.Scale(30, 5, 24).ShouldBe(30);
    }

    [Test]
    public void StatsScaleHealthByGroup()
    {
        ZombieStats.For(ZombieKind.Walker, 1).Health.ShouldBe(42f);
        ZombieStats.For(ZombieKind.Walker, 3).Health.ShouldBe(42f * 1.12f, 0.001f);
    }

    [Test]
    public void OnlyBrutesBreakBarricadesFast()
    {
        float brute = ZombieStats.For(ZombieKind.Brute).DoorDamage;
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.Brute))
        {
            ZombieStats.For(kind).DoorDamage.ShouldBeLessThan(brute / 2f);
        }
    }

    [Test]
    public void RiotArmorOnlyStopsLightHits()
    {
        ZombieStats riot = ZombieStats.For(ZombieKind.Riot);
        riot.Absorb(10f).ShouldBe(4f, 0.001f);
        riot.Absorb(ZombieStats.HeavyHit).ShouldBe(ZombieStats.HeavyHit);
        riot.Absorb(40f).ShouldBe(40f);
        ZombieStats.For(ZombieKind.Walker).Absorb(10f).ShouldBe(10f);
    }

    [Test]
    public void OnlyTheScreamerKeepsItsDistanceAndEveryKindIsDefined()
    {
        ZombieStats.For(ZombieKind.Screamer).Standoff.ShouldBeGreaterThan(100f);
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            ZombieStats stats = ZombieStats.For(kind);
            stats.Health.ShouldBeGreaterThan(0f);
            stats.Speed.ShouldBeGreaterThan(0f);
            if (kind != ZombieKind.Screamer)
            {
                stats.Standoff.ShouldBe(0f);
            }

            Enum.IsDefined((FigureKind)Enum.Parse<FigureKind>(kind.ToString())).ShouldBeTrue();
        }
    }

    [Test]
    public void NetworkNumbersOfTheOriginalKindsAreUnchanged()
    {
        ((byte)ZombieKind.Walker).ShouldBe((byte)0);
        ((byte)ZombieKind.Runner).ShouldBe((byte)1);
        ((byte)ZombieKind.Brute).ShouldBe((byte)2);
    }

    [Test]
    public void OnlyCrawlersAmbush()
    {
        ZombieRoster.Ambushes(ZombieKind.Crawler).ShouldBeTrue();
        ZombieRoster.Ambushes(ZombieKind.Walker).ShouldBeFalse();
    }

    [Test]
    public void HazardsReachAMeasuredAreaOnTheGround()
    {
        HazardPatch gas = new(HazardKind.Gas, 0, new Vector2(100f, 200f), 1);
        gas.Contains(new Vector2(100f, 200f)).ShouldBeTrue();
        gas.Contains(new Vector2(140f, 205f)).ShouldBeTrue();
        gas.Contains(new Vector2(100f, 240f)).ShouldBeFalse();
        gas.Contains(new Vector2(200f, 200f)).ShouldBeFalse();
        gas.Free();
    }
}
