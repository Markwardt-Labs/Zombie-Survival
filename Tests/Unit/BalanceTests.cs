namespace Markwardt.ZombieSurvival;

public class BalanceTests(Node testScene) : TestClass(testScene)
{
    private static readonly Lazy<LootSurvey> survey = new(() => LootSurvey.Build(BalanceReport.Seeds));

    private static readonly float slack = 0.12f;

    [Test]
    public void TheSurveyRollsTheRealLootTableForEveryDistrict()
    {
        survey.Value.Districts.Keys.Order().ShouldBe(Enum.GetValues<District>());
        foreach (DistrictSupply supply in survey.Value.Districts.Values)
        {
            supply.Containers.ShouldBeGreaterThan(30f, supply.District.ToString());
            supply.ItemsPerSearch.ShouldBeInRange(1.5f, 4f);
            supply.ContainersPerBuilding.ShouldBeInRange(2f, 8f);
            RouteModel.SearchesPerMinute(supply).ShouldBeInRange(0.3f, 6f, supply.District.ToString());
        }

        survey.Value.Districts[District.Medical].PerSearch.GetValueOrDefault("antibiotics").ShouldBeGreaterThan(0f);
        survey.Value.Districts[District.Industrial].PerSearch.GetValueOrDefault("bricks").ShouldBeGreaterThan(survey.Value.Districts[District.OldTown].PerSearch.GetValueOrDefault("bricks"));
    }

    [Test]
    public void EverythingTheCampaignAsksForIsInTheWorldAndNothingNeedsOverThreeHoursOfSearching()
    {
        SupplyCheck.NeverObtainable(survey.Value).ShouldBeEmpty();
        SupplyCheck.TooRare(survey.Value).ShouldBeEmpty();
        EconomyPlan.Purchases.SelectMany(p => p.Cost.Keys).Distinct().ShouldAllBe(i => ItemCatalog.Exists(i));
        foreach (Recipe recipe in Recipes.All)
        {
            recipe.Inputs.Keys.ShouldAllBe(i => ItemCatalog.Exists(i), recipe.Output);
        }
    }

    [Test]
    public void NoItemIsAskedForMoreThanTheWorldCanSpare()
    {
        foreach (ItemCoverage coverage in SupplyCheck.Coverage(survey.Value))
        {
            coverage.Supply.ShouldBeGreaterThan(0f, coverage.Item);
            coverage.Load.ShouldBeLessThanOrEqualTo(SupplyCheck.MaxLoad + slack, coverage.Item);
        }

        SupplyCheck.Unused(survey.Value).Count.ShouldBeLessThanOrEqualTo(2);
    }

    [Test]
    public void ProjectsGetCostlierWithTheirGroup()
    {
        double Average(int group)
            => EconomyPlan.Purchases.Where(p => p.Group == group && BaseProjects.Find(p.Id) != null).Average(p => p.Cost.Values.Sum());

        for (int group = 2; group <= SourceCatalog.GroupCount; group++)
        {
            Average(group).ShouldBeGreaterThanOrEqualTo(Average(group - 1) * 0.95, $"group {group}");
        }

        Average(5).ShouldBeGreaterThan(Average(1) * 2);
        foreach (BaseProject project in BaseProjects.All)
        {
            EconomyPlan.GroupOf(project).ShouldBeInRange(1, SourceCatalog.GroupCount);
        }
    }

    [Test]
    public void TheCampaignIsPacedWithinTheTargetsAndInOrder()
    {
        EconomyResult result = EconomyModel.Run(survey.Value);
        result.Milestones.ShouldAllBe(m => m.Minute != null);
        result.Milestones.ShouldAllBe(m => m.OnTime && !m.TooQuick, string.Join(", ", result.Milestones.Where(m => !m.OnTime || m.TooQuick).Select(m => $"{m.Milestone.Name} {m.Minute}")));
        result.Milestones.Select(m => m.Minute!.Value).ShouldBeInOrder();
        result.Purchases.ShouldAllBe(p => p.Minute != null);
        result.Purchases.Where(p => p.Lag != null).ShouldAllBe(p => p.Lag <= 90f, string.Join(", ", result.Purchases.Where(p => p.Lag > 90f).Select(p => $"{p.Purchase.Name} {p.Lag}")));

        EconomyResult slow = EconomyModel.Run(survey.Value, 0.25f);
        slow.Milestones.ShouldAllBe(m => m.Minute != null);
        slow.Milestones[^1].Minute!.Value.ShouldBeLessThanOrEqualTo(EconomyPlan.Milestones[^1].LatestMinutes);
        slow.Milestones.Select(m => m.Minute!.Value).ShouldBeInOrder();
    }

    [Test]
    public void LootingOutTheSuburbsTakesAboutAnHourAndAHalfWhileTheWholeCityTakesDays()
    {
        DistrictSupply suburbs = survey.Value.Districts[District.Suburbs];
        RouteModel.MinutesToExhaust(suburbs).ShouldBeInRange(60f, 180f);
        survey.Value.Districts.Values.Sum(d => RouteModel.MinutesToExhaust(d)).ShouldBeGreaterThan(360f);
        RouteModel.SecondsPerSearch(survey.Value.Districts[District.OldTown]).ShouldBeGreaterThan(RouteModel.SecondsPerSearch(suburbs));
    }

    [Test]
    public void AThirdOfTheRosterFarmingKeepsEverybodyFedAndNoFarmingDrains()
    {
        int regular = SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + 6;
        int third = (int)MathF.Ceiling(regular / 3f);
        UpkeepOutcome farmed = UpkeepModel.SimulateWorst(regular, 4, third, true, 0f, 360f);
        farmed.Sustained.ShouldBeTrue();
        farmed.Stash.ShouldBeGreaterThan(0f);
        UpkeepModel.SimulateWorst(5, 0, 2, true, 0f, 360f).Sustained.ShouldBeTrue();
        UpkeepModel.SimulateWorst(regular, 4, 0, true, 0f, 360f).Sustained.ShouldBeFalse();
        UpkeepModel.SimulateWorst(regular, 4, 0, true, UpkeepModel.LootFoodPerMinute(survey.Value, 0.25f), 360f).Sustained.ShouldBeFalse();
        UpkeepModel.FarmersNeeded(regular + 4, true).ShouldBeLessThanOrEqualTo(third);
        UpkeepModel.FarmPerMinute(1, true).ShouldBeGreaterThan(UpkeepModel.FarmPerMinute(1, false));
        UpkeepModel.UpkeepPerMinute(regular + 4).ShouldBeGreaterThan(UpkeepModel.UpkeepPerMinute(5));
    }

    [Test]
    public void TheGardenAddsToEveryHarvest()
    {
        UpkeepOutcome with = UpkeepModel.Simulate(2, 0, 0, true, 0f, 240f);
        UpkeepOutcome without = UpkeepModel.Simulate(2, 0, 0, false, 0f, 240f);
        with.FarmPerMinute.ShouldBeGreaterThan(0f);
        without.FarmPerMinute.ShouldBe(0f);
        with.Left.ShouldBe(0);
        without.Left.ShouldBe(2);
    }

    [Test]
    public void ARaidIsHeldByAModestDefenseAndNotByABareBase()
    {
        foreach (int group in Enumerable.Range(1, SourceCatalog.GroupCount))
        {
            BaseBuild modest = RaidModel.Reasonable(group);
            RaidModel.Raid(modest, false).Held.ShouldBeTrue(modest.Name);
            RaidModel.Raid(modest, true).Held.ShouldBeTrue(modest.Name);
            BaseBuild bare = RaidModel.Bare(group);
            bare.Threat.ShouldBeGreaterThan(0, bare.Name);
            RaidModel.Raid(bare, false).Held.ShouldBeFalse(bare.Name);
            RaidModel.Raid(bare, true).Held.ShouldBeFalse(bare.Name);
            RaidModel.Reasonable(group).Defense.ShouldBeGreaterThan(RaidModel.Bare(group).Defense);
        }

        RaidModel.Raid(RaidModel.Reasonable(1), false).Total.ShouldBeLessThan(RaidModel.Raid(RaidModel.Reasonable(5), false).Total);
    }

    [Test]
    public void TheFinalRaidIsWonByAFullyDevelopedBaseAndLostByABareOne()
    {
        BaseBuild full = RaidModel.Full();
        BaseBuild bare = RaidModel.BareBeacon();
        RaidModel.FinalRaid(full, false).Held.ShouldBeTrue();
        RaidModel.FinalRaid(full, true).Held.ShouldBeTrue();
        RaidModel.FinalRaid(full, true).Seconds.ShouldBeLessThan(BeaconPlan.TimeLimit);
        RaidModel.FinalRaid(bare, false).Held.ShouldBeFalse();
        RaidModel.FinalRaid(bare, true).Held.ShouldBeFalse();
        full.FinalDefense.ShouldBeGreaterThan(bare.FinalDefense);
        BeaconPlan.Count(full.Threat).ShouldBeGreaterThan(BeaconPlan.Count(bare.Threat));
        RaidModel.FinalRaid(RaidModel.Reasonable(5), false).Total.ShouldBeGreaterThan(100);
    }

    [Test]
    public void TheReportAndTheSimulationAreDeterministic()
    {
        string first = BalanceReport.Build(survey.Value);
        BalanceReport.Build(survey.Value).ShouldBe(first);
        first.ShouldContain("PACING");
        first.ShouldContain("FINAL RAID");
        first.ShouldNotContain("\u2014");
        EconomyModel.Run(survey.Value).Milestones.Select(m => m.Minute).ShouldBe(EconomyModel.Run(survey.Value).Milestones.Select(m => m.Minute));
    }

    [Test]
    public void TheExactAveragesMatchWhatTheRealRollsGive()
    {
        (ContainerKind Kind, BuildingType Building, District District)[] cases = [(ContainerKind.Tools, BuildingType.Hardware, District.Industrial), (ContainerKind.Trunk, BuildingType.Garage, District.Suburbs), (ContainerKind.Crate, BuildingType.Warehouse, District.Waterfront), (ContainerKind.Safe, BuildingType.Bank, District.OldTown)];
        foreach ((ContainerKind kind, BuildingType building, District district) in cases)
        {
            int searches = 20000;
            Dictionary<string, float> sampled = [];
            for (int i = 0; i < searches; i++)
            {
                foreach ((string id, int count) in LootTable.Roll(SeededRandom.From(77, (int)kind, i), kind, building, district))
                {
                    if (!NoteCatalog.IsNote(id))
                    {
                        sampled[id] = sampled.GetValueOrDefault(id) + count;
                    }
                }
            }

            Dictionary<string, float> expected = LootTable.Expected(kind, building, district);
            expected.Values.Sum().ShouldBe(sampled.Values.Sum() / searches, 0.05f, kind.ToString());
            foreach ((string id, float each) in expected.Where(e => e.Value > 0.08f))
            {
                (sampled.GetValueOrDefault(id) / searches).ShouldBe(each, each * 0.2f, $"{kind} {id}");
            }
        }
    }

    [Test]
    public void TheExactEventAveragesMatchTheRealEventRolls()
    {
        int events = 4000;
        Dictionary<string, float> sampled = [];
        for (int i = 0; i < events; i++)
        {
            foreach ((string id, int count) in LootTable.Event(SeededRandom.From(78, i), District.Industrial, 9))
            {
                sampled[id] = sampled.GetValueOrDefault(id) + count;
            }
        }

        foreach ((string id, float each) in LootTable.ExpectedEvent(District.Industrial, 9).Where(e => e.Value > 0.05f))
        {
            (sampled.GetValueOrDefault(id) / (events * 9f)).ShouldBe(each, each * 0.1f, id);
        }
    }
}
