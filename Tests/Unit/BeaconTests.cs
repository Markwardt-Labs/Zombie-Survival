namespace Markwardt.ZombieSurvival;

public class BeaconTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheBeaconNeedsAllThreePartsAndNoRaidUnderWay()
    {
        BeaconPlan.Blocker([], BeaconPhase.Idle).ShouldNotBeNull();
        BeaconPlan.Blocker([BaseProjects.BeaconTower, BaseProjects.SirenArray], BeaconPhase.Idle).ShouldNotBeNull();
        string[] parts = [BaseProjects.BeaconTower, BaseProjects.SirenArray, BaseProjects.BeaconLink];
        BeaconPlan.Blocker(parts, BeaconPhase.Idle).ShouldBeNull();
        BeaconPlan.Blocker(parts, BeaconPhase.Raid).ShouldNotBeNull();
        BeaconPlan.Blocker(parts, BeaconPhase.Won).ShouldNotBeNull();
    }

    [Test]
    public void WavesAddUpToTheWholeRaidAndItGrowsWithTheBase()
    {
        int total = BeaconPlan.Count(12);
        Enumerable.Range(0, BeaconPlan.Waves).Sum(w => BeaconPlan.WaveSize(total, w)).ShouldBe(total);
        BeaconPlan.Count(40).ShouldBeGreaterThan(BeaconPlan.Count(4));
        BeaconPlan.Count(1000).ShouldBeLessThanOrEqualTo(160);
    }

    [Test]
    public void EverySourceAndOutpostAddsToTheFinalDefense()
    {
        BeaconPlan.Defense(10, 4, 0, 0).ShouldBe(14);
        BeaconPlan.Defense(10, 4, 15, 3).ShouldBe(47);
        BeaconPlan.Kills(0, false).ShouldBe(0);
        BeaconPlan.Kills(40, true).ShouldBeLessThan(BeaconPlan.Kills(40, false));
    }

    [Test]
    public void TheRaidMixesEveryZombieKind()
    {
        HashSet<ZombieKind> seen = [];
        for (int i = 0; i < 2000; i++)
        {
            seen.Add(BeaconPlan.Roll(i / 2000f));
        }

        seen.ShouldBe(Enum.GetValues<ZombieKind>().Where(k => BeaconPlan.Weight(k) > 0f).ToHashSet());
    }

    [Test]
    public void TheBeaconPhaseSurvivesASave()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.Beacon = BeaconPhase.Won;
        CampaignState loaded = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        loaded.Load(JsonSerializer.Deserialize<CampaignData>(JsonSerializer.Serialize(campaign.ToData()))!, 1);
        loaded.Beacon.ShouldBe(BeaconPhase.Won);
    }
}
