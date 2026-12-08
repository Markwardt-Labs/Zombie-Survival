namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of staying unseen after dark, as factors on how far the dead notice a player: crouched or standing still is quiet, a lit flashlight or a flare is a beacon, a dark street is cover, a fire or a lamp makes a pool of light that shows whoever stands in it.</summary>
public static class StealthRules
{
    /// <summary>The factor on notice range for a player who is crouched or hiding behind cover.</summary>
    public static readonly float Crouched = 0.6f;

    /// <summary>The factor on notice range for a player who stands still.</summary>
    public static readonly float Still = 0.9f;

    /// <summary>The factor on notice range for a player who walks or runs in the dark with no light.</summary>
    public static readonly float DarkCover = 0.9f;

    /// <summary>The factor on notice range for a player with a lit flashlight at night.</summary>
    public static readonly float Beacon = 1.25f;

    /// <summary>The factor on notice range for a player standing in the glow of a fire or a lamp at night.</summary>
    public static readonly float LitUp = 1.15f;

    /// <summary>Returns the factor on how far the dead notice a player at a time of day.</summary>
    /// <param name="night">Whether it is dark outside.</param>
    /// <param name="outdoors">Whether the player is in the street rather than a room.</param>
    /// <param name="flashlight">Whether the flashlight is on.</param>
    /// <param name="litByFire">Whether a fire or a lamp lights the spot.</param>
    /// <param name="crouched">Whether the player is crouching.</param>
    /// <param name="moving">Whether the player is walking or running.</param>
    public static float NoticeFactor(bool night, bool outdoors, bool flashlight, bool litByFire, bool crouched, bool moving)
    {
        float factor = crouched ? Crouched : moving ? 1f : Still;
        if (!night || !outdoors)
        {
            return factor;
        }

        factor *= flashlight ? Beacon : litByFire ? LitUp : DarkCover;
        return factor;
    }

    /// <summary>Returns the factor on the noise of a step: crouching is quieter, running is louder only when it is dark and the street is empty of cover.</summary>
    public static float StepNoise(bool crouched, bool running)
        => crouched ? 0.5f : running ? 1f : 0.9f;
}
