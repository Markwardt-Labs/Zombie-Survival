namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the elite zombies that guard the special sources: which kind guards which source, how strong it is and what it drops.</summary>
public static class ElitePlan
{
    /// <summary>The factor on damage of every elite.</summary>
    public static readonly float DamageFactor = 1.4f;

    /// <summary>Returns the elite of every placed source, from the seed.</summary>
    public static List<EliteSpawn> Plan(IReadOnlyDictionary<SourceKind, int> sources, int seed)
        => sources.OrderBy(s => (int)s.Key).Select(s => new EliteSpawn(s.Key, s.Value, KindFor(s.Key, SourceCatalog.Of(s.Key).District, seed), SourceCatalog.Of(s.Key).District)).ToList();

    /// <summary>Returns the kind that guards a source: the characteristic zombie of its district.</summary>
    public static ZombieKind KindFor(SourceKind source, District district, int seed)
    {
        SeededRandom random = SeededRandom.From(seed, 77, (int)source);
        return district switch
        {
            District.Suburbs => ZombieKind.Brute,
            District.Midtown => ZombieKind.Riot,
            District.Downtown => ZombieKind.Stalker,
            District.Medical => random.Pick([ZombieKind.Bloater, ZombieKind.Burned, ZombieKind.Crawler]),
            District.Military => ZombieKind.Soldier,
            District.Industrial => random.Chance(0.5f) ? ZombieKind.HiveMother : ZombieKind.Brute,
            District.Waterfront => ZombieKind.Grinder,
            _ => source == SourceKind.AlarmHardware ? ZombieKind.Warden : ZombieKind.Revenant,
        };
    }

    /// <summary>Returns the factor on the health of an elite at a campaign group: three times the normal at the first group and forty percent more for each group after, with the huge kinds, which are tough already, only a little above normal and the warden not scaled at all.</summary>
    public static float HealthFactor(ZombieKind kind, int group)
    {
        float growth = 1f + (0.4f * (ZombieRoster.Clamp(group) - 1));
        return kind switch
        {
            ZombieKind.Warden => 1f,
            ZombieKind.Grinder or ZombieKind.HiveMother => 1.2f * growth,
            _ => 3f * growth,
        };
    }

    /// <summary>Returns what a dead elite drops: two medkits, a stack of heavy parts and, for most kinds, a unique item.</summary>
    public static List<(string Id, int Count)> Loot(ZombieKind kind, int seed)
    {
        SeededRandom random = SeededRandom.From(seed, 78, (int)kind);
        string[] parts = ["gears", "fittings", "electronics", "sheet"];
        string part = random.Pick(parts);
        List<(string Id, int Count)> drops = [("medkit", 2), (part, Math.Min(ItemCatalog.Get(part).MaxStack, 5))];
        string? unique = kind switch
        {
            ZombieKind.Brute => "sledge",
            ZombieKind.Riot => "riotshield",
            ZombieKind.Stalker => "flashlight",
            ZombieKind.Soldier => "katana",
            ZombieKind.Revenant => "spikedbat",
            ZombieKind.Warden => "katana",
            ZombieKind.Grinder => "sledge",
            ZombieKind.HiveMother => "chemicals",
            ZombieKind.Bloater or ZombieKind.Crawler => "adrenaline",
            ZombieKind.Burned => "antiseptic",
            _ => null,
        };
        if (unique != null && ItemCatalog.Exists(unique))
        {
            drops.Add((unique, 1));
        }

        return drops;
    }
}
