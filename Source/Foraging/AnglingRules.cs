namespace Markwardt.ZombieSurvival;

/// <summary>The numbers of angling: the weight of what bites, how each kind fights, what groundbait draws which fish and how long the strike may take.</summary>
public static class AnglingRules
{
    /// <summary>The seconds a thrown handful of groundbait keeps drawing fish.</summary>
    public static readonly float ChumSeconds = 150f;

    /// <summary>How many times likelier a favored fish is over its groundbait.</summary>
    public static readonly float ChumWeight = 4f;

    /// <summary>The share of the wait for a bite that is left over groundbait.</summary>
    public static readonly float ChumBiteFactor = 0.7f;

    /// <summary>The size, from 0 to 1, from which a fish is a big one: one more portion, and it lies twice as large on the bank.</summary>
    public static readonly float BigSize = 0.7f;

    /// <summary>The items that can be thrown on the water as groundbait.</summary>
    public static readonly IReadOnlyList<string> Baits = ["sweetcorn", "berries", "rabbit"];

    /// <summary>The kinds of fish the catch board keeps, in the order they hang.</summary>
    public static readonly IReadOnlyList<CatchLook> Species = [CatchLook.Perch, CatchLook.Carp, CatchLook.Trout, CatchLook.Catfish, CatchLook.Pike, CatchLook.Eel, CatchLook.Crayfish];

    /// <summary>Returns whether a catch is a living one with a weight and a place on the board.</summary>
    public static bool IsFish(CatchLook look)
        => look <= CatchLook.Eel;

    /// <summary>Returns the plain name of a kind of fish.</summary>
    public static string NameOf(CatchLook look)
        => look switch
        {
            CatchLook.Perch => "Perch",
            CatchLook.Carp => "Carp",
            CatchLook.Trout => "Trout",
            CatchLook.Catfish => "Catfish",
            CatchLook.Pike => "Pike",
            CatchLook.Eel => "Eel",
            CatchLook.Crayfish => "Crayfish",
            _ => "Junk",
        };

    /// <summary>Returns what is said about where a fish is found, for one not caught yet.</summary>
    public static string HintOf(CatchLook look)
        => look switch
        {
            CatchLook.Perch => "Common anywhere there is water",
            CatchLook.Carp => "Comes to sweetcorn thrown on the water",
            CatchLook.Trout => "Comes to berries; more at the Waterfront",
            CatchLook.Catfish => "Comes to small game; more at the Waterfront",
            CatchLook.Pike => "Rare; comes to small game at the Waterfront",
            CatchLook.Eel => "Only bites at night",
            CatchLook.Crayfish => "Comes out in the rain",
            _ => string.Empty,
        };

    /// <summary>Returns the lightest and heaviest a kind grows, in grams.</summary>
    public static (int Min, int Max) GramsOf(CatchLook look)
        => look switch
        {
            CatchLook.Perch => (150, 1200),
            CatchLook.Carp => (900, 9000),
            CatchLook.Trout => (300, 3500),
            CatchLook.Catfish => (1500, 16000),
            CatchLook.Pike => (1200, 12000),
            CatchLook.Eel => (300, 2600),
            CatchLook.Crayfish => (20, 140),
            _ => (0, 0),
        };

    /// <summary>Returns the size of a bite from 0 to 1: small ones are common, and a practiced angler hooks bigger ones.</summary>
    public static float RollSize(SeededRandom random, int scavenging)
        => MathF.Pow(random.Range(0f, 1f), 2f - (Math.Clamp(scavenging, 0, 10) * 0.08f));

    /// <summary>Returns the weight in grams of a fish of a size, zero for junk.</summary>
    public static int Grams(CatchLook look, float size)
    {
        (int min, int max) = GramsOf(look);
        return min + (int)MathF.Round((max - min) * Math.Clamp(size, 0f, 1f));
    }

    /// <summary>Returns a weight in words, such as "340 g" or "2.4 kg".</summary>
    public static string Weight(int grams)
        => grams < 1000 ? $"{grams} g" : $"{(grams / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} kg";

    /// <summary>Returns the portions a catch gives: a big fish gives one more.</summary>
    public static int Portions(FishCatch caught, float size)
        => caught.IsFish && size >= BigSize && caught.Look != CatchLook.Crayfish ? caught.Count + 1 : caught.Count;

    /// <summary>Returns whether a groundbait draws a fish.</summary>
    public static bool Draws(string bait, CatchLook look)
        => bait switch
        {
            "sweetcorn" => look == CatchLook.Carp,
            "berries" => look == CatchLook.Trout,
            "rabbit" => look is CatchLook.Catfish or CatchLook.Pike,
            _ => false,
        };

    /// <summary>Returns the seconds after the bobber goes under in which the strike hooks the fish.</summary>
    public static float StrikeSeconds(int scavenging)
        => 1.5f + (Math.Clamp(scavenging, 0, 10) * 0.05f);

    /// <summary>Returns how a catch behaves on the line.</summary>
    public static FightTemper TemperOf(CatchLook look)
        => look switch
        {
            CatchLook.Perch => new(1.4f, 2.4f, 0.4f, 0.8f, 0.75f, 0.08f, 0.3f, false),
            CatchLook.Carp => new(2f, 3f, 1.3f, 2.2f, 0.65f, 0.09f, 0.2f, false),
            CatchLook.Trout => new(1f, 2f, 0.6f, 1.2f, 1f, 0.13f, 0.26f, true),
            CatchLook.Catfish => new(1.5f, 2.4f, 1.8f, 2.8f, 0.7f, 0.07f, 0.17f, false),
            CatchLook.Pike => new(0.9f, 1.6f, 0.9f, 1.8f, 1.15f, 0.14f, 0.24f, true),
            CatchLook.Eel => new(0.5f, 1.1f, 0.3f, 0.7f, 1.2f, 0.1f, 0.26f, false),
            CatchLook.Crayfish => new(1f, 1f, 0f, 0f, 0f, 0f, 0.45f, false),
            _ => new(1f, 1f, 0f, 0f, 0f, 0f, 0.3f, false),
        };
}
