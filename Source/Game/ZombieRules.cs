namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers behind the special abilities of the district zombies: regeneration, the hive, poison and the grinder's shock wave.</summary>
public static class ZombieRules
{
    /// <summary>The seconds without damage after which a revenant starts to heal.</summary>
    public static readonly float RegenDelay = 4f;

    /// <summary>The share of its maximum health a healing revenant regains each second.</summary>
    public static readonly float RegenRate = 0.04f;

    /// <summary>The share of maximum health under which a single blow that gets it there ends its regeneration for good.</summary>
    public static readonly float CripplePoint = 0.15f;

    /// <summary>The most zombies alive at once that one hive mother has birthed.</summary>
    public static readonly int HiveCap = 6;

    /// <summary>The seconds between two births of a hive mother.</summary>
    public static readonly float HiveInterval = 5f;

    /// <summary>The distance within which a player makes a hive mother give birth.</summary>
    public static readonly float HiveRange = 720f;

    /// <summary>The seconds a drowned zombie's poison lasts and the damage it does each second.</summary>
    public static readonly float PoisonSeconds = 4f;

    public static readonly float PoisonPerSecond = 2f;

    /// <summary>The reach, damage and slowing seconds of the shock wave at the death of a grinder.</summary>
    public static readonly float BlastRadius = 130f;

    public static readonly float BlastDamage = 30f;

    public static readonly float BlastSlow = 3f;

    /// <summary>The seconds between two spits of a spitter.</summary>
    public static readonly float SpitInterval = 3.6f;

    /// <summary>The seconds between two howls of a howler that is hunting someone.</summary>
    public static readonly float HowlInterval = 11f;

    /// <summary>How far a howler's cry carries, in pixels.</summary>
    public static readonly float HowlRadius = 780f;

    /// <summary>Returns how far the cry of a kind carries: a screamer's cry, a howler's much further.</summary>
    public static float CryRadius(ZombieKind kind)
        => kind == ZombieKind.Howler ? HowlRadius : ZombieActor.ScreamRadius;

    /// <summary>Returns whether a kind cries out again and again while it hunts.</summary>
    public static bool Howls(ZombieKind kind)
        => kind == ZombieKind.Howler;

    /// <summary>Gets the door damage from which a hit sounds like a sledge instead of a fist.</summary>
    public static readonly float SledgeDamage = 25f;

    /// <summary>The nearest and the furthest distance along the street from which a spitter with a standoff of the given size spits.</summary>
    public static (float Min, float Max) SpitRange(float standoff)
        => (60f, standoff + 110f);

    /// <summary>Returns whether a spitter may spit now: it is ready, the target is neither too close nor too far, roughly in its lane and in clear sight.</summary>
    public static bool MaySpit(float cooldownLeft, float dx, float dy, float standoff, bool clear)
    {
        (float min, float max) = SpitRange(standoff);
        return cooldownLeft <= 0f && clear && dx >= min && dx <= max && dy <= 70f;
    }

    /// <summary>Returns whether a kind never gives up hammering at a door or barricade.</summary>
    public static bool NeverTiresOfDoors(ZombieKind kind)
        => kind == ZombieKind.Sapper;

    /// <summary>Returns what flies off a kind when its armor soaks up a light blow: sparks off steel and plate, dull scraps off one whose own hide is the armor.</summary>
    public static FxKind Soaked(ZombieKind kind)
        => kind is ZombieKind.HiveMother or ZombieKind.Revenant ? FxKind.Hide : FxKind.Spark;

    /// <summary>Returns whether a kind heals itself when left alone.</summary>
    public static bool Regenerates(ZombieKind kind)
        => kind is ZombieKind.Revenant or ZombieKind.Orderly;

    /// <summary>Returns whether a blow ends the healing of a revenant: a heavy hit, or one blow that takes it from above to below the crippling point.</summary>
    public static bool Cripples(float damage, float before, float max)
        => damage >= ZombieStats.HeavyHit || (max > 0f && before / max >= CripplePoint && (before - damage) / max < CripplePoint);

    /// <summary>Returns the health after a tick of healing: nothing until the zombie has gone <see cref="RegenDelay"/> seconds without damage, then a steady share of its maximum.</summary>
    public static float Regenerate(float health, float max, float sinceDamage, float dt)
        => sinceDamage < RegenDelay || health <= 0f ? health : Math.Min(max, health + (max * RegenRate * dt));

    /// <summary>Returns whether a hive mother may birth another zombie.</summary>
    public static bool HiveMayBirth(int alive)
        => alive < HiveCap;

    /// <summary>Returns the kind a hive mother births from a roll: mostly walkers, some crawlers.</summary>
    public static ZombieKind HiveKind(float roll)
        => roll < 0.3f ? ZombieKind.Crawler : ZombieKind.Walker;

    /// <summary>Returns the damage of the shock wave at a distance from the grinder, or zero beyond its reach; it is strongest at the middle.</summary>
    public static float BlastAt(float distance)
        => distance >= BlastRadius ? 0f : BlastDamage * (1f - (0.5f * distance / BlastRadius));
}
