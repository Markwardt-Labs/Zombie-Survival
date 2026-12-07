namespace Markwardt.ZombieSurvival;

public class FloorPlanTests(Node testScene) : TestClass(testScene)
{
    private static IEnumerable<BuildingInfo> Ordinary(CityMap map)
        => map.Buildings.Where(b => !b.IsManor);

    [Test]
    public void FloorsMatchTheFacadeAndStairsJoinThem()
    {
        bool tall = false;
        foreach (int seed in new[] { 1, 2, 3, 4, 5, 6 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                building.Floors.ShouldBe(Math.Clamp(facade.Floors, 1, 4));
                tall |= building.Floors > 1;
                List<ZoneInfo> rooms = building.Rooms.Select(id => map.Zones[id]).ToList();
                rooms.Select(r => r.Level).Distinct().Count().ShouldBe(building.Floors);
                rooms.Count.ShouldBeLessThanOrEqualTo(8);
                for (int level = 0; level + 1 < building.Floors; level++)
                {
                    rooms.Where(r => r.Level == level).Sum(r => r.Gates.Count(g => g.Kind == GateKind.StairsUp)).ShouldBe(1);
                    rooms.Where(r => r.Level == level + 1).Sum(r => r.Gates.Count(g => g.Kind == GateKind.StairsDown)).ShouldBe(1);
                }
            }
        }

        tall.ShouldBeTrue();
    }

    [Test]
    public void FrontWindowsCopyTheFacadeWindowsOnEveryFloor()
    {
        int compared = 0;
        foreach (int seed in new[] { 1, 2, 3, 4, 5, 6 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                List<ZoneInfo> rooms = building.Rooms.Select(id => map.Zones[id]).ToList();
                for (int level = 0; level < building.Floors; level++)
                {
                    int painted = facade.Openings.Count(o => o.Floor == level);
                    int inside = rooms.Where(r => r.Level == level).Sum(r => r.Windows.Count(w => w.Side == GateSide.South));
                    inside.ShouldBe(painted, $"{building.Type} {building.Name} floor {level}");
                    compared++;
                }
            }
        }

        compared.ShouldBeGreaterThan(30);
    }

    [Test]
    public void TheInsideIsALargerCopyOfTheOutside()
    {
        foreach (int seed in new[] { 2, 4 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                FacadeInfo facade = ArtLibrary.Facade(building);
                ZoneInfo entry = map.Zones[building.Rooms[0]];
                float footprint = MathF.Round(facade.Texture.GetWidth() * InteriorGenerator.Scale);
                List<ZoneInfo> ground = building.Rooms.Select(id => map.Zones[id]).Where(r => r.Level == 0).ToList();
                bool twoRows = ground.Any(r => r.Gates.Any(g => g.Kind == GateKind.RoomDoor && g.Side.IsHorizontalEdge));
                float total = ground.Sum(r => r.Width);
                total.ShouldBe(footprint * (twoRows ? 2 : 1), 1f, $"{building.Type} {building.Name}");
                GateInfo front = map.Gates[building.FrontGate];
                map.Other(front).ZoneId.ShouldBe(entry.Id);
                map.Other(front).Side.ShouldBe(GateSide.South);
            }
        }
    }
}
