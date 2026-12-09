namespace Markwardt.ZombieSurvival;

/// <summary>The rules of how the days and the campaign change the city, and the memorials.</summary>
public class CampaignLookTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheCityRunsDownWithTheDays()
    {
        CampaignLookRules.DecayStage(1).ShouldBe(0);
        CampaignLookRules.DecayStage(10).ShouldBe(2);
        CampaignLookRules.DecayStage(25).ShouldBe(3);
        CampaignLookRules.DecayStage(50).ShouldBe(4);
        int Total(int day)
            => Enumerable.Range(0, 200).Select(b => CampaignLookRules.Dressing(12345, b, day, FrontCare.Neglected)).Sum(d => d.Vines + d.Grime + d.Smashed + d.Weeds + d.Rust + d.Stains + d.Sprouts + d.Missing);
        Total(1).ShouldBe(0);
        Total(10).ShouldBeGreaterThan(0);
        Total(25).ShouldBeGreaterThan(Total(10));
        Total(50).ShouldBeGreaterThan(Total(25));
    }

    [Test]
    public void InfestedFrontsGetWorseAndTendedOnesRecover()
    {
        for (int building = 0; building < 100; building++)
        {
            FrontDressing horde = CampaignLookRules.Dressing(4, building, 40, FrontCare.Horde);
            horde.Gore.ShouldBeGreaterThan(0);
            horde.Barricade.ShouldBeTrue();
            horde.Nest.ShouldBeTrue();
            foreach (FrontCare care in new[] { FrontCare.Recovering, FrontCare.Held, FrontCare.Surrounding, FrontCare.Base })
            {
                FrontDressing tended = CampaignLookRules.Dressing(4, building, 40, care);
                (tended.Vines + tended.Smashed + tended.Weeds + tended.Rust + tended.Gore + tended.Rags + tended.Sprouts).ShouldBe(0);
                (tended.Nest || tended.Barricade).ShouldBeFalse();
            }

            FrontDressing held = CampaignLookRules.Dressing(4, building, 40, FrontCare.Held);
            (held.Lantern && held.Planter && held.Broom && held.WindowBox).ShouldBeTrue();
        }
    }

    [Test]
    public void DressingIsTheSameEveryTime()
        => CampaignLookRules.Dressing(7, 33, 22, FrontCare.Infested).ShouldBe(CampaignLookRules.Dressing(7, 33, 22, FrontCare.Infested));

    [Test]
    public void CareFollowsWhatThePlayersKnowAndDid()
    {
        CampaignLookRules.CareOf(FacadeMark.None, true, false, false, false, false).ShouldBe(FrontCare.None);
        CampaignLookRules.CareOf(FacadeMark.Cracked, false, false, true, false, false).ShouldBe(FrontCare.Base);
        CampaignLookRules.CareOf(FacadeMark.Scratched, false, false, false, true, false).ShouldBe(FrontCare.Held);
        CampaignLookRules.CareOf(FacadeMark.Cracked, false, false, false, false, true).ShouldBe(FrontCare.Horde);
        CampaignLookRules.CareOf(FacadeMark.Cleared, false, false, false, false, false).ShouldBe(FrontCare.Recovering);
        CampaignLookRules.CareOf(FacadeMark.Cleared, false, false, false, false, true).ShouldBe(FrontCare.Surrounding);
        // Hidden dead show as nothing, so their front looks like an empty one.
        CampaignLookRules.CareOf(FacadeMark.None, false, false, false, false, false).ShouldBe(FrontCare.Neglected);
    }

    [Test]
    public void TheNeighbourhoodOfTheBaseGrows()
    {
        CampaignLookRules.BaseLevel(0, 0).ShouldBe(0);
        CampaignLookRules.BaseLevel(30, 10).ShouldBe(3);
        CampaignLookRules.BaseRadius(3).ShouldBeGreaterThan(CampaignLookRules.BaseRadius(0));
    }

    [Test]
    public void MemorialsStandApartAndClearOfCover()
    {
        List<MemorialSpot> spots = CampaignLookRules.Spots([(100f, "Bo"), (104f, "Imogen Vale"), (101f, "Maximiliana")]);
        spots.Count.ShouldBe(3);
        spots[1].X.ShouldBeGreaterThanOrEqualTo(spots[0].X + CampaignLookRules.MemorialGap);
        spots[2].X.ShouldBeGreaterThanOrEqualTo(spots[1].X + CampaignLookRules.MemorialGap);
        spots.Select(s => s.Name).ShouldContain("IMOGEN");
        spots.Select(s => s.Name).ShouldContain("MAXIMIL");
        float x = CampaignLookRules.ClearSpot(100f, 10f, [(80f, 120f)], 0f, 500f);
        (x + 10f <= 80f || x - 10f >= 120f).ShouldBeTrue();
        CampaignLookRules.ClearSpot(100f, 10f, [(0f, 500f)], 0f, 500f).ShouldBe(100f);
    }

    [Test]
    public void MemorialsAreSavedAndCapped()
    {
        CityMap city = TestCities.Get(4);
        CampaignState campaign = new(city.Sources, city.OutpostPoint);
        for (int i = 0; i < CampaignState.MostMemorials + 3; i++)
        {
            campaign.AddMemorial(new MemorialData { Zone = 0, X = i, Name = $"N{i}", Day = i });
        }

        campaign.Memorials.Count.ShouldBe(CampaignState.MostMemorials);
        campaign.Memorials[0].Name.ShouldBe("N3");
        CampaignState loaded = new(city.Sources, city.OutpostPoint);
        loaded.Load(JsonSerializer.Deserialize<CampaignData>(JsonSerializer.Serialize(campaign.ToData()))!, city.Buildings.Count);
        loaded.Memorials.ShouldBe(campaign.Memorials);
    }
}
