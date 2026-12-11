namespace Markwardt.ZombieSurvival;

public class HeldArmTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryRaisedToolIsJoinedToTheShoulderByAnArm()
    {
        float height = 45f;
        foreach (CrewTool tool in Enum.GetValues<CrewTool>().Where(FieldUseLook.Raised))
        {
            Vector2 grip = new(FieldUseLook.Reach(tool), -MathF.Round(height * FieldUseLook.Height(tool)));
            IReadOnlyList<Vector2I> arm = HeldArm.Path(height, grip);
            arm[0].ShouldBe(new Vector2I(0, -(int)MathF.Round(height * HeldArm.Shoulder)), $"{tool}");
            arm[^1].ShouldBe(new Vector2I((int)grip.X, (int)grip.Y), $"{tool}");
            for (int i = 1; i < arm.Count; i++)
            {
                Vector2I step = arm[i] - arm[i - 1];
                Math.Max(Math.Abs(step.X), Math.Abs(step.Y)).ShouldBe(1, $"{tool}: a gap in the arm");
            }
        }
    }
}
