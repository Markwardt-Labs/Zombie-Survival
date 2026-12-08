namespace Markwardt.ZombieSurvival;

public class FigureTellTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryVitalConditionHasATell()
    {
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            FigureTellRules.ForVital(kind).ShouldNotBe(FigureTell.None, kind.ToString());
        }
    }

    [Test]
    public void ConditionsChangeHowTheFigureLooks()
    {
        FigurePosture plain = FigurePosture.Plain;
        foreach (FigureTell tell in new[] { FigureTell.Numb, FigureTell.Sick, FigureTell.Wet, FigureTell.Drowsy, FigureTell.Jittery, FigureTell.Crouched, FigureTell.Winded, FigureTell.Doubt, FigureTell.Rooted, FigureTell.Crippled, FigureTell.Stunned, FigureTell.Shiver, FigureTell.Poisoned })
        {
            FigureTellRules.Posture(tell).ShouldNotBe(plain, tell.ToString());
        }

        FigureTellRules.Posture(FigureTell.None).ShouldBe(plain);
    }

    [Test]
    public void CrouchLowersSlowsAndQuietsThePlayer()
    {
        FigureTellRules.Posture(FigureTell.Crouched).Squash.ShouldBeLessThan(0.85f);
        FigureTellRules.SpeedFactor(true).ShouldBeLessThan(FigureTellRules.SpeedFactor(false));
        FigureTellRules.CrouchedNoise(80f).ShouldBeLessThan(80f);
        FigureTellRules.RingWorthy(FigureTellRules.CrouchedNoise(80f)).ShouldBeFalse();
        FigureTellRules.RingWorthy(80f).ShouldBeTrue();
        StealthRules.NoticeFactor(true, true, false, false, true, true).ShouldBeLessThan(StealthRules.NoticeFactor(true, true, false, false, false, true));
    }

    [Test]
    public void CrouchIsABoundKey()
    {
        KeyBindings.Catalog.Any(k => k.Name == GameInput.Crouch.ToString()).ShouldBeTrue();
    }

    [Test]
    public void WarmGlowAndColdShiverDoNotMix()
    {
        FigureTellRules.Posture(FigureTell.Shiver | FigureTell.Warm).Shake.ShouldBe(0f);
        FigureTellRules.Posture(FigureTell.Shiver).Shake.ShouldBeGreaterThan(0f);
    }

    [Test]
    public void DoubtRisesInStages()
    {
        FigureTellRules.DoubtStage(0f, 1f).ShouldBe(0);
        FigureTellRules.DoubtStage(0.35f, 1f).ShouldBe(1);
        FigureTellRules.DoubtStage(0.6f, 1f).ShouldBe(2);
        FigureTellRules.DoubtStage(0.9f, 1f).ShouldBe(3);
        FigureTellRules.DoubtStage(5f, 0f).ShouldBe(0);
    }

    [Test]
    public void WearStagesGrowAsDurabilityFalls()
    {
        FigureTellRules.WearStage(1f).ShouldBe(0);
        FigureTellRules.WearStage(0.4f).ShouldBe(1);
        FigureTellRules.WearStage(0.2f).ShouldBe(2);
        FigureTellRules.WearStage(0.05f).ShouldBe(3);
        FigureTellRules.WearShade(3).ShouldBeLessThan(FigureTellRules.WearShade(1));
    }

    [Test]
    public void FlashlightDimsAndFlickersOnlyInTheLastSeconds()
    {
        FigureTellRules.BeamLevel(60f, 0.1f, false).ShouldBe(1f);
        FigureTellRules.BeamLevel(FigureTellRules.BatteryWarning, 0.1f, false).ShouldBe(1f);
        FigureTellRules.BeamLevel(5f, 0.9f, true).ShouldBeLessThan(1f);
        FigureTellRules.BeamLevel(5f, 0.9f, true).ShouldBe(FigureTellRules.BeamLevel(5f, 0.1f, true));
    }

    [Test]
    public void FlickerNeverFasterThanTheLimit()
    {
        foreach (float left in new[] { 18f, 10f, 3f, 0.5f })
        {
            int changes = 0;
            float previous = FigureTellRules.BeamLevel(left, 0f, false);
            for (int i = 1; i <= 1000; i++)
            {
                float level = FigureTellRules.BeamLevel(left, i / 1000f, false);
                changes += Math.Abs(level - previous) > 0.01f ? 1 : 0;
                previous = level;
            }

            changes.ShouldBeLessThanOrEqualTo((int)(FigureTellRules.MaxFlickerHz * 2f));
        }
    }

    [Test]
    public void ScreenTintHoldsSteadyWhenFlashingIsReduced()
    {
        (Color tint, float strength, float dark) = FigureTellRules.ScreenTint(FigureTell.Bleeding | FigureTell.Drowsy | FigureTell.Sick, 0.1f, true);
        (Color tintLater, float strengthLater, float darkLater) = FigureTellRules.ScreenTint(FigureTell.Bleeding | FigureTell.Drowsy | FigureTell.Sick, 0.7f, true);
        tint.ShouldBe(tintLater);
        strength.ShouldBe(strengthLater);
        dark.ShouldBe(darkLater);
        FigureTellRules.ScreenTint(FigureTell.None, 0.3f, false).Strength.ShouldBe(0f);
        FigureTellRules.ScreenTint(FigureTell.Bleeding, 0.05f, false).Strength.ShouldBeGreaterThan(FigureTellRules.ScreenTint(FigureTell.Bleeding, 0.95f, false).Strength);
    }

    [Test]
    public void RingsFitTheNoise()
    {
        FigureTellRules.RingRadius(150f).ShouldBeGreaterThan(FigureTellRules.RingRadius(80f));
        FigureTellRules.RingRadius(0f).ShouldBeGreaterThan(0f);
        FigureTellRules.RingFor(100f).ShouldBe(FxKind.RingNear);
        FigureTellRules.RingFor(300f).ShouldBe(FxKind.RingMid);
        FigureTellRules.RingFor(600f).ShouldBe(FxKind.RingFar);
        FigureTellRules.SoundRing("whistle").ShouldBe(FxKind.RingFar);
        FigureTellRules.SoundRing("shot_pistol").ShouldBe(FxKind.RingMid);
        FigureTellRules.SoundRing("hit").ShouldBeNull();
    }

    [Test]
    public void ModsGlintInTheirOwnColor()
    {
        FigureTellRules.ModGlint(null).ShouldBeNull();
        FigureTellRules.ModGlint(string.Empty).ShouldBeNull();
        FigureTellRules.ModGlint(ModRules.Sharpened).ShouldNotBeNull();
        FigureTellRules.ModGlint(ModRules.Scope).ShouldNotBe(FigureTellRules.ModGlint(ModRules.Sharpened));
    }

    [Test]
    public void TellParticlesStayBounded()
    {
        FigureTells tells = new(3) { Height = 36f };
        tells.Set(FigureTell.Bleeding | FigureTell.Mending | FigureTell.Rested | FigureTell.Jittery | FigureTell.Drowsy | FigureTell.Sick | FigureTell.Slowed | FigureTell.Poisoned | FigureTell.ColdBreath | FigureTell.Sweat | FigureTell.Wet | FigureTell.Winded | FigureTell.Regrowing | FigureTell.Stunned | FigureTell.Crippled);
        tells.SetGlint(new Color(1f, 1f, 1f));
        for (int i = 0; i < 400; i++)
        {
            if (i % 40 == 0)
            {
                tells.Pulse(TellPulse.Snap);
                tells.Pulse(TellPulse.Notice);
            }

            tells._Process(0.05);
            tells.ParticleCount.ShouldBeLessThanOrEqualTo(40);
        }

        tells.Reset();
        tells.ParticleCount.ShouldBe(0);
        tells.Active.ShouldBe(FigureTell.None);
        tells.Free();
    }

    [Test]
    public void NoticeFlaresTheEyes()
    {
        FigureTells tells = new(4);
        tells.EyesOn.ShouldBeFalse();
        tells.Pulse(TellPulse.Notice);
        tells.EyesOn.ShouldBeTrue();
        for (int i = 0; i < 30; i++)
        {
            tells._Process(0.05);
        }

        tells.EyesOn.ShouldBeFalse();
        tells.Free();
    }
}
