namespace Markwardt.ZombieSurvival;

public class HordeSpecTests(Node testScene) : TestClass(testScene)
{
    private static HordeSpec Roll(int tier, int index, int players = 1, int group = 5, int seed = 12345, bool night = false, bool storm = false, DifficultyLevel level = DifficultyLevel.Normal)
        => HordeSpecs.Roll(seed, index, index * 31, HordeScaling.For(tier, group), (District)tier, players, night, storm, DifficultyRules.For(level));

    [Test]
    public void ACountStaysInTheRangeOfTheTier()
    {
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            HordeProfile profile = HordeScaling.For(tier, 5);
            for (int i = 0; i < 40; i++)
            {
                HordeSpec spec = Roll(tier, i);
                spec.Count.ShouldBeInRange(profile.MinCount, profile.MaxCount);
                spec.Kinds.Count.ShouldBe(spec.Count);
            }
        }
    }

    [Test]
    public void BetweenAQuarterAndThreeQuartersAreActive()
    {
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            for (int i = 0; i < 60; i++)
            {
                HordeSpec spec = Roll(tier, i, 1 + (i % 4));
                spec.Active.ShouldBeGreaterThanOrEqualTo(1);
                spec.ActiveShare.ShouldBeInRange(HordeSpec.MinActiveShare - 0.0001f, HordeSpec.MaxActiveShare + 0.0001f);
            }
        }

        double share = Enumerable.Range(0, 300).Average(i => Roll(3, i).ActiveShare);
        share.ShouldBeInRange(0.45, 0.55);
    }

    [Test]
    public void AggressionFollowsTheTier()
    {
        int[] first = new int[4];
        int[] last = new int[4];
        for (int i = 0; i < 400; i++)
        {
            first[(int)Roll(0, i).Aggression]++;
            last[(int)Roll(7, i).Aggression]++;
        }

        (first[0] + first[1]).ShouldBeGreaterThan(360);
        first[3].ShouldBe(0);
        first[0].ShouldBeGreaterThan(first[1]);
        (last[2] + last[3]).ShouldBeGreaterThan(320);
        last[3].ShouldBeGreaterThan(last[1]);
        last[0].ShouldBe(0);
    }

    [Test]
    public void ARollIsTheSameForTheSameSeedIndexAndTime()
    {
        for (int tier = 0; tier < HordeScaling.Tiers; tier++)
        {
            HordeSpec a = Roll(tier, 4, 2);
            HordeSpec b = Roll(tier, 4, 2);
            a.Kinds.ShouldBe(b.Kinds);
            a.Describe().ShouldBe(b.Describe());
        }

        Roll(2, 4, seed: 1).Describe().ShouldNotBe(Roll(2, 4, seed: 2).Describe());
        HordeSpecs.Roll(5, 1, 100, HordeScaling.For(2, 5), District.Downtown, 1, false, false, DifficultyRules.Normal).Describe()
            .ShouldNotBe(HordeSpecs.Roll(5, 1, 101, HordeScaling.For(2, 5), District.Downtown, 1, false, false, DifficultyRules.Normal).Describe());
    }

    [Test]
    public void HordesDifferFromEachOther()
    {
        HashSet<string> specs = [];
        HashSet<HordeAggression> aggressions = [];
        HashSet<HordeKind> kinds = [];
        HashSet<HordeArrival> arrivals = [];
        HashSet<int> waves = [];
        for (int i = 0; i < 30; i++)
        {
            HordeSpec spec = Roll(2, i);
            specs.Add($"{spec.Count}/{spec.Active}/{spec.Aggression}/{spec.Kind}/{spec.Arrival}/{spec.Cohesion}/{spec.Waves}/{spec.Lure}/{spec.HasLeader}");
            aggressions.Add(spec.Aggression);
            kinds.Add(spec.Kind);
            arrivals.Add(spec.Arrival);
            waves.Add(spec.Waves);
        }

        specs.Count.ShouldBeGreaterThanOrEqualTo(25);
        aggressions.Count.ShouldBeGreaterThanOrEqualTo(3);
        kinds.Count.ShouldBeGreaterThanOrEqualTo(3);
        arrivals.Count.ShouldBeGreaterThanOrEqualTo(4);
        waves.Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Test]
    public void OnlyKindsThatExistAtTheGroupAndInTheDistrictCome()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            for (int group = 1; group <= ZombieRoster.MaxGroup; group++)
            {
                List<ZombieKind> allowed = HordeSpecs.Allowed(district, group);
                allowed.ShouldNotContain(ZombieKind.HiveMother);
                allowed.ShouldNotContain(ZombieKind.Lurker);
                allowed.ShouldNotContain(ZombieKind.Warden);
                HordeProfile profile = HordeScaling.For(district, group);
                for (int i = 0; i < 25; i++)
                {
                    HordeSpec spec = HordeSpecs.Roll(3, i, i, profile, district, 1, false, false, DifficultyRules.Normal);
                    foreach (ZombieKind kind in spec.Kinds)
                    {
                        allowed.ShouldContain(kind);
                    }
                }
            }
        }

        foreach (ZombieKind kind in HordeSpecs.Allowed(District.Suburbs, 1))
        {
            kind.ShouldBeOneOf(ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute);
        }

        HordeSpecs.Allowed(District.Midtown, 2).ShouldContain(ZombieKind.Riot);
        HordeSpecs.Allowed(District.Midtown, 1).ShouldNotContain(ZombieKind.Riot);
    }

    [Test]
    public void TheCharacterOfAHordeDecidesItsKinds()
    {
        SeededRandom random = new(5);
        List<ZombieKind> walkers = HordeSpecs.Compose(HordeKind.Shamblers, District.Midtown, 4, 200, random);
        walkers.Count(k => ZombieStats.For(k).Speed <= 80f).ShouldBeGreaterThan(170);
        List<ZombieKind> runners = HordeSpecs.Compose(HordeKind.Stampede, District.Midtown, 4, 200, random);
        runners.Count(k => ZombieStats.For(k).Speed > 85f).ShouldBeGreaterThan(170);
        List<ZombieKind> heavy = HordeSpecs.Compose(HordeKind.Heavy, District.Industrial, 5, 200, random);
        heavy.Count(k => ZombieStats.For(k).Health >= 80f).ShouldBeGreaterThan(120);
        List<ZombieKind> pack = HordeSpecs.Compose(HordeKind.Pack, District.Downtown, 5, 200, random);
        pack.Count(k => k is ZombieKind.Swarmer or ZombieKind.Prowler or ZombieKind.Runner or ZombieKind.Stalker).ShouldBeGreaterThan(100);
        HordeSpecs.PackAvailable(HordeSpecs.Allowed(District.Suburbs, 1)).ShouldBeFalse();
        HordeSpecs.PackAvailable(HordeSpecs.Allowed(District.Downtown, 3)).ShouldBeTrue();
    }

    [Test]
    public void TheFirstDistrictAtTheStartHasNoPacksOrHeavyHordes()
    {
        for (int i = 0; i < 100; i++)
        {
            HordeSpec spec = Roll(0, i, group: 1);
            spec.Kind.ShouldBeOneOf(HordeKind.Mixed, HordeKind.Shamblers, HordeKind.Stampede);
        }
    }

    [Test]
    public void TheCapOnHordeZombiesHolds()
    {
        foreach (DifficultyLevel level in Enum.GetValues<DifficultyLevel>())
        {
            for (int players = 1; players <= 6; players++)
            {
                for (int i = 0; i < 20; i++)
                {
                    HordeSpec spec = Roll(7, i, players, night: true, level: level);
                    spec.Count.ShouldBeLessThanOrEqualTo(CoopRules.ScaleCap(HordeScaling.MaxAlive, players));
                }
            }
        }

        CoopRules.ScaleCap(HordeScaling.MaxAlive, 1).ShouldBe(70);
    }

    [Test]
    public void NightMakesHordesBiggerAndStormsSmallerAndDifficultyScalesThem()
    {
        double day = Enumerable.Range(0, 80).Average(i => Roll(3, i).Count);
        double night = Enumerable.Range(0, 80).Average(i => Roll(3, i, night: true).Count);
        double storm = Enumerable.Range(0, 80).Average(i => Roll(3, i, storm: true).Count);
        double hard = Enumerable.Range(0, 80).Average(i => Roll(3, i, level: DifficultyLevel.Hard).Count);
        double easy = Enumerable.Range(0, 80).Average(i => Roll(3, i, level: DifficultyLevel.Easy).Count);
        night.ShouldBeGreaterThan(day);
        storm.ShouldBeLessThan(day);
        hard.ShouldBeGreaterThan(day);
        easy.ShouldBeLessThan(day);
        Roll(3, 1, night: true).Night.ShouldBeTrue();
        Roll(3, 1, storm: true).Storm.ShouldBeTrue();
    }

    [Test]
    public void ALeaderIsTheFirstZombieAndAlwaysExistsInTheDistrict()
    {
        int leaders = 0;
        for (int i = 0; i < 200; i++)
        {
            HordeSpec spec = Roll(5, i);
            if (spec.HasLeader)
            {
                leaders++;
                spec.Leader.ShouldBe(spec.Kinds[0]);
                HordeSpecs.Allowed(District.Industrial, 5).ShouldContain(spec.Kinds[0]);
            }
            else
            {
                spec.Leader.ShouldBeNull();
            }
        }

        leaders.ShouldBeGreaterThan(20);
        leaders.ShouldBeLessThan(120);
    }

    [Test]
    public void LuredHordesAndWavesAndDurationsAreRolled()
    {
        int lured = 0;
        int waved = 0;
        for (int i = 0; i < 200; i++)
        {
            HordeSpec spec = Roll(6, i);
            lured += spec.Lure ? 1 : 0;
            waved += spec.Waves > 1 ? 1 : 0;
            spec.Waves.ShouldBeInRange(1, 4);
            spec.WaveGap.ShouldBeInRange(10f, 25f);
            spec.LureSeconds.ShouldBeInRange(20f, 35f);
            spec.Duration.ShouldBeGreaterThanOrEqualTo(HordeScaling.For(6, 5).DurationMin);
        }

        lured.ShouldBeGreaterThan(10);
        waved.ShouldBeGreaterThan(100);
        Enumerable.Range(0, 100).Count(i => Roll(0, i, group: 1).Waves > 1).ShouldBeLessThan(60);
    }

    [Test]
    public void LargeHordesAreAnnouncedByARumble()
    {
        HordeSpec.WarningSounds(HordeKind.Mixed, false).ShouldBe(["roar"]);
        HordeSpec.WarningSounds(HordeKind.Mixed, true).ShouldBe(["roar", "rumble"]);
        HordeSpec.WarningSounds(HordeKind.Stampede, false).ShouldBe(["howlswell"]);
        HordeSpec.WarningSounds(HordeKind.Heavy, true).ShouldBe(["rumble"]);
        HordeSpec.WarningSounds(HordeKind.Pack, false).ShouldBe(["packmoan"]);
        foreach (HordeKind kind in Enum.GetValues<HordeKind>())
        {
            foreach (string sound in HordeSpec.WarningSounds(kind, true))
            {
                SoundBank.Has(sound).ShouldBeTrue();
            }
        }
    }

    [Test]
    public void ASplitGivesEveryPlaceAShareAndAddsUp()
    {
        HordeSpawn.Split(10, [1, 1]).ShouldBe([5, 5]);
        HordeSpawn.Split(10, [3, 1]).Sum().ShouldBe(10);
        HordeSpawn.Split(10, [3, 1])[0].ShouldBeGreaterThan(HordeSpawn.Split(10, [3, 1])[1]);
        HordeSpawn.Split(7, [1, 1, 1]).Sum().ShouldBe(7);
        HordeSpawn.Split(3, [10, 1, 1]).ShouldAllBe(s => s >= 1);
        HordeSpawn.Split(0, [1, 1]).ShouldBe([0, 0]);
        HordeSpawn.Split(5, []).ShouldBeEmpty();
        for (int count = 1; count <= 40; count++)
        {
            foreach (int[] weights in new[] { new[] { 1 }, [1, 2], [2, 2, 1], [1, 1, 1, 1] })
            {
                int[] shares = HordeSpawn.Split(count, weights);
                shares.Sum().ShouldBe(count);
                if (count >= weights.Length)
                {
                    shares.ShouldAllBe(s => s >= 1);
                }
            }
        }
    }

    [Test]
    public void ZombiesComeFromTheSideTheArrivalAsksFor()
    {
        SeededRandom random = new(3);
        HordeSpawn.Side(HordeArrival.Left, 5, random).ShouldBe(-1);
        HordeSpawn.Side(HordeArrival.Right, 5, random).ShouldBe(1);
        HordeSpawn.Side(HordeArrival.Both, 0, random).ShouldBe(-1);
        HordeSpawn.Side(HordeArrival.Both, 1, random).ShouldBe(1);
        HordeSpawn.Side(HordeArrival.Ends, 1, random).ShouldBe(0);
        Enumerable.Range(0, 40).Select(i => HordeSpawn.Side(HordeArrival.Scattered, i, random)).Distinct().Count().ShouldBe(2);
    }

    [Test]
    public void SpawnPointsAreOutOfViewAndCohesionSetsTheSpread()
    {
        SeededRandom random = new(8);
        foreach (HordeCohesion cohesion in Enum.GetValues<HordeCohesion>())
        {
            for (int i = 0; i < 100; i++)
            {
                float distance = HordeSpawn.Distance(cohesion, random);
                distance.ShouldBeGreaterThanOrEqualTo(HordeSpawn.OutOfView);
                distance.ShouldBeLessThanOrEqualTo(HordeSpawn.MaxDistance);
            }
        }

        float tight = Enumerable.Range(0, 200).Select(_ => HordeSpawn.Distance(HordeCohesion.Tight, random)).Max();
        float stream = Enumerable.Range(0, 200).Select(_ => HordeSpawn.Distance(HordeCohesion.Stream, random)).Max();
        stream.ShouldBeGreaterThan(tight + 200f);
        HordeSpawn.IsOutOfView(1000f, [0f, 300f]).ShouldBeTrue();
        HordeSpawn.IsOutOfView(500f, [0f, 300f]).ShouldBeFalse();
    }

    [Test]
    public void WavesComeAGapApartAndTrickleOut()
    {
        HordeSpawn.Waves(9, 3).ShouldBe([0, 0, 0, 1, 1, 1, 2, 2, 2]);
        HordeSpawn.Waves(5, 1).ShouldAllBe(w => w == 0);
        HordeSpawn.At(0, 0, 15f).ShouldBe(0f);
        HordeSpawn.At(2, 0, 15f).ShouldBe(30f);
        HordeSpawn.At(0, 4, 15f).ShouldBeGreaterThan(HordeSpawn.At(0, 2, 15f));
    }

    [Test]
    public void AHordeIsToldAsFootstepsThatComeAndGo()
    {
        HordeNotes.Note(true).ShouldBe(new HudNote("skull", null, "There are many footsteps in the distance."));
        HordeNotes.Note(false).ShouldBe(new HudNote("skull", null, "The footsteps in the distance are gone."));
    }
}
