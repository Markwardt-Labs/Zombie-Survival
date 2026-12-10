namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of the short conditions: bleeding, mending, rested breath, warmth, steady nerves and clotting. They belong to the machine of the player and are not saved.</summary>
public static class VitalRules
{
    /// <summary>The hit points a second of an ordinary bleed.</summary>
    public static readonly float BleedRate = 1.4f;

    /// <summary>The seconds of an ordinary bleed.</summary>
    public static readonly float BleedSeconds = 7f;

    /// <summary>The factor on breath recovery while rested.</summary>
    public static readonly float RestedStamina = 1.4f;

    /// <summary>The factor on breath recovery while jittery.</summary>
    public static readonly float JitteryStamina = 1.25f;

    /// <summary>The factor on breath recovery while drowsy.</summary>
    public static readonly float DrowsyStamina = 0.7f;

    /// <summary>The share of damage numbed pain takes away.</summary>
    public static readonly float NumbShare = 0.15f;

    /// <summary>The share of damage steady nerves take away.</summary>
    public static readonly float SteadyShare = 0.12f;

    /// <summary>The factor a warm drink gives back of a cold snap's stamina penalty, as the winter coat does.</summary>
    public static readonly float WarmRelief = 1.5f;

    /// <summary>Returns the combined factor of gear and warmth on a weather's stamina penalty: a warm drink adds to the winter coat in a cold snap, but together they never give back more than the whole penalty (twice the halved recovery).</summary>
    public static float Relief(WorldEventKind weather, float gear, float warm, float dress = 1f)
        => weather == WorldEventKind.ColdSnap ? Math.Min(gear * warm * dress, 2f) : Math.Min(gear * dress, Math.Max(gear, 1f / WorldEventPlan.StaminaMultiplier(weather)));

    /// <summary>Returns whether an item stops a bleed.</summary>
    public static bool StopsBleeding(string item)
        => item is "pressuredressing" or "tourniquet" or "clottingpowder" or "iodine" or "medkit" or "sutures" or "gauze" or "bandage" or "yarrowpoultice" or "resinbalm" or "aloegel" or "ointment" or "herbalsalve";

    /// <summary>Returns the conditions an item starts when it is eaten, drunk or used.</summary>
    public static IReadOnlyList<VitalEffect> Of(string item)
        => item switch
        {
            "clottingpowder" => [new(VitalKind.Clotted, 90f)],
            "willowtea" => [new(VitalKind.Mending, 20f, 1.2f)],
            "salttabs" => [new(VitalKind.Rested, 120f)],
            "glucose" => [new(VitalKind.Rested, 60f)],
            "hotcocoa" => [new(VitalKind.Warm, 180f)],
            "chickensoup" => [new(VitalKind.Steady, 90f)],
            "moonshine" => [new(VitalKind.Steady, 120f)],
            "sutures" => [new(VitalKind.Mending, 12f, 0.8f)],
            "herbalsalve" => [new(VitalKind.Mending, 10f, 0.6f)],
            _ => ItemCatalogSixth.Vitals(item) is { Count: > 0 } sixth ? sixth : ItemCatalogSeventh.Vitals(item) is { Count: > 0 } seventh ? seventh : ItemCatalogNinth.Vitals(item) is { Count: > 0 } ninth ? ninth : ItemCatalogTenth.Vitals(item),
        };

    /// <summary>Returns the odds that a hit of a kind of zombie leaves a bleeding wound: the claws and blades bleed, a brute's fist does not.</summary>
    public static float BleedChance(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Ripper => 0.8f,
            ZombieKind.Stalker => 0.25f,
            ZombieKind.Prowler => 0.3f,
            ZombieKind.Lurker => 0.15f,
            ZombieKind.Mauler => 0.1f,
            ZombieKind.Swarmer => 0.2f,
            ZombieKind.Runner => 0.12f,
            ZombieKind.Crawler => 0.1f,
            ZombieKind.Burned => 0.08f,
            ZombieKind.Swimmer => 0.08f,
            _ => 0f,
        };

    /// <summary>Returns the seconds a bleed lasts for a medicine level: a trained hand wraps a wound sooner, 4 percent a level.</summary>
    public static float BleedFor(float seconds, int medicine)
        => seconds * (1f - (0.04f * Math.Clamp(medicine, 0, 10)));

    /// <summary>Returns the factor on damage taken with a steady mind.</summary>
    public static float DamageFactor(bool steady)
        => steady ? 1f - SteadyShare : 1f;

    /// <summary>Returns the status word of a condition for the line in the corner: only a bleed shows, since it is the one you can see; the rest have nothing to show.</summary>
    public static string Word(VitalKind kind)
        => kind == VitalKind.Bleeding ? "Bleeding" : string.Empty;
}
