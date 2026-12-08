namespace Markwardt.ZombieSurvival;

public static partial class WorldCues
{
    /// <summary>Gets the noise cues of the tenth wave: a kettle, rolling bottles, a clock, a manhole lid, a weathervane, a tarp, a barrel fire and a street lamp.</summary>
    public static IReadOnlyList<WorldCue> Tenth { get; } =
    [
        new(WorldEventKind.KettleWhistle, "kettlewhistle", 520f, 10f, 0, 1, 260f, 560f),
        new(WorldEventKind.BottleRoll, "bottleroll", 400f, 6f, 0, 1, 200f, 420f),
        new(WorldEventKind.ClockChime, "clockchime", 860f, 14f, 0, 0, 560f, 940f),
        new(WorldEventKind.ManholeLid, "manholelid", 600f, 9f, 1, 3, 280f, 580f),
        new(WorldEventKind.VaneCreak, "vanecreak", 420f, 8f, 0, 0, 260f, 520f),
        new(WorldEventKind.TarpFlap, "tarpflap", 460f, 7f, 0, 2, 240f, 500f),
        new(WorldEventKind.BarrelFlare, "barrelflare", 640f, 12f, 1, 3, 300f, 640f),
        new(WorldEventKind.LampBuzz, "lampbuzz", 500f, 12f, 0, 0, 300f, 620f),
    ];

    /// <summary>Returns whether a kind is one of the noise cues of the tenth wave.</summary>
    public static bool IsTenth(WorldEventKind kind)
        => Tenth.Any(c => c.Kind == kind);

    /// <summary>Adds the tenth wave cues that can happen in a group, a district and a time of day to a list of weights: the kettle and the clock by day, the barrel fire, lamp and manhole at night and in the poorer districts.</summary>
    public static void AddTenthWeights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        list.Add((WorldEventKind.BottleRoll, night ? 0.9f : 0.8f));
        list.Add((WorldEventKind.TarpFlap, 1f));
        list.Add((WorldEventKind.VaneCreak, night ? 0.5f : 1f));
        list.Add((WorldEventKind.LampBuzz, night ? 1.6f : 0.2f));
        if (district is District.Suburbs or District.OldTown or District.Midtown)
        {
            list.Add((WorldEventKind.KettleWhistle, night ? 0.4f : 1.3f));
        }

        if (district is District.OldTown or District.Midtown or District.Downtown)
        {
            list.Add((WorldEventKind.ClockChime, night ? 0.5f : 1f));
        }

        if (district >= District.Midtown)
        {
            list.Add((WorldEventKind.ManholeLid, night ? 1.2f : 0.8f));
            list.Add((WorldEventKind.BarrelFlare, night ? 1.5f : 0.6f));
        }
    }
}
