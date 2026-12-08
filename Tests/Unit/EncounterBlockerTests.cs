#if DEBUG
namespace Markwardt.ZombieSurvival;

public class EncounterBlockerTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void EncounterVehiclesStandOnTheRoadAndTheRestOfThePiecesOnFittingGround()
    {
        int vehicles = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (EncounterPlan plan in EncounterPlanner.Plan(map))
            {
                foreach (EncounterSprite sprite in EncounterRegistry.Of(plan.Kind).Draw(plan, new EncounterState(plan, [])).Sprites.Where(s => s.Canvas == null))
                {
                    StreetPlacements.Allows(StreetPropCatalog.Get(sprite.Prop).Placement, sprite.Foot.Y).ShouldBeTrue($"seed {seed} {plan.Kind} {sprite.Prop} at {sprite.Foot}");
                    vehicles += StreetPropCatalog.Get(sprite.Prop).Placement == StreetPlacement.Road ? 1 : 0;
                }
            }
        }

        vehicles.ShouldBeGreaterThan(5);
    }

    [Test]
    public void EncounterBlockersLeaveEverySpotAndGateReachable()
    {
        int checkedPlans = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            HashSet<int> split = map.Rubble.Select(r => r.Zone).ToHashSet();
            foreach (IGrouping<int, EncounterPlan> group in EncounterPlanner.Plan(map).Where(p => !split.Contains(p.Zone)).GroupBy(p => p.Zone))
            {
                ZoneInfo zone = map.Zones[group.Key];
                List<Rect2> added = [];
                foreach (EncounterPlan plan in group)
                {
                    added.AddRange(EncounterBlockers.Of(plan, new EncounterState(plan, [])));
                    added.AddRange(EncounterBlockers.Of(plan, new EncounterState(plan, [$"{plan.Key}:open", $"{plan.Key}:switch", plan.Key])));
                }

                zone.Blockers.AddRange(added);
                map.ResetNavigation(zone.Id);
                try
                {
                    List<Vector2> spots = group.SelectMany(p => p.Spots.Select(s => s.Point)).ToList();
                    spots.AddRange(zone.Gates.Select(g => zone.Standing(g) + (g.Side.Inward * 6f)));
                    NavGrid grid = map.Navigation(zone.Id);
                    int first = grid.Region(spots[0]);
                    first.ShouldBeGreaterThan(0, $"seed {seed} zone {zone.Id}");
                    foreach (Vector2 spot in spots.Skip(1))
                    {
                        grid.Region(spot).ShouldBe(first, $"seed {seed} zone {zone.Id} spot {spot} is walled off by an encounter");
                    }

                    foreach (EncounterPlan plan in group)
                    {
                        foreach (EncounterSpot spot in plan.Spots)
                        {
                            added.Any(b => b.HasPoint(spot.Point)).ShouldBeFalse($"seed {seed} {plan.Kind} spot {spot.Point} is inside a blocker");
                        }

                        checkedPlans++;
                    }
                }
                finally
                {
                    foreach (Rect2 rect in added)
                    {
                        zone.Blockers.Remove(rect);
                    }

                    map.ResetNavigation(zone.Id);
                }
            }
        }

        checkedPlans.ShouldBeGreaterThan(30);
    }

    [Test]
    public void ABlockerIsMadeOfEveryBlockingCatalogPropAndEveryShadowedPaintedPiece()
    {
        EncounterPicture picture = new(
            [
                new("car", new Vector2(100f, 262f), "car_van"),
                new("blood", new Vector2(150f, 262f), "blood_pool"),
                new("fuse", new Vector2(200f, 262f), string.Empty, new PixelCanvas(14, 20), false, 14),
                new("dog", new Vector2(250f, 262f), string.Empty, new PixelCanvas(14, 20), false, 18),
                new("cable", new Vector2(300f, 262f), string.Empty, new PixelCanvas(14, 20), false, 0),
            ],
            []);
        List<Rect2> rects = EncounterBlockers.Of(picture);
        rects.Count.ShouldBe(2);
        rects[0].ShouldBe(Colliders.Of(StreetPropCatalog.Get("car_van"), new Vector2(100f, 262f)));
        rects[1].Size.X.ShouldBe(14f);
    }
}
#endif
