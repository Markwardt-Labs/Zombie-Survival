namespace Markwardt.ZombieSurvival;

public sealed class RoofStandTests(Node testScene) : TestClass(testScene)
{
    // A flat roof 60 rows down with a mast sticking up from one end and a lower wing at the other.
    private static RoofLine Roof()
        => RoofLine.From([.. Enumerable.Range(0, 200).Select(x => x == 10 ? 5 : x >= 160 ? 90 : 60)], 150);

    [Test]
    public void ThingsStandOnTheRoofAndNotOnTheTopOfThePicture()
    {
        float roof = CityMap.BaseY - 150 + 60;
        RoofStand.Wall(Roof()).ShouldBe(roof);
        RoofStand.Feet(Roof(), 80, 30, 20).ShouldBe(roof + 2f);
    }

    [Test]
    public void NoLegHangsOverALowerPart()
        => RoofStand.Feet(Roof(), 160, 30, 20).ShouldBe(CityMap.BaseY - 150 + 90 + 2);

    [Test]
    public void TallThingsOnTallBuildingsStayOnTheScreen()
        => RoofStand.Feet(RoofLine.From([.. Enumerable.Repeat(4, 100)], CityMap.BaseY), 50, 30, 70).ShouldBe(71f);
}
