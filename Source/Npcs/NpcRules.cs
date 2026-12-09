namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of the people zombies hunt: how strong each is, when they fight and when they run, and what becomes of them.</summary>
public static class NpcRules
{
    /// <summary>How many times their own strength the zombies around may add up to before a person runs instead of fighting.</summary>
    public static readonly float FleeFactor = 1.3f;

    /// <summary>The scale from health, armor and weapon to combat power, chosen so that a waiting survivor (150 health, 40 percent less damage) is worth 2.3 and so runs from more than 3.0.</summary>
    public static readonly float PowerScale = 0.446f;

    /// <summary>The combat power of a player, whatever they hold, and how far a friend may stand to add theirs.</summary>
    public static readonly float PlayerPower = 2.3f;

    public static readonly float AllyRadius = 220f;

    /// <summary>The distance within which a zombie counts in full and the distance beyond which it counts for the least.</summary>
    public static readonly float ThreatNear = 120f;

    public static readonly float ThreatFar = SurvivorDefenseRules.ThreatRadius;

    /// <summary>The share a zombie at the edge of the threat radius still counts for.</summary>
    public static readonly float ThreatEdge = 0.4f;

    /// <summary>The least seconds a person keeps running once they started, so they do not turn back and forth at the edge of what they can take.</summary>
    public static readonly float FleeHoldSeconds = 2.5f;

    /// <summary>The seconds the body of a dead person lies before it is gone.</summary>
    public static readonly float BodySeconds = 20f;

    /// <summary>Returns what a person is worth in a fight from their health, the share of damage that gets through, the damage of a hit and the seconds between hits.</summary>
    public static float PowerOf(float maxHealth, float damageTaken, float averageDamage, float cooldown)
        => PowerScale * ((maxHealth / Math.Max(0.1f, damageTaken) / 60f) + (averageDamage / Math.Max(0.1f, cooldown) / 8f));

    /// <summary>Returns the threat a person can stand against: their own power and that of friends close by, times <see cref="FleeFactor"/>.</summary>
    public static float Limit(float own, float allies)
        => (own + allies) * FleeFactor;

    /// <summary>Returns how much of its threat a zombie at a distance counts for.</summary>
    public static float ThreatWeight(float distance)
        => distance <= ThreatNear ? 1f : distance >= ThreatFar ? ThreatEdge : 1f + ((ThreatEdge - 1f) * ((distance - ThreatNear) / (ThreatFar - ThreatNear)));

    /// <summary>Returns how much of their power a friend at a distance adds: all of it up close, none at <see cref="AllyRadius"/>.</summary>
    public static float AllyWeight(float distance)
        => distance >= AllyRadius ? 0f : distance <= AllyRadius / 2f ? 1f : (AllyRadius - distance) / (AllyRadius / 2f);

    /// <summary>Returns what a person does: fight when the threat is within <see cref="Limit"/> of their power and friends, run when it is above, keep running until it falls below 70 percent of the limit, and fight when there is nowhere to run.</summary>
    public static SurvivorStance Decide(float threat, float power, float allies, bool fleeing, bool cornered)
        => SurvivorDefenseRules.Decide(threat, Limit(power, allies), fleeing, cornered);

    /// <summary>Returns how a person of a kind fights. A recruit fights as their trade does; a civilian is tougher than a party member but swings weaker than a survivor with a weapon.</summary>
    public static NpcProfile ProfileOf(NpcKind kind, SurvivorTrade? trade = null)
        => kind switch
        {
            NpcKind.Crew when trade == SurvivorTrade.Soldier => new NpcProfile(150f, SurvivorDefenseRules.DamageTaken, 8f, 14f, 1f, PartyRules.WeaponFor(SurvivorTrade.Soldier)),
            NpcKind.Crew => new NpcProfile(150f, SurvivorDefenseRules.DamageTaken, SurvivorDefenseRules.DamageMin, SurvivorDefenseRules.DamageMax, SurvivorDefenseRules.AttackCooldown, PartyRules.WeaponFor(trade ?? SurvivorTrade.Cook)),
            NpcKind.Trader => new NpcProfile(110f, 0.7f, 5f, 9f, 1.2f, WeaponStyle.None),
            _ => new NpcProfile(100f, 0.7f, 4f, 8f, 1.2f, WeaponStyle.None),
        };

    /// <summary>Returns the health regained in a tick after some calm seconds.</summary>
    public static float Regen(float calmSeconds, float dt)
        => SurvivorDefenseRules.Regen(calmSeconds, dt);

    /// <summary>Returns how far a noise of a person carries: swinging is loudest.</summary>
    public static float Noise(bool attacking, bool moving)
        => SurvivorDefenseRules.Noise(attacking, moving);
}
