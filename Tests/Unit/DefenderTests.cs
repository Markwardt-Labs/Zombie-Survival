namespace Markwardt.ZombieSurvival;

public class DefenderTests(Node testScene) : TestClass(testScene)
{
    private static SurvivorMember Member(int id, SurvivorRole role)
        => new() { Id = id, Name = $"M{id}", Role = role };

    [Test]
    public void OnlyGuardsStandInTheLineLowestIdFirst()
    {
        List<SurvivorMember> members = [Member(9, SurvivorRole.Guard), Member(2, SurvivorRole.Guard), Member(5, SurvivorRole.Farmer), Member(4, SurvivorRole.Guard)];

        DefenderPlan.Select(members).Select(m => m.Id).ShouldBe([2, 4, 9]);
    }

    [Test]
    public void TheLineIsCappedAtTheMostDefenders()
    {
        List<SurvivorMember> members = [.. Enumerable.Range(1, 12).Select(i => Member(i, SurvivorRole.Guard))];

        List<SurvivorMember> line = DefenderPlan.Select(members);

        line.Count.ShouldBe(DefenderPlan.MaxDefenders);
        line.Select(m => m.Id).ShouldBe(Enumerable.Range(1, DefenderPlan.MaxDefenders));
    }

    [Test]
    public void NoGuardsMeansNoLine()
    {
        DefenderPlan.Select([Member(1, SurvivorRole.Farmer)]).ShouldBeEmpty();
        DefenderPlan.Select([]).ShouldBeEmpty();
    }

    [Test]
    public void SlotsAreEvenlySpacedAndCentredOnTheDoor()
    {
        float[] xs = [.. Enumerable.Range(0, 5).Select(i => DefenderPlan.Slot(i, 5, 400f, 100).X)];

        xs[2].ShouldBe(400f);
        for (int i = 1; i < xs.Length; i++)
        {
            (xs[i] - xs[i - 1]).ShouldBe(DefenderPlan.Spacing);
        }

        DefenderPlan.Slot(0, 5, 400f, 100).Y.ShouldBe(100 + DefenderPlan.LineOffsetY);
    }

    [Test]
    public void AnEvenLineStraddlesTheDoor()
    {
        float left = DefenderPlan.Slot(0, 2, 400f, 100).X;
        float right = DefenderPlan.Slot(1, 2, 400f, 100).X;

        ((left + right) / 2f).ShouldBe(400f, 1f);
        (right - left).ShouldBe(DefenderPlan.Spacing, 1f);
    }

    [Test]
    public void AGuardAloneStandsAtTheDoor()
        => DefenderPlan.Slot(0, 1, 250f, 80).X.ShouldBe(250f);

    [Test]
    public void FiguresShowOnlyDuringARaidForAViewerInTheBaseStreet()
    {
        DefenderPlan.Visible(true, false, true).ShouldBeTrue();
        DefenderPlan.Visible(false, true, true).ShouldBeTrue();
        DefenderPlan.Visible(false, false, true).ShouldBeFalse();
        DefenderPlan.Visible(true, true, false).ShouldBeFalse();
    }

    [Test]
    public void TheNearestGuardsAnswerFirst()
    {
        float[] guards = [100f, 140f, 180f, 220f, 260f];

        DefenderPlan.Nearest(guards, 215f, 2).ShouldBe([3, 2]);
        DefenderPlan.Nearest(guards, 0f, 1).ShouldBe([0]);
        DefenderPlan.Nearest(guards, 1000f, 9).Count.ShouldBe(5);
        DefenderPlan.Nearest([], 50f, 2).ShouldBeEmpty();
    }

    [Test]
    public void ShortBlowsAreMeleeAndLongOnesAreShots()
    {
        DefenderPlan.IsMelee(10f).ShouldBeTrue();
        DefenderPlan.IsMelee(60f).ShouldBeTrue();
        DefenderPlan.IsMelee(61f).ShouldBeFalse();
    }
}
