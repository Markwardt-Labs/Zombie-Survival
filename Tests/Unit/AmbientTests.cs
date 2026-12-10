namespace Markwardt.ZombieSurvival;

/// <summary>The ambient life of the streets: the plan is seeded and identical for every peer, neon never strobes, birds bolt from runners, and the art of every sign text paints.</summary>
public class AmbientTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void AnimalsKeepUnderCoverInFoulWeather()
    {
        foreach (WorldEventKind weather in new[] { WorldEventKind.Hail, WorldEventKind.DustStorm })
        {
            foreach (AmbientLoopKind kind in new[] { AmbientLoopKind.WireBirds, AmbientLoopKind.RoofCat, AmbientLoopKind.RatTail, AmbientLoopKind.FlySwarm, AmbientLoopKind.LampMoths, AmbientLoopKind.StreetMoths })
            {
                CritterRules.Sheltering(kind, weather).ShouldBeTrue($"{kind} {weather}");
                CritterRules.Sheltering(kind, WorldEventKind.None).ShouldBeFalse($"{kind}");
            }

            CritterRules.BatsSheltering(weather).ShouldBeTrue();
        }

        CritterRules.BatsSheltering(WorldEventKind.ColdSnap).ShouldBeTrue();
        CritterRules.BatsSheltering(WorldEventKind.Fog).ShouldBeFalse();
        CritterRules.Sheltering(AmbientLoopKind.Flag, WorldEventKind.Hail).ShouldBeFalse();
    }

    [Test]
    public void PlansAreTheSameForTheSameCityAndNoSignOrPerchLeavesItsStreet()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            int signs = 0;
            int perches = 0;
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<BladeSign> a = AmbientPlan.Blades(city, street);
                IReadOnlyList<BladeSign> b = AmbientPlan.Blades(city, street);
                a.Select(s => (s.Position, s.Text, s.Seed)).ShouldBe(b.Select(s => (s.Position, s.Text, s.Seed)));
                signs += a.Count;
                IReadOnlyList<Perch> p = AmbientPlan.Perches(city, street);
                p.Select(x => x.Position).ShouldBe(AmbientPlan.Perches(city, street).Select(x => x.Position));
                perches += p.Count;
                p.ShouldAllBe(x => x.Position.X > 0f && x.Position.X < street.Width, $"seed {seed} street {street.Id}");
                a.ShouldAllBe(s => s.Position.X > 0f && s.Position.X < street.Width);
            }

            signs.ShouldBeGreaterThan(5, $"seed {seed}");
            perches.ShouldBeGreaterThan(10, $"seed {seed}");
        }
    }

    [Test]
    public void EverySignTextHasItsLettersInTheFontAndPaintsInEveryColor()
    {
        foreach (string text in AmbientPlan.SignTexts())
        {
            foreach (char letter in text)
            {
                PixelFont.Rows(letter).ShouldNotBeNull($"{text}: {letter}");
            }

            for (int color = 0; color < AmbientArt.NeonColors.Length; color++)
            {
                AmbientArt.ImageOf(AmbientArt.Blade(text, color, false)).GetWidth().ShouldBeGreaterThan(8);
                AmbientArt.ImageOf(AmbientArt.Blade(text, color, true)).GetHeight().ShouldBeGreaterThan(text.Length * 5);
            }
        }

        foreach (string key in new[] { AmbientArt.Crow(0), AmbientArt.Crow(1), AmbientArt.Crow(2), AmbientArt.Crow(3), AmbientArt.Bat(0), AmbientArt.Bat(1), AmbientArt.Rat(0), AmbientArt.Rat(1), AmbientArt.Halo(true), AmbientArt.Halo(false) })
        {
            AmbientArt.ImageOf(key).GetWidth().ShouldBeGreaterThan(3, key);
        }
    }

    [Test]
    public void ASignOnARightHandCornerKeepsItsLettersTheRightWayRound()
    {
        Image left = AmbientArt.ImageOf(AmbientArt.Blade("TOOLS", 0, false));
        Image right = AmbientArt.ImageOf(AmbientArt.Blade("TOOLS", 0, false, true));
        for (int y = 5; y < left.GetHeight() - 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                right.GetPixel(5 + x, y).ShouldBe(left.GetPixel(10 + x, y), $"{x},{y}");
            }
        }
    }

    [Test]
    public void NeonNeverSwitchesMoreThanThreeTimesASecondAndBirdsKeepTheirHours()
    {
        foreach (int lit in new[] { 1, 2 })
        {
            for (int seed = 0; seed < 40; seed += 7)
            {
                int switches = 0;
                float last = AmbientPlan.NeonLevel(lit, 0f, seed);
                for (float t = 0.01f; t < 36f; t += 0.01f)
                {
                    float level = AmbientPlan.NeonLevel(lit, t, seed);
                    if (Math.Abs(level - last) > 0.01f)
                    {
                        switches++;
                    }

                    last = level;
                }

                (switches / 36f).ShouldBeLessThan(3f, $"lit {lit} seed {seed}");
            }
        }

        AmbientPlan.Night(1f).ShouldBe(0f);
        AmbientPlan.Night(0f).ShouldBe(1f);
        AmbientPlan.CrowsOut(12f).ShouldBeTrue();
        AmbientPlan.CrowsOut(2f).ShouldBeFalse();
        AmbientPlan.BatsOut(19f).ShouldBeTrue();
        AmbientPlan.BatsOut(12f).ShouldBeFalse();
        AmbientPlan.LampLevel(true, 1.3f, 4).ShouldBeInRange(0.6f, 1f);
    }

    [Test]
    public void CrowsAndRatsBoltFromRunnersAndComeBackOnlyWhenItIsQuiet()
    {
        StartleRules.Bolts(40f, 0f, 60f, 150f).ShouldBeTrue();
        StartleRules.Bolts(120f, 20f, 60f, 150f).ShouldBeFalse();
        StartleRules.Bolts(120f, 110f, 60f, 150f).ShouldBeTrue();
        StartleRules.MayReturn(3f, 400f).ShouldBeFalse();
        StartleRules.MayReturn(12f, 100f).ShouldBeFalse();
        StartleRules.MayReturn(12f, 400f).ShouldBeTrue();
    }

    [Test]
    public void RatsLiveInAlleysAndSewersAndPuddlesAreSeeded()
    {
        CityMap city = TestCities.Get(15);
        city.Zones.Where(z => z.Kind == ZoneKind.Street).Sum(z => AmbientPlan.Rats(city, z).Count).ShouldBeGreaterThan(3);
        city.Zones.Where(z => z.Kind == ZoneKind.Tunnel && z.Access is AccessType.Sewer or AccessType.LargeSewer).All(z => AmbientPlan.Rats(city, z).Count > 0).ShouldBeTrue();
        ZoneInfo street = city.Zones.First(z => z.Kind == ZoneKind.Street);
        AmbientPlan.Puddles(city.Seed, street, 2, 1000f, 1400f).Select(p => p.Position).ShouldBe(AmbientPlan.Puddles(city.Seed, street, 2, 1000f, 1400f).Select(p => p.Position));
    }
}
