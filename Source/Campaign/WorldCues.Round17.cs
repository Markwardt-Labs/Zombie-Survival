namespace Markwardt.ZombieSurvival;

public static partial class WorldCues
{
    /// <summary>Gets the cues of the seventeenth round, each with a staged prop scene: an army convoy rolling past, a flare launched over the city, a surge down a block of lamps and a raid on a shop. The dead follow the noise of each.</summary>
    public static IReadOnlyList<WorldCue> Round17 { get; } =
    [
        new(WorldEventKind.ConvoyPass, "convoyrumble", 900f, 14f, 0, 1, 520f, 900f),
        new(WorldEventKind.SignalFlare, "flarelaunch", 820f, 14f, 0, 0, 380f, 800f),
        new(WorldEventKind.BlockSurge, "surgebuzz", 580f, 10f, 0, 2, 240f, 520f),
        new(WorldEventKind.ShopRaid, "raidrush", 540f, 12f, 1, 2, 280f, 560f),
    ];

    /// <summary>Returns whether a kind is one of the cues of the seventeenth round.</summary>
    public static bool IsRound17(WorldEventKind kind)
        => Round17.Any(c => c.Kind == kind);

    /// <summary>Adds the seventeenth round cues that can happen in a group, a district and a time of day to a list of weights: the convoy by day where the army and the docks run, the flare at night, the surge where there is a grid to surge and the raid in the built up districts.</summary>
    public static void AddRound17Weights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        if (group >= 3)
        {
            list.Add((WorldEventKind.ConvoyPass, (night ? 0.5f : 1f) * (district is District.Military or District.Industrial or District.Downtown ? 1.8f : 0.7f)));
        }

        list.Add((WorldEventKind.SignalFlare, night ? (district is District.Military or District.Waterfront ? 1.6f : 1.1f) : 0.3f));
        if (district >= District.Midtown)
        {
            list.Add((WorldEventKind.BlockSurge, night ? 1.3f : 0.6f));
        }

        if (group >= 3 && district >= District.Midtown)
        {
            list.Add((WorldEventKind.ShopRaid, night ? 1.1f : 0.9f));
        }
    }
}
