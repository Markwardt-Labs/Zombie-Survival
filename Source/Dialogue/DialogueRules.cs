namespace Markwardt.ZombieSurvival;

/// <summary>How fast the words of a speaker appear, the Dialogue text speed setting.</summary>
public enum DialogueSpeed
{
    /// <summary>The whole line at once.</summary>
    Instant,

    /// <summary>About 40 characters a second.</summary>
    Normal,

    /// <summary>About 90 characters a second.</summary>
    Fast,
}

/// <summary>The pure rules of a talk outside the tree: the typed out text, when a zombie breaks a talk off and whether the speaker is still in reach.</summary>
public static class DialogueRules
{
    /// <summary>The characters a second at normal speed.</summary>
    public static readonly float NormalCharsPerSecond = 40f;

    /// <summary>The characters a second at fast speed.</summary>
    public static readonly float FastCharsPerSecond = 90f;

    /// <summary>A zombie that chases the player this close (in pixels) breaks the talk off.</summary>
    public static readonly float SafeDistance = 260f;

    /// <summary>The farthest the player may be from the speaker (in pixels) before the talk ends, for example after a teleport.</summary>
    public static readonly float ReachDistance = 150f;

    /// <summary>The line the speaker calls when a talk is broken off.</summary>
    public static readonly string Warning = "Behind you!";

    /// <summary>Returns the characters per second of a speed, or zero for instant text.</summary>
    public static float Rate(DialogueSpeed speed)
        => speed switch
        {
            DialogueSpeed.Normal => NormalCharsPerSecond,
            DialogueSpeed.Fast => FastCharsPerSecond,
            _ => 0f,
        };

    /// <summary>Returns how many characters of a text show after some seconds: all of them at once for instant text, otherwise the rate times the time, never more than the text has.</summary>
    public static int CharsShown(int length, float seconds, DialogueSpeed speed)
    {
        float rate = Rate(speed);
        if (rate <= 0f)
        {
            return length;
        }

        return Math.Clamp((int)MathF.Floor(Math.Max(0f, seconds) * rate), 0, length);
    }

    /// <summary>Returns the seconds a text needs to show completely.</summary>
    public static float TypingSeconds(int length, DialogueSpeed speed)
    {
        float rate = Rate(speed);
        return rate <= 0f ? 0f : length / rate;
    }

    /// <summary>Returns whether a talk must end now: the player was hurt since it began, or a zombie that targets them is within the safe distance.</summary>
    public static bool Interrupted(float healthAtStart, float healthNow, float? nearestChaser)
        => healthNow < healthAtStart - 0.01f || (nearestChaser is { } distance && distance < SafeDistance);

    /// <summary>Returns whether a talk may go on: the speaker is still there and within reach of the player in the same place.</summary>
    public static bool InReach(bool sameZone, float distance)
        => sameZone && distance <= ReachDistance;
}
