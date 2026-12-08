namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    private static readonly BuildingType[] chimneyKinds = [BuildingType.House, BuildingType.Cottage, BuildingType.Brownstone, BuildingType.Tenement, BuildingType.Bar];

    private static readonly BuildingType[] radarKinds = [BuildingType.Armory, BuildingType.Barracks, BuildingType.CivilDefense, BuildingType.Hospital, BuildingType.Highrise, BuildingType.PowerPlant, BuildingType.PoliceStation];

    private static readonly BuildingType[] buntingKinds = [BuildingType.CornerShop, BuildingType.Bakery, BuildingType.Bar, BuildingType.Diner, BuildingType.Hotel, BuildingType.School, BuildingType.Hardware];

    private static readonly BuildingType[] flareKinds = [BuildingType.Foundry, BuildingType.PowerPlant, BuildingType.Warehouse, BuildingType.PumpStation, BuildingType.ConstructionYard];

    private static readonly BuildingType[] steamKinds = [BuildingType.Warehouse, BuildingType.Hospital, BuildingType.Laundromat, BuildingType.Supermarket, BuildingType.Hotel, BuildingType.Foundry, BuildingType.Bakery];

    private static readonly BuildingType[] vaneKinds = [BuildingType.House, BuildingType.Cottage, BuildingType.Church, BuildingType.Bar, BuildingType.Brownstone, BuildingType.School];

    private static readonly BuildingType[] lanternKinds = [BuildingType.Bar, BuildingType.Hotel, BuildingType.Church, BuildingType.Theater, BuildingType.Brownstone, BuildingType.Diner];

    /// <summary>Plans the seventh round loops from their own random stream (8101, zone, 5), after every older loop so none of them moves: engine lights, tram sparks and buoy lamps on props, and chimney smoke, radar dishes, bunting, gas flares, roof steam, weathervanes and lanterns on buildings.</summary>
    public static IReadOnlyList<AmbientLoop> PlanEighth(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind != ZoneKind.Street)
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 8101, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            Vector2 foot = prop.Position;
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            if (prop.Id == "fire_engine" && random.Chance(0.9f))
            {
                float local = def.Width - 2f - 28f;
                float left = prop.Flip ? foot.X + (def.Width / 2f) - local - 12f : foot.X - (def.Width / 2f) + local;
                loops.Add(new AmbientLoop(AmbientLoopKind.EngineLights, new Vector2(MathF.Round(left), MathF.Round(foot.Y - 49f)), random.Int(1, 1000), prop.Flip, 0));
            }
            else if (prop.Id == "tram_car" && random.Chance(0.7f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.TramSpark, new Vector2(MathF.Round(foot.X - 5f), MathF.Round(foot.Y - def.Height - 4f)), random.Int(1, 1000), false, 0));
            }
            else if (prop.Id == "buoy_pile" && random.Chance(0.8f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.BuoyLight, new Vector2(MathF.Round(foot.X - 3f), MathF.Round(foot.Y - def.Height - 2f)), random.Int(1, 1000), false, 0));
            }
        }

        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor))
        {
            SeededRandom own = SeededRandom.From(building.Seed, 8101, 5);
            float roof = CityMap.BaseY - building.Height;
            float half = (building.Width / 2f) - 22f;
            float RoofX() => building.CenterX + own.Range(-half, half);
            if (building.Height >= 60 && chimneyKinds.Contains(building.Type) && own.Chance(0.4f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.ChimneySmoke, new Vector2(MathF.Round(RoofX()), MathF.Round(roof - 28f)), own.Int(1, 1000), own.Chance(0.5f), 0));
            }

            if (building.Height >= 70 && radarKinds.Contains(building.Type) && own.Chance(0.5f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.RadarSweep, new Vector2(MathF.Round(RoofX()), MathF.Round(roof - 19f)), own.Int(1, 1000), false, 0));
            }

            if (building.Height >= 100 && buntingKinds.Contains(building.Type) && own.Chance(0.3f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.Bunting, new Vector2(MathF.Round(building.CenterX + own.Range(-half * 0.5f, half * 0.5f) - 15f), MathF.Round(CityMap.BaseY - own.Range(88f, Math.Min(104f, building.Height - 14f)))), own.Int(1, 1000), false, 0));
            }

            if (building.Height >= 70 && flareKinds.Contains(building.Type) && building.District == District.Industrial && own.Chance(0.5f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.GasFlare, new Vector2(MathF.Round(RoofX()), MathF.Round(roof - 29f)), own.Int(1, 1000), false, 0));
            }

            if (building.Height >= 70 && steamKinds.Contains(building.Type) && own.Chance(0.3f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.RoofSteam, new Vector2(MathF.Round(RoofX()), MathF.Round(roof - 27f)), own.Int(1, 1000), own.Chance(0.5f), 0));
            }

            if (building.Height >= 70 && vaneKinds.Contains(building.Type) && own.Chance(0.3f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.Weathervane, new Vector2(MathF.Round(RoofX()), MathF.Round(roof - 19f)), own.Int(1, 1000), own.Chance(0.5f), 0));
            }

            if (building.Height >= 70 && lanternKinds.Contains(building.Type) && building.Ruin < 3 && own.Chance(building.District is District.OldTown or District.Waterfront ? 0.6f : 0.25f))
            {
                float side = own.Chance(0.5f) ? 1f : -1f;
                loops.Add(new AmbientLoop(AmbientLoopKind.HangingLantern, new Vector2(MathF.Round(building.CenterX + (side * ((building.Width / 2f) - 12f))), MathF.Round(CityMap.BaseY - own.Range(52f, 62f))), own.Int(1, 1000), false, 0));
            }
        }

        return loops;
    }
}
