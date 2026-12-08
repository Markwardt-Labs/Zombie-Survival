namespace Markwardt.ZombieSurvival;

/// <summary>How a survivor tends to spend a day, taken from their personality line. It shapes only the idle parts of the routine and how often they speak; sleeping and guard shifts never change.</summary>
public enum Temperament : byte
{
    /// <summary>No strong lean.</summary>
    Even = 0,

    /// <summary>Up and at work before most of the base.</summary>
    EarlyRiser = 1,

    /// <summary>Sits up talking long after the evening meal.</summary>
    NightOwl = 2,

    /// <summary>Seeks company, speaks often and takes a kind word to heart.</summary>
    Social = 3,

    /// <summary>Keeps to themselves, speaks seldom and rests when there is nothing to do.</summary>
    Loner = 4,
}

/// <summary>The pure rules of the temperaments of the survivors.</summary>
public static class TemperamentRules
{
    /// <summary>Returns the temperament of a personality line: the same line always gives the same one, on every machine.</summary>
    public static Temperament Of(string? personality)
    {
        if (string.IsNullOrEmpty(personality))
        {
            return Temperament.Even;
        }

        uint hash = 2166136261;
        foreach (char c in personality)
        {
            hash = (hash ^ c) * 16777619;
        }

        return (Temperament)(hash % 5);
    }

    /// <summary>Returns the factor on how often the survivor speaks up: the sociable twice as often as the loners.</summary>
    public static float BarkFactor(Temperament temperament)
        => temperament switch
        {
            Temperament.Social => 1.6f,
            Temperament.Loner => 0.5f,
            Temperament.NightOwl => 1.2f,
            _ => 1f,
        };

    /// <summary>Returns how many missed meals a good moment makes up for: a sociable survivor forgives two, the rest one.</summary>
    public static int MoraleRelief(Temperament temperament)
        => temperament == Temperament.Social ? 2 : 1;

    /// <summary>Returns whether an early riser is already at their work before the base has woken fully.</summary>
    public static bool WorksEarly(Temperament temperament, float hour)
        => temperament == Temperament.EarlyRiser && hour < 7f;

    /// <summary>Returns the idle activity of a survivor with no job to do: the sociable talk, the loners rest, a night owl talks into the evening, and the rest follow their number.</summary>
    public static RoutineActivity Idle(Temperament temperament, int id, float hour)
        => temperament switch
        {
            Temperament.Social => RoutineActivity.Chatting,
            Temperament.Loner => RoutineActivity.Resting,
            Temperament.NightOwl when hour >= 18f => RoutineActivity.Chatting,
            _ => id % 3 == 0 ? RoutineActivity.Resting : RoutineActivity.Chatting,
        };
}
