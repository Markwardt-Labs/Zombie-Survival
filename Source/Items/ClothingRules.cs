namespace Markwardt.ZombieSurvival;

/// <summary>What one worn piece does besides stopping damage: how warm it is, how it copes with heat and rain and how much noise it makes.</summary>
/// <param name="Warm">The share of a cold snap's lost breath it gives back, from zero to one.</param>
/// <param name="Hot">The share it takes away from breath recovery in a heat wave.</param>
/// <param name="Cool">The share it gives back in a heat wave.</param>
/// <param name="Rain">Whether it keeps the rain off, so a storm does not slow breath.</param>
/// <param name="Noise">The factor on the noise of footsteps.</param>
public readonly record struct ClothingTrait(float Warm = 0f, float Hot = 0f, float Cool = 0f, bool Rain = false, float Noise = 1f);

/// <summary>The pure rules of dressing for the weather: wet, cold and hot. Heavy armor protects but is loud and hot, light cloth is quiet and warm or cool but protects little. Worn pieces and a few bag items feed one factor on how fast breath comes back, on top of what the weather itself does.</summary>
public static class ClothingRules
{
    /// <summary>The factor on breath recovery for being out in the rain with nothing to keep it off.</summary>
    public static readonly float WetFactor = 0.92f;

    /// <summary>The most warmth the worn pieces add up to.</summary>
    public static readonly float MaxWarm = 0.6f;

    /// <summary>The most heat the worn pieces add up to, as a share of breath recovery.</summary>
    public static readonly float MaxHot = 0.3f;

    /// <summary>Gets the traits of every worn piece that has any.</summary>
    public static IReadOnlyDictionary<string, ClothingTrait> All { get; } = new Dictionary<string, ClothingTrait>
    {
        ["woolcap"] = new(Warm: 0.25f, Noise: 0.97f),
        ["sunhat"] = new(Cool: 0.3f),
        ["leatherhood"] = new(Warm: 0.15f, Hot: 0.04f, Noise: 0.97f),
        ["sallet"] = new(Hot: 0.1f, Noise: 1.15f),
        ["oilskin"] = new(Warm: 0.1f, Hot: 0.04f, Rain: true, Noise: 0.97f),
        ["woolcoat"] = new(Warm: 0.5f, Hot: 0.1f),
        ["huntingcloak"] = new(Warm: 0.15f, Noise: 0.85f),
        ["concealvest"] = new(Hot: 0.06f),
        ["brigandine"] = new(Hot: 0.15f, Noise: 1.25f),
        ["tireplate"] = new(Hot: 0.18f, Noise: 1.2f),
        ["ringvest"] = new(Hot: 0.12f, Noise: 1.2f),
        ["flakvest"] = new(Hot: 0.08f, Noise: 1.1f),
        ["riotgear"] = new(Hot: 0.12f, Noise: 1.15f),
        ["steelplate"] = new(Hot: 0.14f, Noise: 1.2f),
        ["platecarrier"] = new(Hot: 0.1f, Noise: 1.1f),
        ["scrapcuirass"] = new(Hot: 0.14f, Noise: 1.25f),
        ["riothelmet"] = new(Hot: 0.06f, Noise: 1.08f),
        ["armyhelmet"] = new(Hot: 0.05f, Noise: 1.05f),
        ["quiltedcoat"] = new(Warm: 0.35f, Hot: 0.08f),
        ["leatherjacket"] = new(Warm: 0.15f),
        ["hazmat"] = new(Hot: 0.2f, Rain: true, Noise: 1.1f),
        ["hardhat"] = new(Noise: 1.03f),
        ["motohelmet"] = new(Hot: 0.05f, Noise: 1.05f),
        ["bandana"] = new(Cool: 0.1f, Noise: 0.97f),
        ["balaclava"] = new(Warm: 0.2f, Noise: 0.97f),
        ["bomberjacket"] = new(Warm: 0.3f, Hot: 0.06f),
        ["lifevest"] = new(Hot: 0.05f, Rain: true),
        ["paddedvest"] = new(Hot: 0.12f, Noise: 1.1f),
    };

    /// <summary>Returns the trait of a worn piece, or the plain one.</summary>
    public static ClothingTrait Of(string? id)
        => id != null && All.TryGetValue(id, out ClothingTrait trait) ? trait : new ClothingTrait(Noise: 1f);

    /// <summary>Returns the factor on the noise of footsteps for the worn pieces: heavy plate rings, a cloak or a cap hushes. Never below 0.8 or above 1.5.</summary>
    public static float NoiseFactor(IEnumerable<ItemStack?> worn)
        => Math.Clamp(worn.Where(s => s != null).Aggregate(1f, (factor, piece) => factor * Of(piece!.Id).Noise), 0.8f, 1.5f);

    /// <summary>Returns whether dress helps against a weather: warm clothes in a cold snap, cool ones in a heat wave or rain gear in a storm.</summary>
    public static bool Suits(WorldEventKind weather, IEnumerable<ItemStack?> worn, Func<string, int> have)
        => weather switch
        {
            WorldEventKind.ColdSnap or WorldEventKind.Heatwave => WeatherFactor(weather, worn, have) > 1f,
            WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail => WeatherFactor(weather, worn, have) >= 1f,
            _ => false,
        };

    /// <summary>Returns the factor on breath recovery that dress adds to a weather's own effect: warm pieces give back part of a cold snap, hot ones and cool ones tilt a heat wave, and rain gear (worn, or a poncho in the bag) keeps a storm from slowing breath. It is one for any weather that has nothing to do with clothes.</summary>
    public static float WeatherFactor(WorldEventKind weather, IEnumerable<ItemStack?> worn, Func<string, int> have)
    {
        List<ClothingTrait> traits = worn.Where(s => s != null).Select(s => Of(s!.Id)).ToList();
        switch (weather)
        {
            case WorldEventKind.ColdSnap:
                return 1f + Math.Min(MaxWarm, traits.Sum(t => t.Warm));
            case WorldEventKind.Heatwave:
                return Math.Clamp(1f - Math.Min(MaxHot, traits.Sum(t => t.Hot)) + Math.Min(0.3f, traits.Sum(t => t.Cool)), 0.7f, 1.3f);
            case WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail:
                return traits.Any(t => t.Rain) || have("poncho") > 0 || have("umbrella") > 0 ? 1f : WetFactor;
            default:
                return 1f;
        }
    }
}
