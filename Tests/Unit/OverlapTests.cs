namespace Markwardt.ZombieSurvival;

public class OverlapTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Room()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Room, Width = 400, Height = 300, Floor = ZoneInfo.RoomFloor(400, 200) };
        zone.Blockers.Add(new Rect2(200f, 140f, 40f, 20f));
        return zone;
    }

    [Test]
    public void ABodyByAWallIsDrawnClearOfIt()
    {
        ZoneInfo zone = Room();
        Vector2 feet = new(zone.Floor.Position.X + 2f, 220f);
        float shift = LyingRules.Shift(zone, feet, -28f, 6f);
        shift.ShouldBeGreaterThan(0f);
        LyingRules.Overlap(zone, feet + new Vector2(shift, 0f), -28f, 6f).ShouldBe(0);
    }

    [Test]
    public void ABodyAcrossAPieceSlidesOffItAndOneInTheOpenStays()
    {
        ZoneInfo zone = Room();
        Vector2 feet = new(185f, 150f);
        float shift = LyingRules.Shift(zone, feet, -6f, 28f);
        shift.ShouldBeLessThan(0f);
        LyingRules.Overlap(zone, feet + new Vector2(shift, 0f), -6f, 28f).ShouldBe(0);
        LyingRules.Shift(zone, new Vector2(100f, 220f), -28f, 28f).ShouldBe(0f);
        Math.Abs(LyingRules.Shift(zone, new Vector2(220f, 150f), -28f, 28f)).ShouldBeLessThanOrEqualTo(LyingRules.MostShift);
    }

    [Test]
    public void APlateUnderTheMarkerGoesAboveItAndAPileMovesAsOne()
    {
        Rect2 marker = new(90f, 100f, 30f, 20f);
        Rect2 low = new(80f, 105f, 40f, 11f);
        float raise = NameTagRules.Raise(low, 0, 12f, marker);
        (low.End.Y - raise).ShouldBeLessThan(marker.Position.Y);
        NameTagRules.Raise(low with { Position = low.Position - new Vector2(0f, 12f) }, 1, 12f, marker).ShouldBe(raise);
        NameTagRules.Raise(low with { Position = new Vector2(300f, 105f) }, 0, 12f, marker).ShouldBe(0f);
    }

    [Test]
    public void OnlyHammeringAndStirringNeedAPieceAndItStandsWithinReach()
    {
        foreach (NpcIdlePose pose in Enum.GetValues<NpcIdlePose>())
        {
            WorkStand.Needs(pose).ShouldBe(pose is NpcIdlePose.Hammer or NpcIdlePose.Stir);
        }

        foreach (NpcIdlePose pose in new[] { NpcIdlePose.Hammer, NpcIdlePose.Stir })
        {
            WorkStand.Offset(pose).ShouldBeInRange(10, 22);
            WorkStandArt.Paint(pose).ShouldNotBeNull();
        }
    }

    [Test]
    public void TheSeeThroughCoverReachesPastBothEdgesOfThePicture()
        => OcclusionRules.Range.ShouldBeGreaterThan(CameraRules.ViewSize.X / 2f);
}
