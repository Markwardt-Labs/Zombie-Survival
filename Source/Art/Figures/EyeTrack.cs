namespace Markwardt.ZombieSurvival;

/// <summary>Where the near eye sits in every idle, walk and attack frame of a figure whose eyes shine, from the feet and facing right.</summary>
public sealed record EyeTrack(Vector2[] Idle, Vector2[] Walk, Vector2[] Attack)
{
    /// <summary>Gets the track of a figure whose eyes never shine.</summary>
    public static EyeTrack None { get; } = new([], [], []);

    /// <summary>Returns the eye in a frame of a clip, or zero when that clip shows none.</summary>
    public Vector2 At(AnimClip clip, int frame)
    {
        Vector2[] track = clip switch
        {
            AnimClip.Idle => Idle,
            AnimClip.Walk or AnimClip.Run => Walk,
            AnimClip.Attack => Attack,
            _ => [],
        };
        return track.Length == 0 ? Vector2.Zero : track[Math.Clamp(frame, 0, track.Length - 1)];
    }
}
