namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of preparing and keeping food: raw ingredients make people sick and are cooked at a kitchen or on a camp stove, and food in the base stash slowly spoils unless the base keeps it cold, in a cellar or salted.</summary>
public static class FoodRules
{
    /// <summary>The share of the daily spoilage that remains with a generator running the cold box.</summary>
    public static readonly float ColdBoxFactor = 0.4f;

    /// <summary>The share of the daily spoilage that remains with a root cellar.</summary>
    public static readonly float CellarFactor = 0.6f;

    /// <summary>The share of the daily spoilage of meat that remains with a salt box.</summary>
    public static readonly float SaltFactor = 0.5f;

    /// <summary>The least share of the daily spoilage that can remain, however well the base keeps its food.</summary>
    public static readonly float FloorFactor = 0.2f;

    /// <summary>The spoilage of a cooked dish a day, as a share of the stored count.</summary>
    public static readonly float DishRate = 0.07f;

    /// <summary>Returns the cooked dish of a raw ingredient, or null when it has none.</summary>
    public static string? CookedOf(string raw)
        => raw switch
        {
            "eggs" => "friedeggs",
            "potatoes" => "bakedpotato",
            "rawbacon" => "friedbacon",
            "mushroom" => "friedmushrooms",
            _ => null,
        };

    /// <summary>Returns whether a recipe is plain cooking of one raw ingredient, which a camp stove does as well as a kitchen.</summary>
    public static bool CooksOnStove(string output)
        => output is "friedeggs" or "bakedpotato" or "friedbacon" or "friedmushrooms";

    /// <summary>Returns the odds that eating an ingredient raw makes the eater sick, or zero for anything else.</summary>
    public static float RawSickChance(string item)
        => item switch
        {
            "eggs" => 0.3f,
            "rawbacon" => 0.5f,
            "potatoes" => 0.12f,
            _ => 0f,
        };

    /// <summary>Returns the share of the stored count of a food that spoils in a day, with no way of keeping it, or zero for food that keeps.</summary>
    public static float SpoilRate(string item)
        => item switch
        {
            "eggs" => 0.12f,
            "rawbacon" => 0.18f,
            "potatoes" => 0.03f,
            _ when ItemCatalogNinth.DishIds.Contains(item) => DishRate,
            _ => 0f,
        };

    /// <summary>Returns the factor on the daily spoilage of an item from how the base keeps food: a generator for the cold box, a root cellar, and a salt box for meat. Never below the floor.</summary>
    public static float Keeping(string item, bool coldBox, bool cellar, bool saltBox)
    {
        bool meat = item is "rawbacon" or "friedbacon" or "fishcakes" or "rabbitpie" or "hashbrowns";
        float factor = (coldBox ? ColdBoxFactor : 1f) * (cellar ? CellarFactor : 1f) * (saltBox && meat ? SaltFactor : 1f);
        return Math.Max(FloorFactor, factor);
    }

    /// <summary>Returns how many of a stored count spoil in a day: the expected loss with the fraction rolled from a number between zero and one, so every peer and every day gives the same answer.</summary>
    public static int Spoiled(string item, int count, float keeping, float roll)
    {
        float expected = count * SpoilRate(item) * keeping;
        int whole = (int)MathF.Floor(expected);
        return Math.Min(count, whole + (roll < expected - whole ? 1 : 0));
    }

    /// <summary>Returns the losses of a stash for one day, as item ids with the count that spoiled, for the items that spoil only. The scale is a factor on the keeping, below one for a careful hand.</summary>
    public static IReadOnlyList<(string Id, int Lost)> Spoilage(IReadOnlyDictionary<string, int> stash, bool coldBox, bool cellar, bool saltBox, int seed, int day, float scale = 1f)
    {
        List<(string Id, int Lost)> lost = [];
        foreach (KeyValuePair<string, int> entry in stash.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            if (entry.Value <= 0 || SpoilRate(entry.Key) <= 0f)
            {
                continue;
            }

            int loss = Spoiled(entry.Key, entry.Value, Keeping(entry.Key, coldBox, cellar, saltBox) * scale, SeededRandom.From(seed, 7091, day, StableHash(entry.Key)).Float());
            if (loss > 0)
            {
                lost.Add((entry.Key, loss));
            }
        }

        return lost;
    }

    private static int StableHash(string text)
    {
        int hash = 17;
        foreach (char letter in text)
        {
            hash = (hash * 31) + letter;
        }

        return hash;
    }
}
