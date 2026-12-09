namespace Markwardt.ZombieSurvival;

public class BaseStageTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ASpecimenJarStandsForEachFinishedPower()
    {
        BaseStages.JarStage(0).ShouldBe(0);
        BaseStages.JarStage(3).ShouldBe(3);
        BaseStages.JarStage(40).ShouldBe(BaseStages.JarStages - 1);
        Enum.GetValues<ZombiePower>().Length.ShouldBeLessThanOrEqualTo(BaseStages.JarStages - 1);
    }

    [Test]
    public void CropsGrowThroughTheDayAndAreRipeAtNight()
    {
        BaseStages.CropStage(7f).ShouldBe(0);
        BaseStages.CropStage(10f).ShouldBe(1);
        BaseStages.CropStage(15f).ShouldBe(2);
        BaseStages.CropStage(19f).ShouldBe(3);
        BaseStages.CropStage(2f).ShouldBe(3);
    }

    [Test]
    public void TheStashPileGrowsWithItsStock()
    {
        BaseStages.StashStage(0).ShouldBe(0);
        BaseStages.StashStage(5).ShouldBe(1);
        BaseStages.StashStage(60).ShouldBe(2);
        BaseStages.StashStage(500).ShouldBe(3);
        BaseStages.FoodLow(3, 4).ShouldBeTrue();
        BaseStages.FoodLow(30, 4).ShouldBeFalse();
    }

    [Test]
    public void BarrelsFillInTheRainOnly()
    {
        BaseStages.BarrelStage(0f).ShouldBe(0);
        BaseStages.BarrelStage(10f).ShouldBe(1);
        BaseStages.BarrelStage(30f).ShouldBe(2);
        BaseStages.BarrelStage(70f).ShouldBe(3);
        BaseStages.BarrelFill(false, true).ShouldBe(0f);
        BaseStages.BarrelFill(true, true).ShouldBeGreaterThan(BaseStages.BarrelFill(true, false));
    }

    [Test]
    public void WallsAndGatesBreakInStagesAsHealthFalls()
    {
        BaseStages.DamageStage(100f, 100f).ShouldBe(0);
        BaseStages.DamageStage(60f, 100f).ShouldBe(1);
        BaseStages.DamageStage(20f, 100f).ShouldBe(2);
        BaseStages.DamageStage(0f, 100f).ShouldBe(3);
    }

    [Test]
    public void LampsLightAtNightAndGoOutInAnOutageWithoutAGenerator()
    {
        BaseStages.LampLit(0.9f, false, false).ShouldBeFalse();
        BaseStages.LampLit(0.1f, false, false).ShouldBeTrue();
        BaseStages.LampLit(0.1f, true, false).ShouldBeFalse();
        BaseStages.LampLit(0.1f, true, true).ShouldBeTrue();
    }

    [Test]
    public void StationsAndWorkFollowTheHour()
    {
        BaseStages.Working(BaseProp.Stove, 12f, false).ShouldBeTrue();
        BaseStages.Working(BaseProp.Stove, 15f, false).ShouldBeFalse();
        BaseStages.Working(BaseProp.Forge, 10f, false).ShouldBeTrue();
        BaseStages.Working(BaseProp.Forge, 22f, false).ShouldBeFalse();
        BaseStages.Working(BaseProp.LabBench, 10f, false).ShouldBeFalse();
        BaseStages.Working(BaseProp.LabBench, 10f, true).ShouldBeTrue();
        BaseStages.StationsFor(RoutineActivity.Cooking, SurvivorRole.Crafter, SurvivorTrade.Cook).ShouldContain(BaseProp.Stove);
        BaseStages.StationsFor(RoutineActivity.Farming, SurvivorRole.Farmer, SurvivorTrade.Cook).ShouldContain(BaseProp.Planters);
        BaseStages.StationsFor(RoutineActivity.Chatting, SurvivorRole.Farmer, SurvivorTrade.Cook).ShouldBeEmpty();
    }

    [Test]
    public void SleepersFillTheBedsThereAre()
    {
        BaseStages.Sleepers(5, 3).ShouldBe(3);
        BaseStages.Sleepers(1, 3).ShouldBe(1);
        BaseStages.Sleepers(2, 0).ShouldBe(0);
    }

    [Test]
    public void OutpostFlagsReadFromTheirState()
    {
        BaseStages.FlagOf(true, true, true, false).ShouldBe(OutpostFlag.Lost);
        BaseStages.FlagOf(false, true, true, true).ShouldBe(OutpostFlag.Blocked);
        BaseStages.FlagOf(false, false, true, false).ShouldBe(OutpostFlag.Empty);
        BaseStages.FlagOf(false, true, true, false).ShouldBe(OutpostFlag.Linked);
        BaseStages.FlagOf(false, true, false, false).ShouldBe(OutpostFlag.Cut);
    }

    [Test]
    public void OutpostMarkersFollowTheFlagAndSourcesShowOnlyWhenConnected()
    {
        BaseMarkerPlan.ForOutpost(false, OutpostFlag.Cut).ShouldBe([MarkerPiece.FlagCut, MarkerPiece.Keeper]);
        BaseMarkerPlan.ForOutpost(true, OutpostFlag.Blocked).ShouldBe([MarkerPiece.Lantern, MarkerPiece.FlagBlocked]);
        BaseMarkerPlan.ForOutpost(false, OutpostFlag.Empty).ShouldBe([MarkerPiece.Flag]);
        BaseMarkerPlan.ForOutpost(false, OutpostFlag.Linked).ShouldBe([MarkerPiece.Flag, MarkerPiece.Keeper]);
        BaseMarkerPlan.ForSource(false).ShouldBe([MarkerPiece.SourceSign]);
        BaseMarkerPlan.ForSource(true).ShouldBe([MarkerPiece.SourceSign, MarkerPiece.SourceBanner]);
    }
}
