namespace Markwardt.ZombieSurvival;

/// <summary>The errands: requests done by hand at spots in the streets, which leave something standing there.</summary>
public class ErrandTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static List<ContractSpot> Spots()
        => [new() { Zone = 0, X = 900f, Y = 240f }, new() { Zone = 0, X = 500f, Y = 240f }, new() { Zone = 0, X = 1400f, Y = 240f }, new() { Zone = 1, X = 600f, Y = 240f }];

    [Test]
    public void ErrandsAreOnlyAskedWhereTheStreetsHaveRoom()
    {
        IReadOnlyList<RequestKind> full = RequestPlan.Weights(new RequestContext { Spots = Spots() }).Where(w => w.Weight > 0f).Select(w => w.Kind).ToList();
        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            full.ShouldContain(kind);
        }

        RequestPlan.Weights(new RequestContext()).ShouldNotContain(w => ErrandRules.IsErrand(w.Kind));
        RequestPlan.Weights(new RequestContext { Spots = [Spots()[0]] }).ShouldNotContain(w => w.Kind == RequestKind.Notices);
        RequestPlan.Weights(new RequestContext { Spots = Spots(), CanMendPump = false }).ShouldNotContain(w => w.Kind == RequestKind.Pump);
    }

    [Test]
    public void AnErrandNamesSomeoneAndPicksItsSpotsInOneStreet()
    {
        HashSet<RequestKind> seen = [];
        for (int seed = 0; seed < 300; seed++)
        {
            SurvivorRequest request = RequestPlan.Create(new SeededRandom(seed), 1, 2, "Mara", new RequestContext { Spots = Spots() });
            if (!ErrandRules.IsErrand(request.Kind))
            {
                continue;
            }

            seen.Add(request.Kind);
            request.Spots.Count.ShouldBe(ErrandRules.SpotCount(request.Kind));
            request.Subject.ShouldNotBeEmpty();
            request.Reward.Count.ShouldBe(3);
            request.Total.ShouldBeGreaterThan(RequestPlan.MinDeadline);
            RequestRules.Delivery(request).ShouldBeNull();
            if (request.Kind == RequestKind.Notices)
            {
                request.Spots.ShouldAllBe(s => s.Zone == 0);
            }

            RequestRules.Text(request, "Elm Row").ShouldContain("Elm Row");
            RequestRules.Reason(request).ShouldNotBeEmpty();
            SocialVisualRules.RequestLine(request).ShouldNotBe("Could you do something for me?");
        }

        seen.Count.ShouldBe(ErrandRules.Kinds.Count);
    }

    [Test]
    public void AnErrandIsDoneOnceEverySpotIs()
    {
        SurvivorRequest notices = new() { Kind = RequestKind.Notices, Spots = Spots().Take(3).ToList() };
        RequestFacts facts = new();
        notices.Spots[0].Done = true;
        RequestRules.IsMet(notices, facts).ShouldBeFalse();
        RequestRules.Progress(notices, facts).ShouldBe("1 of 3 notices up");
        foreach (ContractSpot spot in notices.Spots)
        {
            spot.Done = true;
        }

        RequestRules.IsMet(notices, facts).ShouldBeTrue();
        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            ErrandRules.Cost(kind).ShouldAllBe(c => ItemCatalog.Exists(c.Item) && c.Count > 0);
        }

        ItemCatalog.Exists(ErrandRules.PumpWater.Item).ShouldBeTrue();
    }

    [Test]
    public void SpotsAndWorksSurviveSavingAndOldSavesLoad()
    {
        RequestState state = new();
        SurvivorRequest request = new() { Id = 3, Member = 1, Kind = RequestKind.Burial, Subject = "Noor", Spots = [Spots()[0]] };
        state.Add(request);
        state.Build(new ErrandWork { Kind = RequestKind.Pump, Zone = 1, X = 700f, Y = 240f, Dry = true, ReadyAt = 900 });
        RequestData data = JsonSerializer.Deserialize<RequestData>(JsonSerializer.Serialize(state.ToData()))!;
        RequestState loaded = new();
        loaded.Load(data);
        loaded.Find(3)!.Spots[0].X.ShouldBe(900f);
        loaded.Find(3)!.Subject.ShouldBe("Noor");
        loaded.Works.Single().Dry.ShouldBeTrue();
        loaded.Works.Single().ReadyAt.ShouldBe(900);

        // The copy that goes to the save does not move with the game.
        request.Spots[0].Done = true;
        data.Active[0].Spots[0].Done.ShouldBeFalse();

        RequestData old = JsonSerializer.Deserialize<RequestData>("{\"Active\":[{\"Id\":1,\"Kind\":0}]}")!;
        old.Works.ShouldBeEmpty();
        old.Active[0].Spots.ShouldBeEmpty();
    }

    [Test]
    public void TheOldestWorkComesDownWhenThereAreTooMany()
    {
        RequestState state = new();
        int limit = ErrandRules.Limit(RequestKind.Pump);
        for (int i = 0; i <= limit; i++)
        {
            state.Build(new ErrandWork { Kind = RequestKind.Pump, X = i });
        }

        state.Build(new ErrandWork { Kind = RequestKind.Burial, X = 99f });
        state.Works.Count(w => w.Kind == RequestKind.Pump).ShouldBe(limit);
        state.Works.ShouldNotContain(w => w.X == 0f);
        state.Works.Count.ShouldBe(limit + 1);
    }

    [Test]
    public void EveryCityHasFreePlacesForErrandsClearOfDoorsAndSearches()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            int streets = 0;
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<ContractSpot> spots = ErrandSites.In(city, zone, [], new SeededRandom(seed));
                streets += spots.Count >= 3 ? 1 : 0;
                foreach (ContractSpot spot in spots)
                {
                    zone.CanStandBody(spot.Point).ShouldBeTrue();
                    zone.Containers.ShouldAllBe(c => Math.Abs(c.UsePoint.X - spot.X) >= 40f || Math.Abs(c.UsePoint.Y - spot.Y) >= 24f);
                    zone.Gates.Where(g => g.Side.IsHorizontalEdge).ShouldAllBe(g => Math.Abs(g.Position - spot.X) >= 34f);
                }

                if (spots.Count > 0)
                {
                    List<ContractSpot> again = ErrandSites.In(city, zone, [spots[0].Point], new SeededRandom(seed));
                    again.ShouldAllBe(s => s.Point.DistanceTo(spots[0].Point) >= 30f);
                }
            }

            streets.ShouldBeGreaterThanOrEqualTo(2, $"seed {seed}");
        }
    }

    [Test]
    public void EachErrandHasItsOwnPictureBeforeAndAfter()
    {
        List<string> pictures = [];
        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            foreach (bool done in new[] { false, true })
            {
                PixelCanvas picture = ErrandArt.Paint(kind, done, 1);
                pictures.Add(string.Join(',', Enumerable.Range(0, picture.Width * picture.Height).Select(i => picture.Get(i % picture.Width, i / picture.Width).ToRgba32())));
            }
        }

        pictures.Add(string.Join(',', Enumerable.Range(0, 40 * 46).Select(i => ErrandArt.Paint(RequestKind.Pump, true, 1, true).Get(i % 40, i / 40).ToRgba32())));
        pictures.Distinct().Count().ShouldBe(pictures.Count);
    }
}
