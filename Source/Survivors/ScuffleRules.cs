namespace Markwardt.ZombieSurvival;

/// <summary>Where a scuffle between two rivals of the base is in its short course: apart, closing in, trading blows, parting.</summary>
public enum ScufflePhase : byte
{
    /// <summary>Nothing going on: the rivals keep their distance.</summary>
    None = 0,

    /// <summary>The rivals walk toward each other.</summary>
    Close = 1,

    /// <summary>They trade blows.</summary>
    Fight = 2,

    /// <summary>They draw apart again.</summary>
    Part = 3,
}

/// <summary>The pure rules of the scuffle a fight day brings to the base: it breaks out in the morning chat hour between two rivals, who walk together, trade a few blows and part. Cosmetic only; it follows the clock every machine holds.</summary>
public static class ScuffleRules
{
    /// <summary>The hour of the morning the scuffle breaks out.</summary>
    public static readonly float StartHour = 6f;

    /// <summary>The seconds the rivals take to close in.</summary>
    public static readonly float CloseSeconds = 3f;

    /// <summary>The seconds the rivals trade blows.</summary>
    public static readonly float FightSeconds = 9f;

    /// <summary>The seconds the rivals take to part.</summary>
    public static readonly float PartSeconds = 3f;

    /// <summary>The gap in pixels the rivals stand at while they trade blows.</summary>
    public static readonly float FightGap = 28f;

    /// <summary>The seconds between two blows.</summary>
    public static readonly float BlowEvery = 1.1f;

    /// <summary>Returns the phase of the scuffle at an hour of the day, given the seconds a day hour takes.</summary>
    public static ScufflePhase PhaseAt(float hour, float secondsPerHour)
    {
        float t = (hour - StartHour) * secondsPerHour;
        if (t < 0f)
        {
            return ScufflePhase.None;
        }

        if (t < CloseSeconds)
        {
            return ScufflePhase.Close;
        }

        t -= CloseSeconds;
        if (t < FightSeconds)
        {
            return ScufflePhase.Fight;
        }

        return t - FightSeconds < PartSeconds ? ScufflePhase.Part : ScufflePhase.None;
    }

    /// <summary>Returns how far along the way to the fight a rival stands, 0 apart to 1 at the fight gap, at an hour.</summary>
    public static float Closeness(float hour, float secondsPerHour)
    {
        float t = (hour - StartHour) * secondsPerHour;
        return PhaseAt(hour, secondsPerHour) switch
        {
            ScufflePhase.Close => Math.Clamp(t / CloseSeconds, 0f, 1f),
            ScufflePhase.Fight => 1f,
            ScufflePhase.Part => 1f - Math.Clamp((t - CloseSeconds - FightSeconds) / PartSeconds, 0f, 1f),
            _ => 0f,
        };
    }

    /// <summary>Returns where a rival stands along the floor: between their own place and the fight gap about the middle, by how close the scuffle has drawn.</summary>
    public static float StandX(float home, float other, float closeness)
    {
        float middle = (home + other) / 2f;
        float side = home >= other ? 1f : -1f;
        return Mathf.Lerp(home, middle + (side * FightGap / 2f), closeness);
    }

    /// <summary>Returns the number of the blow at a moment of the fight; the first rival throws the even ones and the second the odd ones.</summary>
    public static int Blow(float seconds)
        => (int)MathF.Max(0f, seconds / BlowEvery);
}
