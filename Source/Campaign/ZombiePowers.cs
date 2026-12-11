namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of zombie powers and the numbers each one changes.</summary>
public static class ZombiePowers
{
    /// <summary>The health multiplier of Thick Skin.</summary>
    public static readonly float HealthBonus = 1.15f;

    /// <summary>The stamina recovery multiplier of Second Wind.</summary>
    public static readonly float StaminaBonus = 1.5f;

    /// <summary>The noise multiplier of Light Feet, for walking and running.</summary>
    public static readonly float NoiseFactor = 0.7f;

    /// <summary>The melee damage multiplier of Strong Arms.</summary>
    public static readonly float DamageBonus = 1.1f;

    /// <summary>The multiplier on how far away zombies notice a player with Keen Eyes: they must be 25 percent closer.</summary>
    public static readonly float DetectFactor = 0.75f;

    /// <summary>The multiplier on search time of Quick Hands.</summary>
    public static readonly float SearchFactor = 0.7f;

    /// <summary>The healing multiplier of Iron Stomach.</summary>
    public static readonly float HealBonus = 1.2f;

    /// <summary>The extra melee reach of Predator Instinct, in pixels.</summary>
    public static readonly float ReachBonus = 8f;

    public static IReadOnlyList<ZombiePowerDef> All { get; } =
    [
        new() { Power = ZombiePower.ThickSkin, Name = "Thick Skin", Description = "Maximum health up by 15 percent.", Seconds = 120f, Cost = new() { ["meal"] = 1, ["medkit"] = 1, ["chemicals"] = 2 } },
        new() { Power = ZombiePower.SecondWind, Name = "Second Wind", Description = "Stamina comes back 50 percent faster.", Seconds = 100f, Cost = new() { ["adrenaline"] = 2, ["purified"] = 2, ["bar"] = 3 } },
        new() { Power = ZombiePower.LightFeet, Name = "Light Feet", Description = "Walking and running are 30 percent quieter.", Seconds = 90f, Cost = new() { ["cloth"] = 6, ["rope"] = 2, ["glue"] = 2 } },
        new() { Power = ZombiePower.StrongArms, Name = "Strong Arms", Description = "Melee damage up by 10 percent.", Seconds = 110f, Cost = new() { ["meal"] = 2, ["painkillers"] = 2, ["gears"] = 1 } },
        new() { Power = ZombiePower.KeenEyes, Name = "Keen Eyes", Description = "Zombies must be 25 percent closer to notice you.", Seconds = 100f, Cost = new() { ["electronics"] = 3, ["battery"] = 2, ["bottle"] = 1 } },
        new() { Power = ZombiePower.QuickHands, Name = "Quick Hands", Description = "Searching takes 30 percent less time.", Seconds = 90f, Cost = new() { ["tape"] = 3, ["wire"] = 4, ["springs"] = 2 } },
        new() { Power = ZombiePower.IronStomach, Name = "Iron Stomach", Description = "Food and medicine heal 20 percent more.", Seconds = 110f, Cost = new() { ["soup"] = 3, ["tea"] = 3, ["antiseptic"] = 2, ["chemicals"] = 1 } },
        new() { Power = ZombiePower.PredatorInstinct, Name = "Predator Instinct", Description = $"Melee reach up by {InventoryModel.Meters(ReachBonus)}.", Seconds = 150f, Cost = new() { ["medkit"] = 2, ["adrenaline"] = 1, ["chemicals"] = 2 } },
    ];

    /// <summary>Returns the definition of a power.</summary>
    public static ZombiePowerDef Of(ZombiePower power)
        => All.First(d => d.Power == power);

    /// <summary>Returns the factor on maximum health.</summary>
    public static float Health(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.ThickSkin) ? HealthBonus : 1f;

    /// <summary>Returns the factor on stamina recovery.</summary>
    public static float Stamina(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.SecondWind) ? StaminaBonus : 1f;

    /// <summary>Returns the factor on the noise of walking and running.</summary>
    public static float Noise(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.LightFeet) ? NoiseFactor : 1f;

    /// <summary>Returns the factor on melee damage.</summary>
    public static float Damage(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.StrongArms) ? DamageBonus : 1f;

    /// <summary>Returns the factor on the distance at which zombies notice a player.</summary>
    public static float Detect(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.KeenEyes) ? DetectFactor : 1f;

    /// <summary>Returns the factor on the time a search takes.</summary>
    public static float Search(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.QuickHands) ? SearchFactor : 1f;

    /// <summary>Returns the factor on what food and medicine heal.</summary>
    public static float Heal(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.IronStomach) ? HealBonus : 1f;

    /// <summary>Returns the extra melee reach in pixels.</summary>
    public static float Reach(IReadOnlySet<ZombiePower> owned)
        => owned.Contains(ZombiePower.PredatorInstinct) ? ReachBonus : 0f;
}
