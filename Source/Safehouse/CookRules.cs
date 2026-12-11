namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of cooking over a campfire: which dishes there are, where they go on the fire, how long they take, when they burn and what comes off.</summary>
public static class CookRules
{
    /// <summary>The places on a campfire.</summary>
    public static readonly int Places = 3;

    /// <summary>The place a cooking pot hangs.</summary>
    public static readonly int PotPlace = 1;

    /// <summary>The item that has to be carried to hang a pot over the fire.</summary>
    public static readonly string PotItem = "cookpot";

    /// <summary>The last seconds before burning in which a done dish is seen to catch.</summary>
    public static readonly float CatchSeconds = 10f;

    private static readonly int[] order = [0, 2, 1];

    /// <summary>Gets every dish of the campfire. For a raw food with more than one, the first that can be made is the one put on.</summary>
    public static IReadOnlyList<CookDish> Dishes { get; } =
    [
        new("mushroomstew", CookStyle.Pot, "mushroom", 2, 2, ("herbs", 1), ("cleanwater", 1)),
        new("boiledcrayfish", CookStyle.Pot, "crayfish", 2, 1, ("cleanwater", 1)),
        new("nettlesoup", CookStyle.Pot, "nettles", 2, 2, ("onion", 1), ("cleanwater", 1)),
        new("pumpkinsoup", CookStyle.Pot, "pumpkin", 1, 2, ("onion", 1), ("cleanwater", 1)),
        new("tomatosoup", CookStyle.Pot, "tomato", 3, 2, ("herbs", 1)),
        new("cookedfish", CookStyle.Spit, "fish"),
        new("cookedrabbit", CookStyle.Spit, "rabbit"),
        new("roastpigeon", CookStyle.Spit, "pigeon"),
        new("roasteel", CookStyle.Spit, "eel"),
        new("friedbacon", CookStyle.Spit, "rawbacon"),
        new("friedmushrooms", CookStyle.Spit, "mushroom"),
        new("bakedpotato", CookStyle.Embers, "potatoes"),
        new("bakedapple", CookStyle.Embers, "apple", 2),
        new("roastcorn", CookStyle.Embers, "sweetcorn"),
        new("friedeggs", CookStyle.Embers, "eggs"),
    ];

    /// <summary>Returns the dish of an output item, or null.</summary>
    public static CookDish? Find(string output)
        => Dishes.FirstOrDefault(d => d.Output == output);

    /// <summary>Returns whether an item is the main food of some dish.</summary>
    public static bool IsRaw(string item)
        => Dishes.Any(d => d.Raw == item);

    /// <summary>Returns the place a dish would go on a fire with some dishes already on it, or minus one with no room for it. A pot only hangs in the middle.</summary>
    public static int FreePlace(IReadOnlyCollection<CookPiece> food, CookStyle style)
    {
        if (style == CookStyle.Pot)
        {
            return food.All(p => p.Place != PotPlace) ? PotPlace : -1;
        }

        foreach (int place in order)
        {
            if (food.All(p => p.Place != place))
            {
                return place;
            }
        }

        return -1;
    }

    /// <summary>Returns whether the bag holds everything a dish takes, and a pot when it needs one.</summary>
    public static bool CanMake(CookDish dish, Func<string, int> have)
        => (dish.Style != CookStyle.Pot || have(PotItem) > 0) && dish.Inputs.All(i => have(i.Item) >= i.Count);

    /// <summary>Returns the dish a raw food would make on a fire with some dishes on it, or null when nothing can be made of it there.</summary>
    public static CookDish? For(string raw, Func<string, int> have, IReadOnlyCollection<CookPiece> food)
        => Dishes.FirstOrDefault(d => d.Raw == raw && CanMake(d, have) && FreePlace(food, d.Style) >= 0);

    /// <summary>Returns the seconds a dish takes over a good fire.</summary>
    public static float CookSeconds(CookStyle style)
        => style switch { CookStyle.Pot => 36f, CookStyle.Embers => 30f, _ => 24f };

    /// <summary>Returns the seconds a done dish keeps over a good fire before it burns.</summary>
    public static float KeepSeconds(CookStyle style)
        => style switch { CookStyle.Pot => 50f, CookStyle.Embers => 40f, _ => 30f };

    /// <summary>Returns how fast a fire at a stage of burning cooks: slower as it sinks, which also keeps a done dish longer.</summary>
    public static float Heat(int stage)
        => stage switch { 1 => 0.7f, 2 => 0.45f, _ => 1f };

    /// <summary>Returns how far a dish has got after some seconds of cooking.</summary>
    public static CookStage StageOf(CookStyle style, float cooked)
    {
        float cook = CookSeconds(style);
        float burn = cook + KeepSeconds(style);
        return cooked >= burn ? CookStage.Burnt
            : cooked >= burn - CatchSeconds ? CookStage.Catching
            : cooked >= cook ? CookStage.Done
            : cooked >= cook * 0.45f ? CookStage.Browning
            : CookStage.Raw;
    }

    /// <summary>Returns how far a dish on a fire has got.</summary>
    public static CookStage StageOf(CookPiece piece)
        => StageOf(Find(piece.Dish)?.Style ?? CookStyle.Spit, piece.Cooked);

    /// <summary>Returns whether a dish at a stage comes off as food rather than as what went on.</summary>
    public static bool IsReady(CookStage stage)
        => stage is CookStage.Done or CookStage.Catching;

    /// <summary>Returns what comes off the fire: what went on while it is not done, the dish once it is, and a charred lump after that.</summary>
    public static List<(string Id, int Count)> Yield(CookPiece piece)
    {
        if (Find(piece.Dish) is not { } dish)
        {
            return [];
        }

        CookStage stage = StageOf(dish.Style, piece.Cooked);
        return stage == CookStage.Burnt ? [(ItemCatalogCooking.Charred, 1)]
            : IsReady(stage) ? [(dish.Output, dish.Count)]
            : [.. dish.Inputs];
    }

    /// <summary>Returns the dish a hand reaches for first: a burnt one before it fills the camp with smoke, then the one nearest to burning, or null when none is done.</summary>
    public static CookPiece? NextReady(IEnumerable<CookPiece> food)
        => food.Select(p => (Piece: p, Stage: StageOf(p))).Where(p => p.Stage >= CookStage.Done).OrderByDescending(p => p.Stage == CookStage.Catching).ThenByDescending(p => p.Piece.Cooked).Select(p => p.Piece).FirstOrDefault();

    /// <summary>Returns the dishes of a loaded fire that make sense: known ones in free places, each place once.</summary>
    public static List<CookPiece> Sanitized(IEnumerable<CookPiece>? food)
        => (food ?? []).Where(p => p != null && p.Place >= 0 && p.Place < Places && Find(p.Dish) != null && float.IsFinite(p.Cooked)).GroupBy(p => p.Place).Select(g => g.First()).ToList();
}
