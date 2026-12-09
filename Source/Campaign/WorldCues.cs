namespace Markwardt.ZombieSurvival;

/// <summary>One far off or near noise of a world cue: what is heard, how far it pulls the dead, for how long, how many of the dead are close to it and how far from the player it sounds.</summary>
/// <param name="Kind">The event kind.</param>
/// <param name="Sound">The sound name.</param>
/// <param name="Radius">How far the noise draws the dead of the street.</param>
/// <param name="Seconds">How long the dead stay drawn to the spot.</param>
/// <param name="MinSpawn">The fewest of the dead standing at the spot.</param>
/// <param name="MaxSpawn">The most of the dead standing at the spot, exclusive of none when zero.</param>
/// <param name="NearMin">The nearest the spot is to the player.</param>
/// <param name="NearMax">The farthest the spot is from the player.</param>
public sealed record WorldCue(WorldEventKind Kind, string Sound, float Radius, float Seconds, int MinSpawn, int MaxSpawn, float NearMin, float NearMax);

/// <summary>The sixth wave of world events, all of them cues the player hears or sees the effect of with no text: a flare, a train horn, a slamming shutter, breaking glass, a siren, a chorus of dogs and a burst main, plus a dust storm as weather. Nothing announces them.</summary>
public static partial class WorldCues
{
    /// <summary>The seconds a dust storm blows.</summary>
    public static readonly float DustSeconds = 160f;

    /// <summary>Gets the noise cues.</summary>
    public static IReadOnlyList<WorldCue> All { get; } =
    [
        new(WorldEventKind.FlareArc, "flare", 800f, 12f, 0, 0, 520f, 900f),
        new(WorldEventKind.TrainHorn, "trainhorn", 1000f, 10f, 0, 0, 600f, 950f),
        new(WorldEventKind.ShutterSlam, "shutterbang", 520f, 8f, 1, 3, 240f, 480f),
        new(WorldEventKind.GlassCrash, "glasscrash", 620f, 8f, 1, 4, 260f, 540f),
        new(WorldEventKind.SirenWail, "sirenfar", 1100f, 14f, 0, 0, 640f, 960f),
        new(WorldEventKind.DogChorus, "dogchorus", 560f, 10f, 0, 0, 420f, 780f),
        new(WorldEventKind.PipeBurst, "pipeburst", 640f, 10f, 1, 4, 300f, 620f),
    ];

    /// <summary>Gets the noise cues of the seventh wave.</summary>
    public static IReadOnlyList<WorldCue> Seventh { get; } =
    [
        new(WorldEventKind.HymnDrift, "hymn", 900f, 16f, 0, 0, 640f, 980f),
        new(WorldEventKind.ShiftWhistle, "shiftwhistle", 860f, 12f, 0, 0, 560f, 940f),
        new(WorldEventKind.Crackers, "crackerstring", 600f, 9f, 0, 0, 380f, 760f),
        new(WorldEventKind.ScaffoldFall, "scaffoldfall", 680f, 9f, 2, 4, 300f, 620f),
        new(WorldEventKind.RadioSong, "radiosong", 520f, 18f, 1, 2, 260f, 560f),
        new(WorldEventKind.PackThud, "packthud", 480f, 8f, 1, 3, 220f, 460f),
        new(WorldEventKind.RoofCollapse, "roofcollapse", 760f, 10f, 2, 5, 320f, 700f),
        new(WorldEventKind.CartRattle, "cartrattle", 560f, 8f, 0, 2, 340f, 680f),
    ];

    /// <summary>Gets the noise cues of the ninth wave.</summary>
    public static IReadOnlyList<WorldCue> Ninth { get; } =
    [
        new(WorldEventKind.BuoyBell, "buoybell", 900f, 14f, 0, 0, 600f, 960f),
        new(WorldEventKind.GateClang, "gateclang", 640f, 8f, 1, 2, 300f, 600f),
        new(WorldEventKind.FiddleTune, "fiddletune", 560f, 16f, 0, 2, 320f, 640f),
        new(WorldEventKind.TowerCreak, "towercreak", 600f, 9f, 0, 0, 380f, 740f),
        new(WorldEventKind.ChimneyFall, "chimneycrumble", 720f, 10f, 2, 4, 320f, 640f),
        new(WorldEventKind.WingClap, "wingclap", 460f, 6f, 0, 0, 220f, 480f),
        new(WorldEventKind.SchoolBell, "schoolbell", 840f, 14f, 0, 0, 560f, 940f),
        new(WorldEventKind.HornStuck, "hornstuck", 980f, 18f, 0, 0, 640f, 960f),
        new(WorldEventKind.CanRattle, "canrattle", 420f, 6f, 0, 1, 200f, 420f),
        new(WorldEventKind.OwlHoot, "owlhoot", 380f, 8f, 0, 0, 260f, 540f),
    ];

    /// <summary>Returns the cue of an event kind, or null when it is not a noise cue.</summary>
    public static WorldCue? Of(WorldEventKind kind)
        => All.FirstOrDefault(c => c.Kind == kind) ?? Seventh.FirstOrDefault(c => c.Kind == kind) ?? Ninth.FirstOrDefault(c => c.Kind == kind) ?? Tenth.FirstOrDefault(c => c.Kind == kind) ?? Twelfth.FirstOrDefault(c => c.Kind == kind) ?? Round17.FirstOrDefault(c => c.Kind == kind);

    /// <summary>Returns whether a kind is one of the noise cues of the ninth wave.</summary>
    public static bool IsNinth(WorldEventKind kind)
        => Ninth.Any(c => c.Kind == kind);

    /// <summary>Adds the ninth wave cues that can happen in a group, a district and a time of day to a list of weights: the loud ones in the streets, the owl and the fiddle at night, the school bell by day and the buoy by the water.</summary>
    public static void AddNinthWeights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        list.Add((WorldEventKind.CanRattle, night ? 0.8f : 1.1f));
        list.Add((WorldEventKind.WingClap, night ? 0.4f : 1.2f));
        list.Add((WorldEventKind.GateClang, 1f));
        list.Add((WorldEventKind.FiddleTune, night ? 1.3f : 0.6f));
        if (night)
        {
            list.Add((WorldEventKind.OwlHoot, district <= District.Midtown || district == District.OldTown ? 1.4f : 0.5f));
        }

        if (district is District.Suburbs or District.Midtown or District.OldTown)
        {
            list.Add((WorldEventKind.SchoolBell, night ? 0.3f : 1.1f));
            list.Add((WorldEventKind.HornStuck, 0.7f));
        }

        if (district is District.Waterfront or District.Industrial)
        {
            list.Add((WorldEventKind.BuoyBell, district == District.Waterfront ? 1.8f : 0.5f));
            list.Add((WorldEventKind.TowerCreak, 1.1f));
        }

        if (group >= 3 && district >= District.Midtown)
        {
            list.Add((WorldEventKind.ChimneyFall, 0.9f));
        }
    }

    /// <summary>Returns whether a kind is one of the noise cues of the seventh wave.</summary>
    public static bool IsSeventh(WorldEventKind kind)
        => Seventh.Any(c => c.Kind == kind);

    /// <summary>Adds the seventh wave cues that can happen in a group, a district and a time of day to a list of weights.</summary>
    public static void AddSeventhWeights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        list.Add((WorldEventKind.CartRattle, district >= District.Midtown ? 0.9f : 1.3f));
        list.Add((WorldEventKind.PackThud, 1f));
        list.Add((WorldEventKind.Crackers, night ? 0.6f : 1.2f));
        list.Add((WorldEventKind.RadioSong, night ? 1.5f : 0.7f));
        if (district is District.OldTown or District.Suburbs or District.Midtown)
        {
            list.Add((WorldEventKind.HymnDrift, night ? 1.3f : 0.9f));
        }

        if (district is District.Industrial or District.Waterfront or District.Downtown)
        {
            list.Add((WorldEventKind.ShiftWhistle, 1.2f));
            list.Add((WorldEventKind.ScaffoldFall, night ? 0.5f : 1.1f));
        }

        if (group >= 3 && district >= District.Midtown)
        {
            list.Add((WorldEventKind.RoofCollapse, 0.9f));
        }
    }

    /// <summary>Returns whether a kind is one of the cues of this wave, the dust storm included.</summary>
    public static bool IsSixth(WorldEventKind kind)
        => kind == WorldEventKind.DustStorm || Of(kind) != null;

    /// <summary>Adds the cues that can happen in a group, a district and a time of day to a list of weights.</summary>
    public static void AddWeights(List<(WorldEventKind, float)> list, int group, District district, bool night)
    {
        if (group < 2)
        {
            return;
        }

        list.Add((WorldEventKind.ShutterSlam, district <= District.Midtown ? 1.2f : 0.7f));
        list.Add((WorldEventKind.GlassCrash, district >= District.Midtown ? 1.2f : 0.8f));
        list.Add((WorldEventKind.DogChorus, district <= District.Midtown ? (night ? 1.4f : 0.8f) : 0.5f));
        list.Add((WorldEventKind.FlareArc, night ? 1.5f : 0.4f));
        if (!night)
        {
            list.Add((WorldEventKind.DustStorm, district is District.Industrial or District.Waterfront ? 1.4f : 0.7f));
        }

        if (district is District.Medical or District.Industrial or District.Downtown)
        {
            list.Add((WorldEventKind.PipeBurst, 1f));
        }

        if (group >= 3 && district is District.Downtown or District.Industrial or District.Waterfront)
        {
            list.Add((WorldEventKind.TrainHorn, 1.3f));
        }

        if (group >= 4 && district is District.Military or District.Downtown or District.OldTown)
        {
            list.Add((WorldEventKind.SirenWail, 1.2f));
        }
    }
}
