namespace Markwardt.ZombieSurvival;

/// <summary>How the dead differ from one another: carriage, fall and relics on their sheets, the kneel, what lies round a body, blood by weapon and the jerk of a hit.</summary>
public class ZombieVarietyTests(Node testScene) : TestClass(testScene)
{
    private static readonly FigureLook walker = FigureLook.RandomZombie(FigureKind.Walker, 5000);

    private static Image[] Frames(FigureLook look)
        => [.. FigureSheet.Paint(look, FigureWeapon.None).Frames];

    private static string Hash(IEnumerable<Image> images)
        => string.Join("|", images.Select(i => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(i.GetData()))));

    [Test]
    public void EveryTraitAppearsOnTheZombiesThatSpawnAndNotOnTheSpecialKinds()
    {
        HashSet<ZombieRelic> relics = [];
        HashSet<ZombieCarriage> carriages = [];
        HashSet<ZombieFall> falls = [];
        HashSet<CorpseLitter> litter = [];
        int carrying = 0;
        int count = 0;
        foreach (District district in Enum.GetValues<District>())
        {
            for (int id = 1; id <= 600; id++)
            {
                ZombieKind kind = id % 4 == 0 ? ZombieKind.Runner : ZombieKind.Walker;
                int outfit = ZombieOutfits.Roll(district, kind, SeededRandom.From(id, 41).Float());
                int variant = ZombieOutfits.Variant(outfit, SeededRandom.From(id, 4).Int(0, 5));
                int style = ZombieOutfits.StyleOf(id, kind);
                ZombieRelic relic = ZombieTraits.RelicOf(kind, variant, style);
                relic.ShouldBe(ZombieTraits.RelicOf(kind, variant, style));
                relics.Add(relic);
                carriages.Add(ZombieTraits.CarriageOf(kind, variant, style));
                falls.Add(ZombieTraits.FallOf(kind, variant, style));
                litter.Add(CorpseRules.LitterOf(id, kind, outfit));
                carrying += relic == ZombieRelic.None ? 0 : 1;
                count++;
            }
        }

        relics.Count.ShouldBe(Enum.GetValues<ZombieRelic>().Length);
        carriages.Count.ShouldBe(Enum.GetValues<ZombieCarriage>().Length);
        falls.Count.ShouldBe(Enum.GetValues<ZombieFall>().Length);
        litter.Count.ShouldBe(Enum.GetValues<CorpseLitter>().Length);
        (carrying / (float)count).ShouldBeInRange(0.45f, 0.67f);
        foreach (ZombieKind special in Enum.GetValues<ZombieKind>().Where(k => !ZombieTraits.Applies(k)))
        {
            for (int variant = 0; variant < 20; variant++)
            {
                ZombieTraits.RelicOf(special, variant, 0).ShouldBe(ZombieRelic.None);
                ZombieTraits.CarriageOf(special, variant, 0).ShouldBe(ZombieCarriage.Plain);
                ZombieTraits.FallOf(special, variant, 0).ShouldBe(ZombieFall.Pitch);
            }
        }
    }

    [Test]
    public void EveryRelicShowsOnTheStandingFigureWithoutLiftingItOffTheGround()
    {
        FigureRenderer plain = new(walker, FigureWeapon.None);
        FigurePose[] poses = [FigureAnimator.Idle(FigureKind.Walker, FigureWeapon.None)[0], FigureAnimator.Die(FigureKind.Walker, FigureWeapon.None)[5]];
        string[] bare = [.. poses.Select(p => Hash([plain.Render(p).ToImage()]))];
        int[] bottoms = [.. poses.Select(p => plain.Render(p).BottomRow())];
        foreach (ZombieRelic relic in Enum.GetValues<ZombieRelic>().Where(r => r != ZombieRelic.None))
        {
            FigureRenderer renderer = new(walker with { Relic = relic }, FigureWeapon.None);
            Hash([renderer.Render(poses[0]).ToImage()]).ShouldNotBe(bare[0], relic.ToString());
            for (int i = 0; i < poses.Length; i++)
            {
                renderer.Render(poses[i]).BottomRow().ShouldBeLessThanOrEqualTo(bottoms[i] + 1, $"{relic} {i}");
            }
        }
    }

    [Test]
    public void EveryCarriageAndFallPaintsItsOwnFramesInsideTheCanvas()
    {
        HashSet<string> stances = [];
        foreach (ZombieCarriage carriage in Enum.GetValues<ZombieCarriage>())
        {
            Image[] frames = Frames(walker with { Carriage = carriage });
            stances.Add(Hash(frames.Take(10))).ShouldBeTrue(carriage.ToString());
            foreach (Image frame in frames)
            {
                Rect2I used = frame.GetUsedRect();
                used.Position.X.ShouldBeGreaterThan(0, carriage.ToString());
                used.End.X.ShouldBeLessThan(FigureSheet.FrameSize.X, carriage.ToString());
            }
        }

        FigureRenderer renderer = new(walker, FigureWeapon.None);
        HashSet<string> deaths = [];
        foreach (ZombieFall fall in Enum.GetValues<ZombieFall>())
        {
            Image last = renderer.Render(FigureAnimator.Die(FigureKind.Walker, FigureWeapon.None, fall)[5]).ToImage();
            deaths.Add(Hash([last])).ShouldBeTrue(fall.ToString());
            Rect2I used = last.GetUsedRect();
            used.Size.Y.ShouldBeLessThan(24, fall.ToString());
            used.Position.X.ShouldBeGreaterThan(0, fall.ToString());
            used.End.X.ShouldBeLessThan(FigureSheet.FrameSize.X, fall.ToString());
        }
    }

    [Test]
    public void AZombieThatKneelsOverABodyIsSeenOnItsKnees()
    {
        foreach (FigureKind kind in new[] { FigureKind.Walker, FigureKind.Runner, FigureKind.Brute })
        {
            FigureSheet.Painted painted = FigureSheet.Paint(FigureLook.RandomZombie(kind, 12), FigureWeapon.None);
            Image[] frames = [.. painted.Frames];
            int standing = frames[0].GetUsedRect().Size.Y;
            Image[] kneeling = [.. frames.TakeLast(3)];
            kneeling.Max(f => f.GetUsedRect().Size.Y).ShouldBeLessThan(standing - 4, kind.ToString());
            Hash(kneeling).Split('|').Distinct().Count().ShouldBe(3, kind.ToString());
        }
    }

    [Test]
    public void ABodyGathersAPoolThatSpreadsAndSuitsWhatItWas()
    {
        CorpseRules.Stage(0f).ShouldBe(0);
        CorpseRules.Stage(1f).ShouldBe(1);
        CorpseRules.Stage(3f).ShouldBe(2);
        CorpseRules.Stage(100f).ShouldBe(3);
        CorpseRules.PoolOf(ZombieKind.Walker, 0, false).ShouldBe(PoolKind.Blood);
        CorpseRules.PoolOf(ZombieKind.Walker, 0, true).ShouldBe(PoolKind.Ash);
        CorpseRules.PoolOf(ZombieKind.Drowned, 0, false).ShouldBe(PoolKind.Water);
        CorpseRules.PoolOf(ZombieKind.Rotter, 0, false).ShouldBe(PoolKind.Ooze);
        CorpseDressing dressing = new(3, ZombieKind.Walker, 0, ZombieFall.OnBack, true, false);
        dressing.Advance(0.1f);
        dressing.Stage.ShouldBe(0);
        dressing.Advance(10f);
        dressing.Stage.ShouldBe(3);
        dressing.Free();
        foreach (PoolKind kind in Enum.GetValues<PoolKind>())
        {
            CorpseArt.PaintPool(kind, 1, 1).Width.ShouldBeLessThan(CorpseArt.PaintPool(kind, 1, 3).Width);
        }

        foreach (CorpseLitter item in Enum.GetValues<CorpseLitter>().Where(l => l != CorpseLitter.None))
        {
            CorpseArt.PaintLitter(item).Image.GetUsedRect().HasArea().ShouldBeTrue(item.ToString());
        }
    }

    [Test]
    public void BloodLeavesTheBodyByWhatStruckItAndStillStains()
    {
        HitSprayRules.Melee(WeaponStyle.Machete, true).ShouldBe(FxKind.SlashRight);
        HitSprayRules.Melee(WeaponStyle.Bat, false).ShouldBe(FxKind.BluntLeft);
        HitSprayRules.Shot(true).ShouldBe(FxKind.ShotRight);
        HitSprayRules.IsBlood(FxKind.Spark).ShouldBeFalse();
        foreach (FxKind kind in new[] { FxKind.SlashLeft, FxKind.SlashRight, FxKind.BluntLeft, FxKind.BluntRight, FxKind.ShotLeft, FxKind.ShotRight })
        {
            BurstEffect burst = new(kind, new SeededRandom(4));
            for (int i = 0; i < 60 && !burst.Settled; i++)
            {
                burst._Process(0.05);
            }

            burst.Settled.ShouldBeTrue(kind.ToString());
            burst.Free();
        }
    }

    [Test]
    public void AHarderBlowRocksAZombieFurtherTheSameWayOnEveryMachine()
    {
        HashSet<(float, Vector2)> seen = [];
        for (int id = 1; id <= 80; id++)
        {
            (float lean, Vector2 shift) light = ZombieTellRules.HitReaction(id, 0.9f, 0.05f);
            (float lean, Vector2 shift) heavy = ZombieTellRules.HitReaction(id, 0.4f, 0.5f);
            ZombieTellRules.HitReaction(id, 0.9f, 0.05f).ShouldBe(light);
            heavy.shift.Length().ShouldBeGreaterThan(light.shift.Length());
            seen.Add(light);
            seen.Add(heavy);
        }

        seen.Count.ShouldBe(6);
        ZombieTellRules.Fitting(DeathStyle.Slump, ZombieFall.OnBack).ShouldBe(DeathStyle.Reel);
    }
}
