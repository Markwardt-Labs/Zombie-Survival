namespace Markwardt.ZombieSurvival;

/// <summary>What a weather leaves lying on the streets.</summary>
public enum WeatherMark
{
    /// <summary>Sand banked by a dust storm.</summary>
    Dust,

    /// <summary>Leaves and torn paper stripped by a windstorm.</summary>
    Leaves,

    /// <summary>Pellets of ice left by hail.</summary>
    Hail,

    /// <summary>Flakes of ash settling out of a smoke pall.</summary>
    Ash,
}

/// <summary>How the marks of weather gather while it lasts and go afterwards.</summary>
public static class WeatherMarkRules
{
    /// <summary>The number of kinds of mark.</summary>
    public static readonly int Count = Enum.GetValues<WeatherMark>().Length;

    /// <summary>Returns the level a mark gathers to under a weather, from zero to one.</summary>
    public static float Target(WeatherMark mark, WorldEventKind kind)
        => (mark, kind) switch
        {
            (WeatherMark.Dust, WorldEventKind.DustStorm) => 1f,
            (WeatherMark.Leaves, WorldEventKind.Windstorm) => 1f,
            (WeatherMark.Leaves, WorldEventKind.Thunderstorm) => 0.35f,
            (WeatherMark.Hail, WorldEventKind.Hail) => 1f,
            (WeatherMark.Ash, WorldEventKind.SmokePall) => 1f,
            _ => 0f,
        };

    /// <summary>Returns the level after a step. A mark gathers over some twenty seconds; ice melts in under a minute, while sand, leaves and ash lie for a few.</summary>
    public static float Ease(WeatherMark mark, float current, float target, float seconds)
        => target > current ? Math.Min(target, current + (seconds * 0.05f)) : Math.Max(target, current - (seconds * (mark == WeatherMark.Hail ? 0.02f : 0.005f)));
}
