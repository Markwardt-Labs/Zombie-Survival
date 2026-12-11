namespace Markwardt.ZombieSurvival;

public class TunnelLifeTests(Node testScene) : TestClass(testScene)
{
    private static readonly BatRoost roost = new(new Vector2(600f, TunnelLife.RoostY), 6, 77);

    [Test]
    public void RoostsHangInTunnelsOnlyAndClearOfWhatIsOnTheWall()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones)
            {
                List<TunnelWallPiece> wall = TunnelWall.Plan(zone);
                IReadOnlyList<BatRoost> roosts = TunnelLife.Roosts(zone, wall);
                if (zone.Kind != ZoneKind.Tunnel)
                {
                    roosts.ShouldBeEmpty();
                    continue;
                }

                roosts.ShouldNotBeEmpty(zone.Name);
                TunnelLife.Roosts(zone, wall).ShouldBe(roosts);
                foreach (BatRoost found in roosts)
                {
                    found.At.X.ShouldBeInRange(100f, zone.Width - 100f);
                    zone.Gates.Where(g => g.Side == GateSide.North).ShouldAllBe(g => Math.Abs(g.Position - found.At.X) >= TunnelWall.GateKeep);
                    wall.ShouldAllBe(p => !p.Rect.HasPoint(found.At));
                }
            }
        }
    }

    [Test]
    public void MostAreOutFromDuskToDawn()
    {
        TunnelLife.Home(9, 12f).ShouldBe(9);
        TunnelLife.Home(9, 6f).ShouldBe(9);
        TunnelLife.Home(9, 20f).ShouldBe(3);
        TunnelLife.Home(9, 2f).ShouldBe(3);
        TunnelLife.Home(3, 23f).ShouldBe(1);
    }

    [Test]
    public void AShotARunnerAndALightAreToldFromSomebodyCreepingBy()
    {
        float floor = 280f;
        BatMood Of(float x, float speed, float light, bool crouched, Vector2? shot = null)
            => TunnelLife.React(roost.At, [new BatSense(new Vector2(x, floor), speed, light, crouched)], shot);

        Of(600f, 0f, 0f, false).ShouldBe(BatMood.Calm);
        Of(600f, 84f, 0f, false).ShouldBe(BatMood.Stir);
        Of(600f, 46f, 0f, true).ShouldBe(BatMood.Calm);
        Of(640f, 136f, 0f, false).ShouldBe(BatMood.Burst);
        Of(900f, 136f, 0f, false).ShouldBe(BatMood.Calm);
        Of(620f, 0f, 190f, false).ShouldBe(BatMood.Lit);
        Of(620f, 0f, 190f, true).ShouldBe(BatMood.Lit);
        Of(900f, 0f, 190f, false).ShouldBe(BatMood.Calm);
        Of(900f, 0f, 0f, false, new Vector2(900f, floor)).ShouldBe(BatMood.Burst);
        Of(1800f, 0f, 0f, false, new Vector2(1800f, floor)).ShouldBe(BatMood.Calm);
        TunnelLife.React(roost.At, [], null).ShouldBe(BatMood.Calm);
    }

    [Test]
    public void AShotEmptiesTheLedgeAndTheyComeBackWhenItIsQuiet()
    {
        BatColony colony = new(roost, AccessType.Sewer, 12f);

        colony.Step(0.1f, 12f, [], new Vector2(560f, 280f));
        colony.TakeSound()?.Name.ShouldBe("batchitter");
        Run(colony, 12f, 1f, []);
        colony.Hanging.ShouldBe(0);
        Run(colony, 12f, 5f, []);
        colony.Flying.ShouldBe(0);

        // Nobody comes back to a ledge somebody stands under.
        Run(colony, 12f, 40f, [new BatSense(new Vector2(600f, 280f), 0f, 0f, false)]);
        colony.Hanging.ShouldBe(0);
        Run(colony, 12f, 30f, []);
        colony.Free();
    }

    [Test]
    public void ALightHeldOnThemSendsThemOffAndAGlanceDoesNot()
    {
        List<BatSense> lit = [new BatSense(new Vector2(600f, 280f), 0f, 190f, false)];
        BatColony colony = new(roost, AccessType.Catacomb, 12f);
        Run(colony, 12f, TunnelLife.LightPatience * 0.5f, lit);
        colony.Stirring.ShouldBeTrue();
        Run(colony, 12f, 3f, []);
        Run(colony, 12f, TunnelLife.LightPatience + 1f, lit);
        colony.Hanging.ShouldBe(0);
        colony.Free();
    }

    [Test]
    public void TheyLeaveOneByOneAtDusk()
    {
        BatColony colony = new(roost, AccessType.Subway, 17f);
        Run(colony, 17.5f, 0.1f, []);
        colony.Hanging.ShouldBeGreaterThan(TunnelLife.Home(roost.Count, 17.5f));
        Run(colony, 17.5f, 30f, []);
        colony.Hanging.ShouldBe(TunnelLife.Home(roost.Count, 17.5f));
        colony.Free();
    }

    [Test]
    public void EveryPictureFitsItsCanvas()
    {
        List<PixelCanvas> canvases =
        [
            .. Enumerable.Range(0, TunnelLifeArt.HangFrames).Select(TunnelLifeArt.HangCanvas),
            .. Enumerable.Range(0, TunnelLifeArt.FlyFrames).Select(TunnelLifeArt.FlyCanvas),
            TunnelLifeArt.SwimCanvas(0),
            TunnelLifeArt.SwimCanvas(1),
            .. Enum.GetValues<AccessType>().Select(TunnelLifeArt.LedgeCanvas),
            TunnelLifeArt.StreaksCanvas(0),
            TunnelLifeArt.DroppingsCanvas(0),
        ];
        canvases.ShouldAllBe(c => c.Spilled == 0);
    }

    private static void Run(BatColony colony, float hour, float seconds, IReadOnlyList<BatSense> senses)
    {
        for (float t = 0f; t < seconds; t += 0.05f)
        {
            colony.Step(0.05f, hour, senses, null);
        }
    }

    [Test]
    public void EveryGunThatIsNotSilentAndEveryBlastFrightensAnimals()
    {
        foreach (RangedSpec spec in RangedRules.All)
        {
            (LoudSounds.Reach(spec.Sound) > 0f).ShouldBe(!spec.Silent, spec.Id);
        }

        foreach (string sound in new[] { "explosion", "flashbang", "bang", "fireburst", "thunder", "thunder_b", "thunder_c", "caralarm", "carhorn", "alarm", "sirenwail" })
        {
            LoudSounds.Reach(sound).ShouldBeGreaterThan(300f, sound);
        }

        LoudSounds.Reach("step_concrete").ShouldBe(0f);

        BatRoost roost = new(new Vector2(600f, TunnelLife.RoostY), 5, 7);
        float far = roost.At.X + 900f;
        TunnelLife.React(roost.At, [], new Vector2(far, 280f)).ShouldBe(BatMood.Calm);
        TunnelLife.React(roost.At, [], new Vector2(far, 280f), LoudSounds.Reach("explosion")).ShouldBe(BatMood.Burst);

        BatColony colony = new(roost, AccessType.Sewer, 12f);
        colony.Step(0.1f, 12f, [], new Vector2(far, 280f), LoudSounds.Reach("explosion"));
        for (int i = 0; i < 10; i++)
        {
            colony.Step(0.1f, 12f, [], null);
        }

        colony.Flying.ShouldBeGreaterThan(0);
        colony.Free();
    }
}
