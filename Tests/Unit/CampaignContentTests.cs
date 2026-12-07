namespace Markwardt.ZombieSurvival;

public class CampaignContentTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryRecipeUsesRealItemsAndAKnownStation()
    {
        foreach (Recipe recipe in Recipes.All)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
            recipe.Inputs.Values.ShouldAllBe(count => count > 0);
            recipe.Inputs.ContainsKey(recipe.Output).ShouldBeFalse();
            if (recipe.Station != null)
            {
                BaseProjects.Find(recipe.Station).ShouldNotBeNull();
            }
        }

        Recipes.All.Select(r => r.Id).Distinct().Count().ShouldBe(Recipes.All.Count);
    }

    [Test]
    public void EveryProjectCostsRealItemsAndNeedsAKnownSource()
    {
        foreach (BaseProject project in BaseProjects.All)
        {
            project.Cost.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
            SourceCatalog.Of(project.Requires).Group.ShouldBeLessThanOrEqualTo(SourceCatalog.GroupCount);
            project.Cost.Values.ShouldAllBe(count => count > 0);
            project.Defense.ShouldBeGreaterThanOrEqualTo(0);
            if (project.NeedsProject != null)
            {
                BaseProjects.Find(project.NeedsProject).ShouldNotBeNull();
            }
        }

        BaseProjects.All.Select(p => p.Id).Distinct().Count().ShouldBe(BaseProjects.All.Count);
    }

    [Test]
    public void AProjectNeedsItsSourceConnectedAndItsCostInTheStorage()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 0, [SourceKind.Materials] = 1 }, id => new Vector2(id * 100f, 0));
        BaseProject kitchen = BaseProjects.Find(BaseProjects.Kitchen)!;
        Dictionary<string, int> stash = new() { ["planks"] = 20, ["scrap"] = 20, ["nails"] = 20 };
        campaign.ProjectBlocker(kitchen, stash).ShouldBe("Pick a base first");
        campaign.SetBase(0);
        campaign.ProjectBlocker(kitchen, new Dictionary<string, int>()).ShouldBe("Not enough in the storage");
        campaign.ProjectBlocker(kitchen, stash).ShouldBeNull();
        campaign.ProjectBlocker(BaseProjects.Find(BaseProjects.Armory)!, stash).ShouldNotBeNull();
        campaign.AddProject(kitchen.Id).ShouldBeTrue();
        campaign.ProjectBlocker(kitchen, stash).ShouldBe("Already built");
        campaign.AddProject("nothing").ShouldBeFalse();
    }

    [Test]
    public void EveryProjectAndOutpostRaisesTheThreatOfRaids()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        campaign.Threat().ShouldBe(0);
        campaign.AddProject(BaseProjects.Palisade);
        int one = campaign.Threat();
        one.ShouldBeGreaterThan(0);
        campaign.AddOutpost(1);
        campaign.Threat().ShouldBeGreaterThan(one);
        campaign.Defense().ShouldBe(3);
    }

    [Test]
    public void ProjectsSurviveASaveRoundTripAndTheBaseMoving()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.Load(new CampaignData { Base = 0, Projects = [BaseProjects.Kitchen, "bogus"] }, 3);
        campaign.Projects.ShouldBe([BaseProjects.Kitchen]);
        campaign.SetBase(2);
        campaign.ToData().Projects.ShouldBe([BaseProjects.Kitchen]);
    }

    [Test]
    public void RecipesNeedTheirStationEngineersAndMaterials()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        Recipe soup = Recipes.Find("soup")!;
        Recipes.Blocker(soup, campaign, 0, _ => 9).ShouldBe("Needs the Kitchen");
        campaign.AddProject(BaseProjects.Kitchen);
        Recipes.Blocker(soup, campaign, 0, _ => 0).ShouldBe("Missing materials");
        Recipes.Blocker(soup, campaign, 0, _ => 9).ShouldBeNull();
        campaign.AddProject(BaseProjects.Workbench);
        Recipes.Blocker(Recipes.Find("radiopart")!, campaign, 0, _ => 9).ShouldBe("Needs an engineer working at the base");
        Recipes.Blocker(Recipes.Find("radiopart")!, campaign, 1, _ => 9).ShouldBeNull();
    }

    [Test]
    public void ObjectivesUseRealRewardsAndOpenTierByTier()
    {
        foreach (Objective objective in Objectives.All)
        {
            objective.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), objective.Id);
            objective.Target.ShouldBeGreaterThan(0);
        }

        Objectives.All.Select(o => o.Id).Distinct().Count().ShouldBe(Objectives.All.Count);
        HashSet<string> done = [];
        Objectives.OpenTier(done).ShouldBe(1);
        foreach (Objective objective in Objectives.All.Where(o => o.Tier == 1))
        {
            done.Add(objective.Id);
        }

        Objectives.OpenTier(done).ShouldBe(2);
        Objectives.Open(done).ShouldAllBe(o => o.Tier <= 2);
    }

    [Test]
    public void AnObjectiveIsMetOnceItsCounterReachesTheTarget()
    {
        Dictionary<ObjectiveStat, int> stats = new() { [ObjectiveStat.Kills] = 5, [ObjectiveStat.Searched] = 2 };
        HashSet<string> done = [];
        Objectives.Met(done, stats).Select(o => o.Id).ShouldBe(["kill5"]);
        done.Add("kill5");
        Objectives.Met(done, stats).ShouldBeEmpty();
        stats[ObjectiveStat.Searched] = 3;
        Objectives.Met(done, stats).Select(o => o.Id).ShouldBe(["search3"]);
    }

    [Test]
    public void ObjectiveProgressRoundTripsThroughTheSave()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.Finish("kill5").ShouldBeTrue();
        campaign.Finish("kill5").ShouldBeFalse();
        campaign.Finish("bogus").ShouldBeFalse();
        campaign.Kills = 12;
        campaign.Crafted = 3;
        campaign.SetStats(new Dictionary<ObjectiveStat, int> { [ObjectiveStat.Cleared] = 4 });
        string json = JsonSerializer.Serialize(campaign.ToData());
        CampaignState loaded = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        loaded.Load(JsonSerializer.Deserialize<CampaignData>(json)!, 1);
        loaded.Done.ShouldBe(["kill5"]);
        loaded.Kills.ShouldBe(12);
        loaded.Crafted.ShouldBe(3);
        loaded.Stats[ObjectiveStat.Cleared].ShouldBe(4);
    }

    [Test]
    public void RaidsGrowWithThreatAndComeSoonerButNeverWithoutThreat()
    {
        RaidPlan.Count(0, 1).ShouldBe(0);
        RaidPlan.Count(2, 1).ShouldBeLessThan(RaidPlan.Count(8, 1));
        RaidPlan.Count(500, 5).ShouldBeLessThanOrEqualTo(36);
        RaidPlan.Interval(1).ShouldBeGreaterThan(RaidPlan.Interval(12));
        RaidPlan.Interval(500).ShouldBe(300f);
    }

    [Test]
    public void DefendersPutDownRaidersAndPlayersSplitTheWork()
    {
        RaidPlan.Kills(0, false).ShouldBe(0);
        RaidPlan.Kills(6, false).ShouldBe(2);
        RaidPlan.Kills(6, true).ShouldBe(1);
        RaidPlan.Kills(12, false).ShouldBeGreaterThan(RaidPlan.Kills(6, false));
    }

    [Test]
    public void ALossOnlyFollowsRaidersLeftAliveAndIsCapped()
    {
        RaidPlan.LossShare(0, 10).ShouldBe(0f);
        RaidPlan.LossShare(10, 10).ShouldBeLessThanOrEqualTo(0.3f);
        RaidPlan.LossShare(10, 10).ShouldBeGreaterThan(RaidPlan.LossShare(1, 10));
    }
}
