namespace Markwardt.ZombieSurvival;

/// <summary>What is seen and heard most often comes in more than one way: sounds, searches and plain blows.</summary>
public class RepetitionTests(Node testScene) : TestClass(testScene)
{
    private static readonly FigureLook survivor = ArtLibrary.FigureOf(SurvivorLook.Random(new SeededRandom(3)));

    [Test]
    public void EveryTakeIsADifferentRecordingNoLouderThanItsSound()
    {
        foreach (string sound in SoundTakes.Names)
        {
            SoundBank.Has(sound).ShouldBeTrue(sound);
            List<short[]> heard = [.. SoundTakes.All(sound).Select(SoundBank.Samples)];
            heard.Count.ShouldBe(SoundTakes.Count(sound));
            int peak = heard[0].Max(s => Math.Abs((int)s));
            for (int i = 1; i < heard.Count; i++)
            {
                int own = heard[i].Max(s => Math.Abs((int)s));
                own.ShouldBeInRange(peak / 3, peak + 700, SoundTakes.Name(sound, i));
                heard[i].Length.ShouldBeGreaterThan(500, SoundTakes.Name(sound, i));
                for (int j = 0; j < i; j++)
                {
                    heard[i].AsSpan().SequenceEqual(heard[j]).ShouldBeFalse($"{sound} takes {j} and {i}");
                }
            }
        }
    }

    [Test]
    public void ATakeIsNeverHeardTwiceInARowAndEveryTakeIsHeard()
    {
        SeededRandom random = new(7);
        foreach (string sound in SoundTakes.Names)
        {
            HashSet<int> heard = [];
            int last = -1;
            for (int i = 0; i < 80; i++)
            {
                int take = SoundTakes.Next(sound, last, random.Float());
                take.ShouldNotBe(last, sound);
                take.ShouldBeInRange(0, SoundTakes.Count(sound) - 1);
                heard.Add(take);
                last = take;
            }

            heard.Count.ShouldBe(SoundTakes.Count(sound), sound);
        }

        SoundTakes.Next("roar", -1, 0.99f).ShouldBe(0);
        SoundTakes.Split(SoundTakes.Name("step_wood", 2), out string name, out int number).ShouldBeTrue();
        (name, number).ShouldBe(("step_wood", 2));
        SoundTakes.Split("step_wood", out _, out _).ShouldBeFalse();
    }

    [Test]
    public void TheDeadDieInTheRegisterOfTheirVoice()
    {
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            SoundBank.Has(SoundPicks.Death(kind)).ShouldBeTrue(kind.ToString());
        }

        Enum.GetValues<ZombieKind>().Select(SoundPicks.Death).Distinct().Count().ShouldBe(4);
        SoundPicks.Death(ZombieKind.Walker).ShouldBe("die");
        SoundPicks.Death(ZombieKind.Brute).ShouldBe("die_deep");
        SoundPicks.Death(ZombieKind.Runner).ShouldBe("die_high");
        SoundPicks.Death(ZombieKind.Bloater).ShouldBe("die_wet");
    }

    [Test]
    public void TheCityAsksForAllThreeWaysOfSearching()
    {
        Dictionary<SearchStance, int> counts = [];
        int total = 0;
        CityMap city = TestCities.Get(4);
        foreach (ZoneInfo zone in city.Zones)
        {
            foreach (ContainerInfo container in zone.Containers)
            {
                (SearchStance stance, _) = SearchStanceRules.Of(zone, container);
                counts[stance] = counts.GetValueOrDefault(stance) + 1;
                total++;
            }
        }

        foreach (SearchStance stance in Enum.GetValues<SearchStance>())
        {
            counts.GetValueOrDefault(stance).ShouldBeGreaterThan(total / 10, stance.ToString());
        }

        SearchStanceRules.For(ContainerKind.Wardrobe, 66f).ShouldBe(SearchStance.Reach);
        SearchStanceRules.For(ContainerKind.Desk, 34f).ShouldBe(SearchStance.Stoop);
        SearchStanceRules.For(ContainerKind.Drawers, 24f).ShouldBe(SearchStance.Kneel);
        SearchStanceRules.For(ContainerKind.Safe, 40f).ShouldBe(SearchStance.Kneel);
        SearchStanceRules.For(ContainerKind.Vehicle, 54f).ShouldBe(SearchStance.Stoop);
    }

    [Test]
    public void AStanceReachesTheOtherPeers()
    {
        foreach (SearchStance stance in Enum.GetValues<SearchStance>())
        {
            SearchStanceRules.FromWire(SearchStanceRules.ToWire(stance)).ShouldBe((AnimClip.Search, stance));
        }

        SearchStanceRules.FromWire(AnimClip.Backhand).ShouldBe((AnimClip.Backhand, SearchStance.Kneel));
    }

    [Test]
    public void EachStanceStandsHigherAndHoldsTheHandsHigherThanTheOneBelow()
    {
        FigureRenderer renderer = new(survivor, FigureWeapon.None);
        FigurePose crouch = FigureAnimator.Search(FigureKind.Survivor, FigureWeapon.None)[0];
        FigurePose stoop = FigureAnimator.Rummage(SearchStance.Stoop, FigureWeapon.None)[0];
        FigurePose reach = FigureAnimator.Rummage(SearchStance.Reach, FigureWeapon.None)[0];
        stoop.HipY.ShouldBeLessThan(crouch.HipY - 1f);
        reach.HipY.ShouldBeLessThan(stoop.HipY);
        renderer.Layout(reach).HandN.Y.ShouldBeLessThan(renderer.Layout(stoop).HandN.Y - 8f);

        foreach (SearchStance stance in new[] { SearchStance.Stoop, SearchStance.Reach })
        {
            (Image[] frames, _, _, _) = FigureSheet.PaintStance(survivor, FigureWeapon.None, null, stance);
            frames.Length.ShouldBe(6);
            foreach (Image frame in frames)
            {
                Rect2I used = frame.GetUsedRect();
                used.End.Y.ShouldBeInRange((int)FigureSheet.Feet.Y - 1, (int)FigureSheet.Feet.Y + 3);
            }

            frames[0].GetData().AsSpan().SequenceEqual(frames[2].GetData()).ShouldBeFalse(stance.ToString());
        }
    }

    [Test]
    public void PlainBlowsTakeTurnsBetweenThreeWaysOfStriking()
    {
        FigureSwing[] six = [.. Enumerable.Range(0, 6).Select(SwingRules.Plain)];
        six.ShouldBe([FigureSwing.None, FigureSwing.Backhand, FigureSwing.Sweep, FigureSwing.None, FigureSwing.Backhand, FigureSwing.Sweep]);
        (Image[] back, _, _, int backHit) = FigureSheet.PaintSwing(survivor, FigureWeapon.Bat, null, FigureSwing.Backhand);
        (Image[] sweep, _, _, int sweepHit) = FigureSheet.PaintSwing(survivor, FigureWeapon.Bat, null, FigureSwing.Sweep);

        // The blow lands on the same frame as the plain one, so taking turns changes nothing but the picture.
        backHit.ShouldBe(FigureSheet.AttackHitFrame);
        sweepHit.ShouldBe(FigureSheet.AttackHitFrame);
        back.Length.ShouldBe(6);
        back[3].GetData().AsSpan().SequenceEqual(sweep[3].GetData()).ShouldBeFalse();
        back[1].GetData().AsSpan().SequenceEqual(sweep[1].GetData()).ShouldBeFalse();
    }
}
