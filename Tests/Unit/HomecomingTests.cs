namespace Markwardt.ZombieSurvival;

/// <summary>The city after the win: who comes home, what they set out and what the radio says.</summary>
public class HomecomingTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void TheStageGrowsWithTheDaysSinceTheWin()
    {
        HomecomingRules.Stage(false, 50, 1).ShouldBe(0);
        HomecomingRules.Stage(true, 10, 0).ShouldBe(1);
        HomecomingRules.Stage(true, 10, 10).ShouldBe(1);
        HomecomingRules.Stage(true, 11, 10).ShouldBe(2);
        HomecomingRules.Stage(true, 13, 10).ShouldBe(3);
        HomecomingRules.Stage(true, 17, 10).ShouldBe(HomecomingRules.LastStage);
    }

    [Test]
    public void AFamilyThatCameHomeStaysAndMoreFollow()
    {
        for (int building = 0; building < 300; building++)
        {
            HomecomingRules.Home(4, building, 1).ShouldBeFalse();
            for (int stage = 2; stage < HomecomingRules.LastStage; stage++)
            {
                if (HomecomingRules.Home(4, building, stage))
                {
                    HomecomingRules.Home(4, building, stage + 1).ShouldBeTrue($"building {building} stage {stage}");
                    HomecomingRules.Windows(4, building, stage + 1).ShouldBeGreaterThanOrEqualTo(HomecomingRules.Windows(4, building, stage));
                }
            }
        }
    }

    [Test]
    public void TheSharedCitiesHoldFamiliesPeopleOutsideAndEveryPiece()
    {
        HashSet<HomecomingPiece> seen = [];
        foreach (int seed in seeds)
        {
            List<BuildingInfo> empty = [.. TestCities.Get(seed).Buildings.Where(b => !b.IsManor && b.Infestation == Infestation.Empty)];
            foreach (int stage in new[] { 2, 3, 4 })
            {
                foreach (BuildingInfo building in empty)
                {
                    seen.UnionWith(HomecomingRules.Pieces(seed, building.Id, stage));
                }
            }

            empty.Count(b => HomecomingRules.Home(seed, b.Id, HomecomingRules.LastStage)).ShouldBeGreaterThan(20, $"seed {seed}");
            empty.Count(b => HomecomingRules.Outdoors(seed, b.Id, HomecomingRules.LastStage)).ShouldBeGreaterThan(8, $"seed {seed}");
            empty.Count(b => HomecomingRules.Bunting(seed, b.Id, 1)).ShouldBeGreaterThan(10, $"seed {seed}");
        }

        seen.Count.ShouldBe(Enum.GetValues<HomecomingPiece>().Length);
    }

    [Test]
    public void EveryPieceIsPainted()
    {
        foreach (HomecomingPiece piece in Enum.GetValues<HomecomingPiece>())
        {
            for (int look = 0; look < 3; look++)
            {
                HomecomingArt.ImageOf(piece, look).IsInvisible().ShouldBeFalse($"{piece} {look}");
            }
        }
    }

    [Test]
    public void PeopleOutsideGoThroughSeveralThingsByDayOnly()
    {
        HashSet<NpcIdlePose> poses = [.. Enumerable.Range(0, 40).Select(i => HomecomingRules.PoseAt(4, 11, i * HomecomingRules.PoseSeconds))];
        poses.Count.ShouldBeGreaterThan(4);
        HomecomingRules.Daytime(12f).ShouldBeTrue();
        HomecomingRules.Daytime(23f).ShouldBeFalse();
        HomecomingRules.Daytime(5f).ShouldBeFalse();
        BarkPlan.Lines(BarkSituation.Homecoming).Count.ShouldBeGreaterThan(10);
    }

    [Test]
    public void TheRadioGoesOnAfterTheWinInOtherVoices()
    {
        StorySnapshot won = new() { BaseSet = true, FinalStarted = true, FinalWon = true, DaysSinceWin = 30, Nights = 60 };
        HashSet<string> done = ["final_won"];
        List<StoryBeat> sent = [];
        while (StoryPlan.Next(done, won, 1e9, 0.0) is { } beat && done.Add(beat.Id))
        {
            sent.Add(beat);
        }

        string[] after = ["after_band", "after_doors", "after_wash", "after_posts", "after_lights", "after_market", "after_band_last"];
        sent.Select(b => b.Id).Where(id => id.StartsWith("after_", StringComparison.Ordinal)).ShouldBe(after);
        sent.Where(b => b.Speaker == StoryCatalog.Station).Select(b => b.Id).ShouldBe(["after_band_last"], "Harbor Watch signed off with the win");
        StoryCatalog.Find("after_band")!.When(won with { DaysSinceWin = 0 }).ShouldBeFalse();
        StoryCatalog.Find("after_band")!.When(won with { FinalWon = false }).ShouldBeFalse();
    }

    [Test]
    public void TheDayOfTheWinIsKeptWithTheCampaign()
    {
        CityMap city = TestCities.Get(4);
        CampaignState state = new(city.Sources, city.OutpostPoint) { Beacon = BeaconPhase.Won, WonDay = 23 };
        CampaignState loaded = new(city.Sources, city.OutpostPoint);
        loaded.Load(state.ToData(), 10);
        loaded.WonDay.ShouldBe(23);
        loaded.Load(new CampaignData(), 10);
        loaded.WonDay.ShouldBe(0);
    }
}
