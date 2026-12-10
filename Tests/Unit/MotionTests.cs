namespace Markwardt.ZombieSurvival;

public class MotionTests(Node testScene) : TestClass(testScene)
{
    private static byte[] Bytes(Texture2D texture)
        => texture.GetImage().GetData();

    private static bool Differ(Texture2D[] a, Texture2D[] b)
        => a.Length != b.Length || a.Select(Bytes).Zip(b.Select(Bytes)).Any(pair => !pair.First.SequenceEqual(pair.Second));

    [Test]
    public void ASurvivorSprintsWithItsOwnFramesAndSearchesWithItsOwnFrames()
    {
        foreach (WeaponStyle weapon in new[] { WeaponStyle.None, WeaponStyle.Bat, WeaponStyle.Knife })
        {
            FigureFrames frames = ArtLibrary.Survivor(new SurvivorLook(), weapon);
            Differ(frames.Sprint, frames.Walk).ShouldBeTrue();
            Differ(frames.Search, frames.Idle).ShouldBeTrue();
            frames.Sprint.Length.ShouldBeGreaterThan(3);
            frames.Search.Length.ShouldBeGreaterThan(3);
        }
    }

    [Test]
    public void ZombiesSprintWithTheirWalkAndSearchOnTheirKnees()
    {
        FigureFrames walker = ArtLibrary.Zombie(ZombieKind.Walker, 1);
        walker.Sprint.ShouldBeSameAs(walker.Walk);
        walker.Search.ShouldNotBeSameAs(walker.Idle);

        // A crawler is already down, so it has no kneel of its own.
        FigureFrames crawler = ArtLibrary.Zombie(ZombieKind.Crawler, 1);
        crawler.Search.ShouldBeSameAs(crawler.Idle);
    }

    [Test]
    public void TheSearchClipHasANumberThatTravelsOverTheNetwork()
    {
        ((byte)AnimClip.Search).ShouldBe((byte)7);
        ((byte)AnimClip.Run).ShouldBe((byte)6);
    }
}
