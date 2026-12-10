namespace Markwardt.ZombieSurvival;

public class Hud17Tests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheDialFollowsTheTank()
    {
        FuelGauge.Stage(0f).ShouldBe(0);
        FuelGauge.Stage(1f).ShouldBe(1);
        FuelGauge.Stage(VehicleRules.FuelSeconds * 0.3f).ShouldBe(1);
        FuelGauge.Stage(VehicleRules.FuelSeconds * 0.5f).ShouldBe(2);
        FuelGauge.Stage(VehicleRules.FuelSeconds).ShouldBe(FuelGauge.MaxStage);
        FuelGauge.Sputters(1, false).ShouldBeTrue();
        FuelGauge.Sputters(0, false).ShouldBeTrue();
        FuelGauge.Sputters(1, true).ShouldBeFalse();
        FuelGauge.Sputters(2, false).ShouldBeFalse();
    }

    [Test]
    public void TheGaugeCrossesTheWireBesideTheTells()
    {
        for (int stage = 0; stage <= FuelGauge.MaxStage; stage++)
        {
            foreach (bool spare in new[] { false, true })
            {
                uint wire = FigureTellRules.ToWire(FigureTell.Sick | FigureTell.Bleeding, true) | FuelGauge.ToWire(stage, spare);
                FigureTellRules.FromWire(wire).ShouldBe(FigureTell.Sick | FigureTell.Bleeding);
                FigureTellRules.LowBatteryOf(wire).ShouldBeTrue();
                FuelGauge.SpareOf(wire).ShouldBe(spare);
                FuelGauge.StageOf(wire).ShouldBe(stage);
            }
        }

        (FuelGauge.WireBits & ((uint)FigureTellRules.WireMask | FigureTellRules.LowBatteryBit)).ShouldBe(0u);
    }

    [Test]
    public void ADryDriverHasNoCarOnAnyMachine()
    {
        FuelGauge.StageOf(0u).ShouldBe(FuelGauge.MaxStage);
        FuelGauge.Shown(RideKind.Car, FuelGauge.StageOf(FuelGauge.ToWire(0, false)), false).ShouldBe(RideKind.None);
        FuelGauge.Shown(RideKind.Car, 0, true).ShouldBe(RideKind.Car);
        FuelGauge.Shown(RideKind.Car, 1, false).ShouldBe(RideKind.Car);
        FuelGauge.Shown(RideKind.Handcar, 0, false).ShouldBe(RideKind.Handcar);
    }

    [Test]
    public void ACoughingEnginePuffsInBurstsOnly()
    {
        List<bool> ticks = [.. Enumerable.Range(0, 90).Select(i => FuelGauge.CoughAt(i))];
        ticks.Count(t => t).ShouldBe(30);
        ticks.ShouldContain(false);
        FuelGauge.CoughAt(-9).ShouldBe(FuelGauge.CoughAt(0));
    }

    [Test]
    public void PlatesThatWouldOverlapStack()
    {
        List<(float X, float Width)> tags = [(0f, 60f), (20f, 90f), (45f, 12f), (300f, 40f)];
        NameTagRules.Level(tags, 0).ShouldBe(0);
        NameTagRules.Level(tags, 1).ShouldBe(1);
        NameTagRules.Level(tags, 2).ShouldBe(0);
        NameTagRules.Level(tags, 3).ShouldBe(0);
    }

    [Test]
    public void ABubbleClearsEveryOlderThingInItsWay()
    {
        Rect2 bubble = new(-30f, -80f, 60f, 27f);
        List<Rect2> obstacles = [new Rect2(-20f, -58f, 40f, 21f), new Rect2(-40f, -100f, 70f, 25f), new Rect2(200f, -80f, 30f, 20f)];
        float lift = OverheadStack.Stack(bubble, obstacles);
        Rect2 raised = new(bubble.Position - new Vector2(0f, lift), bubble.Size);
        foreach (Rect2 obstacle in obstacles)
        {
            OverheadStack.Lift(raised, obstacle).ShouldBe(0f);
        }

        OverheadStack.Stack(bubble, []).ShouldBe(0f);
    }

    [Test]
    public void LoadingPicturesPaintAndTellNothing()
    {
        MenuScenes.Loading.ShouldNotContain(SceneKind.BaseNight);
        Enumerable.Range(0, 60).Select(MenuScenes.PickLoading).Distinct().Count().ShouldBe(MenuScenes.Loading.Length);
        foreach (SceneKind kind in new[] { SceneKind.Overpass, SceneKind.LitWindow })
        {
            (PixelCanvas canvas, SceneLife life) = SceneArt.Paint(kind, 5);
            canvas.Get(0, 0).A.ShouldBe(1f);
            canvas.Get(SceneArt.Width - 1, SceneArt.Height - 1).A.ShouldBe(1f);
            life.Rain.ShouldBeFalse();
        }

        LoadingBackdrop.FadeSeconds(true).ShouldBeGreaterThan(LoadingBackdrop.FadeSeconds(false));
    }

    [Test]
    public void TheFuelPartsArePainted()
    {
        for (int stage = 0; stage < FuelGauge.MaxStage; stage++)
        {
            FuelGaugeArt.PaintDial(stage).Image.GetData().ShouldNotBe(FuelGaugeArt.PaintDial(stage + 1).Image.GetData());
        }

        FuelGaugeArt.PaintCan().Get(3, 4).A.ShouldBe(1f);
    }

    [Test]
    public void ADriversLegsAreHiddenByTheCar()
    {
        foreach (RideKind ride in new[] { RideKind.Car, RideKind.UpgradedCar })
        {
            PixelCanvas car = TransportArt.Paint(ride);
            // The car's bottom edge sits 4 px under the actor, so a row of the canvas is this far down from the actor's feet point.
            int feet = (int)TransportArt.Seat + car.Height - 4;
            int hips = feet - 15;
            for (int y = hips; y <= feet; y++)
            {
                for (int x = (car.Width / 2) - 8; x <= (car.Width / 2) + 8; x++)
                {
                    car.Get(x, y).A.ShouldBeGreaterThan(0.5f, $"{ride} at {x},{y}");
                }
            }
        }
    }
}
