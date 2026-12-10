namespace Markwardt.ZombieSurvival;

public class WorldPolishTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryOfferedJobHasAShortNoteThatStaysTheSame()
    {
        foreach (ContractKind kind in Enum.GetValues<ContractKind>())
        {
            Contract job = new() { Id = 7, Kind = kind };
            ContractClients.Note(job).ShouldBe(ContractClients.Note(job));
        }

        ContractClients.All.ShouldAllBe(n => n.Length <= 80 && !n.Contains((char)0x2014));
        Enumerable.Range(0, 60).Select(id => ContractClients.Note(new Contract { Id = id, Kind = ContractKind.Clear })).Distinct().Count().ShouldBeGreaterThan(4);
    }

    [Test]
    public void TheTradersGreetingChangesFromVisitToVisit()
    {
        Enumerable.Range(1, 6).Select(v => TradePlan.Greeting(v, false)).Distinct().Count().ShouldBe(6);
        TradePlan.Greeting(2, true).ShouldBe($"Step up. {TradePlan.Greeting(2, false)}");
        Enumerable.Range(1, 6).ShouldAllBe(v => TradePlan.Greeting(v, true).Length <= 90);
    }

    [Test]
    public void ARideKeepsItsFirstPaintForTheHostAndGathersWearMudAndLoad()
    {
        RideLookRules.For(RideKind.Car, 1, 1, false, false, 0).ShouldBe(default(RideLook));
        RideLookRules.For(RideKind.Car, 1, 30, true, false, 9).ShouldBe(new RideLook(0, 2, 1, 3));
        RideLookRules.For(RideKind.Boat, 2, 10, true, true, 5).ShouldBe(new RideLook(1, 1, 2, 2));
        RideLookRules.For(RideKind.Car, int.MaxValue, 1, false, false, 0).Paint.ShouldBeInRange(0, 4);
    }

    [Test]
    public void EveryRideLookKeepsTheSizeOfItsSprite()
    {
        foreach (RideKind ride in new[] { RideKind.Car, RideKind.UpgradedCar, RideKind.Boat, RideKind.Handcar })
        {
            PixelCanvas plain = TransportArt.Paint(ride);
            PixelCanvas full = TransportArt.Paint(ride, new RideLook(2, 2, 2, 3));
            (full.Width, full.Height).ShouldBe((plain.Width, plain.Height));
        }
    }

    [Test]
    public void WeatherMarksGatherAndGoAgain()
    {
        WeatherMarkRules.Target(WeatherMark.Dust, WorldEventKind.DustStorm).ShouldBe(1f);
        WeatherMarkRules.Target(WeatherMark.Hail, WorldEventKind.Fog).ShouldBe(0f);
        WeatherMarkRules.Ease(WeatherMark.Dust, 0f, 1f, 10f).ShouldBe(0.5f, 0.001f);
        WeatherMarkRules.Ease(WeatherMark.Hail, 1f, 0f, 60f).ShouldBe(0f);
        WeatherMarkRules.Ease(WeatherMark.Leaves, 1f, 0f, 60f).ShouldBe(0.7f, 0.001f);
        foreach (WeatherMark mark in Enum.GetValues<WeatherMark>())
        {
            WeatherMarkArt.Paint(mark, 0).Width.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void AnimalsTakeCoverFromBadWeather()
    {
        CritterRules.Sheltering(CritterKind.Pigeon, WorldEventKind.Hail).ShouldBeTrue();
        CritterRules.Sheltering(CritterKind.Roach, WorldEventKind.Hail).ShouldBeFalse();
        CritterRules.Sheltering(CritterKind.Cat, WorldEventKind.Storm).ShouldBeTrue();
        CritterRules.Sheltering(CritterKind.Duck, WorldEventKind.Storm).ShouldBeFalse();
        CritterRules.Sheltering(CritterKind.Pigeon, WorldEventKind.None).ShouldBeFalse();
    }
}
