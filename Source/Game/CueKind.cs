namespace Markwardt.ZombieSurvival;

/// <summary>The small pops of the economy and the base that show a number changing: a glint for experience, a spark for a saved material, the good itself rising from the stash, a station that works, a plate at a meal, a beam when a group of sources is won, and the mood of a trader.</summary>
public enum CueKind : byte
{
    /// <summary>A tiny gold star above a figure for a gain of experience.</summary>
    Glint = 0,

    /// <summary>A spark where a craft kept a material.</summary>
    Saved = 1,

    /// <summary>The icon of a good rising from the stash as it is deposited; the argument is the item id.</summary>
    Deposit = 2,

    /// <summary>A pulse and a spark on the prop of a project that took part in a use; the argument is the project id.</summary>
    Station = 3,

    /// <summary>A plate rising from a table at a meal; the argument is the item id eaten.</summary>
    Plate = 4,

    /// <summary>A column of light on the horizon when a group of sources is complete.</summary>
    Beam = 5,

    /// <summary>A small arrow over the trader: the day's prices are up.</summary>
    PriceUp = 6,

    /// <summary>A small arrow over the trader: the day's prices are down.</summary>
    PriceDown = 7,

    /// <summary>A small heart over the trader: the trader is fond of the player and prices are kinder.</summary>
    Fond = 8,
}

/// <summary>The pure rules of the pops: how long each lives, how far it rises, how often one may be made and how many may be alive, so the effects stay cheap and never crowd the street.</summary>
public static class CueRules
{
    /// <summary>The most pops alive at once on one machine.</summary>
    public static readonly int MostAlive = 24;

    /// <summary>The seconds a pop of a kind lives.</summary>
    public static float Life(CueKind kind)
        => kind switch
        {
            CueKind.Glint => 0.7f,
            CueKind.Saved => 0.6f,
            CueKind.Deposit => 1.3f,
            CueKind.Station => 0.9f,
            CueKind.Plate => 1.4f,
            CueKind.Beam => 2.4f,
            _ => 1.6f,
        };

    /// <summary>The pixels a pop of a kind rises over its life.</summary>
    public static float Rise(CueKind kind)
        => kind switch
        {
            CueKind.Glint => 10f,
            CueKind.Saved => 8f,
            CueKind.Deposit => 22f,
            CueKind.Station => 14f,
            CueKind.Plate => 16f,
            CueKind.Beam => 0f,
            _ => 4f,
        };

    /// <summary>The seconds to wait before a pop of a kind may be made again at the same place, so a burst of gains makes one pop and not a crowd.</summary>
    public static float Spacing(CueKind kind)
        => kind switch
        {
            CueKind.Glint => 0.45f,
            CueKind.Saved => 0.4f,
            CueKind.Deposit => 0.25f,
            CueKind.Station => 3f,
            CueKind.Plate => 0.6f,
            CueKind.Beam => 6f,
            _ => 30f,
        };

    /// <summary>Returns whether a pop may be made: enough time has passed since the last of its kind and key, and fewer than the most are alive.</summary>
    public static bool May(CueKind kind, double sinceLast, int alive)
        => sinceLast >= Spacing(kind) && alive < MostAlive;

    /// <summary>Returns the key of the glyph a pop draws: the good for a deposit or a plate, else a painted symbol.</summary>
    public static string GlyphKey(CueKind kind, string argument)
        => kind switch
        {
            CueKind.Deposit or CueKind.Plate when argument.Length > 0 => $"item:{argument}",
            CueKind.Plate => "plate",
            CueKind.Deposit => "crate",
            CueKind.Glint => "glint",
            CueKind.Saved or CueKind.Station => "spark",
            CueKind.Beam => "beam",
            CueKind.PriceUp => "up",
            CueKind.PriceDown => "down",
            _ => "heart",
        };

    /// <summary>Returns whether a pop of a kind shows only to the machine it happened on: experience and saved materials belong to one player.</summary>
    public static bool IsPrivate(CueKind kind)
        => kind is CueKind.Glint or CueKind.Saved;

    /// <summary>Returns the arrow, if any, the prices of a day show over a trader: up when they are dearer than the base price, down when cheaper, none when a wobble is too small to see.</summary>
    public static CueKind? PriceMood(float wobble)
        => wobble >= 0.04f ? CueKind.PriceUp : wobble <= -0.04f ? CueKind.PriceDown : null;

    /// <summary>Returns whether a trader is fond of the player: from the second rank on.</summary>
    public static bool TraderFond(int traderRank)
        => traderRank >= 2;
}
