namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules for reading a request: its text, whether it is done and what loyalty does.</summary>
public static class RequestRules
{
    /// <summary>The number of finished requests a survivor needs to pass before they work harder.</summary>
    public static readonly int LoyalAfter = 3;

    /// <summary>The share of extra work a loyal survivor does.</summary>
    public static readonly float LoyalBonus = 0.25f;

    /// <summary>The factor on how fast a loyal survivor is seen to work.</summary>
    public static readonly float LoyalPace = 1.4f;

    /// <summary>Returns the extra share of work for a survivor who has finished some requests: a quarter above three.</summary>
    public static float LoyaltyBonus(int completed)
        => completed > LoyalAfter ? LoyalBonus : 0f;

    /// <summary>Returns the words of a request. The place is the building with its street.</summary>
    public static string Text(SurvivorRequest request, string place)
        => request.Kind switch
        {
            RequestKind.Fetch => $"Bring {request.Count} {ItemName(request.Item)} to the base storage.",
            RequestKind.Medicine => $"Someone is sick. Bring {request.Count} {ItemName(request.Item)} to the base storage.",
            RequestKind.Clear => $"Clear the zombies out of {place}.",
            RequestKind.Scout => $"Go inside {place} and look around.",
            RequestKind.Defend => "Hold the base against the next raid so that it is not breached.",
            _ => $"A lost keepsake is hidden somewhere in {place}. Bring it to the base storage.",
        };

    /// <summary>Returns the item and number taken from the base storage when a request is done, or null when it asks for none.</summary>
    public static (string Item, int Count)? Delivery(SurvivorRequest request)
        => request.Kind is RequestKind.Fetch or RequestKind.Medicine or RequestKind.Recover ? (request.Item, request.Count) : null;

    /// <summary>Returns whether the goal of a request has been reached.</summary>
    public static bool IsMet(SurvivorRequest request, RequestFacts facts)
        => request.Kind switch
        {
            RequestKind.Fetch or RequestKind.Medicine or RequestKind.Recover => facts.Stash(request.Item) >= request.Count,
            RequestKind.Clear => facts.Cleared(request.Building),
            RequestKind.Scout => request.Met || facts.Inside(request.Building),
            _ => request.Met,
        };

    /// <summary>Returns a short line on how far a request has come.</summary>
    public static string Progress(SurvivorRequest request, RequestFacts facts)
        => request.Kind switch
        {
            RequestKind.Fetch or RequestKind.Medicine => $"{Math.Min(request.Count, facts.Stash(request.Item))} of {request.Count} in storage",
            RequestKind.Recover => facts.Stash(request.Item) >= 1 ? "Keepsake in storage" : "Keepsake not found",
            RequestKind.Clear => facts.Cleared(request.Building) ? "Cleared" : "Zombies remain",
            RequestKind.Scout => IsMet(request, facts) ? "Visited" : "Not visited",
            _ => request.Met ? "Held" : "Waiting for a raid",
        };

    /// <summary>Returns the fraction of time left, from 0 to 1.</summary>
    public static float TimeFraction(SurvivorRequest request)
        => request.Total <= 0f ? 0f : Math.Clamp(request.Left / request.Total, 0f, 1f);

    /// <summary>Returns minutes and seconds such as 12:05.</summary>
    public static string FormatTime(float seconds)
    {
        int total = Math.Max(0, (int)MathF.Ceiling(seconds));
        return $"{total / 60}:{total % 60:00}";
    }

    /// <summary>Returns the reward as a line such as 3 beans, 2 bandage.</summary>
    public static string RewardText(SurvivorRequest request)
        => string.Join(", ", request.Reward.Select(r => $"{r.Value} {ItemName(r.Key)}"));

    private static string ItemName(string id)
        => ItemCatalog.Exists(id) ? ItemCatalog.Get(id).Name.ToLowerInvariant() : id;
}
