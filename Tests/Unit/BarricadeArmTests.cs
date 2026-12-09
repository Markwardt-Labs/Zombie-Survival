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
}
