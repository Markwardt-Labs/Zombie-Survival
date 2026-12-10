namespace Markwardt.ZombieSurvival;

public sealed class StreetClockTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void NoTwoClocksAreDrawnWithinSightOfEachOther()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<float> shown = [];
                for (int i = 0; i < zone.StreetProps.Count; i++)
                {
                    if (StreetPropCatalog.DrawnId(zone.StreetProps, i) is "street_clock" or "clock_pillar")
                    {
                        float x = zone.StreetProps[i].Position.X;
                        shown.ShouldAllBe(other => Math.Abs(other - x) >= StreetPropCatalog.ClockSpacing, $"{seed} {zone.Id}");
                        shown.Add(x);
                    }
                }
            }
        }
    }
}
