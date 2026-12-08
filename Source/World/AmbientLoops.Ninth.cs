namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    private static readonly BuildingType[] beaconKinds = [BuildingType.Highrise, BuildingType.Office, BuildingType.Hotel, BuildingType.Hospital, BuildingType.PowerPlant];

    private static readonly BuildingType[] plantKinds = [BuildingType.Apartments, BuildingType.Brownstone, BuildingType.Tenement, BuildingType.House, BuildingType.Hotel];

    private static readonly BuildingType[] plumeKinds = [BuildingType.Foundry, BuildingType.Warehouse, BuildingType.PumpStation, BuildingType.ConstructionYard];

    /// <summary>Plans the round eight loops from their own random stream (9101, zone, 5), after every older loop so none of them moves: moths round a lantern stand, a blinking signal lamp, a torch flame, a patio heater glow, a boiling pot, a tank vent and hopper dust on props, and roof beacons, hanging plants and stack plumes on buildings.</summary>
    public static IReadOnlyList<AmbientLoop> PlanNinth(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind != ZoneKind.Street)
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 9101, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            (AmbientLoopKind Kind, int Width, int Height, float Chance)? found = prop.Id switch
            {
                "lantern_stand" => (AmbientLoopKind.LampMoths, 14, 12, 0.8f),
                "signal_pole" => (AmbientLoopKind.SignalBlink, 6, 6, 1f),
                "torch_cart" => (AmbientLoopKind.TorchFlame, 10, 14, 1f),
                "patio_heater" => (AmbientLoopKind.PatioGlow, 12, 12, 0.8f),
                "boil_pot" => (AmbientLoopKind.BoilSteam, 14, 18, 1f),
                "tank_row" => (AmbientLoopKind.TankVent, 12, 16, 0.7f),
                "hopper_bin" => (AmbientLoopKind.HopperDust, 14, 12, 0.7f),
                _ => null,
            };
            if (found is { } loop && random.Chance(loop.Chance))
            {
                loops.Add(new AmbientLoop(loop.Kind, new Vector2(MathF.Round(prop.Position.X - (loop.Width / 2f)), MathF.Round(prop.Position.Y - def.Height - loop.Height + 3f)), random.Int(1, 1000), random.Chance(0.5f), 0));
            }
        }

        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor))
        {
            SeededRandom own = SeededRandom.From(building.Seed, 9101, 5);
            float roof = CityMap.BaseY - building.Height;
            float half = (building.Width / 2f) - 22f;
            if (building.Height >= 90 && beaconKinds.Contains(building.Type) && own.Chance(0.6f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.RoofBeacon, new Vector2(MathF.Round(building.CenterX + own.Range(-half, half)), MathF.Round(roof - 10f)), own.Int(1, 1000), false, 0));
            }

            if (building.Height >= 80 && plantKinds.Contains(building.Type) && building.Ruin < 3 && own.Chance(0.35f))
            {
                float side = own.Chance(0.5f) ? 1f : -1f;
                loops.Add(new AmbientLoop(AmbientLoopKind.HangingPlant, new Vector2(MathF.Round(building.CenterX + (side * ((building.Width / 2f) - 20f))), MathF.Round(CityMap.BaseY - own.Range(46f, 58f))), own.Int(1, 1000), own.Chance(0.5f), 0));
            }

            if (building.Height >= 70 && plumeKinds.Contains(building.Type) && building.District == District.Industrial && own.Chance(0.4f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.StackPlume, new Vector2(MathF.Round(building.CenterX + own.Range(-half, half)), MathF.Round(roof - 34f)), own.Int(1, 1000), own.Chance(0.5f), 0));
            }
        }

        return loops;
    }
}
