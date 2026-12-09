namespace Markwardt.ZombieSurvival;

public class ZoneArrivalTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheLightOfAZoneIsThereAtOnceOnArrival()
    {
        LightRig rig = new();
        rig.Cycle.Set(12f);
        rig.Update(0f, false, true);
        Color outside = rig.Ambient;
        rig.Update(0f, true, true);
        rig.Ambient.ShouldBe(DayCycle.InteriorAmbientAt(rig.Cycle.Hour));
        rig.Ambient.ShouldNotBe(outside);
        rig.Free();
    }

    [Test]
    public void RainAndStormSkyComeAndGoAtOnceOnArrival()
    {
        RainOverlay rain = new() { Target = 1f };
        WeatherOverlay sky = new();
        sky.Set(WorldEventKind.Fog, 1f);
        rain.Snap();
        sky.Snap();
        rain.Level.ShouldBe(1f);
        sky.Level.ShouldBe(1f);

        rain.Target = 0f;
        sky.Set(WorldEventKind.Fog, 0f);
        rain.Snap();
        sky.Snap();
        rain.Level.ShouldBe(0f);
        rain.Visible.ShouldBeFalse();
        sky.Level.ShouldBe(0f);
        sky.Visible.ShouldBeFalse();
        rain.Free();
        sky.Free();
    }
}
