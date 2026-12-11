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
            ForageKind.Plant => Colliders.Foot(site.Position.X, site.Position.Y, site.Plant switch { PlantKind.Apples => 12f, PlantKind.Pumpkins or PlantKind.Grapes => 34f, _ => 28f }, site.Plant == PlantKind.Apples ? 6f : 8f),
            ForageKind.Barrel => Colliders.Foot(site.Position.X, site.Position.Y, 14f, 6f),
            _ => null,
        };

    public static readonly float SnareReach = 26f;

    /// <summary>The share of the wait for a bite that is left while it rains.</summary>
    public static readonly float RainBiteFactor = 0.7f;

    /// <summary>The share of the wait for a bite that is left with a feather lure in the bag.</summary>
    public static readonly float LureBiteFactor = 0.7f;

    /// <summary>How much a feather lure lowers the odds of bringing up junk.</summary>
    public static readonly float LureJunkLess = 0.08f;

    /// <summary>The health a stand of nettles costs bare hands.</summary>
    public static readonly float NettleSting = 3f;

    private static readonly (string Name, string Item, int Count, float Weight, CatchLook Look)[] fish =
    [
        ("a perch", "fish", 1, 34f, CatchLook.Perch),
        ("a carp", "fish", 2, 24f, CatchLook.Carp),
        ("a trout", "fish", 2, 16f, CatchLook.Trout),
        ("a catfish", "fish", 3, 8f, CatchLook.Catfish),
        ("a pike", "fish", 4, 3f, CatchLook.Pike),
        ("a crayfish", "crayfish", 1, 12f, CatchLook.Crayfish),
        ("an eel", "eel", 1, 0f, CatchLook.Eel),
    ];

    private static readonly (string Name, string Item, int Count, CatchLook Look)[] junk =
    [
        ("an old boot", "cloth", 1, CatchLook.Boot),
        ("a rusty can", "scrap", 1, CatchLook.Can),
        ("a bottle", "bottle", 1, CatchLook.Bottle),
        ("a tangle of line", "wire", 1, CatchLook.Line),
        ("a sealed jar", "jamjar", 1, CatchLook.Jar),
        ("a tin of nails", "nails", 4, CatchLook.NailTin),
        ("a drowned radio", "electronics", 1, CatchLook.Radio),
        ("a lunch tin", "bar", 1, CatchLook.LunchTin),
    ];

    private static readonly (SnareGame Game, string Name, float Weight)[] game =
    [
        (SnareGame.Rabbit, "a rabbit", 45f),
        (SnareGame.Rat, "a fat rat", 22f),
        (SnareGame.Squirrel, "a squirrel", 13f),
        (SnareGame.Pigeon, "a wood pigeon", 20f),
    ];

    /// <summary>Returns where along the near bank a landed catch lies in view: the wanted spot, else the nearest other one, or null when something stands in front of the whole bank.</summary>
    /// <param name="pond">The pond it came out of.</param>
    /// <param name="wanted">The x in front of the angler.</param>
    /// <param name="fronts">The foot and size of everything standing in the street.</param>
    public static float? LandingSpot(ForageSite pond, float wanted, IReadOnlyList<(Vector2 Foot, float Width, float Height)> fronts)
    {
        float y = pond.Position.Y + 5f;
        foreach (float x in new[] { wanted, (2f * pond.Position.X) - wanted, pond.Position.X, pond.Position.X - 30f, pond.Position.X + 30f }.OrderBy(x => Math.Abs(x - wanted)))
        {
            if (!fronts.Any(f => f.Foot.Y > y && f.Foot.Y - f.Height < y && Math.Abs(f.Foot.X - x) < (f.Width / 2f) + 8f))
            {
                return x;
            }
        }

        return null;
    }

    /// <summary>Returns whether something laid on the ground at a point would stand in the water of a pond.</summary>
    public static bool InWater(ForageSite site, Vector2 point)
        => site.Kind == ForageKind.Pond && Math.Abs(point.X - site.Position.X) < site.HalfWidth + 20f && point.Y > site.Position.Y - 28f && point.Y < site.Position.Y + 8f;

    /// <summary>Returns the seconds until a fish bites, 6 to 14, sooner in the rain, with a feather lure and over groundbait.</summary>
    public static float BiteWait(SeededRandom random, bool rain = false, bool lure = false, bool chum = false)
        => random.Range(BiteMin, BiteMax) * (rain ? RainBiteFactor : 1f) * (lure ? LureBiteFactor : 1f) * (chum ? AnglingRules.ChumBiteFactor : 1f);

    /// <summary>Returns what a cast brings up. Roughly one cast in five is junk, less with a feather lure; the water of the waterfront holds more catfish and pike, eels only bite at night, crayfish come out in the rain and a keen eye tips the odds a little. The pool of a burst main holds fewer big fish and more junk; groundbait draws its own kind.</summary>
    public static FishCatch RollCatch(SeededRandom random, District district, int scavenging, bool night = false, bool rain = false, bool lure = false, bool flooded = false, string bait = "")
    {
        if (random.Chance(Math.Max(0.06f, 0.2f - (scavenging * 0.01f) - (lure ? LureJunkLess : 0f) + (flooded ? 0.08f : 0f))))
        {
            (string name, string item, int count, CatchLook look) = junk[random.Int(0, junk.Length)];
            return new FishCatch { Name = name, Item = item, Count = count, IsFish = false, Look = look };
        }

        float[] weights = fish.Select(f => CatchWeight(f.Look, f.Weight, district, scavenging, night, rain)
            * (flooded && f.Look is CatchLook.Catfish or CatchLook.Pike ? 0.4f : 1f)
            * (AnglingRules.Draws(bait, f.Look) ? AnglingRules.ChumWeight : 1f)).ToArray();
        (string fishName, string fishItem, int fishCount, float _, CatchLook fishLook) = fish[random.Weighted(weights)];
        return new FishCatch { Name = fishName, Item = fishItem, Count = fishCount, IsFish = true, Look = fishLook };
    }

    private static float CatchWeight(CatchLook look, float weight, District district, int scavenging, bool night, bool rain)
    {
        if (look == CatchLook.Eel)
        {
            return night ? 22f : 0f;
        }

        float factor = look is CatchLook.Trout or CatchLook.Catfish or CatchLook.Pike && district == District.Waterfront ? 1.8f : 1f;
        factor *= scavenging >= 5 && look is CatchLook.Carp or CatchLook.Trout or CatchLook.Catfish or CatchLook.Pike ? 1.2f : 1f;
        factor *= rain && look == CatchLook.Crayfish ? 1.8f : 1f;
        return weight * factor;
    }

    /// <summary>Returns what the bag gets for an animal found in a snare: small game, or a pigeon and some of its feathers.</summary>
    public static List<(string Id, int Count)> SnareLoot(SeededRandom random, SnareGame caught, int count)
        => caught == SnareGame.Pigeon ? [("pigeon", count), ("feathers", random.Int(1, 4))] : [("rabbit", count)];

    /// <summary>Returns what a plant site gives: two to four of its plant, one more with keen eyes, and now and then a second plant.</summary>
    public static List<(string Id, int Count)> RollPlant(SeededRandom random, PlantKind kind, int scavenging)
    {
        string item = ItemOf(kind);
        int count = random.Int(2, 5) + (scavenging >= 5 ? 1 : 0);

        // A pumpkin is heavy: a patch gives one or two.
        List<(string Id, int Count)> found = [(item, kind switch { PlantKind.Berries => count, PlantKind.Pumpkins => Math.Max(1, count - 2), _ => Math.Max(1, count - 1) })];
        if (random.Chance(0.2f))
        {
            string other = kind == PlantKind.Herbs ? "berries" : "herbs";
            found.Add((other, random.Int(1, 3)));
        }

        // An old bed has gone to seed: now and then there is some to take home and sow.
        GardenCrop crop = kind switch
        {
            PlantKind.Pumpkins => GardenCrop.Pumpkin,
            PlantKind.Tomatoes => GardenCrop.Tomato,
            PlantKind.Sweetcorn => GardenCrop.Sweetcorn,
            PlantKind.Onions => GardenCrop.Onion,
            PlantKind.Herbs => GardenCrop.Herbs,
            _ => GardenCrop.None,
        };
        if (crop != GardenCrop.None && random.Chance(0.4f))
        {
            found.Add((GardenRules.SeedOf(crop), random.Int(1, 3)));
        }

        return found;
    }

    /// <summary>Returns the item a plant gives.</summary>
    public static string ItemOf(PlantKind kind)
        => kind switch
        {
            PlantKind.Berries => "berries",
            PlantKind.Herbs => "herbs",
            PlantKind.Onions => "onion",
            PlantKind.Apples => "apple",
            PlantKind.Nettles => "nettles",
            PlantKind.Pumpkins => "pumpkin",
            PlantKind.Tomatoes => "tomato",
            PlantKind.Sweetcorn => "sweetcorn",
            PlantKind.Grapes => "grapes",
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
    public static (SnareGame Game, string Name, int Count)? SnareCatch(SeededRandom random, float seconds)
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

        (SnareGame caught, string name, float _) = game[random.Weighted(game.Select(g => g.Weight).ToArray())];
        return (caught, name, caught == SnareGame.Rabbit && random.Chance(0.2f) ? 2 : 1);
    }

    /// <summary>Returns whether an item is found by foraging: picked, fished or snared.</summary>
    public static bool IsForaged(string item)
        => item is "berries" or "herbs" or "mushroom" or "fish" or "rabbit" or "onion" or "apple" or "nettles" or "eel" or "crayfish" or "pigeon" or "feathers" or "pumpkin" or "tomato" or "sweetcorn" or "grapes";

    /// <summary>Returns the odds that eating an item raw makes the eater sick: unknown mushrooms most, then small game and birds, crayfish, eel and fish.</summary>
    public static float SicknessChance(string item)
        => item switch
        {
            "mushroom" => 0.6f,
            "rabbit" or "pigeon" => 0.5f,
            "crayfish" => 0.45f,
            "eel" => 0.4f,
            "fish" => 0.35f,
            _ => 0f,
        };
}
