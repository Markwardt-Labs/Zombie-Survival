namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    private static readonly HashSet<string> tentIds = ["tent", "army_tent_big", "hazmat_tent", "food_drive", "medical_tent", "tent_camp"];

    private static readonly HashSet<string> binIds = ["dumpster", "trash_heap", "trash_bags", "crate_pile", "rubble_heap", "wheelie_bins"];

    private static readonly BuildingType[] neonKinds = [BuildingType.Bar, BuildingType.Diner, BuildingType.CornerShop, BuildingType.Pharmacy, BuildingType.Hotel, BuildingType.Theater, BuildingType.Laundromat];

    private static readonly BuildingType[] fanKinds = [BuildingType.Office, BuildingType.Apartments, BuildingType.Tenement, BuildingType.Hotel, BuildingType.Clinic, BuildingType.Highrise, BuildingType.Supermarket, BuildingType.Bakery];

    private static readonly BuildingType[] sockKinds = [BuildingType.Warehouse, BuildingType.Armory, BuildingType.Barracks, BuildingType.Foundry, BuildingType.PowerPlant, BuildingType.ConstructionYard, BuildingType.PumpStation];

    private static readonly BuildingType[] washKinds = [BuildingType.Apartments, BuildingType.Tenement, BuildingType.House, BuildingType.Cottage, BuildingType.Brownstone];

    /// <summary>The words of the neon signs by variant: 0 OPEN (red), 1 BAR (cyan), 2 24H (amber).</summary>
    public static readonly string[] NeonWords = ["OPEN", "BAR", "24H"];

    /// <summary>Returns the frame of a flickering neon sign: on, with a short stutter of dim and off every few seconds, at the pace of a frame so it never changes faster than the other loops.</summary>
    public static int NeonFrame(float time, int seed)
    {
        int step = (int)MathF.Floor(time / Pace(AmbientLoopKind.NeonFlicker)) + (seed % 40);
        return (step % 40) switch
        {
            17 or 19 or 31 => 1,
            18 => 2,
            _ => 0,
        };
    }

    /// <summary>Plans the sixth round loops from their own random stream (7101, zone, 5) so no earlier loop moves: neon signs and rooftop fans, windsocks and laundry on the buildings, and fountain jets, campfires, rats, birds on wires, crane lights and cycling traffic lights on the props.</summary>
    public static IReadOnlyList<AmbientLoop> PlanMore(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind != ZoneKind.Street && zone.Kind != ZoneKind.Tunnel)
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 7101, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            Vector2 foot = prop.Position;
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            if (tentIds.Contains(prop.Id) && random.Chance(0.55f))
            {
                float x = foot.X + (def.Width / 2f) + 3f;
                loops.Add(new AmbientLoop(AmbientLoopKind.Campfire, new Vector2(MathF.Round(x), MathF.Round(foot.Y - 15f)), random.Int(1, 1000), false, 0));
            }
            else if (binIds.Contains(prop.Id) && zone.Kind == ZoneKind.Street && random.Chance(0.35f))
            {
                float x = foot.X + random.Range(-def.Width / 3f, def.Width / 3f);
                loops.Add(new AmbientLoop(AmbientLoopKind.RatTail, new Vector2(MathF.Round(x), MathF.Round(foot.Y - 5f)), random.Int(1, 1000), random.Chance(0.5f), 0));
            }
            else if (prop.Id is "stone_fountain" && random.Chance(0.8f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.FountainSplash, new Vector2(MathF.Round(foot.X - 8f), MathF.Round(foot.Y - def.Height + 2f)), random.Int(1, 1000), false, 0));
            }
            else if (prop.Id is "water_fountain" && random.Chance(0.6f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.FountainSplash, new Vector2(MathF.Round(foot.X - 5f), MathF.Round(foot.Y - def.Height - 1f)), random.Int(1, 1000), false, 1));
            }
            else if (prop.Id == "utility_pole" && zone.Kind == ZoneKind.Street && random.Chance(0.4f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.WireBirds, new Vector2(MathF.Round(foot.X - 14f), MathF.Round(foot.Y - AmbientPlan.PoleHeight + 1f)), random.Int(1, 1000), random.Chance(0.5f), 0));
            }
            else if (prop.Id == "portal_crane")
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.CraneLight, new Vector2(MathF.Round(foot.X - 4f), MathF.Round(foot.Y - def.Height)), random.Int(1, 1000), false, 0));
            }
            else if (prop.Id == "traffic_light" && random.Chance(0.6f))
            {
                float left = prop.Flip ? foot.X + 8f - 5f - 6f : foot.X - 8f + 5f;
                loops.Add(new AmbientLoop(AmbientLoopKind.TrafficCycle, new Vector2(MathF.Round(left), MathF.Round(foot.Y - def.Height + 4f)), random.Int(1, 1000), prop.Flip, 0));
            }
        }

        if (zone.Kind == ZoneKind.Street)
        {
            foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor))
            {
                SeededRandom own = SeededRandom.From(building.Seed, 7101, 5);
                float roof = CityMap.BaseY - building.Height;
                float half = (building.Width / 2f) - 24f;
                if (neonKinds.Contains(building.Type) && building.Ruin < 3 && own.Chance(0.5f))
                {
                    int word = building.Type switch { BuildingType.Bar or BuildingType.Hotel => 1, BuildingType.CornerShop or BuildingType.Pharmacy or BuildingType.Laundromat => 2, _ => 0 };
                    float edge = building.CenterX + ((own.Chance(0.5f) ? 1f : -1f) * own.Range(half * 0.45f, half));
                    loops.Add(new AmbientLoop(AmbientLoopKind.NeonFlicker, new Vector2(MathF.Round(edge - 10f), MathF.Round(CityMap.BaseY - own.Range(34f, 46f))), own.Int(1, 1000), false, word));
                }

                if (building.Height >= 70 && fanKinds.Contains(building.Type) && own.Chance(0.4f))
                {
                    loops.Add(new AmbientLoop(AmbientLoopKind.SpinFan, new Vector2(MathF.Round(building.CenterX + own.Range(-half, half)), MathF.Round(roof - 11f)), own.Int(1, 1000), false, 0));
                }

                if (building.Height >= 70 && sockKinds.Contains(building.Type) && own.Chance(0.4f))
                {
                    loops.Add(new AmbientLoop(AmbientLoopKind.Windsock, new Vector2(MathF.Round(building.CenterX + own.Range(-half, half)), MathF.Round(roof - 23f)), own.Int(1, 1000), own.Chance(0.5f), 0));
                }

                if (building.Height >= 90 && washKinds.Contains(building.Type) && own.Chance(0.35f))
                {
                    loops.Add(new AmbientLoop(AmbientLoopKind.Clothesline, new Vector2(MathF.Round(building.CenterX + own.Range(-half * 0.6f, half * 0.6f) - 20f), MathF.Round(CityMap.BaseY - own.Range(50f, Math.Min(86f, building.Height - 24f)))), own.Int(1, 1000), own.Chance(0.5f), 0));
                }
            }
        }

        return loops;
    }
}
