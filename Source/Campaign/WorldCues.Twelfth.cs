namespace Markwardt.ZombieSurvival;

public static partial class WorldCues
{
    /// <summary>Gets the cues of the twelfth wave, all of a quarantined city: a searchlight, a loudspeaker, a burn pit, a drone, a shorting transformer and a pounded door. Each has a sound, a prop scene and a small pull on the dead of the street.</summary>
    public static IReadOnlyList<WorldCue> Twelfth { get; } =
    [
        new(WorldEventKind.SearchlightSweep, "beamhum", 700f, 14f, 0, 0, 480f, 880f),
        new(WorldEventKind.TannoyCrackle, "tannoy", 520f, 10f, 0, 1, 260f, 560f),
        new(WorldEventKind.PyreSmoke, "pyrecrackle", 800f, 16f, 0, 0, 600f, 950f),
        new(WorldEventKind.DroneBuzz, "dronebuzz", 600f, 10f, 0, 0, 300f, 700f),
        new(WorldEventKind.TransformerSpark, "transformerpop", 560f, 8f, 1, 2, 240f, 520f),
        new(WorldEventKind.DoorPounding, "doorpound", 420f, 9f, 1, 2, 200f, 460f),
    ];

    /// <summary>Returns whether a kind is one of the cues of the twelfth wave.</summary>
    public static bool IsTwelfth(WorldEventKind kind)
        => Twelfth.Any(c => c.Kind == kind);

    /// <summary>Adds the twelfth wave cues that can happen in a group, a district and a time of day to a list of weights: the searchlight at night over the army and the hospital, the drone by day, the loudspeaker and the burn pit where the quarantine is hardest, the transformer in the built up districts and the pounded door in the quiet ones.</summary>
    public static void AddTwelfthWeights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        bool hard = district is District.Military or District.Medical or District.Downtown;
        if (night)
        {
            list.Add((WorldEventKind.SearchlightSweep, district == District.Military ? 1.8f : hard ? 1.2f : 0.4f));
        }
        else
        {
            list.Add((WorldEventKind.DroneBuzz, hard ? 1.2f : 0.5f));
        }

        list.Add((WorldEventKind.TannoyCrackle, hard || district == District.Midtown ? (night ? 0.7f : 1.2f) : 0.4f));
        list.Add((WorldEventKind.PyreSmoke, district is District.Military or District.Medical or District.Industrial ? 1.4f : 0.6f));
        if (district >= District.Midtown)
        {
            list.Add((WorldEventKind.TransformerSpark, night ? 1.2f : 0.8f));
        }

        list.Add((WorldEventKind.DoorPounding, district is District.Suburbs or District.Midtown or District.OldTown or District.Medical ? (night ? 1.5f : 1.1f) : 0.6f));
    }
}
