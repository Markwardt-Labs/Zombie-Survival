namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what weather does to fire, noise and a drink. They stay light: rain puts fires down and muffles sound, a hot spell makes water worth more and a cold snap makes hot food worth more.</summary>
public static class WeatherRules
{
    /// <summary>Returns the factor on how long a fire burns in a weather: rain puts fires down faster.</summary>
    public static float FireFactor(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => 0.6f,
            WorldEventKind.Thunderstorm => 0.5f,
            WorldEventKind.Fog => 0.9f,
            WorldEventKind.Hail => 0.75f,
            WorldEventKind.Windstorm => 0.8f,
            WorldEventKind.DustStorm => 0.85f,
            _ => 1f,
        };

    /// <summary>Returns the factor on how far a loud noise carries in a weather: rain and fog muffle it.</summary>
    public static float NoiseFactor(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Storm => 0.85f,
            WorldEventKind.Thunderstorm => 0.75f,
            WorldEventKind.Fog => 0.9f,
            WorldEventKind.Hail => 0.8f,
            WorldEventKind.SmokePall => 0.95f,
            WorldEventKind.Windstorm => 0.7f,
            WorldEventKind.DustStorm => 0.8f,
            _ => 1f,
        };

    /// <summary>Returns the factor on the stamina a drink or a meal gives back in a weather: water is worth a third more in a heatwave and hot food a quarter more in a cold snap.</summary>
    public static float StaminaUse(WorldEventKind kind, string item)
        => kind switch
        {
            WorldEventKind.Heatwave when item is "water" or "cleanwater" or "purified" or "treatedwater" or "puritabs" => 1.33f,
            WorldEventKind.ColdSnap when GearRules.IsHot(item) => 1.25f,
            _ => 1f,
        };

    /// <summary>Returns how hard the wind blows in a weather, from zero (calm air) to one (a windstorm); it drives how fast flags, banners, washing lines and hanging signs move.</summary>
    public static float WindStrength(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.Windstorm => 1f,
            WorldEventKind.DustStorm => 0.8f,
            WorldEventKind.Thunderstorm => 0.55f,
            WorldEventKind.Storm => 0.4f,
            WorldEventKind.Hail => 0.25f,
            WorldEventKind.ColdSnap => 0.15f,
            _ => 0f,
        };

    /// <summary>Returns whether a looping prop is moved by the wind: flags, windsocks, bunting, banners, washing lines, hanging signs, lanterns and plants, and the weathervane.</summary>
    public static bool WindMoves(AmbientLoopKind kind)
        => kind is AmbientLoopKind.Flag or AmbientLoopKind.Windsock or AmbientLoopKind.Bunting or AmbientLoopKind.BannerSwing or AmbientLoopKind.Clothesline or AmbientLoopKind.HangingSign or AmbientLoopKind.HangingLantern or AmbientLoopKind.HangingPlant or AmbientLoopKind.Weathervane;

    /// <summary>Returns the speed of the loops the wind moves for a wind strength: normal in calm air, three times as fast in a full windstorm.</summary>
    public static float WindSpeed(float strength)
        => 1f + (2f * Math.Clamp(strength, 0f, 1f));

    /// <summary>Returns how thick fog lies in a district compared with the common value of one: heaviest on the Waterfront where it comes off the water, thick in Old Town's narrow lanes and Industrial smog, thinnest between the towers of Downtown.</summary>
    public static float FogDensity(District district)
        => district switch
        {
            District.Waterfront => 1.55f,
            District.OldTown => 1.25f,
            District.Industrial => 1.15f,
            District.Suburbs => 1.0f,
            District.Medical => 0.95f,
            District.Military => 0.9f,
            District.Midtown => 0.85f,
            District.Downtown => 0.75f,
            _ => 1f,
        };

    /// <summary>Returns how much snow lies on open roofs in a weather, from zero to one: a cold snap dusts every roof white, and it melts away when the weather ends.</summary>
    public static float SnowCover(WorldEventKind kind)
        => kind == WorldEventKind.ColdSnap ? 1f : 0f;

    /// <summary>Returns how a wetness or snow level moves in a step: it rises quickly while the weather lasts and falls slowly afterwards, so puddles and drifts dry and melt over a minute.</summary>
    public static float Ease(float current, float target, float seconds)
        => target > current ? Math.Min(target, current + (seconds * 0.3f)) : Math.Max(target, current - (seconds * 0.03f));

    /// <summary>Returns how full a puddle is at a ground wetness, from zero to one: puddles with a later phase form later, and all shrink again as the ground dries.</summary>
    public static float PuddleFill(float wetness, float phase)
        => Math.Clamp((wetness * 1.4f) - (phase * 0.6f), 0f, 1f);
}
