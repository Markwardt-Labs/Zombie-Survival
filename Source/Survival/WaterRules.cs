namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of drinking from the city: which pieces hold water, how much, whether it is foul and what it gives. Everything follows from the id and seed the piece already has, so nothing new is generated.</summary>
public static class WaterRules
{
    /// <summary>The share of pipe sources whose water runs brown with rust.</summary>
    public static readonly float RustyShare = 0.4f;

    /// <summary>The share of taps and drinking fountains whose pipe ran empty long ago.</summary>
    public static readonly float EmptyShare = 0.25f;

    /// <summary>The share of troughs that have turned green.</summary>
    public static readonly float GreenTroughShare = 0.6f;

    /// <summary>The share of drinks of foul water that make the drinker sick.</summary>
    public static readonly float FoulChance = IllnessRules.DirtyWaterChance;

    /// <summary>The seconds it takes to drink.</summary>
    public static readonly float DrinkSeconds = 1.6f;

    /// <summary>The seconds it takes to fill a bottle.</summary>
    public static readonly float FillSeconds = 2f;

    /// <summary>The points of water a drink from a source gives.</summary>
    public static readonly float DrinkWater = 35f;

    /// <summary>A survivor with less water than this is offered a drink.</summary>
    public static readonly float WantsBelow = 90f;

    /// <summary>The id of the fountain before the manor house. It is part of the yard and not a prop, and stands stagnant until the base has safe water.</summary>
    public static readonly string ManorFountain = "manor_fountain";

    private static readonly Dictionary<string, WaterSourceKind> pieces = new()
    {
        ["bath_sink"] = WaterSourceKind.Tap,
        ["sink_counter"] = WaterSourceKind.Tap,
        ["water_cooler"] = WaterSourceKind.Cooler,
        ["hydrant"] = WaterSourceKind.Hydrant,
        ["water_fountain"] = WaterSourceKind.Fountain,
        ["stone_fountain"] = WaterSourceKind.Pool,
        ["plaza_fountain"] = WaterSourceKind.Pool,
        ["water_trough"] = WaterSourceKind.Trough,
        ["stone_well"] = WaterSourceKind.Well,
        ["wellhead"] = WaterSourceKind.Well,
    };

    /// <summary>Gets the ids of every piece that holds water.</summary>
    public static IEnumerable<string> Pieces => pieces.Keys;

    /// <summary>Returns the kind of water a piece holds, or null.</summary>
    public static WaterSourceKind? KindOf(string propId)
        => pieces.TryGetValue(propId, out WaterSourceKind kind) ? kind : null;

    /// <summary>Returns whether a source is fed by the city mains, which a connected water works fills again.</summary>
    public static bool Piped(WaterSourceKind kind)
        => kind is WaterSourceKind.Tap or WaterSourceKind.Hydrant or WaterSourceKind.Fountain;

    /// <summary>Returns the drinks a source holds, or -1 when it never runs out.</summary>
    /// <param name="kind">The kind of source.</param>
    /// <param name="seed">The seed of the piece.</param>
    /// <param name="look">The look of the piece, which for a cooler shows how full its jug is.</param>
    /// <param name="mains">Whether the water works is connected, so the pipes have pressure again.</param>
    public static int Capacity(WaterSourceKind kind, int seed, int look, bool mains)
    {
        if (mains && Piped(kind))
        {
            return -1;
        }

        return kind switch
        {
            WaterSourceKind.Tap => Roll(seed, 1) < EmptyShare ? 0 : 2,
            WaterSourceKind.Hydrant => 4,
            WaterSourceKind.Fountain => Roll(seed, 1) < EmptyShare ? 0 : 3,
            // The looks of the cooler: one has no jug at all and one is nearly drunk dry.
            WaterSourceKind.Cooler => look == 1 ? 0 : look == 2 ? 1 : 3,
            _ => -1,
        };
    }

    /// <summary>Returns the drinks left in a source after some were drawn, or -1 when it never runs out.</summary>
    public static int Left(int capacity, int drawn)
        => capacity < 0 ? -1 : Math.Max(0, capacity - Math.Max(0, drawn));

    /// <summary>Returns the count of drinks drawn after one more. A source that never runs out is only marked as used, so losing the water works later finds the pipes as they were.</summary>
    public static int Drawn(int capacity, int drawn)
        => capacity < 0 ? Math.Max(1, drawn) : drawn + 1;

    /// <summary>Returns whether the water of a source is foul: brown with rust from a pipe, or green and standing. It always shows.</summary>
    /// <param name="kind">The kind of source.</param>
    /// <param name="propId">The piece.</param>
    /// <param name="seed">The seed of the piece.</param>
    /// <param name="look">The look of the piece.</param>
    /// <param name="safe">Whether the base has safe water, which runs the mains clear.</param>
    public static bool Foul(WaterSourceKind kind, string propId, int seed, int look, bool safe)
    {
        if (safe && Piped(kind))
        {
            return false;
        }

        return kind switch
        {
            WaterSourceKind.Tap or WaterSourceKind.Hydrant or WaterSourceKind.Fountain => Roll(seed, 2) < RustyShare,
            // The manor fountain turns stagnant until the base has safe water to run through it.
            WaterSourceKind.Pool when propId == ManorFountain => !safe,
            // The plaza fountain's own art holds blue water in one of its looks and sludge in the others.
            WaterSourceKind.Pool => propId != "plaza_fountain" || look != 1,
            WaterSourceKind.Trough => Roll(seed, 2) < GreenTroughShare,
            _ => false,
        };
    }

    /// <summary>Returns the odds that a drink makes the drinker sick.</summary>
    public static float SickChance(bool foul)
        => foul ? FoulChance : 0f;

    /// <summary>Returns the item a bottle filled at a source becomes.</summary>
    public static string Filled(bool foul)
        => foul ? "water" : "cleanwater";

    /// <summary>Returns what the action says about a source: "tap", "water cooler" and so on.</summary>
    public static string Name(WaterSourceKind kind)
        => kind switch
        {
            WaterSourceKind.Tap => "tap",
            WaterSourceKind.Cooler => "water cooler",
            WaterSourceKind.Hydrant => "hydrant",
            WaterSourceKind.Fountain => "drinking fountain",
            WaterSourceKind.Pool => "fountain",
            WaterSourceKind.Trough => "trough",
            _ => "well",
        };

    // A steady number from 0 to 1 for a piece, apart for each question asked of it.
    private static float Roll(int seed, int question)
    {
        uint mixed = unchecked((uint)((seed * 73856093) ^ (question * 19349663)));
        mixed ^= mixed >> 13;
        mixed = unchecked(mixed * 0x5bd1e995u);
        mixed ^= mixed >> 15;
        return (mixed % 1000u) / 1000f;
    }
}
