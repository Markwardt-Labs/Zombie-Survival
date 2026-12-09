namespace Markwardt.ZombieSurvival;

/// <summary>The arms that reach through a barricade while the dead press at it and the wear the planks show.</summary>
public class BarricadeArmTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ArmsReachOnlyThroughABarricadeThatWasJustStruck()
    {
        BarricadeArmRules.Reaching(2, false, 10.0, 9.0).ShouldBeTrue();
        BarricadeArmRules.Reaching(0, false, 10.0, 9.9).ShouldBeFalse();
        BarricadeArmRules.Reaching(2, true, 10.0, 9.9).ShouldBeFalse();
        BarricadeArmRules.Reaching(2, false, 10.0, 10.0 - BarricadeArmRules.Hold - 0.1).ShouldBeFalse();
    }

    [Test]
    public void MoreBlowsBringMoreArmsUpToTheCap()
    {
        BarricadeArmRules.Arms(1).ShouldBe(2);
        BarricadeArmRules.Arms(4).ShouldBe(3);
        BarricadeArmRules.Arms(7).ShouldBe(4);
        BarricadeArmRules.Arms(500).ShouldBe(BarricadeArmRules.MaxArms);
    }

    [Test]
    public void PlanksWearThroughFourStagesAsTheDoorLosesHealth()
    {
        BarricadeArmRules.DamageStage(300f, 300f).ShouldBe(0);
        BarricadeArmRules.DamageStage(200f, 300f).ShouldBe(1);
        BarricadeArmRules.DamageStage(120f, 300f).ShouldBe(2);
        BarricadeArmRules.DamageStage(30f, 300f).ShouldBe(3);
        BarricadeArmRules.DamageStage(0f, 0f).ShouldBe(3);
    }

    [Test]
    public void ABlowCountsAgainAfterTheDeadHaveBeenQuiet()
    {
        DoorState door = new(200f);
        door.Press(10.0);
        door.Press(10.5);
        door.Presses.ShouldBe(2);
        door.Press(10.5 + BarricadeArmRules.Hold + 1.0);
        door.Presses.ShouldBe(1);
        door.PressedAt.ShouldBe(10.5 + BarricadeArmRules.Hold + 1.0);
    }

    [Test]
    public void TheBoardsOfEachKindOfDoorFollowTheBarricadeLevel()
    {
        Rect2 hole = new(-14, -46, 28, 46);
        BarricadeArmRules.FacadeBoards(hole, 0).ShouldBeEmpty();
        BarricadeArmRules.FacadeBoards(hole, 3).Count.ShouldBe(3);
        BarricadeArmRules.CrossBoards(60f, 2).Count.ShouldBe(2);
        BarricadeArmRules.SideBoards(56f, 3).Count.ShouldBe(3);
        BarricadeArmRules.SideBoards(56f, 9).Count.ShouldBe(3);
    }

    [Test]
    public void PatchDoorsAndTheManorGateGetPlanksAndRailsTheArmsReachThrough()
    {
        Rect2 patch = new(-20f, -12f, 40f, 8f);
        BarricadeArmRules.PatchBoards(patch, 0).ShouldBeEmpty();
        List<(Vector2 From, Vector2 To)> planks = BarricadeArmRules.PatchBoards(patch, 5);
        planks.Count.ShouldBe(DoorState.MaxBarricade);
        foreach ((Vector2 from, Vector2 to) in planks)
        {
            from.X.ShouldBeLessThan(patch.Position.X);
            to.X.ShouldBeGreaterThan(patch.End.X);
            from.Y.ShouldBe(to.Y);
            from.Y.ShouldBeInRange(patch.Position.Y, patch.End.Y);
        }

        List<(Vector2 From, Vector2 To)> rails = BarricadeArmRules.GateRails(120f, 90f);
        rails.Count.ShouldBe(3);
        rails.Select(r => r.From.Y).Distinct().Count().ShouldBe(3);
        foreach ((Vector2 from, Vector2 to) in rails)
        {
            from.X.ShouldBeGreaterThan(-60f);
            to.X.ShouldBeLessThan(60f);
            from.Y.ShouldBeInRange(-90f, 0f);
        }

        BarricadeArmRules.GateRails(0f, 0f).Count.ShouldBe(3);
    }

    [Test]
    public void TheDeadHuddleRoundTheFirstFireWithinReachAndNoOtherFire()
    {
        Vector2 zombie = new(500f, 300f);
        ZombieBehaviorRules.HuddleAt(zombie, []).ShouldBeNull();
        ZombieBehaviorRules.HuddleAt(zombie, [new Vector2(500f + ZombieBehaviorRules.HuddleRadius + 5f, 300f)]).ShouldBeNull();
        Vector2 near = new(500f + ZombieBehaviorRules.HuddleRadius - 5f, 300f);
        ZombieBehaviorRules.HuddleAt(zombie, [new Vector2(900f, 300f), near]).ShouldBe(near);
        // A band wide enough that wanderers turned away by a campfire still stand where they huddle.
        ZombieBehaviorRules.HuddleRadius.ShouldBeGreaterThan(CampfireRules.KeepOutRadius + 40f);
    }
}
