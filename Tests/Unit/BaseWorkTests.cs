namespace Markwardt.ZombieSurvival;

public class BaseWorkTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ASurvivorWhoMissedMealsSlumpsAndHoldsAnEmptyBowl()
    {
        BaseCrewRules.HungerLean(0).ShouldBe(0f);
        BaseCrewRules.HungerLean(1).ShouldBeLessThan(BaseCrewRules.HungerLean(2));
        BaseCrewRules.HungerLean(9).ShouldBe(BaseCrewRules.HungerLean(2));
        BaseCrewRules.HungerSquash(0).ShouldBe(1f);
        BaseCrewRules.HungerSquash(2).ShouldBeLessThan(1f);
        BaseCrewRules.BowlFor(0).ShouldBe(CrewTool.Bowl);
        BaseCrewRules.BowlFor(1).ShouldBe(CrewTool.EmptyBowl);
    }

    [Test]
    public void ASpecialistWorksTheirPostInTheWorkingHours()
    {
        BaseCrewRules.SpecialistActivity(Specialist.Scientist, RoutineActivity.Chatting, 10f).ShouldBe(RoutineActivity.Tending);
        BaseCrewRules.SpecialistActivity(Specialist.Engineer, RoutineActivity.Resting, 10f).ShouldBe(RoutineActivity.Crafting);
        BaseCrewRules.SpecialistActivity(Specialist.Scout, RoutineActivity.Chatting, 10f).ShouldBe(RoutineActivity.Guarding);
        BaseCrewRules.SpecialistActivity(Specialist.Demolitions, RoutineActivity.Chatting, 10f).ShouldBe(RoutineActivity.Chatting);
        BaseCrewRules.SpecialistActivity(Specialist.Scientist, RoutineActivity.Sleeping, 10f).ShouldBe(RoutineActivity.Sleeping);
        BaseCrewRules.SpecialistActivity(Specialist.Scientist, RoutineActivity.Eating, 12.5f).ShouldBe(RoutineActivity.Eating);
        BaseCrewRules.SpecialistActivity(Specialist.Scientist, RoutineActivity.Chatting, 20f).ShouldBe(RoutineActivity.Chatting);
        BaseCrewRules.SpecialistActivity(null, RoutineActivity.Chatting, 10f).ShouldBe(RoutineActivity.Chatting);
        BaseCrewRules.PoseOf(RoutineActivity.Tending, 10f, Specialist.Scientist).ShouldBe(CrewPose.Study);
        BaseCrewRules.PoseOf(RoutineActivity.Guarding, 10f, Specialist.Scout).ShouldBe(CrewPose.Watch);
        BaseCrewRules.ToolOf(CrewPose.Study, SurvivorRole.Idle).ShouldBe(CrewTool.Flask);
        BaseCrewRules.ToolOf(CrewPose.Hammer, SurvivorRole.Idle, Specialist.Engineer).ShouldBe(CrewTool.Wrench);
        BaseStages.StationsFor(RoutineActivity.Tending, SurvivorRole.Idle, SurvivorTrade.Nurse, Specialist.Scientist).ShouldBe([BaseProp.LabBench, BaseProp.ApothecaryShelf, BaseProp.DressingTable]);
        BaseStages.StationsFor(RoutineActivity.Guarding, SurvivorRole.Idle, SurvivorTrade.Nurse, Specialist.Scout).ShouldContain(BaseProp.Lookout);
        CrewActor.WeaponOf(RoutineActivity.Guarding, 10f, Specialist.Scout).ShouldBe(WeaponStyle.Rifle);
    }

    [Test]
    public void AScuffleClosesInTradesBlowsAndParts()
    {
        float perHour = 30f;
        ScuffleRules.PhaseAt(5.9f, perHour).ShouldBe(ScufflePhase.None);
        ScuffleRules.PhaseAt(6.02f, perHour).ShouldBe(ScufflePhase.Close);
        ScuffleRules.PhaseAt(6.2f, perHour).ShouldBe(ScufflePhase.Fight);
        ScuffleRules.PhaseAt(6.47f, perHour).ShouldBe(ScufflePhase.Part);
        ScuffleRules.PhaseAt(6.8f, perHour).ShouldBe(ScufflePhase.None);
        ScuffleRules.Closeness(6.2f, perHour).ShouldBe(1f);
        ScuffleRules.Closeness(6.05f, perHour).ShouldBeInRange(0.01f, 0.99f);
        ScuffleRules.Closeness(7f, perHour).ShouldBe(0f);
        float a = ScuffleRules.StandX(100f, 300f, 1f);
        float b = ScuffleRules.StandX(300f, 100f, 1f);
        Math.Abs(a - b).ShouldBe(ScuffleRules.FightGap, 0.01f);
        ScuffleRules.StandX(100f, 300f, 0f).ShouldBe(100f);
        ScuffleRules.Blow(0.1f).ShouldBe(0);
        ScuffleRules.Blow(ScuffleRules.BlowEvery + 0.1f).ShouldBe(1);
    }

    [Test]
    public void TheStashShowsGapsOnlyAfterALoss()
    {
        BaseStages.StashLook(100, 100f).ShouldBe(BaseStages.StashStage(100));
        BaseStages.StashLook(40, 100f).ShouldBe(BaseStages.StashStage(40) + 3);
        BaseStages.StashLook(0, 100f).ShouldBe(0);
        BaseStages.StashLook(8, 10f).ShouldBe(BaseStages.StashStage(8));
        BaseStages.StashPeak(50f, 80, 1f).ShouldBe(80f);
        float fading = BaseStages.StashPeak(100f, 40, 10f);
        fading.ShouldBeLessThan(100f);
        fading.ShouldBeGreaterThan(40f);
        BaseStages.StashPeak(100f, 40, 100000f).ShouldBe(40f);
        for (int look = 0; look < BasePropArt.Stages(BaseProp.Stash); look++)
        {
            BasePropArt.Paint(BaseProp.Stash, 0, look).Width.ShouldBeGreaterThan(0);
        }

        BasePropArt.Stages(BaseProp.Stash).ShouldBe(BaseStages.RansackedStash + 1);
        HashSet<string> seen = [];
        for (int look = 0; look < BaseStages.StashStages; look++)
        {
            seen.Add(Convert.ToHexString(BasePropArt.Paint(BaseProp.Stash, 0, look).Image.GetData())).ShouldBeTrue($"stash look {look}");
        }
    }

    [Test]
    public void TheFuelRackFollowsTheFuelInTheStash()
    {
        BaseStages.FuelStage(0).ShouldBe(0);
        BaseStages.FuelStage(2).ShouldBe(1);
        BaseStages.FuelStage(9).ShouldBe(2);
        HashSet<string> seen = [];
        for (int stage = 0; stage < BaseStages.FuelStages; stage++)
        {
            seen.Add(Convert.ToHexString(BasePropArt.Paint(BaseProp.FuelStore, 0, stage).Image.GetData())).ShouldBeTrue($"fuel look {stage}");
        }

        HashSet<string> cars = [];
        for (int stage = 0; stage < BasePropArt.Stages(BaseProp.Vehicle); stage++)
        {
            cars.Add(Convert.ToHexString(BasePropArt.Paint(BaseProp.Vehicle, 0, stage).Image.GetData())).ShouldBeTrue($"vehicle look {stage}");
        }

        foreach (bool upgraded in new[] { false, true })
        {
            RideLook worn = RideLookRules.For(RideKind.Car, 1, 30, false, true, 9);
            RideLookRules.CarOf(RideLookRules.ParkedCar(upgraded, true, worn)).ShouldBe(worn);
            RideLookRules.ParkedCar(upgraded, false, worn).ShouldBeLessThan(RideLookRules.ParkedCarStages);
        }

        RideLook boat = RideLookRules.For(RideKind.Boat, 1, 30, false, false, 9);
        RideLookRules.CraftOf(RideLookRules.ParkedCraft(boat)).ShouldBe(boat);
    }

    [Test]
    public void EatingShowsACookedDishOrARawBowl()
    {
        BaseCrewRules.PlateFor("friedeggs").ShouldBe(CrewTool.Plate);
        BaseCrewRules.PlateFor("bakedpotato").ShouldBe(CrewTool.Plate);
        BaseCrewRules.PlateFor("eggs").ShouldBe(CrewTool.RawPlate);
        BaseCrewRules.PlateFor("rawbacon").ShouldBe(CrewTool.RawPlate);
        BaseCrewRules.PlateFor("bandage").ShouldBe(CrewTool.None);
        foreach (CrewTool tool in new[] { CrewTool.Plate, CrewTool.RawPlate, CrewTool.Flask, CrewTool.EmptyBowl })
        {
            BaseDetailArt.Paint(BaseDetailArt.Tool(tool)).Width.ShouldBeGreaterThan(4);
        }

        BaseDetailArt.Paint(BaseDetailArt.Lid()).Width.ShouldBeGreaterThan(4);
        BaseDetailArt.Paint(BaseDetailArt.Parcel(1)).Width.ShouldBeGreaterThan(4);
        Convert.ToHexString(BaseDetailArt.Paint(BaseDetailArt.Tool(CrewTool.Plate)).Image.GetData()).ShouldNotBe(Convert.ToHexString(BaseDetailArt.Paint(BaseDetailArt.Tool(CrewTool.RawPlate)).Image.GetData()));
    }

    [Test]
    public void ADogEatsForSecondsAndAPartyThatHoldsStandsBraced()
    {
        DogRules.EatSeconds.ShouldBeGreaterThan(2f);
        PartyRules.Braced(true, false, false, true).ShouldBeTrue();
        PartyRules.Braced(true, true, false, true).ShouldBeFalse();
        PartyRules.Braced(true, false, false, false).ShouldBeFalse();
        PartyRules.Braced(false, false, false, true).ShouldBeFalse();
        PartyRules.HoldPosture.Squash.ShouldBeLessThan(1f);
    }

    [Test]
    public void TheHarderTheDifficultyTheGreyerTheDead()
    {
        DifficultyRules.Normal.ZombieTint.ShouldBe(Colors.White);
        DifficultyRules.All.First(d => d.Level == DifficultyLevel.Hard).ZombieTint.R.ShouldBeLessThan(1f);
        DifficultyRules.All.First(d => d.Level == DifficultyLevel.Nightmare).ZombieTint.G.ShouldBeLessThan(DifficultyRules.All.First(d => d.Level == DifficultyLevel.Hard).ZombieTint.G);
    }
}
