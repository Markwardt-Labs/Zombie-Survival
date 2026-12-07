namespace Markwardt.ZombieSurvival;

public class InfestationRulesTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Floor(float width, float height)
        => new() { Id = 0, Kind = ZoneKind.Room, Width = width, Height = height, Floor = new Rect2(14, 102, width - 28, height - 120) };

    [Test]
    public void SmallBuildingsKeepThePlainCountAndBigOnesGetMore()
    {
        InfestationRules.Crowd([Floor(900f, 420f)]).ShouldBe(1f);
        float big = InfestationRules.Crowd([Floor(1400f, 600f), Floor(1400f, 600f), Floor(1400f, 600f)]);
        big.ShouldBeGreaterThan(1.4f);
        big.ShouldBeLessThanOrEqualTo(InfestationRules.MaxCrowd);
        InfestationRules.Crowd(Enumerable.Range(0, 4).Select(_ => Floor(2000f, 800f))).ShouldBe(InfestationRules.MaxCrowd);
        InfestationRules.Scaled(4, [Floor(900f, 420f)]).ShouldBe(4);
        InfestationRules.Scaled(4, Enumerable.Range(0, 4).Select(_ => Floor(2000f, 800f))).ShouldBe(7);
    }

    [Test]
    public void HordeCountsStayBetweenElevenAndTwenty()
    {
        InfestationRules.HordeCount([Floor(900f, 420f)]).ShouldBe(20);
        InfestationRules.HordeCount([Floor(300f, 200f)]).ShouldBe(11);
        foreach (int seed in new[] { 4, 15 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                int count = InfestationRules.HordeCount(building.Rooms.Select(id => map.Zones[id]));
                count.ShouldBeInRange(11, 20);
            }
        }
    }
}
