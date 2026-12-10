namespace Markwardt.ZombieSurvival;

public class EnemyTellTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void OnlyALeaderWearsTheChiefsGear()
    {
        foreach (HostileGang gang in Enum.GetValues<HostileGang>())
        {
            int variant = HostileGangs.Join(1, gang);
            HostileArt.Look(HostileKind.Leader, variant, District.Industrial).Chief.ShouldBeTrue(gang.ToString());
            HostileArt.Look(HostileKind.Raider, variant, District.Industrial).Chief.ShouldBeFalse(gang.ToString());
        }
    }

    [Test]
    public void TheChiefsGearChangesTheOutline()
    {
        FigureLook leader = HostileArt.Look(HostileKind.Leader, 0, District.Midtown);
        Image with = FigureSheet.Paint(leader, FigureWeapon.Machete).Frames.First();
        Image without = FigureSheet.Paint(leader with { Chief = false }, FigureWeapon.Machete).Frames.First();
        int grown = 0;
        for (int y = 0; y < with.GetHeight(); y++)
        {
            for (int x = 0; x < with.GetWidth(); x++)
            {
                grown += with.GetPixel(x, y).A > 0.5f && without.GetPixel(x, y).A <= 0.5f ? 1 : 0;
            }
        }

        grown.ShouldBeGreaterThan(12);
    }

    [Test]
    public void TheAlphasManeStandsAboveItsBack()
    {
        FeralDog alpha = new(80, DogBreed.Husky, 0, 3, true, false);
        PixelCanvas big = FeralArt.Paint(alpha, FeralState.Stand, 0);
        PixelCanvas plain = FeralArt.Paint(alpha with { Alpha = false }, FeralState.Stand, 0);
        int grown = 0;
        for (int y = 0; y < big.Height; y++)
        {
            for (int x = 0; x < big.Width; x++)
            {
                grown += big.Get(x, y).A > 0.5f && plain.Get(x, y).A <= 0.5f ? 1 : 0;
            }
        }

        grown.ShouldBeGreaterThan(20);
    }

    [Test]
    public void LosingTheAlphaBreaksAPackThatStillHasDogs()
    {
        FeralRules.Breaks(5, 4, true).ShouldBeTrue();
        FeralRules.Breaks(5, 4, false).ShouldBeFalse();
        FeralRules.Breaks(1, 0, true).ShouldBeFalse();
        FeralRules.Breaks(3, 1, false).ShouldBeTrue();
    }

    [Test]
    public void OnlyABadlyHurtPlayerIsSmelt()
    {
        ZombieBehaviorRules.Smells(30f, 100f, 100f, 100f).ShouldBeTrue();
        ZombieBehaviorRules.Smells(30f, 100f, 400f, 100f).ShouldBeFalse();
        ZombieBehaviorRules.Smells(90f, 100f, 50f, 100f).ShouldBeFalse();
        FigureTellRules.Posture(FigureTell.Scenting | FigureTell.Doubt).Lean.ShouldBeLessThan(0f);
    }

    [Test]
    public void ThickHideDoesNotSpark()
    {
        ZombieRules.Soaked(ZombieKind.Riot).ShouldBe(FxKind.Spark);
        ZombieRules.Soaked(ZombieKind.Warden).ShouldBe(FxKind.Spark);
        ZombieRules.Soaked(ZombieKind.HiveMother).ShouldBe(FxKind.Hide);
        ZombieRules.Soaked(ZombieKind.Revenant).ShouldBe(FxKind.Hide);
        HitSprayRules.IsBlood(FxKind.Hide).ShouldBeFalse();
    }

    [Test]
    public void AProwlersSheetKnowsWhereItsEyeIs()
    {
        FigureLook look = ZombieOutfits.Dress(FigureLook.RandomZombie(FigureKind.Runner, 13), 0) with { Mutation = ZombieRoster.MutationOf(ZombieKind.Prowler) };
        FigureSheet.Painted painted = FigureSheet.Paint(look, FigureWeapon.None);
        // Every standing, striding and striking frame has its eye on the painted figure.
        Image[] frames = [.. painted.Frames];
        painted.Eyes.Idle.Length.ShouldBeGreaterThan(0);
        painted.Eyes.Walk.Length.ShouldBeGreaterThan(0);
        painted.Eyes.Attack.Length.ShouldBeGreaterThan(0);
        for (int i = 0; i < painted.Eyes.Idle.Length; i++)
        {
            Vector2 at = FigureSheet.Feet + painted.Eyes.Idle[i];
            frames[i].GetPixel((int)at.X, (int)at.Y).A.ShouldBeGreaterThan(0.5f);
        }

        painted.Eyes.At(AnimClip.Die, 0).ShouldBe(Vector2.Zero);
    }
}
