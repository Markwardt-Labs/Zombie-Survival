namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of foraging: fishing, plants, wrecks, rain barrels, snares, regrowing and the sickness of raw food.</summary>
public static class ForageRules
{
    /// <summary>The least seconds a fish takes to bite.</summary>
    public static readonly float BiteMin = 6f;

    /// <summary>The most seconds a fish takes to bite.</summary>
    public static readonly float BiteMax = 14f;

    /// <summary>The seconds a plant needs to grow back: one in-game day.</summary>
    public static readonly float RegrowSeconds = DayCycle.DayLength;

    /// <summary>The seconds it takes to pick a plant site, before skills.</summary>
    public static readonly float PickSeconds = 2.5f;

    /// <summary>The seconds it takes to strip a wreck by hand.</summary>
    public static readonly float StripSeconds = 6.5f;

    /// <summary>The seconds it takes to strip a wreck with a crowbar.</summary>
    public static readonly float CrowbarStripSeconds = 3f;

    /// <summary>The most water a rain barrel holds.</summary>
    public static readonly int BarrelCapacity = 4;

    /// <summary>The seconds of storm it takes a barrel to gain one unit of water.</summary>
    public static readonly float BarrelFillSeconds = 20f;

    /// <summary>The seconds of storm it takes when the purifier is built, which is faster.</summary>
    public static readonly float PurifiedFillSeconds = 13f;

    /// <summary>The most snares one player has out.</summary>
    public static readonly int MaxSnares = 3;

    /// <summary>The seconds a snare must sit before it can have caught anything.</summary>
    public static readonly float SnareMinSeconds = 120f;

    /// <summary>How far a snare must be from another.</summary>
    public static readonly float SnareSpacing = 50f;

    /// <summary>How close the player must be to a snare to check it.</summary>
    /// <summary>Returns the ground a site blocks: a plant bed or a rain barrel stops people like any prop of its size, a pond and a wreck (a street prop with its own blocker) add nothing.</summary>
    public static Rect2? Block(ForageSite site)
        => site.Kind switch
        {
            ForageKind.Plant => Colliders.Foot(site.Position.X, site.Position.Y, 28f, 8f),
            ForageKind.Barrel => Colliders.Foot(site.Position.X, site.Position.Y, 14f, 6f),
            _ => null,
        };

    public static readonly float SnareReach = 26f;

    private static readonly (string Name, string Item, int Count, float Weight)[] fish =
    [
        ("a perch", "fish", 1, 34f),
        ("a carp", "fish", 2, 24f),
        ("a trout", "fish", 2, 16f),
        ("a catfish", "fish", 3, 8f),
    ];

    private static readonly (string Name, string Item, int Count)[] junk =
    [
        ("an old boot", "cloth", 1),
        ("a rusty can", "scrap", 1),
        ("a bottle", "bottle", 1),
        ("a tangle of line", "wire", 1),
    ];

    /// <summary>Returns the seconds until a fish bites, 6 to 14.</summary>
    public static float BiteWait(SeededRandom random)
        => random.Range(BiteMin, BiteMax);

    /// <summary>Returns what a cast brings up. Roughly one cast in five is junk; the water of the waterfront holds more catfish, and a keen eye tips the odds a little.</summary>
    public static FishCatch RollCatch(SeededRandom random, District district, int scavenging)
    {
        if (random.Chance(Math.Max(0.1f, 0.2f - (scavenging * 0.01f))))
        {
            (string name, string item, int count) = junk[random.Int(0, junk.Length)];
            return new FishCatch { Name = name, Item = item, Count = count, IsFish = false };
        }

        float[] weights = fish.Select((f, i) => f.Weight * (district == District.Waterfront && i >= 2 ? 1.8f : 1f) * (scavenging >= 5 && i >= 1 ? 1.2f : 1f)).ToArray();
        (string fishName, string fishItem, int fishCount, float _) = fish[random.Weighted(weights)];
        return new FishCatch { Name = fishName, Item = fishItem, Count = fishCount, IsFish = true };
    }

    /// <summary>Returns what a plant site gives: two to four of its plant, one more with keen eyes, and now and then a second plant.</summary>
    public static List<(string Id, int Count)> RollPlant(SeededRandom random, PlantKind kind, int scavenging)
    {
        string item = ItemOf(kind);
        int count = random.Int(2, 5) + (scavenging >= 5 ? 1 : 0);
        List<(string Id, int Count)> found = [(item, kind == PlantKind.Berries ? count : Math.Max(1, count - 1))];
        if (random.Chance(0.2f))
        {
            string other = kind == PlantKind.Herbs ? "berries" : "herbs";
            found.Add((other, random.Int(1, 3)));
        }

        return found;
    }

    /// <summary>Returns the item a plant gives.</summary>
    public static string ItemOf(PlantKind kind)
        => kind switch
        {
            PlantKind.Berries => "berries",
            PlantKind.Herbs => "herbs",
            _ => "mushroom",
        };

    /// <summary>Returns what stripping a wreck gives: scrap and nails, springs about half the time and gears now and then.</summary>
    public static List<(string Id, int Count)> RollWreck(SeededRandom random)
    {
        List<(string Id, int Count)> found = [("scrap", random.Int(2, 5)), ("nails", random.Int(1, 5))];
        if (random.Chance(0.5f))
        {
            found.Add(("springs", random.Int(1, 3)));
        }

        if (random.Chance(0.15f))
        {
            found.Add(("gears", 1));
        }

        return found;
    }

    /// <summary>Returns the seconds it takes to strip a wreck.</summary>
    public static float StripTime(bool crowbar)
        => crowbar ? CrowbarStripSeconds : StripSeconds;

    /// <summary>Returns whether an item makes stripping quicker: the crowbar and the tools like it.</summary>
    public static bool IsPryTool(string item)
        => item is "crowbar" or "tireiron" or "halligan";

    /// <summary>Returns whether a plant site is ready: never picked, or a day has passed since it was.</summary>
    public static bool IsReady(double readyAt, double now)
        => now >= readyAt;

    /// <summary>Returns when a plant picked now is ready again.</summary>
    public static double NextReady(double now)
        => now + RegrowSeconds;

    /// <summary>Returns the units of water a barrel holds after some seconds of storm. It gains one every <see cref="BarrelFillSeconds"/> seconds, or sooner with the purifier, up to its capacity.</summary>
    public static int BarrelAfter(int level, float stormSeconds, bool purifier)
        => Math.Min(BarrelCapacity, level + (int)(stormSeconds / (purifier ? PurifiedFillSeconds : BarrelFillSeconds)));

    /// <summary>Returns the item a barrel gives: clean water, or purified water when the purifier is built.</summary>
    public static string WaterItem(bool purifier)
        => purifier ? "purified" : "cleanwater";

    /// <summary>Returns whether a snare can be set here: outdoors on a street, at its edge rather than in the middle of the road, and away from other snares.</summary>
    public static bool CanSet(ZoneKind zone, float y, IEnumerable<Vector2> others, Vector2 point)
        => zone == ZoneKind.Street && (y <= CityMap.FloorTop + 52f || y >= CityMap.FloorBottom - 40f) && others.All(o => o.DistanceTo(point) >= SnareSpacing);

    /// <summary>Returns what a snare caught after it sat for some seconds, or null for nothing yet. The longer it sits the likelier it has caught something, and a roll is made each time it is checked.</summary>
    public static (string Name, int Count)? SnareCatch(SeededRandom random, float seconds)
    {
        if (seconds < SnareMinSeconds)
        {
            return null;
        }

        float chance = Math.Min(0.9f, 0.3f + (seconds / 900f));
        if (!random.Chance(chance))
        {
            return null;
        }

        return random.Chance(0.65f) ? ("a rabbit", random.Chance(0.2f) ? 2 : 1) : ("a fat rat", 1);
    }

    /// <summary>Returns whether an item is found by foraging: picked, fished or snared.</summary>
    public static bool IsForaged(string item)
        => item is "berries" or "herbs" or "mushroom" or "fish" or "rabbit";

    /// <summary>Returns the odds that eating an item raw makes the eater sick: unknown mushrooms most, then small game, then fish.</summary>
    public static float SicknessChance(string item)
        => item switch
        {
            "mushroom" => 0.6f,
            "rabbit" => 0.5f,
            "fish" => 0.35f,
            _ => 0f,
        };
}
