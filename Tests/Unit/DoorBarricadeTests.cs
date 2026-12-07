namespace Markwardt.ZombieSurvival;

public class DoorBarricadeTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ABarricadeCanBeTakenOffAnUnbrokenDoor()
    {
        DoorState door = new(100f);
        door.AddBarricade();
        door.AddBarricade();
        door.RemoveBarricade().ShouldBeTrue();
        door.Barricade.ShouldBe(1);
        door.Health.ShouldBeLessThanOrEqualTo(door.MaxHealth);
        door.RemoveBarricade().ShouldBeTrue();
        door.Barricade.ShouldBe(0);
        door.RemoveBarricade().ShouldBeFalse();
        door.Broken.ShouldBeFalse();
    }

    [Test]
    public void ABrokenDoorKeepsItsBarricadeWreckage()
    {
        DoorState door = new(100f);
        door.AddBarricade();
        door.Hit(10000f);
        door.RemoveBarricade().ShouldBeFalse();
        door.Barricade.ShouldBe(1);
    }

    [Test]
    public void AddingAndRemovingABarricadeNeverMendsADamagedDoor()
    {
        DoorState door = new(100f);
        door.Hit(70f);
        float before = door.Health;
        door.AddBarricade();
        door.RemoveBarricade();
        door.Health.ShouldBeLessThanOrEqualTo(before);
    }

    [Test]
    public void ABarricadedStairwellDoorBlocksUseUntilItIsOpenedOrBroken()
    {
        DoorState door = new(70f);
        door.Passable.ShouldBeFalse();
        door.AddBarricade();
        door.Passable.ShouldBeFalse();
        door.Open = true;
        door.Passable.ShouldBeTrue();
        door.Open = false;
        door.Hit(10000f);
        door.Passable.ShouldBeTrue();
    }

    [Test]
    public void EveryStairsGateOfTheSharedCitiesKeysAnExistingDoor()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (GateInfo gate in map.Gates.Where(g => g.IsStairs))
            {
                map.HasDoor(gate.DoorId).ShouldBeTrue();
                map.DoorwayOf(gate.DoorId).ShouldBeNull();
            }
        }
    }

    [Test]
    public void EveryFacadeReportsWhereItsDoorLeafIsAndPaintsNoBoards()
    {
        foreach (BuildingType type in Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor))
        {
            BuildingKind kind = Enum.Parse<BuildingKind>(type.ToString());
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int ruin = 0; ruin <= 3; ruin++)
            {
                FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 5 + ruin, Width = range.X + 10, Ruin = ruin });
                Rect2I leaf = facade.DoorOpening;
                leaf.Size.X.ShouldBeGreaterThan(8);
                leaf.Size.Y.ShouldBeGreaterThan(20);
                leaf.Position.X.ShouldBeGreaterThanOrEqualTo(0);
                (leaf.End.X).ShouldBeLessThanOrEqualTo(facade.Size.X);
                (leaf.End.Y).ShouldBeLessThanOrEqualTo(facade.Size.Y);
                Math.Abs(leaf.Position.X + (leaf.Size.X / 2) - facade.DoorCenterX).ShouldBeLessThanOrEqualTo(2);
                facade.Openings.ShouldAllBe(o => o.Width > 0);
            }
        }
    }
}
