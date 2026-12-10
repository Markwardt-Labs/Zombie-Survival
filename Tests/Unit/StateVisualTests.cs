namespace Markwardt.ZombieSurvival;

/// <summary>State that was only a number now shows on the world: hurt people, bashed bare doors, burned down campfires, emptied event crates, rattled tripwires and the chain of guardians.</summary>
public class StateVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ACampfireBurnsDownThroughThreeLooks()
    {
        CampfireRules.Stage(CampfireRules.BurnSeconds).ShouldBe(0);
        CampfireRules.Stage(CampfireRules.LowSeconds).ShouldBe(1);
        CampfireRules.Stage(CampfireRules.EmberSeconds).ShouldBe(2);
        CampfireRules.Burn(1).Light.ShouldBeLessThan(CampfireRules.Burn(0).Light);
        CampfireRules.Burn(2).Light.ShouldBeLessThan(CampfireRules.Burn(1).Light);
        CampfireRules.Burn(2).Flame.ShouldBeLessThan(CampfireRules.Burn(1).Flame);

        PixelCanvas fresh = CampfireArt.Paint(0);
        PixelCanvas low = CampfireArt.Paint(1);
        PixelCanvas embers = CampfireArt.Paint(2);
        Differ(fresh, low).ShouldBeTrue();
        Differ(low, embers).ShouldBeTrue();
    }

    [Test]
    public void ABashedBareDoorSplitsAndHolesInsideItsLeaf()
    {
        BarricadeArmRules.Splits(0).ShouldBe(0);
        BarricadeArmRules.Splits(2).ShouldBeGreaterThan(BarricadeArmRules.Splits(1));
        Rect2 leaf = new(-14f, -46f, 28f, 45f);
        Rect2 grown = leaf.Grow(0.5f);
        for (int seed = 0; seed < 20; seed++)
        {
            for (int i = 0; i < BarricadeArmRules.Splits(3); i++)
            {
                BarricadeArmRules.Split(leaf, seed, i).ShouldAllBe(p => grown.HasPoint(p), $"split {seed} {i}");
            }

            grown.Encloses(BarricadeArmRules.Hole(leaf, seed)).ShouldBeTrue($"hole {seed}");
        }
    }

    [Test]
    public void AHurtPersonStoopsOnlyWhenBadlyHurt()
    {
        ActorSprite sprite = new() { StoopsWhenHurt = true };
        sprite.ShowZombie(ZombieKind.Walker, 1);
        sprite.SetWounds(1f, 3);
        sprite.WoundStage.ShouldBe(0);
        sprite.Stooped.ShouldBeFalse();
        sprite.SetWounds(0.1f, 3);
        sprite.WoundStage.ShouldBe(WoundArt.MostMarks);
        sprite.Stooped.ShouldBeTrue();
        sprite.Free();
    }

    [Test]
    public void AChainedFigureKeepsDrawingUntilReset()
    {
        FigureTells tells = new(1);
        tells.IsProcessing().ShouldBeFalse();
        tells.Chained = true;
        tells.IsProcessing().ShouldBeTrue();
        tells.Reset();
        tells.Chained.ShouldBeFalse();
        tells.Free();
    }

    [Test]
    public void AnEmptiedSupplyCrateAndARattledWireHaveLooksOfTheirOwn()
    {
        Vector2I size = new(38, 30);
        ContainerStateArt.OpenedSupplyCrate(size).GetSize().ShouldBe(new Vector2(size.X, size.Y));
        TrapArt.Rattle(true).ShouldNotBe(TrapArt.Rattle(false));
        TrapArt.Rattle(true).GetSize().ShouldBe(TrapArt.Get(TrapKind.Tripwire, false).GetSize());
    }

    [Test]
    public void AnOpenedLidSitsOnTheCrateAndNotOnTheBottleStandingOnIt()
    {
        PixelCanvas crate = new(30, 30);
        crate.Rect(13, 0, 3, 12, new Color(0.4f, 0.2f, 0.5f));
        crate.Rect(0, 12, 30, 18, new Color(0.2f, 0.4f, 0.7f));
        int lift = ContainerLooks.Lift(ContainerOpening.Lid);
        Image overlay = ContainerStateArt.Opened("test:bottle", ContainerKind.Crate, crate.ToTexture()).GetImage();
        overlay.GetUsedRect().Position.Y.ShouldBeGreaterThanOrEqualTo(lift + 12 - 6);
    }

    private static bool Differ(PixelCanvas first, PixelCanvas second)
    {
        for (int y = 0; y < first.Height; y++)
        {
            for (int x = 0; x < first.Width; x++)
            {
                if (first.Get(x, y) != second.Get(x, y))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
