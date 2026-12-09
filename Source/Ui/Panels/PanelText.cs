namespace Markwardt.ZombieSurvival;

/// <summary>Pure wording of the rows of the conversation and its panels: costs, stock, daily uses, shortfalls and the cue of how well the speaker knows the player.</summary>
public static class PanelText
{
    /// <summary>Returns the number shown on an item chip: just what is needed, or what is held over what is needed when <paramref name="showHave"/> is set.</summary>
    public static string Count(int have, int need, bool showHave)
        => showHave ? $"{have}/{need}" : need.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Returns the stock of a deal: a count, or sold when none is left.</summary>
    public static string Stock(int stock)
        => stock > 0 ? $"x{stock}" : "sold";

    /// <summary>Returns the daily uses of a limited service, such as "2 of 3 left today", or empty when it is not limited.</summary>
    public static string Uses(int left, int perDay)
        => perDay <= 0 ? string.Empty : left > 0 ? $"{left} of {perDay} left today" : "none left today";

    /// <summary>Returns whether the bag holds every cost.</summary>
    public static bool Affordable(IReadOnlyList<ItemAmount> costs, Func<string, int> have)
        => costs.All(c => have(c.Item) >= c.Count);

    /// <summary>Returns what is missing for a cost as a short line such as "Needs 2 more scrap", or null when nothing is.</summary>
    public static string? Shortfall(IReadOnlyList<ItemAmount> costs, Func<string, int> have)
    {
        ItemAmount? lacking = costs.FirstOrDefault(c => have(c.Item) < c.Count);
        return lacking == null ? null : $"Needs {lacking.Count - have(lacking.Item)} more {ItemCatalog.Get(lacking.Item).Name.ToLowerInvariant()}";
    }

    /// <summary>Returns the total barter value of a list of items, from <see cref="ItemValues"/>.</summary>
    public static int Worth(IEnumerable<ItemAmount> items)
        => items.Sum(i => ItemValues.Of(i.Item) * i.Count);

    /// <summary>Returns the faint cue under the name: a new face before the first talk, a friend from the trust of friends, otherwise nothing. Trust itself is never shown as a number.</summary>
    public static string Cue(int visits, int trust)
        => visits == 0 ? "new face" : trust >= PlaceRules.FriendTrust ? "friend" : string.Empty;

    /// <summary>Returns the standing line of a shop: the tier and the share it takes off, or just the tier when it takes nothing.</summary>
    public static string Standing(StandingTier tier, float cut)
        => cut > 0f ? $"{tier}: {MathF.Round(cut * 100f):0} percent off" : $"{tier}: full prices";

    /// <summary>Returns the foot line of the trade panel: the standing tier with its price cut, and how the day's prices lean.</summary>
    public static string TradeSummary(StandingTier tier, float cut, float mood)
        => $"{Standing(tier, cut)}. {(mood > 0.03f ? "Prices run dear today." : mood < -0.03f ? "Prices run kind today." : "Prices are steady today.")}";

    /// <summary>Returns the line about the margin of the stall: every deal asks a share more than the goods are worth.</summary>
    public static string Margin(float share)
        => $"Asks {MathF.Round(share * 100f):0} percent over worth";

    /// <summary>Returns how worn something is as a line, such as "Condition 80 percent".</summary>
    public static string Condition(float wear)
        => $"Condition {Math.Clamp((int)MathF.Round((1f - wear) * 100f), 0, 100)} percent";

    /// <summary>Returns the tooltip of an item chip: the description and how many the player has.</summary>
    public static string ChipTip(string item, int have)
        => $"{ItemCatalog.Get(item).Name}: {ItemCatalog.Get(item).Description}\nYou have {have}.";
}
