namespace Markwardt.ZombieSurvival;

public class MusicTests(Node testScene) : TestClass(testScene)
{
    private static MusicScene Calm(float hour = 12f, ZoneKind kind = ZoneKind.Street, District district = District.Suburbs)
        => new(0f, DirectorPhase.Quiet, RaidStage.Quiet, false, hour, district, kind, false, 1f, 0, false);

    private static float[] Wanted(MusicScene scene)
    {
        float[] levels = new float[MusicPlan.LayerCount];
        MusicPlan.Want(scene, levels);
        return levels;
    }

    private static float Level(float[] levels, MusicLayer layer)
        => levels[(int)layer];

    [Test]
    public void TensionRisesWithNumberAndNearnessAndSaturates()
    {
        MusicPlan.Tension([]).ShouldBe(0f);
        float far = MusicPlan.Tension([600f]);
        float near = MusicPlan.Tension([100f]);
        float two = MusicPlan.Tension([100f, 120f]);
        MusicPlan.Tension([900f]).ShouldBe(0f);
        far.ShouldBeLessThan(near);
        near.ShouldBeLessThan(two);
        MusicPlan.Tension(Enumerable.Repeat(100f, 60)).ShouldBeLessThanOrEqualTo(1f);
        MusicPlan.Tension(Enumerable.Repeat(100f, 60)).ShouldBeGreaterThan(0.95f);
    }

    [Test]
    public void AQuietDayWantsTheDroneAndPlucksOnly()
    {
        float[] levels = Wanted(Calm());
        Level(levels, MusicLayer.Drone).ShouldBeGreaterThan(0f);
        Level(levels, MusicLayer.Pluck).ShouldBeGreaterThan(0f);
        foreach (MusicLayer layer in new[] { MusicLayer.Pulse, MusicLayer.Heart, MusicLayer.Warm, MusicLayer.Dread, MusicLayer.Ending })
        {
            Level(levels, layer).ShouldBe(0f, layer.ToString());
        }
    }

    [Test]
    public void StateTable()
    {
        MusicScene hunted = Calm() with { Tension = 0.8f };
        Level(Wanted(hunted), MusicLayer.Pulse).ShouldBeGreaterThan(0.5f);
        Level(Wanted(hunted), MusicLayer.Pluck).ShouldBe(0f);

        MusicScene horde = Calm() with { Phase = DirectorPhase.Horde, Tension = 0.9f };
        Level(Wanted(horde), MusicLayer.Dread).ShouldBeGreaterThan(0.8f);
        Level(Wanted(Calm() with { Phase = DirectorPhase.Warning }), MusicLayer.Dread).ShouldBeInRange(0.1f, 0.6f);
        Level(Wanted(Calm() with { Raid = RaidStage.Raid }), MusicLayer.Dread).ShouldBeGreaterThan(0.8f);
        Level(Wanted(Calm() with { Raid = RaidStage.Warning }), MusicLayer.Dread).ShouldBeGreaterThan(0f);

        Level(Wanted(Calm() with { Health = 0.1f }), MusicLayer.Heart).ShouldBeGreaterThan(0.7f);
        Level(Wanted(Calm() with { Health = 0.6f }), MusicLayer.Heart).ShouldBe(0f);

        MusicScene baseNight = Calm(23f, ZoneKind.Room) with { AtBase = true };
        Level(Wanted(baseNight), MusicLayer.Warm).ShouldBeGreaterThan(0.7f);
        Level(Wanted(Calm(23f, ZoneKind.Room)), MusicLayer.Warm).ShouldBe(0f);
        Level(Wanted(baseNight with { Raid = RaidStage.Overrun }), MusicLayer.Warm).ShouldBe(0f);

        MusicScene hiding = Calm() with { Hiding = true, Tension = 0.6f };
        Level(Wanted(hiding), MusicLayer.Pluck).ShouldBe(0f);
        Level(Wanted(hiding), MusicLayer.Pulse).ShouldBeLessThan(Level(Wanted(hiding with { Hiding = false }), MusicLayer.Pulse));
        Level(Wanted(hiding), MusicLayer.Heart).ShouldBeGreaterThan(0f);

        float calmDrone = Level(Wanted(Calm()), MusicLayer.Drone);
        Level(Wanted(Calm() with { ThinOutStage = 2 }), MusicLayer.Drone).ShouldBeLessThan(calmDrone);

        float[] ending = Wanted(Calm() with { Ending = true, Tension = 1f });
        Level(ending, MusicLayer.Ending).ShouldBe(1f);
        Level(ending, MusicLayer.Pulse).ShouldBe(0f);
    }

    [Test]
    public void NightIsDeeperThanDay()
        => Level(Wanted(Calm(23f)), MusicLayer.Drone).ShouldBeGreaterThan(Level(Wanted(Calm(12f)), MusicLayer.Drone));

    [Test]
    public void NoMoreThanThreeLayersAreEverWantedOrAudible()
    {
        MusicScene everything = new(1f, DirectorPhase.Horde, RaidStage.Raid, true, 23f, District.Military, ZoneKind.Room, true, 0.1f, 1, false);
        float[] current = new float[MusicPlan.LayerCount];
        float[] targets = new float[MusicPlan.LayerCount];
        MusicPlan.Targets(everything, 10.0, 7, current, targets);
        targets.Count(t => t > 0f).ShouldBeLessThanOrEqualTo(MusicPlan.MostPlaying);
        targets[(int)MusicLayer.Dread].ShouldBeGreaterThan(0f);
        targets[(int)MusicLayer.Pulse].ShouldBeGreaterThan(0f);
    }

    [Test]
    public void ACrossfadeNeverHasMoreThanThreeAudibleAndNeverJumps()
    {
        MusicScene[] states =
        [
            Calm(),
            Calm() with { Tension = 0.8f },
            Calm() with { Phase = DirectorPhase.Horde, Tension = 1f, Health = 0.2f },
            Calm(23f, ZoneKind.Room) with { AtBase = true },
            Calm() with { Hiding = true, Tension = 0.5f },
            Calm() with { Ending = true },
            Calm(),
        ];
        float[] levels = new float[MusicPlan.LayerCount];
        float[] targets = new float[MusicPlan.LayerCount];
        float[] before = new float[MusicPlan.LayerCount];
        double clock = 0.0;
        float dt = 0.1f;
        foreach (MusicScene state in states)
        {
            for (int step = 0; step < 900; step++)
            {
                clock += dt;
                MusicPlan.Targets(state, clock, 3, levels, targets);
                Array.Copy(levels, before, levels.Length);
                for (int i = 0; i < levels.Length; i++)
                {
                    levels[i] = MusicPlan.Step((MusicLayer)i, levels[i], targets[i], dt);
                    Math.Abs(levels[i] - before[i]).ShouldBeLessThanOrEqualTo((dt / 3f) + 0.0001f, ((MusicLayer)i).ToString());
                    levels[i].ShouldBeInRange(0f, 1f);
                }

                levels.Count(l => l > 0.001f).ShouldBeLessThanOrEqualTo(MusicPlan.MostPlaying);
            }
        }
    }

    [Test]
    public void EveryFadeTakesThreeToSixSeconds()
    {
        foreach (MusicLayer layer in Enum.GetValues<MusicLayer>())
        {
            MusicPlan.FadeSeconds(layer, true).ShouldBeInRange(3f, 6f);
            MusicPlan.FadeSeconds(layer, false).ShouldBeInRange(3f, 6f);
            MusicPlan.Gain(layer).ShouldBeLessThanOrEqualTo(0.6f);
        }
    }

    [Test]
    public void TheScoreRestsInLongSilences()
    {
        double silent = 0;
        double sounding = 0;
        double longest = 0;
        double run = 0;
        for (double t = 0; t < 600; t += 1)
        {
            if (MusicPlan.Rest(MusicLayer.Pluck, t, 5) > 0f)
            {
                sounding++;
                run = 0;
            }
            else
            {
                silent++;
                run++;
                longest = Math.Max(longest, run);
            }

            MusicPlan.Rest(MusicLayer.Pulse, t, 5).ShouldBe(1f);
            MusicPlan.Rest(MusicLayer.Heart, t, 5).ShouldBe(1f);
            MusicPlan.Rest(MusicLayer.Dread, t, 5).ShouldBe(1f);
        }

        silent.ShouldBeGreaterThan(sounding);
        longest.ShouldBeGreaterThanOrEqualTo(60);
    }

    [Test]
    public void EveryDistrictHasItsOwnKey()
    {
        Enum.GetValues<District>().Select(MusicPlan.Key).Distinct().Count().ShouldBe(Enum.GetValues<District>().Length);
    }

    [Test]
    public void EveryLoopIsShortSeamlessQuietAndRepeats()
    {
        foreach (MusicLayer layer in Enum.GetValues<MusicLayer>())
        {
            MusicBank.Seconds(layer).ShouldBeInRange(8f, 24f);
            float[] data = MusicBank.Render(layer, District.Medical, 11);
            data.Length.ShouldBe((int)(MusicBank.Seconds(layer) * 22050));
            float peak = data.Max(Math.Abs);
            peak.ShouldBeInRange(0.3f, 0.81f, layer.ToString());
            float jump = Math.Abs(data[0] - data[^1]);
            float step = 0f;
            for (int i = 1; i < 4000; i++)
            {
                step = Math.Max(step, Math.Abs(data[i] - data[i - 1]));
            }

            jump.ShouldBeLessThanOrEqualTo(Math.Max(step * 3f, 0.02f), layer.ToString());
            MusicBank.Render(layer, District.Medical, 11).ShouldBe(data);
        }
    }

    [Test]
    public void ThemedLoopsDifferByDistrictAndSeedAndTheOthersDoNot()
    {
        MusicBank.Render(MusicLayer.Drone, District.Suburbs, 1).ShouldNotBe(MusicBank.Render(MusicLayer.Drone, District.Industrial, 1));
        MusicBank.Render(MusicLayer.Pluck, District.Suburbs, 1).ShouldNotBe(MusicBank.Render(MusicLayer.Pluck, District.Suburbs, 2));
        MusicBank.Themed(MusicLayer.Heart).ShouldBeFalse();
        MusicBank.Themed(MusicLayer.Pluck).ShouldBeTrue();
    }

    [Test]
    public void PlucksLeaveLongSilences()
    {
        float[] data = MusicBank.Render(MusicLayer.Pluck, District.Downtown, 3);
        float peak = data.Max(Math.Abs);
        int window = 22050;
        int quiet = 0;
        for (int start = 0; start + window <= data.Length; start += window / 2)
        {
            float most = 0f;
            for (int i = start; i < start + window; i++)
            {
                most = Math.Max(most, Math.Abs(data[i]));
            }

            if (most < peak * 0.06f)
            {
                quiet++;
            }
        }

        quiet.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Test]
    public void TheDirectorMovesLevelsButPlaysNothingInAutomatedRuns()
    {
        AudioBuses.Silenced.ShouldBeTrue();
        MusicDirector director = new(TestScene);
        MusicScene scene = Calm();
        float most = 0f;
        for (int i = 0; i < 400; i++)
        {
            director.Update(0.1f, scene, 5);
            most = Math.Max(most, director.Levels.Max());
            director.Audible.ShouldBeLessThanOrEqualTo(MusicPlan.MostPlaying);
        }

        director.Playing.ShouldBe(0);
        most.ShouldBeGreaterThan(0.1f);
        TestScene.GetChildren().OfType<AudioStreamPlayer>().Any(p => p.Bus == AudioBuses.Music).ShouldBeFalse();
    }

    [Test]
    public void TheScoreVolumeIsAnAppendedSettingWithItsOwnBus()
    {
        new GameSettings().ScoreVolume.ShouldBe(0.5f);
        GameSettings old = JsonSerializer.Deserialize<GameSettings>("{\"MasterVolume\":0.5,\"MusicVolume\":0.2}")!;
        old.ScoreVolume.ShouldBe(0.5f);
        old.MusicVolume.ShouldBe(0.2f);
        GameSettings loaded = JsonSerializer.Deserialize<GameSettings>(JsonSerializer.Serialize(new GameSettings { ScoreVolume = 0.3f }))!;
        loaded.ScoreVolume.ShouldBe(0.3f);
        AudioBuses.Music.ShouldNotBe(AudioBuses.Effects);
    }
}
