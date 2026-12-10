namespace Markwardt.ZombieSurvival.Tests;

/// <summary>Checks that a canvas handed back by one figure leaves nothing behind for the next.</summary>
public sealed class FigureRecycleTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ReusedCanvasesPaintTheSamePicture()
    {
        FigureRenderer walker = new(FigureLook.RandomZombie(FigureKind.Walker, 13), FigureWeapon.None);
        FigureRenderer brute = new(FigureLook.RandomZombie(FigureKind.Brute, 990), FigureWeapon.None);
        FigurePose pose = FigureAnimator.Idle(FigureKind.Walker, FigureWeapon.None)[0];
        byte[] first = walker.Render(pose).Flatten().GetData();
        byte[] other = brute.Render(FigureAnimator.Idle(FigureKind.Brute, FigureWeapon.None)[0]).Flatten().GetData();
        other.ShouldNotBe(first);
        walker.Render(pose).Flatten().GetData().ShouldBe(first);
    }
}
