namespace Markwardt.ZombieSurvival;

public class RoofSightTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AMastThatWouldCrossAThingBehindItIsShownDown()
    {
        ZoneInfo roof = TestCities.Get(4).Zones.First(z => z.IsRoof);
        List<StreetProp> saved = [.. roof.StreetProps];
        try
        {
            roof.StreetProps.Clear();
            roof.StreetProps.Add(new StreetProp { Id = "roof_garden", Position = new Vector2(200f, 170f), Seed = 1 });
            roof.StreetProps.Add(new StreetProp { Id = "roof_antenna", Position = new Vector2(210f, 192f), Seed = 1 });
            roof.StreetProps.Add(new StreetProp { Id = "roof_antenna", Position = new Vector2(400f, 192f), Seed = 1 });

            RoofSight.MastDown(roof, 0).ShouldBeFalse();
            RoofSight.MastDown(roof, 1).ShouldBeTrue();
            RoofSight.MastDown(roof, 2).ShouldBeFalse();

            RoofSight.UnderProp(roof, new RoofDecal("decal_conduit", new Vector2(200f, 168f), 1)).ShouldBeTrue();
            RoofSight.UnderProp(roof, new RoofDecal("decal_conduit", new Vector2(600f, 168f), 1)).ShouldBeFalse();
            RoofSight.UnderProp(roof, new RoofDecal("decal_tar", new Vector2(200f, 168f), 1)).ShouldBeFalse();
        }
        finally
        {
            roof.StreetProps.Clear();
            roof.StreetProps.AddRange(saved);
        }
    }
}
