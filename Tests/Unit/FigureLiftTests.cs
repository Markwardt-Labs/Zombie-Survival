namespace Markwardt.ZombieSurvival;

public class FigureLiftTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void DaylightLeavesFiguresAlone()
    {
        FigureLift.For(DayCycle.AmbientAt(12f), false).ShouldBe(Colors.White);
        FigureLift.For(DayCycle.AmbientAt(8f), false).ShouldBe(Colors.White);
    }

    [Test]
    public void NightLiftsFiguresFaintlyButNeverToDaylight()
    {
        Color ambient = DayCycle.AmbientAt(23f);
        Color lift = FigureLift.For(ambient, false);
        lift.R.ShouldBeGreaterThan(1.3f);
        lift.B.ShouldBeGreaterThan(1.1f);
        (ambient.B * lift.B).ShouldBeLessThan(0.65f);
        (ambient.R * lift.R).ShouldBeLessThan(0.4f);
    }

    [Test]
    public void TheLiftIsBoundedAndSmallerIndoors()
    {
        Color dark = new(0.02f, 0.02f, 0.02f);
        Color outdoors = FigureLift.For(dark, false);
        outdoors.R.ShouldBeLessThanOrEqualTo(FigureLift.MostLift);
        FigureLift.For(new Color(0.05f, 0.05f, 0.075f), true).R.ShouldBeLessThan(outdoors.R + 0.001f);
        FigureLift.For(DayCycle.AmbientAt(23f), true).R.ShouldBeLessThan(FigureLift.For(DayCycle.AmbientAt(23f), false).R);
    }

    [Test]
    public void DuskLiftsLessThanMidnight()
    {
        FigureLift.For(DayCycle.AmbientAt(20.3f), false).B.ShouldBeLessThan(FigureLift.For(DayCycle.AmbientAt(23f), false).B);
    }
}
