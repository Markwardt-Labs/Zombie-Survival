namespace Markwardt.ZombieSurvival;

public class PursuitMeterTests(Node testScene) : TestClass(testScene)
{
    private static readonly PursuitSituation Seen = new(false, true, false);

    private static readonly PursuitSituation Hidden = new(false, false, true);

    private static float DoubtAfter(float seconds, PursuitSituation situation)
    {
        PursuitMeter meter = new();
        meter.Begin(1);
        meter.Update(seconds, situation);
        return meter.Doubt;
    }

    [Test]
    public void LosingSightAndDistanceRaiseDoubtButBeingCloseClearsIt()
    {
        DoubtAfter(30f, Hidden).ShouldBeGreaterThan(DoubtAfter(30f, new PursuitSituation(false, false, false)));
        DoubtAfter(30f, new PursuitSituation(false, false, false)).ShouldBeGreaterThan(0f);
        DoubtAfter(30f, Seen).ShouldBe(0f);
        PursuitMeter meter = new();
        meter.Begin(1);
        meter.Update(30f, Hidden);
        meter.Update(30f, new PursuitSituation(true, true, false));
        meter.Doubt.ShouldBe(0f);
    }

    [Test]
    public void BarricadedDoorsMakeZombiesDoubtMoreThanBareOnes()
    {
        PursuitMeter bare = new();
        PursuitMeter barricaded = new();
        for (int i = 0; i < 5; i++)
        {
            bare.Bash(0);
            barricaded.Bash(3);
        }

        barricaded.Doubt.ShouldBeGreaterThan(bare.Doubt * 4f);
    }

    [Test]
    public void OnlyNewZonesAddDoubtSoGoingInAndOutOfARoomDoesNotHelp()
    {
        PursuitMeter meter = new();
        meter.Begin(1);
        meter.Enter(2);
        float afterOne = meter.Doubt;
        afterOne.ShouldBe(PursuitMeter.NewZoneDoubt);
        for (int i = 0; i < 20; i++)
        {
            meter.Enter(1);
            meter.Enter(2);
        }

        meter.Doubt.ShouldBe(afterOne);
        meter.Enter(3);
        meter.Enter(4);
        meter.Doubt.ShouldBeGreaterThan(afterOne);
    }

    [Test]
    public void StrongerZombiesNeedMoreDoubtToGiveUp()
    {
        PursuitMeter meter = new();
        meter.Begin(1);
        meter.Update(60f, Hidden);
        meter.Exceeds(ZombieStats.For(ZombieKind.Runner).Tenacity, 1f).ShouldBeTrue();
        meter.Exceeds(ZombieStats.For(ZombieKind.Brute).Tenacity, 1f).ShouldBeFalse();
        ZombieStats.For(ZombieKind.Brute).Tenacity.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Walker).Tenacity);
        ZombieStats.For(ZombieKind.Walker).Tenacity.ShouldBeGreaterThanOrEqualTo(ZombieStats.For(ZombieKind.Runner).Tenacity);
    }

    [Test]
    public void AGroupAlwaysKeepsAMinimumShareChasing()
    {
        int peak = 40;
        int chasing = peak;
        while (PursuitMeter.GroupAllowsGivingUp(chasing, peak))
        {
            chasing--;
        }

        chasing.ShouldBe((int)Math.Ceiling(peak * PursuitMeter.MinimumPursuing));
        PursuitMeter.GroupAllowsGivingUp(1, 1).ShouldBeFalse();
        PursuitMeter.GroupAllowsGivingUp(2, 2).ShouldBeTrue();
    }
}
