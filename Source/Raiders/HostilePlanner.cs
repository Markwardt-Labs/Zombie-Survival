namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, the camps of the enemy survivors around the source buildings of the districts they hold.</summary>
public static class HostilePlanner
{
    /// <summary>Returns the camp members of every held district that exists: three to five around the building of its first source, the first of them the leader.</summary>
    public static List<HostileSpawn> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyDictionary<SourceKind, int> sources, int seed, Func<int, District> districtOfZone, IReadOnlyList<ZoneInfo>? zones = null)
    {
        List<HostileSpawn> camp = [];
        foreach (District district in HostilePlan.HeldDistricts)
        {
            SourceDef? def = SourceCatalog.All.FirstOrDefault(s => s.District == district && sources.ContainsKey(s.Kind));
            BuildingInfo? building = def == null ? null : buildings.FirstOrDefault(b => b.Id == sources[def.Kind]);
            if (building == null || districtOfZone(building.Street) != district)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(seed, 211, building.Id);
            int count = random.Int(3, 6);
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                float x = building.DoorX + (side * (30f + (random.Range(0f, 70f) * ((i / 2) + 1))));
                camp.Add(new HostileSpawn
                {
                    CampId = (building.Id * 8) + i,
                    District = district,
                    Building = building.Id,
                    Street = building.Street,
                    Position = Standable(zones, building.Street, new Vector2(x, CityMap.LaneY + random.Range(-26f, 30f))),
                    Kind = i == 0 ? HostileKind.Leader : HostileKind.Raider,
                    Variant = random.Int(0, HostileArt.Variants),
                });
            }
        }

        return camp;
    }

    // A camp member stands on open ground: a planned spot inside a prop or a wreck moves to the nearest place a body fits.
    private static Vector2 Standable(IReadOnlyList<ZoneInfo>? zones, int street, Vector2 wanted)
        => zones?[street].NearestStandable(wanted) ?? wanted;
}
