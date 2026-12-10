namespace Markwardt.ZombieSurvival.Tests;

public sealed class FigureFrameTests(Node testScene) : TestClass(testScene)
{
    private static readonly FigureLook survivor = ArtLibrary.FigureOf(SurvivorLook.Random(new SeededRandom(3)));

    [Test]
    public void SwungWeaponsStayInsideTheFrame()
    {
        foreach (FigureWeapon weapon in Enum.GetValues<FigureWeapon>())
        {
            ShouldFit($"{weapon}", FigureSheet.Paint(survivor, weapon));
        }
    }

    [Test]
    public void TheLongestWeaponItemOfEveryStyleStaysInsideTheFrame()
    {
        IEnumerable<WeaponLook> longest = WeaponLooks.Ids.Select(id => WeaponLooks.Get(ModLook.Combine(WeaponLooks.Code(id), 0x7F))!).GroupBy(l => l.Style).Select(g => g.MaxBy(l => l.Length)!);
        foreach (WeaponLook look in longest)
        {
            ShouldFit($"{look.Style} item {look.Code}", FigureSheet.Paint(survivor, Enum.Parse<FigureWeapon>(look.Style.ToString()), look));
        }
    }

    [Test]
    public void TheBiggestOfTheDeadStayInsideTheFrame()
    {
        foreach (ZombieKind kind in new[] { ZombieKind.Brute, ZombieKind.Juggernaut, ZombieKind.Warden, ZombieKind.Angler })
        {
            FigureLook look = FigureLook.RandomZombie(Enum.Parse<FigureKind>(ZombieRoster.LookKind(kind).ToString()), 13) with { Build = ZombieRoster.BuildOf(kind) ?? 0, Mutation = ZombieRoster.MutationOf(kind) };
            ShouldFit($"{kind}", FigureSheet.Paint(look, FigureWeapon.None));
        }
    }

    // The ground line is the bottom of the body cell, so only the other three edges have to stay clear.
    private static void ShouldFit(string name, FigureSheet.Painted painted)
    {
        foreach (Image image in painted.Frames)
        {
            Rect2I used = image.GetUsedRect();
            used.Position.X.ShouldBeGreaterThan(0, name);
            used.Position.Y.ShouldBeGreaterThan(0, name);
            used.End.X.ShouldBeLessThan(image.GetWidth(), name);
        }
    }
}
