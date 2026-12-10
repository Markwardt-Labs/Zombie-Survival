namespace Markwardt.ZombieSurvival;

public class NumberVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void APlaceSetsOutWhatItsKeeperHoldsForThePlayers()
    {
        SpecialLocation doctor = SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor);
        PlaceRegard stranger = PlaceRegard.Of(doctor, 5, 3, 0, false, false);
        stranger.Parcel.ShouldBeTrue();
        stranger.Mugs.ShouldBe(0);
        stranger.Brought.ShouldBeEmpty();
        PlaceRegard friend = PlaceRegard.Of(doctor, 5, 3, PlaceRules.FriendTrust, true, false);
        friend.Parcel.ShouldBeFalse();
        friend.Mugs.ShouldBe(2);
        friend.Brought.ShouldContain("medkit");
    }

    [Test]
    public void AServiceNotYetOpenIsUnderACloth()
    {
        SpecialLocation oracle = SpecialCatalog.All.First(l => l.Rule.FromDay > 1);
        PlaceRegard.Of(oracle, 1, 3, 3, true, true).Closed.ShouldBeTrue();
        PlaceRegard.Of(oracle, oracle.Rule.FromDay, 3, 3, true, true).Closed.ShouldBeFalse();
    }

    [Test]
    public void EveryStoolPaintsWhatIsOnIt()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            PlaceStationArt.PaintRegard(PlaceRegard.Of(location, 9, 5, DialogueState.MaxTrust, false, false)).Width.ShouldBe(64);
        }
    }

    [Test]
    public void EverySpecialistHasAPieceOnlyWhileThere()
    {
        CityMap city = TestCities.Get(4);
        BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [BaseProjects.Kitchen], 4, specialists: Enum.GetValues<Specialist>());
        layout.Spots.Count(s => s.Project.StartsWith("specialist:", StringComparison.Ordinal)).ShouldBe(4);
        BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [BaseProjects.Kitchen], 4).Spots.ShouldNotContain(s => s.Prop == BaseProp.DoseRack);
    }

    [Test]
    public void SpecialistPiecesFindWallInAFullyBuiltBase()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, BaseProjects.All.Select(p => p.Id), seed, specialists: Enum.GetValues<Specialist>());
            layout.Spots.Count(s => s.Project.StartsWith("specialist:", StringComparison.Ordinal)).ShouldBe(4, $"seed {seed}");
        }
    }

    [Test]
    public void ProjectGoodsPileUpWithTheStock()
    {
        BaseStages.YieldItem(BaseProp.Apiary).ShouldBe("honey");
        BaseStages.YieldPieces(0).ShouldBe(0);
        BaseStages.YieldPieces(1).ShouldBe(1);
        BaseStages.YieldPieces(3).ShouldBe(2);
        BaseStages.YieldPieces(20).ShouldBe(3);
        foreach (BaseProp prop in Enum.GetValues<BaseProp>())
        {
            if (BaseStages.YieldItem(prop) is { } item)
            {
                ItemCatalog.Exists(item).ShouldBeTrue(item);
            }
        }
    }
}
