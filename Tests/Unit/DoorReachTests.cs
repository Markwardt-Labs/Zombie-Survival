namespace Markwardt.ZombieSurvival;

public class DoorReachTests(Node testScene) : TestClass(testScene)
{
    private static readonly Doorway Vertical = new(100f, 200f, 20f);

    private static readonly Doorway Horizontal = new(300f, 100f, 20f, true);

    [Test]
    public void StandingInTheGapIsInReachWhateverTheDoorIsDoing()
    {
        DoorReach.InReach(Vertical, new Vector2(100f, 200f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(100f, 181f)).ShouldBeTrue();
        DoorReach.InReach(Horizontal, new Vector2(300f, 100f)).ShouldBeTrue();
        DoorReach.Distance(Vertical, new Vector2(100f, 200f)).ShouldBe(0f);
    }

    [Test]
    public void BesideAWallRunningFrontToBackBothSidesAreInReach()
    {
        DoorReach.InReach(Vertical, new Vector2(70f, 200f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(130f, 200f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(40f, 200f)).ShouldBeFalse();
        DoorReach.InReach(Vertical, new Vector2(150f, 200f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(155f, 200f)).ShouldBeFalse();
    }

    [Test]
    public void ThirtyPixelsAlongTheWallIsInReachAndFiftyIsNot()
    {
        DoorReach.InReach(Vertical, new Vector2(100f, 250f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(100f, 150f)).ShouldBeTrue();
        DoorReach.InReach(Vertical, new Vector2(100f, 270f)).ShouldBeFalse();
        DoorReach.InReach(Vertical, new Vector2(100f, 130f)).ShouldBeFalse();
        DoorReach.InReach(Horizontal, new Vector2(350f, 100f)).ShouldBeTrue();
        DoorReach.InReach(Horizontal, new Vector2(370f, 100f)).ShouldBeFalse();
    }

    [Test]
    public void InFrontOfAndBehindAWallRunningSideToSideAreInReach()
    {
        DoorReach.InReach(Horizontal, new Vector2(300f, 65f)).ShouldBeTrue();
        DoorReach.InReach(Horizontal, new Vector2(300f, 138f)).ShouldBeTrue();
        DoorReach.InReach(Horizontal, new Vector2(300f, 50f)).ShouldBeFalse();
        DoorReach.InReach(Horizontal, new Vector2(300f, 160f)).ShouldBeFalse();
        DoorReach.InReach(Horizontal, new Vector2(280f, 130f)).ShouldBeTrue();
    }

    [Test]
    public void FurnitureAgainstADoorWidensTheReachAcrossTheWall()
    {
        Vector2 far = new(190f, 200f);
        DoorReach.InReach(Vertical, far).ShouldBeFalse();
        DoorReach.InReach(Vertical, far, true).ShouldBeTrue();
    }

    [Test]
    public void DistanceIsFromTheFootprintNotItsMiddle()
    {
        DoorReach.Distance(Vertical, new Vector2(142f, 200f)).ShouldBe(30f);
        DoorReach.Distance(Vertical, new Vector2(100f, 250f)).ShouldBe(30f);
        DoorReach.Distance(Vertical, new Vector2(112f + 30f, 220f + 40f)).ShouldBe(50f);
    }

    [Test]
    public void AGateDoorIsInReachFromBesideItAndInFrontOfIt()
    {
        CityMap city = TestCities.Get(4);
        ZoneInfo zone = city.Zones.First(z => z.Gates.Any(g => g.HasDoor && !g.IsStairs));
        GateInfo gate = zone.Gates.First(g => g.HasDoor && !g.IsStairs);
        Vector2 standing = zone.Standing(gate);
        Vector2 along = gate.Side.IsHorizontalEdge ? Vector2.Right : Vector2.Down;
        DoorReach.InReach(zone, gate, standing).ShouldBeTrue();
        DoorReach.InReach(zone, gate, standing + (along * (gate.HalfWidth + 30f))).ShouldBeTrue();
        DoorReach.InReach(zone, gate, standing + (along * (gate.HalfWidth + 50f))).ShouldBeFalse();
        DoorReach.InReach(zone, gate, standing + (gate.Side.Inward * 35f)).ShouldBeTrue();
        DoorReach.InReach(zone, gate, standing + (gate.Side.Inward * 55f)).ShouldBeFalse();
    }
}
