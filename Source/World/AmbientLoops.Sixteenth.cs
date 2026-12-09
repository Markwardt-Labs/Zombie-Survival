namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    private static readonly BuildingType[] catRoofs = [BuildingType.House, BuildingType.Apartments, BuildingType.Brownstone, BuildingType.Tenement, BuildingType.CornerShop, BuildingType.Hotel, BuildingType.Bakery];

    /// <summary>Returns whether a loop is shown at a night level from zero (day) to one: flies only in the warm daylight, moths only after dark.</summary>
    public static bool ShownAt(AmbientLoopKind kind, float night)
        => kind switch
        {
            AmbientLoopKind.FlySwarm => night < 0.5f,
            AmbientLoopKind.StreetMoths => night > 0.45f,
            _ => true,
        };

    /// <summary>Returns what a loop sounds like now and then while it is on screen, or null for the silent ones: the flies buzz and the cat on the roof mews.</summary>
    public static CritterCall? Call(AmbientLoopKind kind)
        => kind switch
        {
            AmbientLoopKind.FlySwarm => new CritterCall("flybuzz", 0.22f, 5f, 12f),
            AmbientLoopKind.RoofCat => new CritterCall("pet_mew", 0.22f, 25f, 60f),
            _ => null,
        };

    /// <summary>Plans the round sixteen loops from their own random stream (9717, zone, 5), after every older loop so none of them moves: flies over a sheeted body and now and then a heap of rubbish, moths round the head of a street lamp, and a cat on the roof of a house or a shop.</summary>
    public static IReadOnlyList<AmbientLoop> PlanSixteenth(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind != ZoneKind.Street)
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 9717, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            (AmbientLoopKind Kind, int Width, int Height, float Chance, int Rise)? found = prop.Id switch
            {
                "sheet_bodies" => (AmbientLoopKind.FlySwarm, 18, 12, 0.95f, 6),
                "dumpster" or "trash_heap" => (AmbientLoopKind.FlySwarm, 18, 12, 0.4f, 6),
                _ => null,
            };
            if (found is not { } loop || !random.Chance(loop.Chance))
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            loops.Add(new AmbientLoop(loop.Kind, new Vector2(MathF.Round(prop.Position.X - (loop.Width / 2f)), MathF.Round(prop.Position.Y - def.Height - loop.Height + loop.Rise)), random.Int(1, 1000), random.Chance(0.5f), 0));
        }

        // Moths gather only at the lamps that still burn: round the head of each, one in two.
        foreach (LampGlow lamp in LampPlan.Burning(zone))
        {
            if (random.Chance(0.5f))
            {
                loops.Add(new AmbientLoop(AmbientLoopKind.StreetMoths, new Vector2(MathF.Round(lamp.Position.X - 10f), MathF.Round(lamp.Position.Y - 9f)), random.Int(1, 1000), random.Chance(0.5f), 0));
            }
        }

        int cats = 0;
        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor))
        {
            SeededRandom own = SeededRandom.From(building.Seed, 9717, 5);
            if (cats < 2 && building.Height >= 60 && building.Ruin < 3 && catRoofs.Contains(building.Type) && own.Chance(0.3f))
            {
                float half = (building.Width / 2f) - 22f;
                int before = loops.Count;
                AddRoof(loops, building, AmbientLoopKind.RoofCat, building.CenterX + own.Range(-half, half), own.Int(1, 1000), own.Chance(0.5f));
                cats += loops.Count - before;
            }
        }

        return loops;
    }
}
