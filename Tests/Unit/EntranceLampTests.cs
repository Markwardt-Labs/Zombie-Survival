namespace Markwardt.ZombieSurvival;

/// <summary>The lamp over a front door keeps off the name board and the house number of its facade.</summary>
public class EntranceLampTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void LampNeverHangsOverTheNameOrNumber()
    {
        int checkedDoors = 0;
        int moved = 0;
        List<string> bad = [];
        CityMap city = TestCities.Get(12345);
        foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor))
        {
            FacadeInfo facade = ArtLibrary.Facade(building);
            Vector2 spot = EntranceLampRules.Spot(facade);
            Rect2I box = EntranceLampRules.Fixture(facade, spot);
            checkedDoors++;
            moved += spot.X != 0f ? 1 : 0;
            if (box.Intersects(facade.SignArea) || box.Intersects(facade.NumberPlate))
            {
                bad.Add($"{building.Type} {building.Seed}: lamp {box} sign {facade.SignArea} plate {facade.NumberPlate} door {facade.DoorOpening}");
            }
        }

        GD.Print($"entrance lamps checked {checkedDoors}, hung beside the door {moved}, over text {bad.Count}");
        checkedDoors.ShouldBeGreaterThan(20);
        bad.ShouldBeEmpty();
    }

    [Test]
    public void LampStaysOverTheDoorWhereThereIsRoom()
    {
        CityMap city = TestCities.Get(12345);
        BuildingInfo[] lit = [.. city.Buildings.Where(b => !b.IsManor)];
        lit.Count(b => EntranceLampRules.Spot(ArtLibrary.Facade(b)).X == 0f).ShouldBeGreaterThan(lit.Length / 3);
    }

    [Test]
    public void MothsGatherAtTheLampWhereItHangs()
    {
        CityMap city = TestCities.Get(12345);
        int checkedMoths = 0;
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            foreach (GateInfo gate in street.Gates.Where(g => g.Kind == GateKind.FrontDoor))
            {
                AmbientLoop planned = new(AmbientLoopKind.StreetMoths, LampPlan.MothSpot(new Vector2(gate.Position, CityMap.BaseY - NightLights.EntranceHeight)), 1, false, 0);
                Vector2 spot = EntranceLampRules.Spot(ArtLibrary.Facade(city.Buildings[gate.BuildingId]));
                EntranceLampRules.Moths(city, street.Id, planned).Position.ShouldBe(LampPlan.MothSpot(new Vector2(gate.Position + spot.X, CityMap.BaseY - spot.Y)));
                checkedMoths++;
            }
        }

        checkedMoths.ShouldBeGreaterThan(20);
    }

    [Test]
    public void PaintedWordsKeepClearOfTheCornerSigns()
    {
        foreach (int width in new[] { 120, 160, 240 })
        {
            foreach (int word in new[] { 22, 46 })
            {
                for (int x = -10; x < width + 10; x++)
                {
                    int at = FacadeWeather.ClearOfCorners(x, word, width);
                    at.ShouldBeGreaterThanOrEqualTo(24);
                    (at + word).ShouldBeLessThanOrEqualTo(width - 24);
                }
            }
        }
    }
}
