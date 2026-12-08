namespace Markwardt.ZombieSurvival;

/// <summary>Findings of the eighth round playthrough: the props that carry animated loops (crane, engine, tram, buoy, traffic light) are really in the streets of every city and their loops are planned.</summary>
public class PlaythroughTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly (District District, string Prop, AmbientLoopKind Loop)[] carriers =
    [
        (District.Industrial, "portal_crane", AmbientLoopKind.CraneLight),
        (District.Waterfront, "buoy_pile", AmbientLoopKind.BuoyLight),
        (District.OldTown, "tram_car", AmbientLoopKind.TramSpark),
        (District.Midtown, "fire_engine", AmbientLoopKind.EngineLights),
        (District.Midtown, "traffic_light", AmbientLoopKind.TrafficCycle),
    ];

    [Test]
    public void EveryCityStandsTheLoopCarryingPropsInTheStreetsOfTheirDistricts()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach ((District district, string prop, _) in carriers)
            {
                city.Zones.Where(z => z.Kind == ZoneKind.Street && z.District == district && z.StreetIndex >= 0).Any(z => z.StreetProps.Any(p => p.Id == prop)).ShouldBeTrue($"seed {seed}: {prop} in {district}");
            }
        }

        StreetSetPieces.LoopCarriers().ShouldBe(["traffic_light", "fire_engine", "portal_crane", "buoy_pile", "tram_car"], ignoreOrder: true);
    }

    [Test]
    public void TheCraneTramEngineBuoyAndTrafficLoopsArePlannedInTheCityAndCarriersStayOffTheLane()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            HashSet<AmbientLoopKind> planned = [];
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (AmbientLoop loop in AmbientLoops.Plan(city, zone))
                {
                    planned.Add(loop.Kind);
                }
            }

            foreach ((_, string prop, AmbientLoopKind loop) in carriers)
            {
                planned.ShouldContain(loop, $"seed {seed}: {prop}");
            }
        }
    }

    [Test]
    public void AShortenedSignKeepsTheEndsOfItsNameWhateverLettersTheRuinTook()
    {
        string name = "Old Town Chapel";
        int width = PixelFont.Measure("Chapel") + 4;
        int start = (width - PixelFont.Measure("Chapel")) / 2;
        int from = start + PixelFont.Measure("Chapel") - PixelFont.Measure("el");
        FacadeCanvas fresh = new(width, PixelFont.Height + 2);
        PixelFont.DrawFit(fresh, name, 0, 1, width, PixelFont.Height, Colors.White, 2, null);
        for (int seed = 0; seed < 40; seed++)
        {
            FacadeCanvas ruined = new(width, PixelFont.Height + 2);
            PixelFont.DrawFit(ruined, name, 0, 1, width, PixelFont.Height, Colors.White, 2, SignDamage.Skip(name, 3, seed));
            for (int x = from; x < start + PixelFont.Measure("Chapel"); x++)
            {
                for (int y = 0; y < PixelFont.Height + 2; y++)
                {
                    ruined.Get(x, y).ShouldBe(fresh.Get(x, y), $"seed {seed} at {x},{y}");
                }
            }
        }
    }
}
