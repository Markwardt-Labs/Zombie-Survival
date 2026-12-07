namespace Markwardt.ZombieSurvival;

public class CorpseTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void BodiesStayForFiveMinutes()
    {
        ZombieActor.CorpseLifetime.ShouldBe(300f);
        ZombieActor.IsExpired(ZombieState.Dead, 0f).ShouldBeFalse();
        ZombieActor.IsExpired(ZombieState.Dead, 299f).ShouldBeFalse();
        ZombieActor.IsExpired(ZombieState.Dead, 301f).ShouldBeTrue();
    }

    [Test]
    public void LivingZombiesNeverExpire()
    {
        foreach (ZombieState state in Enum.GetValues<ZombieState>().Where(s => s != ZombieState.Dead))
        {
            ZombieActor.IsExpired(state, 100000f).ShouldBeFalse();
        }
    }
}
