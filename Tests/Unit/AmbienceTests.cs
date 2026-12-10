namespace Markwardt.ZombieSurvival;

public class AmbienceTests(Node testScene) : TestClass(testScene)
{
    private static float Seconds(string name)
        => SoundBank.Samples(name).Length / (float)SoundBank.SampleRate;

    private static double Rms(short[] samples)
        => Math.Sqrt(samples.Average(s => (double)s * s));

    private static float[] Levels(AmbienceScene scene)
    {
        float[] levels = new float[AmbiencePlan.LayerCount];
        float[] pitches = new float[AmbiencePlan.LayerCount];
        AmbiencePlan.Fill(scene, levels, pitches);
        return levels;
    }

    private static AmbienceScene Scene(ZoneKind kind, AccessType access = AccessType.Street, District district = District.Suburbs, bool storm = false, RideKind ride = RideKind.None, bool moving = false)
        => new(kind, access, district, storm, ride, moving);

    [Test]
    public void OnlyCarryingGroundThrowsSomethingUpAndCarefulStepsNever()
    {
        foreach (string step in new[] { "step_wood", "step_tile", "step_wet", "step_gravel", "step_metal", "step_water", "step_concrete", "step_grass", "step_carpet", "step_sand", "step_snow" })
        {
            (AccentPlan.StepKick(step, true, false, 1) != null).ShouldBe(AccentPlan.StepLoudness(step) > 1f, step);
            AccentPlan.StepKick(step, true, true, 1).ShouldBeNull(step);
        }

        AccentPlan.StepKick("step_water", false, false, 1).ShouldBeNull();
        AccentPlan.StepKick("step_water", false, false, 2).ShouldBe(FxKind.Splash);
    }

    [Test]
    public void EveryCueExistsIsAudibleAndDoesNotClip()
    {
        SoundBank.Cues.Count.ShouldBeGreaterThanOrEqualTo(27);
        foreach (string name in SoundBank.Cues)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            short[] samples = SoundBank.Samples(name);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeGreaterThan(3000, name);
            peak.ShouldBeLessThan(29000, name);
            Rms(samples).ShouldBeGreaterThan(300, name);
            Math.Abs((int)samples[^1]).ShouldBeLessThan(200, name);
            SoundBank.IsLoop(name).ShouldBeFalse(name);
        }
    }

    [Test]
    public void CueDurationsAreSane()
    {
        foreach (string name in SoundBank.Cues)
        {
            Seconds(name).ShouldBeInRange(0.1f, 6.2f, name);
        }

        Seconds("siren").ShouldBeGreaterThanOrEqualTo(5f);
        Seconds("thunder").ShouldBeGreaterThanOrEqualTo(3f);
        Seconds("ping").ShouldBeLessThan(0.8f);
        Seconds("hostilegrunt").ShouldBeLessThan(0.6f);
    }

    [Test]
    public void CuesAreDistinctFromEachOther()
    {
        List<string> names = [.. SoundBank.Cues];
        for (int a = 0; a < names.Count; a++)
        {
            for (int b = a + 1; b < names.Count; b++)
            {
                short[] first = SoundBank.Samples(names[a]);
                short[] second = SoundBank.Samples(names[b]);
                bool same = first.Length == second.Length && first.AsSpan().SequenceEqual(second);
                same.ShouldBeFalse($"{names[a]} and {names[b]}");
            }
        }
    }

    [Test]
    public void SoundsAreTheSameEveryTimeTheyAreBuilt()
    {
        SoundBank.Samples("thunder").AsSpan().SequenceEqual(SoundBank.Samples("thunder")).ShouldBeTrue();
    }

    [Test]
    public void EveryBedLoopsSeamlesslyAndIsQuietEnoughToSitUnderTheEffects()
    {
        SoundBank.Beds.Count.ShouldBe(AmbiencePlan.LayerCount);
        foreach (string name in SoundBank.Beds)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.IsLoop(name).ShouldBeTrue(name);
            SoundBank.Get(name).LoopMode.ShouldBe(AudioStreamWav.LoopModeEnum.Forward, name);
            short[] samples = SoundBank.Samples(name);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeGreaterThan(5000, name);
            peak.ShouldBeLessThan(20000, name);
            Rms(samples).ShouldBeGreaterThan(400, name);
            Seconds(name).ShouldBeInRange(1.9f, 12.1f, name);

            double step = 0;
            for (int i = 1; i < samples.Length; i++)
            {
                step += Math.Abs(samples[i] - samples[i - 1]);
            }

            step /= samples.Length - 1;
            double seam = Math.Abs(samples[0] - samples[^1]);
            seam.ShouldBeLessThan((step * 6) + 50, name);
        }
    }

    [Test]
    public void BedsOpenAndCloseWithoutAJumpInLoudness()
    {
        foreach (string name in SoundBank.Beds)
        {
            short[] samples = SoundBank.Samples(name);
            int window = SoundBank.SampleRate / 10;
            double start = Rms(samples[..window]);
            double end = Rms(samples[^window..]);
            double whole = Rms(samples);
            (start / whole).ShouldBeInRange(0.15, 3.5, name);
            (end / whole).ShouldBeInRange(0.15, 3.5, name);
        }
    }

    [Test]
    public void TheSirenRisesAndFallsTwice()
    {
        short[] samples = SoundBank.Samples("siren");
        int window = SoundBank.SampleRate / 20;
        List<int> crossings = [];
        for (int start = 0; start + window < samples.Length; start += window)
        {
            int count = 0;
            for (int i = start + 1; i < start + window; i++)
            {
                count += (samples[i - 1] < 0) != (samples[i] < 0) ? 1 : 0;
            }

            crossings.Add(count);
        }

        int low = crossings.Skip(4).Take(crossings.Count - 8).Min();
        int high = crossings.Max();
        high.ShouldBeGreaterThan((int)(low * 1.6));
        int peaks = 0;
        for (int i = 1; i < crossings.Count - 1; i++)
        {
            peaks += crossings[i] > high * 0.93 && crossings[i] >= crossings[i - 1] && crossings[i] >= crossings[i + 1] ? 1 : 0;
        }

        peaks.ShouldBeGreaterThan(1);
    }

    [Test]
    public void ThunderRumblesLowAndTheHissIsHigh()
    {
        short[] thunder = SoundBank.Samples("thunder");
        short[] hiss = SoundBank.Samples("hiss");
        Share(thunder).ShouldBeGreaterThan(0.6);
        Share(hiss).ShouldBeLessThan(0.15);
    }

    private static double Share(short[] samples)
    {
        double total = 0;
        double low = 0;
        float state = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            state += 0.1f * (samples[i] - state);
            total += (double)samples[i] * samples[i];
            low += (double)state * state;
        }

        return low / total;
    }

    [Test]
    public void StreetsGetWindOrHumByDistrictAndRoomsAreMuffled()
    {
        float[] suburbs = Levels(Scene(ZoneKind.Street, district: District.Suburbs));
        suburbs[(int)AmbienceLayer.Wind].ShouldBeGreaterThan(0.4f);
        suburbs[(int)AmbienceLayer.Hum].ShouldBe(0f);
        float[] industrial = Levels(Scene(ZoneKind.Street, district: District.Industrial));
        industrial[(int)AmbienceLayer.Hum].ShouldBeGreaterThan(0.4f);
        float[] room = Levels(Scene(ZoneKind.Room, district: District.Industrial));
        room[(int)AmbienceLayer.Wind].ShouldBeLessThan(0.2f);
        room[(int)AmbienceLayer.Hum].ShouldBeLessThan(0.2f);
    }

    [Test]
    public void TunnelsPlayTheirOwnBedAndNothingElse()
    {
        (AccessType Access, AmbienceLayer Bed)[] tunnels = [(AccessType.Subway, AmbienceLayer.Subway), (AccessType.Sewer, AmbienceLayer.Sewer), (AccessType.LargeSewer, AmbienceLayer.Cistern), (AccessType.Catacomb, AmbienceLayer.Catacomb)];
        foreach ((AccessType access, AmbienceLayer bed) in tunnels)
        {
            float[] levels = Levels(Scene(ZoneKind.Tunnel, access, District.Downtown, storm: true));
            for (int i = 0; i < levels.Length; i++)
            {
                levels[i].ShouldBe(i == (int)bed ? 1f : 0f, $"{access} {(AmbienceLayer)i}");
            }
        }
    }

    [Test]
    public void ACrowdOfTheDeadMurmursOutdoorsInStepsAndNeverIndoors()
    {
        AmbiencePlan.CrowdLevel(0).ShouldBe(0f);
        AmbiencePlan.CrowdLevel(3).ShouldBe(0f);
        AmbiencePlan.CrowdLevel(8).ShouldBeLessThan(AmbiencePlan.CrowdLevel(16));
        AmbiencePlan.CrowdLevel(60).ShouldBe(1f);
        Levels(Scene(ZoneKind.Street) with { Crowd = 20 })[(int)AmbienceLayer.Murmur].ShouldBeGreaterThan(0.5f);
        Levels(Scene(ZoneKind.Street))[(int)AmbienceLayer.Murmur].ShouldBe(0f);
        Levels(Scene(ZoneKind.Room) with { Crowd = 20 })[(int)AmbienceLayer.Murmur].ShouldBe(0f);
        Levels(Scene(ZoneKind.Tunnel, AccessType.Subway) with { Crowd = 20 })[(int)AmbienceLayer.Murmur].ShouldBe(0f);
    }

    [Test]
    public void RainPlaysOutsideInAStormAndMutedInsideButNotInTunnels()
    {
        Levels(Scene(ZoneKind.Street, storm: true))[(int)AmbienceLayer.Rain].ShouldBe(1f);
        Levels(Scene(ZoneKind.Yard, storm: true))[(int)AmbienceLayer.Rain].ShouldBe(1f);
        Levels(Scene(ZoneKind.Room, storm: true))[(int)AmbienceLayer.Rain].ShouldBeInRange(0.1f, 0.5f);
        Levels(Scene(ZoneKind.Tunnel, AccessType.Subway, storm: true))[(int)AmbienceLayer.Rain].ShouldBe(0f);
        Levels(Scene(ZoneKind.Street))[(int)AmbienceLayer.Rain].ShouldBe(0f);
    }

    [Test]
    public void RidesPlayTheirLoopOnlyWhileMountedAndRattleOnlyWhenMoving()
    {
        Levels(Scene(ZoneKind.Street, ride: RideKind.Car, moving: true))[(int)AmbienceLayer.Engine].ShouldBe(1f);
        float idle = Levels(Scene(ZoneKind.Street, ride: RideKind.Car))[(int)AmbienceLayer.Engine];
        idle.ShouldBeInRange(0.1f, 0.6f);
        Levels(Scene(ZoneKind.Tunnel, AccessType.Subway, ride: RideKind.Handcar))[(int)AmbienceLayer.Handcar].ShouldBe(0f);
        Levels(Scene(ZoneKind.Tunnel, AccessType.Subway, ride: RideKind.Handcar, moving: true))[(int)AmbienceLayer.Handcar].ShouldBe(1f);
        Levels(Scene(ZoneKind.Tunnel, AccessType.LargeSewer, ride: RideKind.Boat, moving: true))[(int)AmbienceLayer.Boat].ShouldBe(1f);
        Levels(Scene(ZoneKind.Street, moving: true))[(int)AmbienceLayer.Engine].ShouldBe(0f);
    }

    [Test]
    public void AnUpgradedVehicleRunsHigherThanAPlainOne()
    {
        float[] levels = new float[AmbiencePlan.LayerCount];
        float[] plain = new float[AmbiencePlan.LayerCount];
        float[] upgraded = new float[AmbiencePlan.LayerCount];
        AmbiencePlan.Fill(Scene(ZoneKind.Street, ride: RideKind.Car, moving: true), levels, plain);
        AmbiencePlan.Fill(Scene(ZoneKind.Street, ride: RideKind.UpgradedCar, moving: true), levels, upgraded);
        upgraded[(int)AmbienceLayer.Engine].ShouldBeGreaterThan(plain[(int)AmbienceLayer.Engine]);
    }

    [Test]
    public void EveryLayerHasABedWithASaneGain()
    {
        for (int i = 0; i < AmbiencePlan.LayerCount; i++)
        {
            AmbienceLayer layer = (AmbienceLayer)i;
            SoundBank.Beds.ShouldContain(AmbiencePlan.Bed(layer));
            AmbiencePlan.Gain(layer).ShouldBeInRange(0.05f, 0.6f);
            AmbiencePlan.FadeSeconds(layer).ShouldBeInRange(0.3f, 5f);
        }
    }

    [Test]
    public void AChannelFadesInPlaysAndStopsOnceFadedOut()
    {
        AmbienceChannel channel = new(AmbienceLayer.Rain, TestScene);
        channel.Playing.ShouldBeFalse();
        channel.Update(0.5f, 0f, 1f, 0.6f);
        channel.Playing.ShouldBeFalse();
        channel.Update(0.5f, 1f, 1f, 0.6f);
        channel.Playing.ShouldBeTrue();
        channel.Level.ShouldBeInRange(0.1f, 0.3f);
        for (int i = 0; i < 20; i++)
        {
            channel.Update(0.5f, 1f, 1f, 0.6f);
        }

        channel.Level.ShouldBe(1f);
        for (int i = 0; i < 20; i++)
        {
            channel.Update(0.5f, 0f, 1f, 0.6f);
        }

        channel.Level.ShouldBe(0f);
        channel.Playing.ShouldBeFalse();
    }
}
