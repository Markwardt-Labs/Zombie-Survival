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
}
