#if DEBUG
namespace Markwardt.ZombieSurvival;

public class StreetPlacementTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    /// <summary>Lawn, garden and yard things that make no sense on a street or sidewalk.</summary>
    private static readonly string[] banned = ["tree_dead", "tree_oak", "bush", "pool", "swimming_pool", "kiddie_pool", "hedge", "playground", "garden_chair", "laundry_line"];

    [Test]
    public void NoLawnOrGardenKindExistsInTheCatalogOrTheStreets()
    {
        foreach (string id in banned)
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeFalse(id);
        }

        foreach (int seed in seeds)
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                zone.StreetProps.Select(p => p.Id).Intersect(banned).ShouldBeEmpty($"seed {seed} zone {zone.Id}");
            }
        }
    }

    [Test]
    public void EveryKindInAStreetPoolHasAPlacementThatFitsItsRow()
    {
        List<(string Name, StreetStyle Style)> styles = [("standard", StreetPropPlacer.Standard)];
        styles.AddRange(Enum.GetValues<District>().Select(d => (d.ToString(), DistrictStyles.Of(d))).Where(p => p.Item2 != null).Select(p => (p.Item1, p.Item2!)));
        foreach ((string name, StreetStyle style) in styles)
        {
            foreach (string id in style.Back.Concat(style.Front).Append(style.Lamp))
            {
                StreetPropCatalog.Get(id).Placement.ShouldNotBe(StreetPlacement.Road, $"{name}: {id} is a road prop in a sidewalk pool");
            }

            foreach (string id in style.Road.Concat(style.Decals))
            {
                StreetPropCatalog.Get(id).Placement.ShouldNotBe(StreetPlacement.Sidewalk, $"{name}: {id} is a sidewalk prop in a road pool");
            }

            foreach (StreetPropPlacer.Piece piece in style.Clusters.SelectMany(c => c.Pieces))
            {
                StreetPlacements.Allows(StreetPropCatalog.Get(piece.Id).Placement, piece.Row).ShouldBeTrue($"{name}: {piece.Id} in row {piece.Row}");
            }
        }
    }

    [Test]
    public void EveryPlacedStreetPropStandsInARowItsPlacementAllows()
    {
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => p.Position.X > CityMap.Margin && p.Position.X < street.Width - CityMap.Margin))
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    StreetPlacements.Allows(def.Placement, prop.Position.Y).ShouldBeTrue($"seed {seed} zone {street.Id} {prop.Id} ({def.Placement}) at {prop.Position}");
                    checkedProps++;
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(1500);
    }

    [Test]
    public void VehiclesAndBarricadesAreRoadPropsAndFurnitureIsSidewalkOnly()
    {
        foreach (string id in new[] { "car_sedan", "car_van", "car_wreck", "burned_car", "truck", "concrete_barrier", "army_truck", "army_jeep", "ambulance_wreck", "shipping_container" })
        {
            StreetPropCatalog.Get(id).Placement.ShouldBe(StreetPlacement.Road, id);
        }

        foreach (string id in new[] { "bench", "hydrant", "mailbox", "lamp_post", "bus_stop", "phone_booth", "parking_meter", "planter", "newsstand" })
        {
            StreetPropCatalog.Get(id).Placement.ShouldBe(StreetPlacement.Sidewalk, id);
        }

        StreetPlacements.Allows(StreetPlacement.Sidewalk, StreetPropPlacer.Row.Front).ShouldBeTrue();
        StreetPlacements.Allows(StreetPlacement.Sidewalk, StreetPropPlacer.Row.RoadUpper).ShouldBeFalse();
        StreetPlacements.Allows(StreetPlacement.Road, StreetPropPlacer.Row.Back).ShouldBeFalse();
        StreetPlacements.Allows(StreetPlacement.Any, StreetPropPlacer.Row.RoadLower).ShouldBeTrue();
        StreetPlacements.Allows(StreetPlacement.Road, StreetPlacements.RoadTop).ShouldBeTrue();
        StreetPlacements.Allows(StreetPlacement.Sidewalk, StreetPlacements.RoadTop - 1f).ShouldBeTrue();
    }
}
#endif
