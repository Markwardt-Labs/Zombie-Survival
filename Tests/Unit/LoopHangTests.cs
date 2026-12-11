namespace Markwardt.ZombieSurvival;

/// <summary>Washing, bunting and hanging signs are never drawn across the name of a building.</summary>
public class LoopHangTests(Node testScene) : TestClass(testScene)
{
    private static readonly Rect2 front = new(0f, 0f, 200f, 150f);

    private static readonly Rect2 board = new(40f, 60f, 100f, 14f);

    [Test]
    public void ElectricLoopsNeedPowerAndFlamesDoNot()
    {
        AmbientLoops.NeedsPower(AmbientLoopKind.NeonFlicker).ShouldBeTrue();
        AmbientLoops.NeedsPower(AmbientLoopKind.TrafficCycle).ShouldBeTrue();
        AmbientLoops.NeedsPower(AmbientLoopKind.Flame).ShouldBeFalse();
        AmbientLoops.NeedsPower(AmbientLoopKind.BuoyLight).ShouldBeFalse();
    }

    [Test]
    public void ALoopClearOfTheBoardStaysWhereItWasPlanned()
        => LoopHang.Clear(new Vector2(60f, 90f), new Vector2(30f, 16f), [board], front).ShouldBe(new Vector2(60f, 90f));

    [Test]
    public void ALoopAcrossTheBoardHangsUnderIt()
    {
        Vector2? at = LoopHang.Clear(new Vector2(60f, 66f), new Vector2(30f, 16f), [board], front);
        at.ShouldBe(new Vector2(60f, board.End.Y + 1f));
        board.Intersects(new Rect2(at!.Value, 30f, 16f)).ShouldBeFalse();
    }

    [Test]
    public void ALoopWithNoRoomUnderTheBoardGoesBesideIt()
    {
        Rect2 low = new(40f, 110f, 100f, 14f);
        LoopHang.Clear(new Vector2(60f, 112f), new Vector2(30f, 16f), [low], front).ShouldBe(new Vector2(low.End.X + 2f, 112f));
    }

    [Test]
    public void ALoopWithNowhereClearIsNotHung()
        => LoopHang.Clear(new Vector2(0f, 120f), new Vector2(200f, 40f), [new Rect2(0f, 20f, 200f, 120f)], front).ShouldBeNull();

    [Test]
    public void LoopsOnTheStreetSortBehindWhatStandsInFrontOfThem()
    {
        AmbientLoops.WallFoot.ShouldBeGreaterThanOrEqualTo(CityMap.BaseY);
        AmbientLoops.WallFoot.ShouldBeLessThan(CityMap.FloorTop);
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel))
            {
                foreach (AmbientLoop loop in AmbientLoops.Plan(city, zone))
                {
                    if (loop.Kind is AmbientLoopKind.NeonFlicker or AmbientLoopKind.Clothesline or AmbientLoopKind.Bunting or AmbientLoopKind.HangingSign or AmbientLoopKind.HangingLantern or AmbientLoopKind.HangingPlant && loop.Foot > 0f && zone.StreetProps.All(p => p.Position.Y != loop.Foot))
                    {
                        loop.Foot.ShouldBe(AmbientLoops.WallFoot);
                    }

                    if (loop.Kind is AmbientLoopKind.Flame or AmbientLoopKind.Steam or AmbientLoopKind.Campfire or AmbientLoopKind.FountainSplash)
                    {
                        zone.StreetProps.ShouldContain(p => p.Position.Y == loop.Foot);
                    }
                }
            }
        }
    }

}
