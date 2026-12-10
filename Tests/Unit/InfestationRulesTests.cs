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
        InfestationRules.HordeCount([Floor(900f, 420f)], 2).ShouldBe(20);
        InfestationRules.HordeCount([Floor(900f, 420f)], 1).ShouldBe(11);
        InfestationRules.HordeCount([Floor(300f, 200f)], 2).ShouldBe(11);
        InfestationRules.HordeCount(Enumerable.Range(0, 4).Select(_ => Floor(2000f, 800f)), 1).ShouldBe(20);
        foreach (int seed in new[] { 4, 15 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                List<ZoneInfo> rooms = [.. building.Rooms.Select(id => map.Zones[id])];
                int first = InfestationRules.HordeCount(rooms, 1);
                first.ShouldBeInRange(11, 20);
                first.ShouldBeLessThanOrEqualTo(InfestationRules.HordeCount(rooms, 2));
            }
        }
    }

    [Test]
    public void TheStartingBlockIsSmallAndEveryCityHasOne()
    {
        InfestationRules.Effective(Infestation.Horde, true).ShouldBe(Infestation.Few);
        InfestationRules.Effective(Infestation.Horde, false).ShouldBe(Infestation.Horde);
        InfestationRules.Effective(Infestation.Hidden, true).ShouldBe(Infestation.Hidden);
        InfestationRules.PlainCount(4, [Floor(2000f, 800f), Floor(2000f, 800f)], true).ShouldBe(InfestationRules.StartBlockCap);
        InfestationRules.PlainCount(4, [Floor(2000f, 800f), Floor(2000f, 800f)], false).ShouldBeGreaterThan(4);
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            List<BuildingInfo> block = [.. map.Buildings.Where(b => InfestationRules.IsStartBlock(map, b))];
            block.Count.ShouldBeGreaterThanOrEqualTo(3);
            block.ShouldAllBe(b => b.Street == map.StartZone);
            block.Count.ShouldBeLessThan(map.Buildings.Count(b => b.Street == map.StartZone) / 2);
        }
    }
}
