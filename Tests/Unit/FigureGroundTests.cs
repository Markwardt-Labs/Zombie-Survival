namespace Markwardt.ZombieSurvival;

/// <summary>Figures stay whole and on the ground: no frame runs into the last row of its cell, where it would be sliced off flat, and what a body holds comes down with it.</summary>
public class FigureGroundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int lastRow = FigureSheet.TopMargin + 63;

    private static bool Cut(Image frame)
        => frame.GetUsedRect().End.Y > lastRow;

    [Test]
    public void NoFrameOfTheBigDeadOrOfAnArmedSurvivorIsSlicedOffAtTheGround()
    {
        foreach (ZombieKind kind in new[] { ZombieKind.Mauler, ZombieKind.Warden, ZombieKind.Riot })
        {
            FigureLook look = FigureLook.RandomZombie(Enum.Parse<FigureKind>(ZombieRoster.LookKind(kind).ToString()), 13) with { Mutation = ZombieRoster.MutationOf(kind) };
            FigureSheet.Paint(look, FigureWeapon.None).Frames.Count(Cut).ShouldBe(0, kind.ToString());
        }

        FigureSheet.Paint(FigureLook.Survivor(new Color(0.2f, 0.4f, 0.8f), new Color(0.2f, 0.2f, 0.25f), 0, new Color(0.2f, 0.1f, 0.05f), new Color(0.8f, 0.6f, 0.45f)), FigureWeapon.Bat).Frames.Count(Cut).ShouldBe(0);
    }

    [Test]
    public void ARiotShieldFallsFlatWithItsBearer()
    {
        FigureSheet.Painted painted = FigureSheet.Paint(FigureLook.RandomZombie(FigureKind.Riot, 13), FigureWeapon.None);
        int standing = painted.Frames.First().GetUsedRect().Size.Y;
        painted.Deaths[^1].GetUsedRect().Size.Y.ShouldBeLessThan(standing / 2);
    }
}
