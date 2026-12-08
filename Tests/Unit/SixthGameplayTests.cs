namespace Markwardt.ZombieSurvival;

public class SixthGameplayTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void TheStreetFindsOfTheFifthRoundReallyTurnUpInTheCitiesOfTheTestSeeds()
    {
        EncounterKind[] kinds = [EncounterKind.ForgeCart, EncounterKind.SeamstressTrunk, EncounterKind.KidsFort, EncounterKind.DeadDrop, EncounterKind.FishermansBucket, EncounterKind.HerbalistCart];
        HashSet<EncounterKind> seen = [];
        foreach (int seed in seeds)
        {
            List<EncounterPlan> plans = EncounterPlanner.Plan(TestCities.Get(seed));
            seen.UnionWith(plans.Select(p => p.Kind).Where(kinds.Contains));
            kinds.Count(k => plans.Any(p => p.Kind == k)).ShouldBeGreaterThan(1, $"seed {seed}: the finds must fit on the sidewalk");
        }

        seen.Count.ShouldBeGreaterThan(3);
    }

    [Test]
    public void EveryFifthRoundSpotSitsOnGroundABodyCanStandOn()
    {
        foreach (EncounterKind kind in new[] { EncounterKind.ForgeCart, EncounterKind.SeamstressTrunk, EncounterKind.KidsFort, EncounterKind.DeadDrop, EncounterKind.FishermansBucket, EncounterKind.HerbalistCart })
        {
            foreach (int seed in seeds)
            {
                CityMap city = TestCities.Get(seed);
                foreach (EncounterPlan plan in EncounterPlanner.Plan(city).Where(p => p.Kind == kind))
                {
                    plan.Spots.ShouldNotBeEmpty();
                    foreach (EncounterSpot spot in plan.Spots)
                    {
                        city.Zones[plan.Zone].CanStandBody(spot.Point, true).ShouldBeTrue($"{kind} seed {seed}");
                    }
                }
            }
        }
    }
}
