namespace Markwardt.ZombieSurvival;

/// <summary>One layer of the adaptive score. At most three play at once and the score as a whole stays quiet: the layers are sparse and the music is mostly absent.</summary>
public enum MusicLayer
{
    /// <summary>A slow, low pad that holds the key of the district.</summary>
    Drone,

    /// <summary>A few slow, bell like plucks in a minor mode, with long silences between them.</summary>
    Pluck,

    /// <summary>A low pulse that rises with the number and nearness of the zombies hunting the player.</summary>
    Pulse,

    /// <summary>A soft, physical heartbeat at low health or while hiding from a hunt.</summary>
    Heart,

    /// <summary>A warm, consonant pad for the base once it is quiet.</summary>
    Warm,

    /// <summary>A dissonant swell for a horde on its way, a horde and a raid.</summary>
    Dread,

    /// <summary>The resolved chords of the ending.</summary>
    Ending,
}

/// <summary>What decides the score: how hunted the local player is, the director, the base, the place and the hour, and the state of the body.</summary>
/// <param name="Tension">How hunted the player is, from 0 to 1, see <see cref="MusicPlan.Tension"/>.</param>
/// <param name="Phase">The phase of the pacing director.</param>
/// <param name="Raid">Where a base raid stands.</param>
/// <param name="AtBase">Whether the player is inside the base.</param>
/// <param name="Hour">The hour of the day, from 0 to 24.</param>
/// <param name="District">The district of the zone the player is in.</param>
/// <param name="Kind">The kind of zone the player is in.</param>
/// <param name="Hiding">Whether the player is hiding.</param>
/// <param name="Health">The health of the player as a fraction, from 0 to 1.</param>
/// <param name="ThinOutStage">The stage of the dead growing quieter: 0 none, 1 quieter, 2 very quiet.</param>
/// <param name="Ending">Whether the ending is on screen.</param>
public readonly record struct MusicScene(float Tension, DirectorPhase Phase, RaidStage Raid, bool AtBase, float Hour, District District, ZoneKind Kind, bool Hiding, float Health, int ThinOutStage, bool Ending);
