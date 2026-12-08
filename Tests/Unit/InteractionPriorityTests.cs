namespace Markwardt.ZombieSurvival;

public class InteractionPriorityTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void NoCandidatesPickNothing()
    {
        InteractionPriority.Pick([]).ShouldBe(-1);
    }

    [Test]
    public void TheNearestTargetWins()
    {
        InteractionCandidate stranger = new(30f, InteractionImportance.Stranger);
        InteractionCandidate bedroll = new(14f, InteractionImportance.Trap);
        InteractionPriority.Pick([stranger, bedroll]).ShouldBe(1);
        InteractionPriority.Pick([bedroll, stranger]).ShouldBe(0);
    }

    [Test]
    public void AboutEqualDistancesGoToTheMoreImportantAction()
    {
        InteractionCandidate stranger = new(20f, InteractionImportance.Stranger);
        InteractionCandidate bedroll = new(20f - InteractionPriority.TieBand, InteractionImportance.Trap);
        InteractionPriority.Pick([bedroll, stranger]).ShouldBe(1);
        InteractionPriority.Pick([stranger, bedroll]).ShouldBe(0);
    }

    [Test]
    public void TargetsUnderTheFeetCountAsEqualDistance()
    {
        InteractionCandidate shelter = new(0f, InteractionImportance.Shelter);
        InteractionCandidate stranger = new(InteractionPriority.Floor - 1f, InteractionImportance.Stranger);
        InteractionPriority.Pick([shelter, stranger]).ShouldBe(1);
    }

    [Test]
    public void ABedrollNextToAStrangerIsNotHiddenWhenItIsNearer()
    {
        InteractionCandidate stranger = new(26f, InteractionImportance.Stranger);
        InteractionCandidate bedroll = new(12f, InteractionImportance.Trap);
        InteractionPriority.Beats(bedroll, stranger).ShouldBeTrue();
        InteractionPriority.Beats(stranger, bedroll).ShouldBeFalse();
    }

    [Test]
    public void TheRankOrderIsStable()
    {
        InteractionPriority.Pick([new(15f, InteractionImportance.Route), new(15f, InteractionImportance.Event), new(15f, InteractionImportance.Trap)]).ShouldBe(1);
    }

    [Test]
    public void AFollowingDogOnlyGetsTheMarkerWhenNothingElseIsInReach()
    {
        InteractionPriority.CompanionWins(true).ShouldBeFalse();
        InteractionPriority.CompanionWins(false).ShouldBeTrue();
    }
}
