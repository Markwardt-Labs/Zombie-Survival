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

    /// <summary>Returns whether a request happens somewhere the compass can point at: an errand out in a street, or a building to clear, look around or search.</summary>
    public static bool CanTrack(SurvivorRequest request)
        => ErrandRules.IsErrand(request.Kind) || (request.Kind is RequestKind.Clear or RequestKind.Scout or RequestKind.Recover && request.Building >= 0);

    /// <summary>Returns the name shown under the compass for a tracked request about a building.</summary>
    public static string BuildingCompassName(RequestKind kind, string building)
        => kind switch
        {
            RequestKind.Clear => $"Clear {building}",
            RequestKind.Scout => $"Scout {building}",
            _ => $"Keepsake in {building}",
        };

    /// <summary>Returns the words of a request. The place is the building with its street.</summary>
    public static string Text(SurvivorRequest request, string place)
        => request.Kind switch
        {
            RequestKind.Fetch => $"Bring {request.Count} {SocialVisualRules.Counted(ItemName(request.Item), request.Count)} to the base storage.",
            RequestKind.Medicine => $"Someone is sick. Bring {request.Count} {SocialVisualRules.Counted(ItemName(request.Item), request.Count)} to the base storage.",
            RequestKind.Clear => $"Clear the zombies out of {place}.",
            RequestKind.Scout => $"Go inside {place} and look around.",
            RequestKind.Defend => "Hold the base against the next raid so that it is not breached.",
            RequestKind.Burial => $"{request.Subject} still lies out on {place}. Take {ErrandRules.CostText(request.Kind)} and give them a grave.",
            RequestKind.Notices => $"Nail a notice about {request.Subject} to the {request.Spots.Count} bare posts on {place}. Each takes {ErrandRules.CostText(request.Kind)}.",
            RequestKind.Lantern => $"Hang a lantern on the bare post on {place} so {request.Subject} can find the way. It takes {ErrandRules.CostText(request.Kind)}.",
            RequestKind.Pump => $"Mend the broken hand pump on {place}. It takes {ErrandRules.CostText(request.Kind)}.",
            _ => $"A lost keepsake is hidden somewhere in {place}. Bring it to the base storage.",
        };

    private static readonly Dictionary<RequestKind, string[]> reasons = new()
    {
        [RequestKind.Fetch] =
        [
            "The pantry shelf has gone bare.", "I promised somebody I would not run short again.", "It is for the winter, whenever that starts.", "I used the last of it and said nothing.",
            "I have an idea, and it needs supplies.", "I counted twice. We are low.", "Somebody keeps borrowing from my pile.", "I sleep better with a spare.",
            "Rain got into the last crate.", "I want to make something for the others.", "A mouse found it before I did.", "I gave mine to a stranger at the door.",
        ],
        [RequestKind.Medicine] = ["There is a fever in the back bed.", "A cut went bad overnight.", "The coughing has not stopped since supper.", "I do not like the color of that wound.", "The child is hot to the touch.", "I have been hiding a limp.", "We used the last clean cloth on Sunday.", "Nobody should have to sweat it out alone."],
        [RequestKind.Clear] = ["I hear them through the wall at night.", "I left a friend's key under a mat in there.", "Anything that close will find us sooner or later.", "Children used to play there.", "The dog will not walk past it.", "I watched one standing at the window all morning.", "I want to hang washing out without looking back.", "That is where we used to buy bread."],
        [RequestKind.Scout] = ["I saw a curtain move.", "A light showed there two nights running.", "I used to know the people. I want to know.", "Somebody should look before we sleep.", "There was knocking. It may have been a shutter.", "I left a note on the door and want to know if it is gone.", "Somebody said there is a piano. I need to know.", "The curtains were open last week. They are shut now."],
        [RequestKind.Defend] = ["I have had a bad feeling all week.", "They were louder than usual last night.", "I want one night where the door holds.", "I have only just made this place mine.", "I dreamed the gate was open.", "The birds all left the roof at once.", "I cannot lose another place.", "Last time I hid. I do not want to hide."],
        [RequestKind.Recover] = ["It was my mother's.", "I dropped it running and I think about it every night.", "It is the only thing with their handwriting.", "It is worth nothing to anybody but me.", "I promised to give it back one day.", "I cannot remember the face without it.", "It was in my pocket the day we got out.", "I laughed at it then. I would not now."],
        [RequestKind.Burial] = ["We ran and left them where they fell.", "I cannot sleep knowing the crows have found them.", "They carried me once. I never said thank you.", "Nobody should be left out like trash.", "I want somewhere to stand and talk to them."],
        [RequestKind.Notices] = ["Somebody out there must have seen them.", "We said we would meet and they never came.", "If they pass this way, I want them to know I am alive.", "A face on a post is better than nothing.", "I drew it from memory. It is nearly right."],
        [RequestKind.Lantern] = ["They always said to leave a light.", "It is so dark out there you could walk past your own door.", "If they are coming back they will come at night.", "I promised I would keep it burning."],
        [RequestKind.Pump] = ["My grandmother had one like it. It never ran dry.", "Rain barrels will not carry us through a dry month.", "I heard water under there when I kicked it.", "Clean water we do not have to boil. Imagine."],
    };

    /// <summary>Returns why the survivor asks, in their own words, the same for one request.</summary>
    public static string Reason(SurvivorRequest request)
    {
        string[] pool = reasons.GetValueOrDefault(request.Kind) ?? reasons[RequestKind.Fetch];
        return pool[(int)((uint)DialogueText.Mix(request.Id, request.Member) % (uint)pool.Length)];
    }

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
            RequestKind.Defend => request.Met,
            _ => request.Spots.Count > 0 && request.Spots.All(s => s.Done),
        };

    /// <summary>Returns a short line on how far a request has come.</summary>
    public static string Progress(SurvivorRequest request, RequestFacts facts)
        => request.Kind switch
        {
            RequestKind.Fetch or RequestKind.Medicine => $"{Math.Min(request.Count, facts.Stash(request.Item))} of {request.Count} in storage",
            RequestKind.Recover => facts.Stash(request.Item) >= 1 ? "Keepsake in storage" : "Keepsake not found",
            RequestKind.Clear => facts.Cleared(request.Building) ? "Cleared" : "Zombies remain",
            RequestKind.Scout => IsMet(request, facts) ? "Visited" : "Not visited",
            RequestKind.Defend => request.Met ? "Held" : "Waiting for a raid",
            RequestKind.Notices => $"{request.Spots.Count(s => s.Done)} of {request.Spots.Count} notices up",
            _ => IsMet(request, facts) ? "Done" : "Not done yet",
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

    /// <summary>Returns the reward as a line such as 3 canned beans, 2 bandages.</summary>
    public static string RewardText(SurvivorRequest request)
        => string.Join(", ", request.Reward.Select(r => $"{r.Value} {SocialVisualRules.Counted(ItemName(r.Key), r.Value)}"));

    private static string ItemName(string id)
        => ItemCatalog.Exists(id) ? ItemCatalog.Get(id).Name.ToLowerInvariant() : id;
}
