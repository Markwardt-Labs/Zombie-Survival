namespace Markwardt.ZombieSurvival;

public class DoorwayDoorTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Floor(CityMap map)
        => map.Zones.First(z => z.IsRoom && z.Doorways.Any(d => !d.Horizontal));

    [Test]
    public void EveryDoorwayHasAUniqueDoorIdAboveTheGates()
    {
        CityMap map = CityMap.Generate(5);
        List<Doorway> doorways = map.Zones.SelectMany(z => z.Doorways).ToList();
        doorways.Count.ShouldBeGreaterThan(0);
        doorways.ShouldAllBe(d => d.DoorId >= CityMap.DoorwayBase);
        doorways.Select(d => d.DoorId).Distinct().Count().ShouldBe(doorways.Count);
        doorways.ShouldAllBe(d => map.HasDoor(d.DoorId));
        map.HasDoor(map.Gates.Count + 5).ShouldBeFalse();
    }

    [Test]
    public void AShutDoorBlocksTheGapAndAnOpenOneDoesNot()
    {
        CityMap map = CityMap.Generate(5);
        ZoneInfo floor = Floor(map);
        Doorway doorway = floor.Doorways.First(d => !d.Horizontal);
        Vector2 middle = new(doorway.X, doorway.Y);
        bool shut = false;
        floor.DoorShut = _ => shut;
        floor.CanStand(middle).ShouldBeTrue();
        shut = true;
        floor.CanStand(middle).ShouldBeFalse();
        floor.CanStand(middle, true).ShouldBeTrue();
        floor.LineClear(middle + new Vector2(-30, 0), middle + new Vector2(30, 0)).ShouldBeFalse();
        floor.LineClear(middle + new Vector2(-30, 0), middle + new Vector2(30, 0), true).ShouldBeTrue();
    }

    [Test]
    public void RoutesIgnoreShutDoorsSoZombiesWalkUpToThemAndBreakThem()
    {
        CityMap map = CityMap.Generate(5);
        ZoneInfo floor = Floor(map);
        Doorway doorway = floor.Doorways.First(d => !d.Horizontal);
        floor.DoorShut = _ => true;
        List<Vector2>? path = map.Navigation(floor.Id).FindPath(new Vector2(doorway.X - 40, doorway.Y), new Vector2(doorway.X + 40, doorway.Y));
        path.ShouldNotBeNull();
    }

    [Test]
    public void SwingAlternatesBetweenDoorways()
    {
        CityMap map = CityMap.Generate(5);
        List<int> swings = map.Zones.SelectMany(z => z.Doorways).Select(d => d.Swing).ToList();
        swings.ShouldContain(1);
        swings.ShouldContain(-1);
    }

    [Test]
    public void ABrokenDoorLetsEveryoneThroughAndAddsNoBarricade()
    {
        DoorState door = new(70f);
        door.Passable.ShouldBeFalse();
        door.Hit(500f);
        door.Passable.ShouldBeTrue();
        door.Barricade.ShouldBe(0);
    }

    [Test]
    public void TheDoorFaceFootprintIsTheGapAndTheHeaderStandsExactlyAboveIt()
    {
        CityMap map = CityMap.Generate(5);
        foreach (Doorway doorway in map.Zones.SelectMany(z => z.Doorways).Where(d => !d.Horizontal))
        {
            float depth = doorway.HalfWidth * 2f;
            (float footTop, float footBottom) = DoorFace.FootprintRows(depth);
            (float headTop, float headBottom) = DoorFace.HeaderRows(depth);
            (footBottom - footTop).ShouldBe(depth);
            footBottom.ShouldBe(0f);
            headBottom.ShouldBe(footTop);
            (headBottom - headTop).ShouldBe(DoorFace.DoorHeight);
        }
    }

    [Test]
    public void TheThresholdPlateIsPaleAndTheHeaderAboveItIsDark()
    {
        float sill = (DoorFace.Sill.R * 0.3f) + (DoorFace.Sill.G * 0.59f) + (DoorFace.Sill.B * 0.11f);
        float header = (DoorFace.Header.R * 0.3f) + (DoorFace.Header.G * 0.59f) + (DoorFace.Header.B * 0.11f);
        (sill - header).ShouldBeGreaterThan(0.15f);
    }
}
