namespace Markwardt.ZombieSurvival;

/// <summary>Street encounters are staged over the clutter of the street, so what they stand on has to give way or stand in front.</summary>
public class StagedGroundTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void ClutterAnEncounterStandsOnGivesWayAndSearchablePiecesStandInFront()
    {
        int cleared = 0;
        int fronted = 0;
        int pieces = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            pieces += city.PlannedEncounters.Sum(p => p.Points.Keys.Count(name => city.Staged.PieceFrontOf(p.Key, name) > p.Point(name).Y));
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlySet<int> gone = city.Staged.Cleared(zone.Id);
                HashSet<int> hidden = city.HiddenProps(zone);
                cleared += gone.Count;
                foreach (ContainerInfo container in zone.Containers)
                {
                    gone.ShouldNotContain(container.PropIndex);
                    fronted += city.Staged.FrontOf(zone.Id, container.PropIndex) is { } ? 1 : 0;
                }

                foreach (LiveCar car in city.StreetHazards.Cars.Where(c => c.Zone == zone.Id))
                {
                    gone.ShouldNotContain(car.PropIndex);
                }

                // Nothing small is left drawn through a vehicle or other piece that hides it.
                foreach ((float left, float right, float foot, float height) in city.PlannedEncounters.Where(p => p.Zone == zone.Id).SelectMany(StagedGround.Pieces))
                {
                    for (int i = 0; i < zone.StreetProps.Count; i++)
                    {
                        StreetProp prop = zone.StreetProps[i];
                        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                        bool small = def.Width <= 30 && def.Height <= 30 && prop.Id is "bollard" or "flowering_bush" or "queue_stanchions";
                        if (small && !hidden.Contains(i) && zone.Containers.All(c => c.PropIndex != i))
                        {
                            StagedGround.Swallowed(prop.Position, def.Width, def.Height, left, right, foot, height).ShouldBeFalse($"seed {seed} zone {zone.Id} {prop.Id} at {prop.Position}");
                        }
                    }
                }
            }
        }

        pieces.ShouldBeGreaterThan(0);
        cleared.ShouldBeGreaterThan(20);
        cleared.ShouldBeLessThan(600);
        fronted.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ForageSitesKeepOutOfEncountersJobSpotsAndDens()
    {
        int sites = 0;
        List<string> crowded = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            ILookup<int, Vector2> markers = ContractSites.Plan(city, city.PlannedEncounters).Values.SelectMany(v => v).Select(s => (s.Zone, Point: new Vector2(s.X, s.Y)))
                .Concat(city.Packs.Select(p => (p.Zone, Point: p.Den)))
                .ToLookup(m => m.Zone, m => m.Point);
            foreach (ForageSite site in ForagePlan.Plan(city, seed).Where(s => s.Kind != ForageKind.Wreck && city.Zones[s.Zone].Kind == ZoneKind.Street))
            {
                sites++;
                if (ForagePlan.Crowded(site.HalfWidth, site.Position, city.PlannedEncounters.Where(p => p.Zone == site.Zone), markers[site.Zone]))
                {
                    crowded.Add($"seed {seed} zone {site.Zone} {site.Kind} at {site.Position}");
                }
            }
        }

        sites.ShouldBeGreaterThan(100);

        // A street with no other room in view keeps its site where it was.
        crowded.Count.ShouldBeLessThan(sites / 30, string.Join("; ", crowded));
    }

    [Test]
    public void CartsAndPilesKeepOffDensAndSearchSpots()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            (List<(int Zone, Vector2 Position)> carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> piles) = HaulPlanner.Plan(city, (zone, point, half) => HaulPlanner.ClearOfFixed(city, zone, point, half, []));
            carts.Count.ShouldBeGreaterThan(0);
            foreach ((int zone, Vector2 at) in carts.Concat(piles.Select(p => (p.Zone, p.Position))))
            {
                city.Packs.Where(p => p.Zone == zone).ShouldAllBe(p => Math.Abs(p.Den.X - at.X) >= 50f);
                city.Zones[zone].Containers.ShouldAllBe(c => Math.Abs(c.UsePoint.X - at.X) >= 32f || Math.Abs(c.UsePoint.Y - at.Y) >= 30f);
            }
        }
    }

    [Test]
    public void ClearedClutterNoLongerBlocks()
    {
        CityMap city = CityMap.Generate(4);
        int before = city.Zones.Sum(z => z.Blockers.Count);
        city.ClearStagedBlockers();
        city.Zones.Sum(z => z.Blockers.Count).ShouldBeLessThan(before);
    }
}
