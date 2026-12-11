namespace Markwardt.ZombieSurvival;

public class BaseCrewTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EachActivityHasItsPoseAndTool()
    {
        BaseCrewRules.PoseOf(RoutineActivity.Farming, 9f).ShouldBe(CrewPose.Hoe);
        BaseCrewRules.PoseOf(RoutineActivity.Crafting, 9f).ShouldBe(CrewPose.Hammer);
        BaseCrewRules.PoseOf(RoutineActivity.Tending, 9f).ShouldBe(CrewPose.Dress);
        BaseCrewRules.PoseOf(RoutineActivity.Cooking, 9f).ShouldBe(CrewPose.Stir);
        BaseCrewRules.PoseOf(RoutineActivity.Eating, 12.5f).ShouldBe(CrewPose.Eat);
        BaseCrewRules.PoseOf(RoutineActivity.Chatting, 9f).ShouldBe(CrewPose.Stand);
        BaseCrewRules.ToolOf(CrewPose.Hammer, SurvivorRole.Crafter).ShouldBe(CrewTool.Hammer);
        BaseCrewRules.ToolOf(CrewPose.Hammer, SurvivorRole.Engineer).ShouldBe(CrewTool.Wrench);
        BaseCrewRules.ToolOf(CrewPose.Hoe, SurvivorRole.Farmer).ShouldBe(CrewTool.Hoe);
        BaseCrewRules.ToolOf(CrewPose.Stand, SurvivorRole.Farmer).ShouldBe(CrewTool.None);
        BaseCrewRules.Bends(CrewPose.Hoe).ShouldBeTrue();
        BaseCrewRules.Bends(CrewPose.Hammer).ShouldBeFalse();
    }

    [Test]
    public void GuardsPatrolByDayAndStandWatchAtNight()
    {
        BaseCrewRules.PoseOf(RoutineActivity.Guarding, 10f).ShouldBe(CrewPose.Patrol);
        BaseCrewRules.PoseOf(RoutineActivity.Guarding, 23f).ShouldBe(CrewPose.Watch);
        BaseCrewRules.Armed(CrewPose.Patrol).ShouldBeTrue();
        BaseCrewRules.Armed(CrewPose.Watch).ShouldBeTrue();
        BaseCrewRules.Armed(CrewPose.Hoe).ShouldBeFalse();
        CrewActor.WeaponOf(RoutineActivity.Guarding, 23f).ShouldBe(WeaponStyle.Rifle);
        CrewActor.WeaponOf(RoutineActivity.Farming, 9f).ShouldBe(WeaponStyle.None);
    }

    [Test]
    public void ThePatrolStaysOnItsShortBeatAndPauses()
    {
        bool walked = false;
        bool paused = false;
        for (float t = 0f; t < 60f; t += 0.25f)
        {
            (float offset, bool walking, bool right) = BaseCrewRules.Patrol(3, t);
            Math.Abs(offset).ShouldBeLessThanOrEqualTo(BaseCrewRules.PatrolRange + 0.01f);
            walked |= walking;
            paused |= !walking;
            if (!walking)
            {
                Math.Abs(Math.Abs(offset) - BaseCrewRules.PatrolRange).ShouldBeLessThan(0.01f);
            }
        }

        walked.ShouldBeTrue();
        paused.ShouldBeTrue();
        BaseCrewRules.Patrol(1, 5f).ShouldBe(BaseCrewRules.Patrol(1, 5f));
    }

    [Test]
    public void ToolSwingsNeverFlashAndTheHammerStrikes()
    {
        foreach (CrewPose pose in Enum.GetValues<CrewPose>())
        {
            BaseCrewRules.SwingRate(pose).ShouldBeLessThanOrEqualTo(2f);
        }

        bool struck = false;
        for (float t = 0f; t < 3f; t += 0.02f)
        {
            struck |= BaseCrewRules.Strikes(CrewPose.Hammer, t);
            BaseCrewRules.Strikes(CrewPose.Hoe, t).ShouldBeFalse();
        }

        struck.ShouldBeTrue();
    }

    [Test]
    public void MealsAndTheHarvestFollowTheClock()
    {
        BaseCrewRules.MealTime(12.5f).ShouldBeTrue();
        BaseCrewRules.MealTime(18.5f).ShouldBeTrue();
        BaseCrewRules.MealTime(15f).ShouldBeFalse();
        BaseCrewRules.Harvested(3, 0).ShouldBeTrue();
        BaseCrewRules.Harvested(2, 3).ShouldBeFalse();
        BaseCrewRules.Harvested(0, 1).ShouldBeFalse();
        BaseCrewRules.YieldFill(7f).ShouldBe(3);
        BaseCrewRules.YieldFill(11f).ShouldBe(2);
        BaseCrewRules.YieldFill(15f).ShouldBe(1);
        BaseCrewRules.YieldFill(22f).ShouldBe(0);
        BaseCrewRules.WorksOutdoors(RoutineActivity.Farming).ShouldBeTrue();
        BaseCrewRules.WorksOutdoors(RoutineActivity.Cooking).ShouldBeFalse();
    }

    [Test]
    public void BedrollsFillTheCapacityTheBedsDoNotHold()
    {
        BaseCrewRules.ExtraBeds(2, 0).ShouldBe(2);
        BaseCrewRules.ExtraBeds(6, 4).ShouldBe(2);
        BaseCrewRules.ExtraBeds(4, 6).ShouldBe(0);
        BaseCrewRules.ExtraBeds(40, 0).ShouldBe(BaseCrewRules.MostBedrolls);
    }

    [Test]
    public void SpoiledFoodShowsOnlyWhenItIsLeftOut()
    {
        BaseStages.SpoilLevel(0, false).ShouldBe(0);
        BaseStages.SpoilLevel(5, true).ShouldBe(1);
        BaseStages.SpoilLevel(5, false).ShouldBe(2);
        BaseStages.SpoilLevel(BaseStages.SpoiledPile, false).ShouldBe(3);
        BaseStages.LarderFrost(false, false).ShouldBeTrue();
        BaseStages.LarderFrost(true, false).ShouldBeFalse();
        BaseStages.LarderFrost(true, true).ShouldBeTrue();
    }

    [Test]
    public void FortifiedOutpostsGetPlanksAndWire()
    {
        BaseMarkerPlan.Fortification(1).ShouldBe(MarkerPiece.Sandbags);
        BaseMarkerPlan.Fortification(2).ShouldBe(MarkerPiece.SandbagsPlanked);
        BaseMarkerPlan.Fortification(3).ShouldBe(MarkerPiece.SandbagsWired);
        BaseDetailArt.Paint(BaseDetailArt.Tool(CrewTool.Hoe)).Width.ShouldBeGreaterThan(4);
        foreach (CrewTool tool in Enum.GetValues<CrewTool>().Where(t => t != CrewTool.None))
        {
            PixelCanvas canvas = BaseDetailArt.Paint(BaseDetailArt.Tool(tool));
            Vector2 grip = BaseDetailArt.Grip(tool);
            grip.X.ShouldBeLessThan(canvas.Width);
            grip.Y.ShouldBeLessThan(canvas.Height);
        }
    }

    [Test]
    public void TheBaseLaysBedrollsAndTheQuietDayLanterns()
    {
        CityMap city = TestCities.Get(4);
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        BaseLayout plain = BaseLayoutPlan.ForCity(city, manor.Id, [], 4, null, BaseDayLook.None, 4);
        plain.Spots.Count(s => s.Prop == BaseProp.Bedroll).ShouldBe(4);
        BaseLayout none = BaseLayoutPlan.ForCity(city, manor.Id, [], 4, null, BaseDayLook.None, 0);
        none.Spots.Any(s => s.Prop == BaseProp.Bedroll).ShouldBeFalse();
        BaseLayout quiet = BaseLayoutPlan.ForCity(city, manor.Id, [BaseProjects.Kitchen], 4, null, BaseDayLook.Quiet, 0);
        quiet.Spots.Any(s => s.Prop == BaseProp.QuietLanterns).ShouldBeTrue();
        quiet.Spots.Select(s => (s.Prop, s.Foot)).Where(p => p.Prop is not (BaseProp.QuietLanterns or BaseProp.Laundry))
            .ShouldBe(BaseLayoutPlan.ForCity(city, manor.Id, [BaseProjects.Kitchen], 4, null, BaseDayLook.None, 0).Spots.Select(s => (s.Prop, s.Foot)));
    }

    [Test]
    public void TheVehicleBayAndBoatyardPutTheirVehiclesInTheStoreRoom()
    {
        BaseCatalog.SitesOf(BaseProjects.VehicleBay).Any(s => s.Prop == BaseProp.Vehicle).ShouldBeTrue();
        BaseCatalog.SitesOf(BaseProjects.Boatyard).Any(s => s.Prop == BaseProp.BoatStand).ShouldBeTrue();
        BaseCatalog.SitesOf(BaseProjects.Handcar).Any(s => s.Prop == BaseProp.HandcarCradle).ShouldBeTrue();
        BasePropArt.Stages(BaseProp.Vehicle).ShouldBe(RideLookRules.ParkedCarStages);
    }

    [Test]
    public void ACrewSharingOneStationNeverStandsInsideOneAnother()
    {
        List<Vector2> taken = [];
        Vector2 post = new(200f, 200f);
        for (int i = 0; i < 12; i++)
        {
            Vector2 spot = BaseCrewRules.Apart(post, taken, _ => true);
            taken.All(t => Math.Abs(t.X - spot.X) >= BaseCrewRules.RoomX || Math.Abs(t.Y - spot.Y) >= BaseCrewRules.RoomY).ShouldBeTrue($"person {i} at {spot}");
            taken.Add(spot);
        }

        taken[0].ShouldBe(post);
        BaseCrewRules.Apart(post, taken, _ => false).ShouldBe(post);
    }

    [Test]
    public void NobodyWorksTheAirAwayFromTheirStation()
    {
        foreach (CrewPose pose in new[] { CrewPose.Hoe, CrewPose.Hammer, CrewPose.Dress, CrewPose.Stir, CrewPose.Study })
        {
            BaseCrewRules.NeedsStation(pose).ShouldBeTrue();
        }

        BaseCrewRules.NeedsStation(CrewPose.Eat).ShouldBeFalse();
        BaseCrewRules.NeedsStation(CrewPose.Patrol).ShouldBeFalse();
        Vector2 bench = new(600f, 112f);
        BaseCrewRules.Reaches(bench + new Vector2(36f, 14f), bench, 56f).ShouldBeTrue();
        BaseCrewRules.Reaches(bench + new Vector2(90f, 14f), bench, 56f).ShouldBeFalse();
        BaseCrewRules.Reaches(bench + new Vector2(0f, 80f), bench, 56f).ShouldBeFalse();
    }

    [Test]
    public void WantedThingsStandOnTheSideNobodyElseDoes()
    {
        Vector2 at = new(200f, 100f);
        RequestDisplay.Side(2, at, []).ShouldBe(1f);
        RequestDisplay.Side(3, at, []).ShouldBe(-1f);
        RequestDisplay.Side(2, at, [at + new Vector2(20f, 4f)]).ShouldBe(-1f);
        RequestDisplay.Side(2, at, [at + new Vector2(20f, 40f)]).ShouldBe(1f);
        RequestDisplay.Side(2, at, [at + new Vector2(20f, 0f), at + new Vector2(-20f, 0f)]).ShouldBe(1f);
    }
}
