namespace Markwardt.ZombieSurvival;

/// <summary>The visual leftovers of round six: weather sprites and rain styles, district dawn and dusk skies, street lamp kinds, night window lights, small street animals, new wall and floor treatments and the hunched and small zombie builds all exist, repeat for a seed, differ and stay inside their limits.</summary>
public class LeftoverArtTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly WorldEventKind[] airs = [WorldEventKind.Windstorm, WorldEventKind.DustStorm, WorldEventKind.SmokePall, WorldEventKind.ColdSnap, WorldEventKind.Heatwave, WorldEventKind.Fog];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryAirHasBoundedSeededSpritesThatStayInsideTheFieldAndPaint()
    {
        foreach (WorldEventKind kind in airs)
        {
            IReadOnlyList<ParticleSpec> plan = WeatherParticles.Of(kind);
            plan.Count.ShouldBeInRange(6, 50, kind.ToString());
            WeatherParticles.Of(kind).ShouldBe(plan);
            foreach (ParticleSpec spec in plan)
            {
                for (float t = 0f; t < 120f; t += 7.3f)
                {
                    Vector2 at = WeatherParticles.PositionAt(spec, t, Vector2.Zero);
                    at.X.ShouldBeInRange(-250f, 900f, kind.ToString());
                    at.Y.ShouldBeInRange(-65f, 425f, kind.ToString());
                }

                spec.Rate.ShouldBeLessThan(3.4f, "a sway under about half a turn a second");
            }

            foreach (string key in WeatherArt.KeysOf(kind))
            {
                WeatherArt.ImageOf(key).GetWidth().ShouldBeGreaterThan(1, key);
            }
        }

        WeatherParticles.Of(WorldEventKind.Windstorm).Select(s => s.Sprite).Distinct().Count().ShouldBe(2);
        WeatherParticles.Of(WorldEventKind.Storm).Count.ShouldBe(0);
        foreach (string key in WeatherArt.KeysOf(WorldEventKind.Thunderstorm).Concat(WeatherArt.KeysOf(WorldEventKind.Hail)))
        {
            WeatherArt.ImageOf(key).GetWidth().ShouldBeGreaterThan(1, key);
        }
    }

    private static float Period(ParticleSpec spec, bool horizontal)
        => spec.Sprite == WeatherSprite.Bank ? (horizontal ? 1120f : 480f) : (horizontal ? WeatherParticles.Field.X : WeatherParticles.Field.Y);

    // The signed distance between two places on a repeating axis, from minus half the period to half.
    private static float Gap(float a, float b, float period)
        => ((((a - b) % period) + (period * 1.5f)) % period) - (period / 2f);

    [Test]
    public void WorldSpritesShiftOppositeToTheCameraAndStayInsideTheirField()
    {
        float[] steps = [1f, 37f, 120f, 333f, -200f, 719f, 1121f];
        foreach (WorldEventKind kind in airs)
        {
            foreach (ParticleSpec spec in WeatherParticles.Of(kind))
            {
                foreach (float t in new[] { 0f, 3.7f, 41.3f })
                {
                    Vector2 view = new(412f, 20f);
                    Vector2 at = WeatherParticles.PositionAt(spec, t, view);
                    foreach (float dx in steps)
                    {
                        Vector2 moved = WeatherParticles.PositionAt(spec, t, view + new Vector2(dx, 0f));
                        Gap(moved.X, at.X - dx, Period(spec, true)).ShouldBe(0f, 0.01f, $"{kind} x by {dx}");
                        moved.Y.ShouldBe(at.Y, 0.01f, $"{kind} y unchanged by {dx}");
                        float dy = dx / 3f;
                        Vector2 lifted = WeatherParticles.PositionAt(spec, t, view + new Vector2(0f, dy));
                        Gap(lifted.Y, at.Y - dy, Period(spec, false)).ShouldBe(0f, 0.01f, $"{kind} y by {dy}");
                        lifted.X.ShouldBe(at.X, 0.01f, $"{kind} x unchanged by {dy}");
                    }

                    // Without a wrap in between, a walk is an exact shift.
                    Vector2 near = WeatherParticles.PositionAt(spec, t, view + new Vector2(1f, 0f));
                    if (at.X - 1f >= (spec.Sprite == WeatherSprite.Bank ? -240f : -40f))
                    {
                        near.X.ShouldBe(at.X - 1f, 0.01f, kind.ToString());
                    }
                }
            }
        }
    }

    [Test]
    public void WorldSpritesKeepTheirDensityAcrossTheZoneAndTheWrapSeams()
    {
        foreach (WorldEventKind kind in airs.Where(k => k != WorldEventKind.Fog))
        {
            IReadOnlyList<ParticleSpec> plan = WeatherParticles.Of(kind);
            foreach (float t in new[] { 0f, 17.3f, 90f })
            {
                List<int> counts = [];
                int last = -1;
                for (float x = -1500f; x < 3500f; x += 1f)
                {
                    int shown = plan.Count(s => InPicture(WeatherParticles.PositionAt(s, t, new Vector2(x, 0f))));
                    if (last >= 0)
                    {
                        Math.Abs(shown - last).ShouldBeLessThanOrEqualTo(2, $"{kind} no pop at {x}");
                    }

                    last = shown;
                    counts.Add(shown);
                }

                double mean = counts.Average();
                mean.ShouldBeGreaterThan(plan.Count * 0.3, kind.ToString());
                counts.Min().ShouldBeGreaterThanOrEqualTo((int)(mean * 0.5) - 1, kind.ToString());
                counts.Max().ShouldBeLessThanOrEqualTo((int)(mean * 1.5) + 1, kind.ToString());
                // One whole repeat further along looks exactly the same.
                int here = plan.Count(s => InPicture(WeatherParticles.PositionAt(s, t, new Vector2(100f, 0f))));
                plan.Count(s => InPicture(WeatherParticles.PositionAt(s, t, new Vector2(100f + (WeatherParticles.Field.X * 3f), 0f)))).ShouldBe(here, kind.ToString());
            }
        }
    }

    private static bool InPicture(Vector2 at)
        => at.X is >= 0f and < 640f && at.Y is >= 0f and < 360f;

    [Test]
    public void FogBanksAreWorldBanksThatTheCameraPasses()
    {
        foreach (ParticleSpec bank in WeatherParticles.Of(WorldEventKind.Fog))
        {
            Vector2 at = WeatherParticles.PositionAt(bank, 12f, Vector2.Zero);
            Vector2 walked = WeatherParticles.PositionAt(bank, 12f, new Vector2(150f, 0f));
            Gap(walked.X, at.X - 150f, 1120f).ShouldBe(0f, 0.01f);
            walked.Y.ShouldBe(at.Y, 0.01f);
            at.Y.ShouldBeInRange(100f, 330f, "banks sit low over the street");
        }
    }

    [Test]
    public void TheDustDevilStandsInTheWorldAndWrapsOffScreenAsOneColumn()
    {
        for (float t = 0f; t < 80f; t += 0.9f)
        {
            Vector2 foot = DustDevil.Foot(t, new Vector2(300f, 0f));
            foreach (float dx in new[] { 1f, 90f, 250f, -400f })
            {
                Vector2 walked = DustDevil.Foot(t, new Vector2(300f + dx, 0f));
                Gap(walked.X, foot.X - dx, DustDevil.Span).ShouldBe(0f, 0.01f);
                walked.Y.ShouldBe(foot.Y, 0.01f);
                for (int i = 0; i < DustDevil.Grains; i += 7)
                {
                    Vector2 grain = DustDevil.Grain(i, t, new Vector2(300f + dx, 0f));
                    Math.Abs(grain.X - walked.X).ShouldBeLessThan(40f);
                }
            }

            foot.X.ShouldBeInRange(-60f, 740f);
        }
    }

    [Test]
    public void RainDropsAndSplashesStayInTheWorldWhileTheCameraWalks()
    {
        RainFall fall = default;
        RainStyle style = RainStyle.For(WorldEventKind.Thunderstorm, 0.5f);
        fall = fall.Advance(style, 3.3f);
        foreach (float dx in new[] { 1f, 60f, 120f, 699f, -350f })
        {
            for (int i = 0; i < RainStyle.MostDrops; i += 5)
            {
                Vector2 at = RainField.PositionAt(i, fall, new Vector2(80f, 0f));
                at.X.ShouldBeInRange(-30f, 670f);
                at.Y.ShouldBeInRange(-30f, 370f);
                Vector2 walked = RainField.PositionAt(i, fall, new Vector2(80f + dx, 0f));
                Gap(walked.X, at.X - dx, RainField.Field.X).ShouldBe(0f, 0.01f);
                walked.Y.ShouldBe(at.Y, 0.01f);
            }

            for (int spot = 0; spot < 34; spot++)
            {
                Vector2 at = RainField.SplashAt(spot, 3, new Vector2(80f, 0f));
                Vector2 walked = RainField.SplashAt(spot, 3, new Vector2(80f + dx, 0f));
                Gap(walked.X, at.X - dx, RainField.SplashSpan).ShouldBe(0f, 1.01f);
                walked.Y.ShouldBe(at.Y, 0.01f);
                at.Y.ShouldBeInRange(190f, 360f, "splashes stay on the ground of the street");
            }
        }
    }

    [Test]
    public void RainFallsContinuouslyAsTheStormSwellsAndKeepsItsDensityAcrossSeams()
    {
        RainFall fall = default;
        Vector2[] last = new Vector2[RainStyle.MostDrops];
        float dt = 1f / 60f;
        for (float t = 0f; t < 140f; t += dt)
        {
            fall = fall.Advance(RainStyle.For(WorldEventKind.Storm, RainStyle.Swell(t)), dt);
            for (int i = 0; i < RainStyle.MostDrops; i += 9)
            {
                Vector2 at = RainField.PositionAt(i, fall, new Vector2(40f, 0f));
                if (t > 0f)
                {
                    Math.Abs(Gap(at.Y, last[i].Y, RainField.Field.Y)).ShouldBeLessThan(12f, "a drop never jumps");
                    Math.Abs(Gap(at.X, last[i].X, RainField.Field.X)).ShouldBeLessThan(6f);
                }

                last[i] = at;
            }
        }

        List<int> counts = [];
        for (float x = -800f; x < 2400f; x += 3f)
        {
            counts.Add(Enumerable.Range(0, RainStyle.MostDrops).Count(i => InPicture(RainField.PositionAt(i, fall, new Vector2(x, 0f)))));
        }

        double mean = counts.Average();
        mean.ShouldBeGreaterThan(RainStyle.MostDrops * 0.7);
        counts.Min().ShouldBeGreaterThan((int)(mean * 0.85));
        counts.Max().ShouldBeLessThan((int)(mean * 1.15));
    }

    [Test]
    public void TheWeatherViewIsTheCameraAsDrawnShakeIncluded()
    {
        CameraRules.TopLeft(new Vector2(320f, 180f), Vector2.Zero).ShouldBe(Vector2.Zero);
        CameraRules.TopLeft(new Vector2(1000f, 500f), new Vector2(-3f, 2f)).ShouldBe(new Vector2(677f, 322f));
    }

    [Test]
    public void FogBanksEnterAndLeaveWhollyOffScreen()
    {
        foreach (ParticleSpec bank in WeatherParticles.Of(WorldEventKind.Fog))
        {
            float width = 190f + ((bank.Variant + 1) * 60f);
            for (float t = 0f; t < 600f; t += 0.5f)
            {
                float x = WeatherParticles.PositionAt(bank, t, Vector2.Zero).X;
                float next = WeatherParticles.PositionAt(bank, t + 0.5f, Vector2.Zero).X;
                if (next < x - 100f)
                {
                    (x - (width / 2f)).ShouldBeGreaterThanOrEqualTo(640f - 4f, "a bank only jumps once it has left the right edge");
                    (next + (width / 2f)).ShouldBeLessThanOrEqualTo(4f, "and comes back from beyond the left edge");
                }
            }
        }
    }

    [Test]
    public void RainStylesGrowFromDrizzleToDownpourAndHailFallsAsPellets()
    {
        RainStyle drizzle = RainStyle.For(WorldEventKind.Storm, 0f);
        RainStyle steady = RainStyle.For(WorldEventKind.Storm, 1f);
        RainStyle downpour = RainStyle.For(WorldEventKind.Thunderstorm, 0.5f);
        drizzle.Count.ShouldBeLessThan(steady.Count);
        steady.Count.ShouldBeLessThan(downpour.Count);
        downpour.Count.ShouldBeLessThanOrEqualTo(RainStyle.MostDrops);
        drizzle.MinSpeed.ShouldBeLessThan(downpour.MinSpeed);
        downpour.Slant.ShouldBeGreaterThan(drizzle.Slant);
        downpour.Length.ShouldBeGreaterThan(drizzle.Length);
        downpour.Splash.ShouldBe(1f);
        RainStyle.For(WorldEventKind.Hail, 0.5f).Pellets.ShouldBeTrue();
        RainStyle.For(WorldEventKind.Storm, 0.5f).Pellets.ShouldBeFalse();
        float last = RainStyle.Swell(0f);
        for (float t = 0.1f; t < 140f; t += 0.1f)
        {
            float now = RainStyle.Swell(t);
            now.ShouldBeInRange(0f, 1f);
            Math.Abs(now - last).ShouldBeLessThan(0.025f, "the storm swells slowly");
            last = now;
        }
    }

    [Test]
    public void DustDevilsFadeInAndOutAndTheirGrainsStayNearTheColumn()
    {
        DustDevil.Strength(0f).ShouldBe(0f, 0.001f);
        DustDevil.Strength(DustDevil.Life).ShouldBe(0f, 0.001f);
        DustDevil.Strength(DustDevil.Life / 2f).ShouldBe(1f, 0.001f);
        DustDevil.Strength(DustDevil.Life + 2f).ShouldBe(0f);
        for (float t = 0f; t < 100f; t += 0.37f)
        {
            Vector2 foot = DustDevil.Foot(t, Vector2.Zero);
            for (int i = 0; i < DustDevil.Grains; i++)
            {
                Vector2 grain = DustDevil.Grain(i, t, Vector2.Zero);
                Math.Abs(grain.X - foot.X).ShouldBeLessThan(40f);
                (foot.Y - grain.Y).ShouldBeInRange(-12f, 90f);
            }
        }
    }

    [Test]
    public void DawnAndDuskSkiesDifferByDistrictAreSmoothAndTheOtherHoursAreShared()
    {
        foreach (SkyPhase phase in new[] { SkyPhase.Dawn, SkyPhase.Dusk })
        {
            HashSet<string> looks = [];
            foreach (District district in Enum.GetValues<District>())
            {
                SkyStyle style = SkyStyle.For(phase, district);
                style.Smooth.ShouldBeTrue();
                looks.Add(string.Join(",", style.Bands.Select(b => b.ToHtml())));
                for (int i = 1; i < style.Bands.Length; i++)
                {
                    Color a = style.Bands[i - 1];
                    Color b = style.Bands[i];
                    (Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B)).ShouldBeLessThan(0.5f, $"{district} {phase} band {i}");
                }

                GroundSky.DistrictBackdrop(1, phase, district).Length.ShouldBe(1);
            }

            looks.Count.ShouldBeGreaterThanOrEqualTo(7, phase.ToString());
        }

        foreach (SkyPhase phase in new[] { SkyPhase.Night, SkyPhase.Day })
        {
            GroundSky.DistrictBackdrop(1, phase, District.Industrial).Length.ShouldBe(0);
            SkyStyle.For(phase, District.Waterfront).Bands.ShouldBe(SkyStyle.For(phase).Bands);
        }
    }

    [Test]
    public void SmoothSkyGradientsHaveNoStepsBiggerThanASmallFraction()
    {
        Color[] bands = SkyStyle.For(SkyPhase.Dusk, District.Downtown).Bands;
        int[] ends = [20, 42, 64, 84, 102, 118, 132, 144, 156, 200];
        Color last = GroundSky.SmoothBand(bands, ends, 0);
        for (int y = 1; y < 200; y++)
        {
            Color now = GroundSky.SmoothBand(bands, ends, y);
            (Math.Abs(now.R - last.R) + Math.Abs(now.G - last.G) + Math.Abs(now.B - last.B)).ShouldBeLessThan(0.06f, $"row {y}");
            last = now;
        }
    }

    [Test]
    public void LampsHaveFiveLivingKindsAndDeadOnesAndTheirHalosMatchTheKind()
    {
        HashSet<LampKind> kinds = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<LampGlow> all = LampPlan.All(street);
                all.Select(l => (l.Position, l.Kind, l.Tone)).ShouldBe(LampPlan.All(street).Select(l => (l.Position, l.Kind, l.Tone)));
                foreach (LampGlow lamp in all)
                {
                    kinds.Add(lamp.Kind);
                }

                AmbientPlan.Lamps(street).ShouldAllBe(l => l.Kind != LampKind.Dead);
                AmbientPlan.Lamps(street).Count.ShouldBe(all.Count(l => l.Kind != LampKind.Dead));
            }
        }

        kinds.ShouldContain(LampKind.Dead);
        kinds.Count.ShouldBeGreaterThanOrEqualTo(5);
        LampPlan.Radius(LampKind.Bright).ShouldBeGreaterThan(LampPlan.Radius(LampKind.Steady));
        AmbientArt.ImageOf(AmbientArt.Halo(LampTone.Cool, true)).GetWidth().ShouldBe(LampPlan.WideHaloRadius * 2);
        AmbientArt.ImageOf(AmbientArt.Halo(LampTone.Cool, false)).GetWidth().ShouldBe(LampPlan.HaloRadius * 2);
        HashSet<string> halos = [];
        foreach (LampTone tone in Enum.GetValues<LampTone>())
        {
            Image halo = AmbientArt.ImageOf(AmbientArt.Halo(tone, false));
            halos.Add(Hash(halo)).ShouldBeTrue(tone.ToString());
            halo.GetPixel(halo.GetWidth() / 2, halo.GetHeight() / 2).A.ShouldBeGreaterThan(halo.GetPixel(2, halo.GetHeight() / 2).A);
        }

        for (int seed = 0; seed < 30; seed++)
        {
            LampPlan.ToneOf(LampKind.Bright, false, seed).ShouldBe(LampTone.Cool);
            LampPlan.ToneOf(LampKind.Steady, true, seed).ShouldBe(LampTone.Warm);
            LampPlan.KindOf("gas_lamp", seed).ShouldBeOneOf(LampKind.Flicker, LampKind.Failing);
        }
    }

    [Test]
    public void LampLightNeverSwitchesMoreThanThreeTimesASecondAndDeadLampsGiveNothing()
    {
        foreach (LampKind kind in Enum.GetValues<LampKind>())
        {
            for (int seed = 0; seed < 50; seed += 9)
            {
                int flips = 0;
                float last = LampPlan.Level(kind, 0f, seed);
                bool falling = false;
                for (float t = 0.01f; t < 48f; t += 0.01f)
                {
                    float level = LampPlan.Level(kind, t, seed);
                    level.ShouldBeInRange(0f, 1.01f);
                    if (kind == LampKind.Dead)
                    {
                        level.ShouldBe(0f);
                    }

                    bool down = level < last - 0.001f;
                    if (kind == LampKind.Failing && down && !falling)
                    {
                        flips++;
                    }

                    falling = down;
                    last = level;
                }

                (flips / 48f).ShouldBeLessThan(3f, $"{kind} seed {seed}");
            }
        }
    }

    [Test]
    public void NightWindowsVaryByDistrictAndRuinRepeatAndTelevisionsStayUnderThreeHertz()
    {
        FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = BuildingKind.Apartments, Seed = 77, Width = 200, Ruin = 0 });
        facade.Openings.Count.ShouldBeGreaterThan(3);
        Dictionary<District, HashSet<WindowLightKind>> kinds = [];
        int clean = 0;
        int ruined = 0;
        for (int seed = 1; seed < 80; seed++)
        {
            foreach (District district in Enum.GetValues<District>())
            {
                IReadOnlyList<LitWindow> a = WindowLights.Plan(seed, BuildingType.Apartments, district, 0, facade.Openings);
                a.ShouldBe(WindowLights.Plan(seed, BuildingType.Apartments, district, 0, facade.Openings));
                kinds.TryAdd(district, []);
                foreach (LitWindow window in a)
                {
                    kinds[district].Add(window.Kind);
                    window.Rect.Position.X.ShouldBeGreaterThanOrEqualTo(0);
                    window.Rect.End.X.ShouldBeLessThanOrEqualTo(facade.Size.X);
                }

                clean += a.Count;
                ruined += WindowLights.Plan(seed, BuildingType.Apartments, district, 3, facade.Openings).Count;
            }
        }

        ruined.ShouldBeLessThan(clean / 2);
        kinds[District.OldTown].ShouldContain(WindowLightKind.Candle);
        kinds[District.Suburbs].ShouldContain(WindowLightKind.Tv);
        kinds.Values.Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(14);
        for (int seed = 0; seed < 40; seed += 3)
        {
            int changes = 0;
            float last = WindowLights.Level(WindowLightKind.Tv, 0f, seed);
            for (float t = 0.01f; t < 30f; t += 0.01f)
            {
                float level = WindowLights.Level(WindowLightKind.Tv, t, seed);
                if (Math.Abs(level - last) > 0.001f)
                {
                    changes++;
                }

                last = level;
                WindowLights.Level(WindowLightKind.Candle, t, seed).ShouldBeInRange(0.3f, 1.01f);
            }

            (changes / 30f).ShouldBeLessThanOrEqualTo(WindowLights.TvRate + 0.1f, $"seed {seed}");
        }
    }

    [Test]
    public void WindowLightLayersPaintOnlyInsideTheirWindows()
    {
        FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = BuildingKind.Office, Seed = 9, Width = 220, Ruin = 0 });
        IReadOnlyList<LitWindow> lit = WindowLights.Plan(9, BuildingType.Office, District.Downtown, 0, facade.Openings);
        lit.Count.ShouldBeGreaterThan(0);
        Image layer = WindowLights.Paint(lit, facade.Size, false, false);
        layer.GetWidth().ShouldBe(facade.Size.X);
        int lights = 0;
        for (int y = 0; y < layer.GetHeight(); y++)
        {
            for (int x = 0; x < layer.GetWidth(); x++)
            {
                if (layer.GetPixel(x, y).A > 0.5f)
                {
                    lights++;
                    lit.Any(w => w.Rect.Grow(1).HasPoint(new Vector2I(x, y))).ShouldBeTrue($"{x},{y}");
                }
            }
        }

        lights.ShouldBeGreaterThan(20);
    }

    [Test]
    public void StreetsHaveSeededCrittersByDistrictAndEveryFramePaints()
    {
        HashSet<CritterKind> kinds = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<CritterSpot> plan = AmbientCritters.Plan(city, street);
                plan.Select(p => (p.Position, p.Kind, p.Variant)).ShouldBe(AmbientCritters.Plan(city, street).Select(p => (p.Position, p.Kind, p.Variant)));
                plan.Count(p => p.Kind == CritterKind.Cat).ShouldBeGreaterThanOrEqualTo(street.District == District.Industrial ? 0 : 1);
                foreach (CritterSpot spot in plan)
                {
                    kinds.Add(spot.Kind);
                    spot.Position.X.ShouldBeInRange(0f, street.Width);
                    spot.Position.Y.ShouldBeInRange(CityMap.FloorTop, CityMap.FloorBottom);
                    spot.Variant.ShouldBeInRange(0, CritterRules.Variants(spot.Kind) - 1);
                }

                if (street.District == District.Waterfront)
                {
                    plan.ShouldContain(p => p.Kind == CritterKind.Gull);
                }

                if (street.District == District.Suburbs)
                {
                    plan.ShouldContain(p => p.Kind == CritterKind.Sparrow);
                }
            }
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(6);
        HashSet<string> hashes = [];
        foreach (CritterKind kind in Enum.GetValues<CritterKind>())
        {
            for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
            {
                for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
                {
                    Image image = CritterArt.ImageOf(CritterArt.Key(kind, variant, frame));
                    image.GetWidth().ShouldBeGreaterThan(5);
                    hashes.Add(Hash(image)).ShouldBeTrue($"{kind} {variant} {frame}");
                }
            }
        }

        Enumerable.Range(0, 6).Select(v => Hash(CritterArt.ImageOf(CritterArt.Key(CritterKind.Cat, v, 0)))).Distinct().Count().ShouldBe(6);
    }

    [Test]
    public void CrittersKeepTheirHoursAndStartleLikeOtherAnimals()
    {
        CritterRules.Active(CritterKind.Pigeon, 12f, 0f, 0f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Pigeon, 2f, 1f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Raccoon, 12f, 0f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Raccoon, 23f, 1f, 0f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Frog, 12f, 0f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Frog, 12f, 0f, 0.8f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Cat, 23f, 1f, 0f).ShouldBeFalse();
        CritterRules.Flies(CritterKind.Gull).ShouldBeTrue();
        CritterRules.Flies(CritterKind.Cat).ShouldBeFalse();
        CritterRules.Sleeping(CritterKind.Cat).ShouldBe(4);
        foreach (CritterKind kind in Enum.GetValues<CritterKind>())
        {
            (float close, float run) = CritterRules.Alarm(kind);
            run.ShouldBeGreaterThan(close);
            CritterRules.Walk(kind).A.ShouldBeLessThan(CritterRules.Frames(kind));
            CritterRules.Walk(kind).B.ShouldBeLessThan(CritterRules.Frames(kind));
            CritterRules.Speeds(kind).Flee.ShouldBeGreaterThan(CritterRules.Speeds(kind).Stroll);
        }
    }

    [Test]
    public void RoomsOfTheSameTypeLookDifferentAcrossBuildingsAndTheNewTreatmentsPaint()
    {
        int extra = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            Dictionary<RoomType, HashSet<(int Wall, int Floor, SurfaceGroup Group)>> byType = [];
            Dictionary<RoomType, HashSet<string>> tiles = [];
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Sections.Count > 0 && z.BuildingId >= 0))
            {
                BuildingType type = city.Buildings[zone.BuildingId].Type;
                SurfaceLook[] looks = InteriorSurfaces.ForZone(zone, city);
                for (int i = 0; i < looks.Length; i++)
                {
                    RoomType room = zone.Sections[i].Type;
                    byType.TryAdd(room, []);
                    byType[room].Add((looks[i].Wall, looks[i].Floor, looks[i].Group));
                    tiles.TryAdd(room, []);
                    if (tiles[room].Count < 12)
                    {
                        tiles[room].Add(Hash(InteriorWallStyles.Wall(room, looks[i]).Image) + Hash(InteriorFloorStyles.Floor(room, looks[i]).Image));
                    }

                    if (looks[i].Wall >= InteriorSurfaces.BaseVariants || looks[i].Floor >= InteriorSurfaces.BaseVariants)
                    {
                        extra++;
                    }
                }
            }

            foreach (RoomType room in new[] { RoomType.Bedroom, RoomType.Kitchen, RoomType.Living })
            {
                byType[room].Count.ShouldBeGreaterThanOrEqualTo(4, $"seed {seed} {room}");
                tiles[room].Count.ShouldBeGreaterThanOrEqualTo(4, $"seed {seed} {room}");
            }
        }

        extra.ShouldBeGreaterThan(20);
        foreach (RoomType room in new[] { RoomType.Bedroom, RoomType.Kitchen, RoomType.Office, RoomType.Storage, RoomType.Bathroom, RoomType.Library })
        {
            foreach (SurfaceGroup group in Enum.GetValues<SurfaceGroup>())
            {
                HashSet<string> walls = [];
                HashSet<string> floors = [];
                for (int v = InteriorSurfaces.BaseVariants; v < InteriorSurfaces.WallVariants; v++)
                {
                    PixelCanvas wall = InteriorWallStyles.Wall(room, new SurfaceLook(group, v, 0, SurfaceWear.None));
                    PixelCanvas floor = InteriorFloorStyles.Floor(room, new SurfaceLook(group, 0, v, SurfaceWear.None));
                    wall.Width.ShouldBe(32);
                    wall.Height.ShouldBe(96);
                    floor.Width.ShouldBe(32);
                    walls.Add(Hash(wall.Image));
                    floors.Add(Hash(floor.Image));
                    InteriorWallStyles.Describe(room, group, v).ShouldNotBeNullOrEmpty();
                }

                walls.Count.ShouldBeGreaterThanOrEqualTo(5, $"{room} {group} walls");
                floors.Count.ShouldBeGreaterThanOrEqualTo(5, $"{room} {group} floors");
            }
        }
    }

    [Test]
    public void SurfaceLooksStayTheSameForTheFirstTwelveVariantsOfEarlierRounds()
    {
        int kept = 0;
        for (int seed = 1; seed < 400; seed++)
        {
            SurfaceLook look = InteriorSurfaces.Choose(RoomType.Bedroom, BuildingType.House, District.Suburbs, seed);
            if (look.Wall < InteriorSurfaces.BaseVariants)
            {
                look.Wall.ShouldBe(InteriorSurfaces.Mix(seed, 1) % InteriorSurfaces.BaseVariants);
                kept++;
            }
        }

        kept.ShouldBeGreaterThan(120);
    }

    [Test]
    public void HunchedAndSmallZombiesExistAndDrawDifferentlyWhileTheOlderBuildsKeepTheirShare()
    {
        int[] counts = new int[6];
        for (int v = 0; v < 3000; v++)
        {
            int build = ZombieOutfits.BuildOf(v, ZombieKind.Walker);
            counts[build]++;
            ZombieOutfits.BuildOf(v, ZombieKind.Walker).ShouldBe(ZombieOutfits.BuildOf(v, ZombieKind.Walker));
            ZombieOutfits.BuildOf(v, ZombieKind.Crawler).ShouldNotBe(4);
            ZombieOutfits.BuildOf(v, ZombieKind.Brute).ShouldBe(0);
        }

        for (int build = 1; build <= 5; build++)
        {
            counts[build].ShouldBeGreaterThan(150, $"build {build}");
        }

        counts[0].ShouldBeGreaterThan(900);
        FigureLook look = FigureLook.RandomZombie(FigureKind.Walker, 13);
        Image plain = FigureSheet.Paint(look with { Build = 0 }, FigureWeapon.None).Frames.First();
        Image hunched = FigureSheet.Paint(look with { Build = 4 }, FigureWeapon.None).Frames.First();
        Image small = FigureSheet.Paint(look with { Build = 5 }, FigureWeapon.None).Frames.First();
        Hash(hunched).ShouldNotBe(Hash(plain));
        Hash(small).ShouldNotBe(Hash(plain));
        Top(hunched).ShouldBeGreaterThan(Top(plain), "the hunched zombie holds its head lower");
        Top(small).ShouldBeGreaterThan(Top(plain), "the small zombie is shorter");
        Bottom(hunched).ShouldBe(Bottom(plain), "and both keep their feet on the ground");
        Bottom(small).ShouldBe(Bottom(plain));
        Right(hunched).ShouldBeGreaterThanOrEqualTo(Right(plain) - 1);
    }

    [Test]
    public void TheMenuBackdropFollowsTheTimeOfDay()
    {
        MenuBackdrop.LookAt(6f).Phase.ShouldBe(SkyPhase.Dawn);
        MenuBackdrop.LookAt(12f).Phase.ShouldBe(SkyPhase.Day);
        MenuBackdrop.LookAt(18f).Phase.ShouldBe(SkyPhase.Dusk);
        MenuBackdrop.LookAt(23f).Phase.ShouldBe(SkyPhase.Night);
        MenuBackdrop.LookAt(2f).Phase.ShouldBe(SkyPhase.Night);
        MenuBackdrop.LookAt(26f).Phase.ShouldBe(SkyPhase.Night);
        MenuBackdrop.LookAt(12f).Shade.ShouldBeGreaterThan(MenuBackdrop.LookAt(18f).Shade);
        Enumerable.Range(0, 24).Select(h => MenuBackdrop.LookAt(h).Phase).Distinct().Count().ShouldBe(4);
    }

    private static int Top(Image image)
    {
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    return y;
                }
            }
        }

        return image.GetHeight();
    }

    private static int Bottom(Image image)
    {
        for (int y = image.GetHeight() - 1; y >= 0; y--)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    return y;
                }
            }
        }

        return 0;
    }

    private static int Right(Image image)
    {
        for (int x = image.GetWidth() - 1; x >= 0; x--)
        {
            for (int y = 0; y < image.GetHeight(); y++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    return x;
                }
            }
        }

        return 0;
    }
}
