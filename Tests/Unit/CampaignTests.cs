namespace Markwardt.ZombieSurvival;

public class CampaignTests(Node testScene) : TestClass(testScene)
{
    private static CampaignState Make(Dictionary<SourceKind, int> sites, params Vector2[] points)
        => new(sites, id => points[id]);

    [Test]
    public void SourcesOfAGroupAreListedAndOnlyGroupOneIsKnownAtTheStart()
    {
        CampaignState campaign = Make(new() { [SourceKind.Food] = 0, [SourceKind.Fuel] = 1, [SourceKind.Materials] = 2, [SourceKind.LightWeapons] = 3 }, new Vector2(0, 0), new Vector2(100, 0), new Vector2(200, 0), new Vector2(300, 0));
        campaign.Revealed().Select(d => d.Kind).ShouldBe([SourceKind.Food, SourceKind.Fuel, SourceKind.Materials]);
        campaign.RevealedGroups().ShouldBe(1);
    }

    [Test]
    public void ASourceNeedsAChainOfClaimedBuildingsFromTheBase()
    {
        float step = CampaignState.OutpostRange - 50f;
        CampaignState campaign = Make(new() { [SourceKind.Food] = 3 }, new Vector2(0, 0), new Vector2(step, 0), new Vector2(step * 2f, 0), new Vector2(step * 3f, 0));
        campaign.SetBase(0);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.AddOutpost(2).ShouldBeTrue();
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.Network().ShouldBe([0]);
        campaign.AddOutpost(1).ShouldBeTrue();
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        campaign.RemoveOutpost(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
    }

    [Test]
    public void ABrokenChainLeavesTheFarEndOutOfTheNetwork()
    {
        float far = CampaignState.BaseRange + 10f;
        CampaignState campaign = Make(new() { [SourceKind.Food] = 2 }, new Vector2(0, 0), new Vector2(far, 0), new Vector2(far + 100f, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.Network().ShouldBe([0]);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
    }

    [Test]
    public void TheBaseCanMoveAndIsNeverAnOutpost()
    {
        CampaignState campaign = Make([], new Vector2(0, 0), new Vector2(100, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(0).ShouldBeFalse();
        campaign.AddOutpost(1).ShouldBeTrue();
        campaign.SetBase(1);
        campaign.Base.ShouldBe(1);
        campaign.Outposts.ShouldBeEmpty();
    }

    [Test]
    public void ConnectingEveryPlacedSourceOfAGroupRevealsTheNext()
    {
        CampaignState campaign = Make(new() { [SourceKind.Food] = 0, [SourceKind.Fuel] = 1, [SourceKind.Materials] = 2, [SourceKind.LightWeapons] = 3 }, new Vector2(0, 0), new Vector2(100, 0), new Vector2(200, 0), new Vector2(5000, 0));
        campaign.SetBase(0);
        campaign.IsComplete(1).ShouldBeTrue();
        campaign.RevealedGroups().ShouldBe(2);
        campaign.Revealed().Select(d => d.Kind).ShouldContain(SourceKind.LightWeapons);
    }

    [Test]
    public void AGroupWithNothingPlacedNeverRevealsLaterOnes()
    {
        CampaignState campaign = Make(new() { [SourceKind.Food] = 0 }, new Vector2(0, 0));
        campaign.SetBase(0);
        campaign.IsComplete(1).ShouldBeTrue();
        campaign.IsComplete(2).ShouldBeFalse();
        campaign.RevealedGroups().ShouldBe(2);
    }

    [Test]
    public void TheBearingPointsFromAPointToTheSourceAndIsNullWithoutOne()
    {
        CampaignState campaign = Make(new() { [SourceKind.Food] = 0 }, new Vector2(100, 0));
        campaign.Bearing(new Vector2(0, 0), SourceKind.Food).ShouldBe(0f);
        campaign.Bearing(new Vector2(200, 0), SourceKind.Food)!.Value.ShouldBe(Mathf.Pi, 0.001f);
        campaign.Bearing(new Vector2(100, -50), SourceKind.Food)!.Value.ShouldBe(Mathf.Pi / 2f, 0.001f);
        campaign.Bearing(Vector2.Zero, SourceKind.Fuel).ShouldBeNull();
    }

    [Test]
    public void SavedDataRoundTripsAndDropsUnknownBuildings()
    {
        CampaignState campaign = Make([], new Vector2(0, 0), new Vector2(100, 0));
        campaign.Load(new CampaignData { Base = 0, Outposts = [1, 0, 9, -3] }, 2);
        campaign.Base.ShouldBe(0);
        campaign.Outposts.ShouldBe([1]);
        campaign.ToData().Outposts.ShouldBe([1]);
    }

    [Test]
    public void ARouteOnlyRunsThroughMannedOutposts()
    {
        HashSet<int> manned = [];
        CampaignState campaign = Make(new() { [SourceKind.Food] = 2 }, new Vector2(0, 0), new Vector2(1000, 0), new Vector2(2000, 0));
        campaign.IsManned = manned.Contains;
        campaign.SetBase(0);
        campaign.AddOutpost(1).ShouldBeTrue();
        campaign.Network().ShouldBe([0]);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.Unmanned().ShouldBe([1]);
        manned.Add(1);
        campaign.Network().ShouldBe([0, 1], ignoreOrder: true);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        campaign.Unmanned().ShouldBeEmpty();
        manned.Clear();
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
    }

    [Test]
    public void EveryLinkOfAChainMustBeMannedAndWithoutABaseThereIsNoRoute()
    {
        float step = CampaignState.OutpostRange - 50f;
        HashSet<int> manned = [1];
        CampaignState campaign = Make(new() { [SourceKind.Food] = 3 }, new Vector2(0, 0), new Vector2(step, 0), new Vector2(step * 2f, 0), new Vector2(step * 3f, 0));
        campaign.IsManned = manned.Contains;
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.AddOutpost(2);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        manned.Add(2);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        manned.Remove(1);
        campaign.Network().ShouldBe([0]);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        manned.Add(1);
        campaign.SetBase(-1);
        campaign.Network().ShouldBeEmpty();
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
    }

    [Test]
    public void ALostOutpostStopsBeingOneAndCanOnlyBeRetaken()
    {
        CampaignState campaign = Make([], new Vector2(0, 0), new Vector2(100, 0), new Vector2(200, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.LoseOutpost(2).ShouldBeFalse();
        campaign.LoseOutpost(1).ShouldBeTrue();
        campaign.Outposts.ShouldBeEmpty();
        campaign.Lost.ShouldBe([1]);
        campaign.IsNode(1).ShouldBeFalse();
        campaign.AddOutpost(1).ShouldBeFalse();
        campaign.RetakeOutpost(2).ShouldBeFalse();
        campaign.RetakeOutpost(1).ShouldBeTrue();
        campaign.Outposts.ShouldBe([1]);
        campaign.Lost.ShouldBeEmpty();
        campaign.Retaken.ShouldBe(1);
        campaign.RetakeOutpost(1).ShouldBeFalse();
    }

    [Test]
    public void LosingAnOutpostCutsTheNetworkAndRetakingMendsIt()
    {
        CampaignState campaign = Make(new() { [SourceKind.Food] = 2 }, new Vector2(0, 0), new Vector2(1000, 0), new Vector2(2000, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        campaign.LoseOutpost(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.RetakeOutpost(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
    }

    [Test]
    public void LostOutpostsAndTheRetakenCountRoundTripAndMovingTheBaseThereClearsIt()
    {
        CampaignState campaign = Make([], new Vector2(0, 0), new Vector2(100, 0), new Vector2(200, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.AddOutpost(2);
        campaign.LoseOutpost(1);
        campaign.RetakeOutpost(1);
        campaign.LoseOutpost(1);
        string json = JsonSerializer.Serialize(campaign.ToData());
        CampaignState loaded = Make([], new Vector2(0, 0), new Vector2(100, 0), new Vector2(200, 0));
        loaded.Load(JsonSerializer.Deserialize<CampaignData>(json)!, 3);
        loaded.Lost.ShouldBe([1]);
        loaded.Outposts.ShouldBe([2]);
        loaded.Retaken.ShouldBe(1);
        loaded.Load(new CampaignData { Base = 0, Outposts = [2], Lost = [2, 0, 1, 9, -1] }, 3);
        loaded.Lost.ShouldBe([1]);
        loaded.SetBase(1);
        loaded.Lost.ShouldBeEmpty();
    }
}
