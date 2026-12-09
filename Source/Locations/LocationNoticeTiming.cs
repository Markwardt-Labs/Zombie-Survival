namespace Markwardt.ZombieSurvival;

/// <summary>How long the note about a new location shows: it fades in, stays and fades out.</summary>
public static class LocationNoticeTiming
{
    /// <summary>The seconds the note takes to appear.</summary>
    public static readonly float FadeIn = 0.2f;

    /// <summary>The seconds the note stays fully shown.</summary>
    public static readonly float Hold = 4f;

    /// <summary>The seconds the note takes to go.</summary>
    public static readonly float FadeOut = 0.5f;

    /// <summary>Gets the seconds one note lasts in all.</summary>
    public static float Total => FadeIn + Hold + FadeOut;

    /// <summary>Returns how opaque the note is after a number of seconds: 0 before it shows and after it is gone, 1 while it holds.</summary>
    public static float Alpha(float seconds)
    {
        if (seconds <= 0f || seconds >= Total)
        {
            return 0f;
        }

        if (seconds < FadeIn)
        {
            return seconds / FadeIn;
        }

        return seconds <= FadeIn + Hold ? 1f : 1f - ((seconds - FadeIn - Hold) / FadeOut);
    }
}
