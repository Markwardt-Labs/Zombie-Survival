namespace Markwardt.ZombieSurvival;

/// <summary>The content coverage audit: the street props, set pieces, loops, critters, ground marks and interior props that generated cities never place are found, and the coverage pass puts the missing ones in without moving anything older or any planned encounter.</summary>
public class CoverageTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Signature(IEnumerable<EncounterPlan> plans)
        => string.Join(";", plans.Select(p => $"{p.Key}:{p.Kind}:{p.Anchor}:{p.Seed}:{string.Join(",", p.Points.OrderBy(q => q.Key, StringComparer.Ordinal).Select(q => $"{q.Key}={q.Value}"))}"));

    [Test]
    public void TheEncountersPlannedBeforeTheCoveragePassAreTheOnesOfTheFinishedCity()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            city.PlannedEncounters.ShouldNotBeEmpty();
            Signature(EncounterPlanner.Plan(city)).ShouldBe(Signature(city.PlannedEncounters), $"seed {seed}");
        }
    }

    [Test]
    public void TheCoveragePassKeepsEveryStreetFreeOfAnythingThatBlocksTheWalkingLaneOrADoor()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<float> openings = [.. street.Gates.Select(g => g.Position), .. city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).Select(b => b.DoorX)];
                foreach (StreetProp prop in street.CoverageProps.Where(p => StreetPropCatalog.Get(p.Id).Blocks))
                {
                    Rect2 rect = Colliders.Of(StreetPropCatalog.Get(prop.Id), prop.Position);
                    (rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} street {street.Id} {prop.Id} blocks the walking lane");
                    if (prop.Position.Y < CityMap.LaneY)
                    {
                        openings.Any(o => o > rect.Position.X - 12f && o < rect.End.X + 12f).ShouldBeFalse($"seed {seed} street {street.Id} {prop.Id} covers a door or gate");
                    }
                }
            }
        }
    }

    [Test]
    public void EveryDistrictOfEverySharedCityPlansEncountersEvenTheMedicalOneCutByRubble()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.District != District.Downtown))
            {
                city.PlannedEncounters.Count(p => p.Zone == street.Id).ShouldBeGreaterThan(0, $"seed {seed} {street.District} street {street.Id}");
            }
        }
    }

    [Test]
    public void EverySharedCityShowsEachAmbientLoopThatAPropCarries()
    {
        AmbientLoopKind[] carried =
        [
            AmbientLoopKind.Flame, AmbientLoopKind.Campfire, AmbientLoopKind.TorchFlame, AmbientLoopKind.TankVent, AmbientLoopKind.HopperDust, AmbientLoopKind.BoilSteam,
            AmbientLoopKind.CraneLight, AmbientLoopKind.TrafficCycle, AmbientLoopKind.EngineLights, AmbientLoopKind.TramSpark, AmbientLoopKind.BuoyLight, AmbientLoopKind.FountainSplash,
        ];
        // The tour city (the default seed) must show every one, the others at least as a group, since a loop is planned by chance from its prop.
        HashSet<AmbientLoopKind> all = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            HashSet<AmbientLoopKind> kinds = [.. city.Zones.SelectMany(z => AmbientLoops.Plan(city, z).Select(l => l.Kind))];
            all.UnionWith(kinds);
            if (seed == 12345)
            {
                foreach (AmbientLoopKind kind in carried)
                {
                    kinds.ShouldContain(kind, $"seed {seed} plans no {kind} loop");
                }
            }
        }

        foreach (AmbientLoopKind kind in carried)
        {
            all.ShouldContain(kind, $"no shared seed plans a {kind} loop");
        }
    }

    [Test]
    public void TheSharedCitiesAndTheDistrictRulesAgreeOnWhereEveryUnplacedPropMayStand()
    {
        CoverageReport report = CoverageAudit.Of(seeds.Select(TestCities.Get));
        foreach (string id in report.UnplacedStreetProps)
        {
            StreetPropContext.Has(id).ShouldBeTrue(id);
            StreetPropContext.Of(id).Districts.ShouldNotBeEmpty(id);
        }

        CoverageAudit.RequiredStreetProps().ShouldNotContain("scarecrow");
        CoverageAudit.RequiredStreetProps().ShouldNotContain("tunnel_pillar");
        CoverageAudit.Describe(report).ShouldContain(l => l.StartsWith("COVERAGE seeds", StringComparison.Ordinal));
    }

    [Test]
    public void TwelveMoreCitiesPlaceEveryStreetPropLoopCritterGroundMarkAndInteriorPropAtLeastOnce()
    {
        int[] all = [.. seeds, .. CoverageAudit.MoreSeeds];
        CityMap[] cities = new CityMap[all.Length];
        Parallel.For(0, all.Length, i => cities[i] = seeds.Contains(all[i]) ? TestCities.Get(all[i]) : CityMap.Generate(all[i]));
        CoverageReport report = CoverageAudit.Of(cities);
        string[] misses = [.. CoverageAudit.Describe(report).Where(l => l.Contains("COVERAGE FAIL", StringComparison.Ordinal))];
        string.Join("\n", misses).ShouldBeEmpty();
    }
}
