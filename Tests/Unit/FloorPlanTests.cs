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
                rooms.Count.ShouldBe(building.Floors);
                for (int level = 0; level + 1 < building.Floors; level++)
                {
                    rooms[level].Gates.Count(g => g.Kind == GateKind.StairsUp).ShouldBe(1);
                    rooms[level + 1].Gates.Count(g => g.Kind == GateKind.StairsDown).ShouldBe(1);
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
                ZoneInfo ground = map.Zones[building.Rooms[0]];
                float footprint = MathF.Round(facade.Texture.GetWidth() * InteriorGenerator.Scale);
                ground.Width.ShouldBe(footprint, $"{building.Type} {building.Name}");
                foreach (IGrouping<int, RoomSection> row in ground.Sections.GroupBy(s => s.Row))
                {
                    RoomSection[] sections = row.OrderBy(s => s.X0).ToArray();
                    sections[0].X0.ShouldBe(0f);
                    sections[^1].X1.ShouldBe(footprint);
                    for (int i = 1; i < sections.Length; i++)
                    {
                        sections[i].X0.ShouldBe(sections[i - 1].X1);
                    }
                }

                GateInfo front = map.Gates[building.FrontGate];
                map.Other(front).ZoneId.ShouldBe(ground.Id);
                map.Other(front).Side.ShouldBe(GateSide.South);
                map.Other(front).Position.ShouldBe(MathF.Round(facade.DoorCenterX * footprint / facade.Texture.GetWidth()));
            }
        }
    }

    [Test]
    public void ManyBuildingsHaveTwoRowsWithAsManyVerticalDoorwaysAsHorizontal()
    {
        int buildings = 0;
        int twoRow = 0;
        int horizontal = 0;
        int vertical = 0;
        foreach (int seed in new[] { 1, 2, 3, 4, 5, 6 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                ZoneInfo ground = map.Zones[building.Rooms[0]];
                buildings++;
                if (ground.Sections.Any(s => s.Row == 1))
                {
                    twoRow++;
                    vertical += ground.Doorways.Count(d => d.Horizontal);
                    horizontal += ground.Doorways.Count(d => !d.Horizontal);
                }
            }
        }

        twoRow.ShouldBeGreaterThan(buildings / 4);
        vertical.ShouldBeGreaterThan(0);
        vertical.ShouldBeGreaterThanOrEqualTo(horizontal / 2);
    }

    [Test]
    public void EverySectionIsReachableFromTheFrontDoorOnEveryFloor()
    {
        int checkedSections = 0;
        foreach (int seed in new[] { 1, 2, 3 })
        {
            CityMap map = CityMap.Generate(seed);
            foreach (BuildingInfo building in Ordinary(map))
            {
                foreach (ZoneInfo floor in building.Rooms.Select(id => map.Zones[id]))
                {
                    NavGrid grid = new(floor);
                    RoomSection first = floor.Sections[0];
                    Vector2 start = new((first.X0 + first.X1) / 2f, (first.Y0 + first.Y1) / 2f + 20f);
                    foreach (RoomSection section in floor.Sections.Skip(1))
                    {
                        float middle = MathF.Min(floor.Floor.End.Y - 20f, (section.Y0 + section.Y1) / 2f + 20f);
                        List<Vector2> candidates = [];
                        for (float x = section.X0 + 20f; x < section.X1 - 10f; x += 24f)
                        {
                            for (float y = section.Y0 + 20f; y < MathF.Min(section.Y1, floor.Floor.End.Y) - 10f; y += 24f)
                            {
                                Vector2 point = new(x, y);
                                if (floor.CanStand(point))
                                {
                                    candidates.Add(point);
                                }
                            }
                        }

                        // A prop may happen to sit on the exact middle of the room, so any open spot of the room that can be reached counts.
                        Vector2 center = new((section.X0 + section.X1) / 2f, middle);
                        bool reachable = candidates.OrderBy(c => c.DistanceTo(center)).Take(12).Any(c => grid.FindPath(start, c, 100000) != null);
                        reachable.ShouldBeTrue($"{building.Type} {building.Name} section {section.Row} {section.X0}");
                        checkedSections++;
                    }
                }
            }
        }

        checkedSections.ShouldBeGreaterThan(20);
    }
}
