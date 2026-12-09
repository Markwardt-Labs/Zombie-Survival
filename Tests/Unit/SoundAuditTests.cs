namespace Markwardt.ZombieSurvival;

public class SoundAuditTests(Node testScene) : TestClass(testScene)
{
    private static readonly System.Text.RegularExpressions.Regex playCall = new("""\b(?:PlaySound|BroadcastSound|PlayCue|BroadcastCue|CueTo|EmitSound|PlayMenuSound|Sound)\(\s*"([a-z][a-z_0-9]*)"[,)]""");

    private static string? sources;

    /// <summary>Every source file apart from the bank itself and the table, as one text: a sound counts as used when its name is written somewhere in it.</summary>
    private static string Sources()
    {
        if (sources == null)
        {
            string root = ProjectSettings.GlobalizePath("res://Source");
            sources = string.Join('\n', Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Where(f => !Path.GetFileName(f).StartsWith("SoundBank", StringComparison.Ordinal) && Path.GetFileName(f) != "SoundTable.cs").Select(File.ReadAllText));
        }

        return sources;
    }

    private static bool Written(string name)
        => Sources().Contains($"\"{name}\"", StringComparison.Ordinal);

    [Test]
    public void EverySoundTheCodePlaysByNameExistsInTheBank()
    {
        List<string> missing = [];
        foreach (System.Text.RegularExpressions.Match match in playCall.Matches(Sources()))
        {
            string name = match.Groups[1].Value;
            if (!SoundBank.Has(name))
            {
                missing.Add(name);
            }
        }

        missing.Distinct().ShouldBeEmpty();
    }

    [Test]
    public void EverySoundOfTheBankIsNamedSomewhereInTheGame()
    {
        List<string> unused = [.. SoundBank.AllNames.Where(n => !Written(n))];
        unused.ShouldBeEmpty();
    }

    [Test]
    public void EverySoundTheBankListsIsMadeAndNoneFallsBackToTheBeep()
    {
        byte[] beep = SoundBank.Synthesize("no_such_sound");
        foreach (string name in SoundBank.AllNames)
        {
            byte[] data = SoundBank.Synthesize(name);
            data.Length.ShouldBeGreaterThan(0, name);
            data.SequenceEqual(beep).ShouldBeFalse(name);
        }
    }

    [Test]
    public void EveryRowOfTheSoundTablePlaysARealSoundOrSaysWhyItIsQuiet()
    {
        SoundTable.Rows.Count.ShouldBeGreaterThan(80);
        foreach (SoundRow row in SoundTable.Rows)
        {
            row.Mechanic.ShouldNotBeEmpty();
            row.Trigger.ShouldNotBeEmpty();
            if (row.Sound == null)
            {
                row.Quiet.ShouldNotBeEmpty(row.Mechanic);
            }
            else
            {
                SoundBank.Has(row.Sound).ShouldBeTrue($"{row.Mechanic}: {row.Sound}");
                Written(row.Sound).ShouldBeTrue($"{row.Mechanic}: {row.Sound} is never played");
            }
        }

        SoundTable.Rows.Select(r => (r.Mechanic, r.Trigger)).Distinct().Count().ShouldBe(SoundTable.Rows.Count);
    }

    [Test]
    public void TheNewSoundsAreShortAndNotHarsh()
    {
        foreach (string name in SoundBank.Polish)
        {
            short[] samples = SoundBank.Samples(name);
            samples.Length.ShouldBeLessThan(SoundBank.SampleRate * 3);
            samples.Max(s => Math.Abs((int)s)).ShouldBeLessThan(16000, name);
            samples.Max(s => Math.Abs((int)s)).ShouldBeGreaterThan(2000, name);
        }
    }

    [Test]
    public void TheInteriorSoundsAreShortAndNotHarsh()
    {
        foreach (string name in SoundBank.Interiors)
        {
            short[] samples = SoundBank.Samples(name);
            samples.Length.ShouldBeLessThan(SoundBank.SampleRate * 3);
            samples.Max(s => Math.Abs((int)s)).ShouldBeLessThan(21000, name);
            samples.Max(s => Math.Abs((int)s)).ShouldBeGreaterThan(2000, name);
        }
    }

    [Test]
    public void SwingsContainersPickupsDoorsAndVoicesFollowWhatIsThere()
    {
        SoundPicks.Swing(WeaponStyle.None).ShouldBe("swing_fist");
        SoundPicks.Swing(WeaponStyle.Knife).ShouldBe("swing_blade");
        SoundPicks.Swing(WeaponStyle.FireAxe).ShouldBe("swing_heavy");
        SoundPicks.Swing(WeaponStyle.Pipe).ShouldBe("swing_long");
        SoundPicks.Swing(WeaponStyle.Bat).ShouldBe("swing");
        SoundPicks.Open(ContainerKind.Drawers).ShouldBe("open_wood");
        SoundPicks.Open(ContainerKind.Locker).ShouldBe("open_metal");
        SoundPicks.Open(ContainerKind.Luggage).ShouldBe("open_cloth");
        SoundPicks.PickupOf([("beans", ItemKind.Food), ("pistolammo", ItemKind.Material), ("scrap", ItemKind.Material)]).ShouldBe("pickup_ammo");
        SoundPicks.PickupOf([]).ShouldBe("pickup");
        SoundPicks.FrontDoor(DoorStyle.Steel).ShouldBe("door_metal");
        SoundPicks.Doorway(RoomType.Hall, RoomType.Cell).ShouldBe("door_metal");
        SoundPicks.Doorway(RoomType.Living, RoomType.Bedroom).ShouldBe("door");
        SoundPicks.Voice(ZombieKind.Brute).ShouldBe("groan_deep");
        SoundPicks.Voice(ZombieKind.Walker).ShouldBe("groan");
        SoundPicks.Gunshot(District.Downtown).ShouldBe("gunshot_echo");

        List<string> picked = [.. Enum.GetValues<WeaponStyle>().Select(SoundPicks.Swing)];
        picked.AddRange(Enum.GetValues<ContainerKind>().Select(SoundPicks.Open));
        picked.AddRange(Enum.GetValues<ItemKind>().Select(k => SoundPicks.Pickup("scrap", k)));
        picked.AddRange(Enum.GetValues<DoorStyle>().Select(SoundPicks.FrontDoor));
        picked.AddRange(Enum.GetValues<ZombieKind>().Select(SoundPicks.Voice));
        picked.AddRange(Enum.GetValues<District>().Select(SoundPicks.Gunshot));
        picked.Where(n => !SoundBank.Has(n)).ShouldBeEmpty();
    }

    [Test]
    public void OnlyRoomsAndTunnelsEcho()
    {
        SoundPicks.Echo(ZoneKind.Street, RoomType.Living, 90000f).Wet.ShouldBe(0f);
        SoundPicks.Echo(ZoneKind.Tunnel, RoomType.Living, 0f).Wet.ShouldBeGreaterThan(0.1f);
        SoundPicks.Echo(ZoneKind.Room, RoomType.Sanctuary, 60000f).Wet.ShouldBeGreaterThan(SoundPicks.Echo(ZoneKind.Room, RoomType.Bedroom, 60000f).Wet);
        SoundPicks.Echo(ZoneKind.Room, RoomType.Storage, 120000f).RoomSize.ShouldBeGreaterThan(SoundPicks.Echo(ZoneKind.Room, RoomType.Storage, 30000f).RoomSize);
    }

    [Test]
    public void AMeleeBlowSoundsLikeWhatIsInTheHand()
    {
        HitSoundRules.Hit(WeaponStyle.None).ShouldBe("thud");
        HitSoundRules.Hit(WeaponStyle.Knife).ShouldBe("slice");
        HitSoundRules.Hit(WeaponStyle.Cleaver).ShouldBe("slice");
        HitSoundRules.Hit(WeaponStyle.Pipe).ShouldBe("clank");
        HitSoundRules.Hit(WeaponStyle.FryingPan).ShouldBe("clank");
        HitSoundRules.Hit(WeaponStyle.Bat).ShouldBe("hit");
        foreach (WeaponStyle style in Enum.GetValues<WeaponStyle>())
        {
            SoundBank.Has(HitSoundRules.Hit(style)).ShouldBeTrue();
            HitSoundRules.Volume(style).ShouldBeInRange(0.3f, 1f);
        }
    }

    [Test]
    public void TheWeatherChangesTheGroundUnderAStep()
    {
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Midtown, null, WorldEventKind.ColdSnap).ShouldBe("step_snow");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Midtown, null, WorldEventKind.Storm).ShouldBe("step_wet");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Industrial, null, WorldEventKind.Hail).ShouldBe("step_wet");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Suburbs, null, WorldEventKind.Storm).ShouldBe("step_grass");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Midtown, null).ShouldBe("step_concrete");
        AccentPlan.Step(ZoneKind.Room, AccessType.Street, District.Midtown, RoomType.Kitchen, WorldEventKind.ColdSnap).ShouldBe("step_tile");
        AccentPlan.StepDust(true, AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Midtown, null, WorldEventKind.Storm), true).ShouldBeFalse();
    }

    [Test]
    public void EachWeatherHasItsOwnAccentAndNoneIsMadeIndoorsButHail()
    {
        AccentPlan.WeatherAccent(WorldEventKind.Hail, ZoneKind.Street, District.Midtown, 12f, 0.1f).ShouldBe("hailpatter");
        AccentPlan.WeatherAccent(WorldEventKind.Hail, ZoneKind.Room, District.Midtown, 12f, 0.1f).ShouldBe("hailpatter");
        AccentPlan.WeatherAccent(WorldEventKind.Heatwave, ZoneKind.Street, District.Midtown, 12f, 0.1f).ShouldBe("cicadas");
        AccentPlan.WeatherAccent(WorldEventKind.Heatwave, ZoneKind.Street, District.Midtown, 23f, 0.1f).ShouldBe("crickets");
        AccentPlan.WeatherAccent(WorldEventKind.ColdSnap, ZoneKind.Yard, District.Midtown, 12f, 0.1f).ShouldBe("icecreak");
        AccentPlan.WeatherAccent(WorldEventKind.DustStorm, ZoneKind.Street, District.Midtown, 12f, 0.1f).ShouldBe("dustwhisper");
        AccentPlan.WeatherAccent(WorldEventKind.Fog, ZoneKind.Street, District.Waterfront, 12f, 0.1f).ShouldBe("foghorn");
        AccentPlan.WeatherAccent(WorldEventKind.Fog, ZoneKind.Room, District.Waterfront, 12f, 0.1f).ShouldBeNull();
        AccentPlan.WeatherAccent(WorldEventKind.Windstorm, ZoneKind.Tunnel, District.Midtown, 12f, 0.1f).ShouldBeNull();
        AccentPlan.WeatherAccent(WorldEventKind.None, ZoneKind.Street, District.Midtown, 12f, 0.1f).ShouldBeNull();
        AccentPlan.WeatherAccent(WorldEventKind.Hail, ZoneKind.Street, District.Midtown, 12f, 0.9f).ShouldBeNull();
        foreach (WorldEventKind weather in Enum.GetValues<WorldEventKind>())
        {
            foreach (float roll in new[] { 0f, 0.2f, 0.4f, 0.54f })
            {
                string? accent = AccentPlan.WeatherAccent(weather, ZoneKind.Street, District.Waterfront, 12f, roll);
                if (accent != null)
                {
                    SoundBank.Has(accent).ShouldBeTrue(accent);
                }
            }
        }
    }

    [Test]
    public void TheWeatherShapesTheWindAndRainLoopsOutdoorsOnly()
    {
        float[] clear = new float[AmbiencePlan.LayerCount];
        float[] clearPitch = new float[AmbiencePlan.LayerCount];
        float[] windy = new float[AmbiencePlan.LayerCount];
        float[] windyPitch = new float[AmbiencePlan.LayerCount];
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Downtown, false, RideKind.None, false), clear, clearPitch);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Downtown, false, RideKind.None, false, WorldEventKind.Windstorm), windy, windyPitch);
        windy[(int)AmbienceLayer.Wind].ShouldBeGreaterThan(clear[(int)AmbienceLayer.Wind]);
        windyPitch[(int)AmbienceLayer.Wind].ShouldBeGreaterThan(clearPitch[(int)AmbienceLayer.Wind]);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Downtown, false, RideKind.None, false, WorldEventKind.Fog), windy, windyPitch);
        windy[(int)AmbienceLayer.Hum].ShouldBeLessThan(clear[(int)AmbienceLayer.Hum]);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Room, AccessType.Street, District.Downtown, false, RideKind.None, false, WorldEventKind.Windstorm), windy, windyPitch);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Room, AccessType.Street, District.Downtown, false, RideKind.None, false), clear, clearPitch);
        windy.ShouldBe(clear);
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Downtown, true, RideKind.None, false, WorldEventKind.Hail), windy, windyPitch);
        windyPitch[(int)AmbienceLayer.Rain].ShouldBeGreaterThan(1f);
        foreach (WorldEventKind weather in Enum.GetValues<WorldEventKind>())
        {
            AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Street, AccessType.Street, District.Downtown, false, RideKind.None, false, weather), windy, windyPitch);
            windy.ShouldAllBe(l => l >= 0f && l <= 1f);
        }
    }

    [Test]
    public void TheMoonWalksThroughItsPhasesOverAMonthOfDays()
    {
        HashSet<int> seen = [];
        for (int day = 1; day <= 30; day++)
        {
            seen.Add(GroundSky.MoonPhaseOfDay(day));
            GroundSky.MoonPhaseOfDay(day + 30).ShouldBe(GroundSky.MoonPhaseOfDay(day));
        }

        seen.Count.ShouldBe(8);
        GroundSky.MoonPhaseOfDay(1).ShouldBe(2);
        GroundSky.MoonPhaseOfDay(-5).ShouldBeInRange(0, 7);
        Enumerable.Range(0, 8).Select(i => GroundSky.MoonImage(i)).All(image => image.GetWidth() == GroundSky.MoonSize).ShouldBeTrue();
    }
}
