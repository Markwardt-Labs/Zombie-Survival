namespace Markwardt.ZombieSurvival;

public class ProjectStageTests(Node testScene) : TestClass(testScene)
{
    private static ProjectState State(bool built = false, bool unlocked = false, bool funded = false, bool generator = false, bool outage = false, float hour = 12f, bool researching = false)
        => new(built, unlocked, funded, generator, outage, hour, researching);

    [Test]
    public void AnUnknownProjectIsNotDrawn()
    {
        ProjectStage.Of(BaseProjects.Kitchen, State()).ShouldBe(ProjectStage.Hidden);
        ProjectStage.Visible(BaseProjects.Kitchen, State()).ShouldBeFalse();
    }

    [Test]
    public void AProjectGrowsFromPlotToStockToBuilt()
    {
        ProjectStage.Of(BaseProjects.Garden, State(unlocked: true)).ShouldBe(ProjectStage.Staked);
        ProjectStage.Of(BaseProjects.Garden, State(unlocked: true, funded: true)).ShouldBe(ProjectStage.Stocked);
        ProjectStage.Of(BaseProjects.Garden, State(built: true, unlocked: true)).ShouldBe(ProjectStage.Working);
        ProjectStage.Of(BaseProjects.Kitchen, State(built: true, hour: 3f)).ShouldBe(ProjectStage.Built);
    }

    [Test]
    public void ABuiltProjectNeverFallsBelowBuilt()
    {
        foreach (BaseProject project in BaseProjects.All)
        {
            foreach (float hour in new[] { 0f, 6f, 12f, 20f })
            {
                ProjectStage.Of(project.Id, State(built: true, outage: true, hour: hour)).ShouldBeGreaterThanOrEqualTo(ProjectStage.Built);
                ProjectStage.Of(project.Id, State(built: true, hour: hour)).ShouldBeLessThan(ProjectStage.Count);
            }
        }
    }

    [Test]
    public void PoweredProjectsGoDarkInAnOutageUnlessTheGeneratorRuns()
    {
        ProjectStage.Powered(BaseProjects.Floodlights, State(built: true, outage: true)).ShouldBeFalse();
        ProjectStage.Powered(BaseProjects.Floodlights, State(built: true, outage: true, generator: true)).ShouldBeTrue();
        ProjectStage.Powered(BaseProjects.Floodlights, State(built: true)).ShouldBeTrue();
        ProjectStage.Powered(BaseProjects.Kitchen, State(built: true, outage: true)).ShouldBeTrue();
        ProjectStage.Powered(BaseProjects.Floodlights, State(outage: false)).ShouldBeFalse();
        ProjectStage.Of(BaseProjects.Floodlights, State(built: true, outage: true, hour: 22f)).ShouldBe(ProjectStage.Built);
        ProjectStage.Of(BaseProjects.Floodlights, State(built: true, hour: 22f)).ShouldBe(ProjectStage.Working);
    }

    [Test]
    public void ProjectsWorkAtTheirHours()
    {
        ProjectStage.Active(BaseProjects.Kitchen, State(built: true, hour: 12f)).ShouldBeTrue();
        ProjectStage.Active(BaseProjects.Kitchen, State(built: true, hour: 15f)).ShouldBeFalse();
        ProjectStage.Active(BaseProjects.Forge, State(built: true, hour: 9f)).ShouldBeTrue();
        ProjectStage.Active(BaseProjects.Forge, State(built: true, hour: 23f)).ShouldBeFalse();
        ProjectStage.Active(BaseProjects.Laboratory, State(built: true, researching: true)).ShouldBeTrue();
        ProjectStage.Active(BaseProjects.Laboratory, State(built: true)).ShouldBeFalse();
        ProjectStage.Active(BaseProjects.Forge, State(unlocked: true, funded: true, hour: 9f)).ShouldBeFalse();
    }
}
