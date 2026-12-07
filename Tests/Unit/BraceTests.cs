namespace Markwardt.ZombieSurvival;

public class BraceTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FurnitureAddsHealthAndPullingItAwayNeverMendsADamagedDoor()
    {
        DoorState door = new(70f);
        door.AddBrace(4, 1).ShouldBeTrue();
        door.Braced.ShouldBeTrue();
        door.MaxHealth.ShouldBe(70f + DoorState.BraceHealth);
        door.Health.ShouldBe(door.MaxHealth);
        door.Hit(100f);
        door.RemoveBrace().ShouldBeTrue();
        door.Braced.ShouldBeFalse();
        door.Health.ShouldBeLessThan(door.MaxHealth);
        door.Health.ShouldBeGreaterThan(0f);
        door.AddBrace(4, 1);
        door.RemoveBrace();
        door.Health.ShouldBeLessThan(70f);
    }

    [Test]
    public void BreakingABracedDoorSmashesTheFurniture()
    {
        DoorState door = new(70f);
        door.AddBrace(7, -1);
        door.Hit(10000f).ShouldBeTrue();
        door.Broken.ShouldBeTrue();
        door.Braced.ShouldBeFalse();
        door.WreckedProp.ShouldBe(7);
    }

    [Test]
    public void ABrokenOrAlreadyBracedDoorTakesNoFurniture()
    {
        DoorState door = new(70f);
        door.AddBrace(1, 1);
        door.AddBrace(2, 1).ShouldBeFalse();
        DoorState broken = new(70f);
        broken.Hit(500f);
        broken.AddBrace(1, 1).ShouldBeFalse();
    }

    [Test]
    public void BraceStateSurvivesSavingAndLoading()
    {
        DoorState door = new(70f);
        door.AddBrace(3, -1);
        DoorState loaded = new(70f);
        loaded.Load(door.ToSave());
        loaded.BraceProp.ShouldBe(3);
        loaded.BraceSide.ShouldBe(-1);
        loaded.Health.ShouldBe(door.Health);
        DoorState wrecked = new(70f);
        wrecked.AddBrace(5, 1);
        wrecked.Hit(10000f);
        DoorState again = new(70f);
        again.Load(wrecked.ToSave());
        again.WreckedProp.ShouldBe(5);
        again.Broken.ShouldBeTrue();
    }

    [Test]
    public void OnlyPlainHeavyFurnitureCanBePushedAndHidingPlacesCannot()
    {
        PropCatalog.All.Count(p => p.Pushable).ShouldBeGreaterThan(8);
        PropCatalog.All.Where(p => p.Pushable).ShouldAllBe(p => p.Container == ContainerKind.None && !p.Shelter && p.Blocks && p.Width >= 30);
        PropCatalog.Get("wardrobe").Pushable.ShouldBeFalse();
        PropCatalog.Get("wardrobe").Shelter.ShouldBeTrue();
        PropCatalog.Get("sofa").Pushable.ShouldBeTrue();
    }

    [Test]
    public void PushedFurnitureStandsAgainstTheDoorOnTheChosenSide()
    {
        PropDef def = PropCatalog.Get("sofa");
        Doorway side = new(300f, 150f, 28f);
        BraceGeometry.AtDoorway(def, side, 1).X.ShouldBeGreaterThan(300f);
        BraceGeometry.AtDoorway(def, side, -1).X.ShouldBeLessThan(300f);
        Doorway cross = new(300f, 226f, 28f, true);
        BraceGeometry.AtDoorway(def, cross, 1).Y.ShouldBeGreaterThan(226f);
        BraceGeometry.AtDoorway(def, cross, -1).Y.ShouldBeLessThan(226f);
        Rect2 block = BraceGeometry.Block(def, 300f, 226f);
        block.GetCenter().X.ShouldBe(300f);
    }

    [Test]
    public void ShelterRulesNameTheHidingPlaces()
    {
        Shelters.IsInterior("wardrobe").ShouldBeTrue();
        Shelters.IsInterior("sofa").ShouldBeFalse();
        Shelters.IsStreet("dumpster").ShouldBeTrue();
        Shelters.IsStreet("lamp_post").ShouldBeFalse();
        Shelters.SafeDistance.ShouldBeGreaterThan(Shelters.FindDistance * 4f);
    }
}
