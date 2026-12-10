namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of the traps. Traps only ever hurt zombies and wild dogs, never players, the party or friendly animals.</summary>
public static class TrapRules
{
    /// <summary>How many traps one player can have out at a time.</summary>
    public static readonly int MaxPerPlayer = 6;

    /// <summary>How much damage a bear trap does.</summary>
    public static readonly float BearDamage = 25f;

    /// <summary>How many seconds a bear trap holds a zombie.</summary>
    public static readonly float BearRootSeconds = 5f;

    /// <summary>How much damage a spike trap does, once.</summary>
    public static readonly float SpikeDamage = 40f;

    /// <summary>How much damage caltrops do, once.</summary>
    public static readonly float CaltropDamage = 6f;

    /// <summary>How many seconds caltrops hold a zombie.</summary>
    public static readonly float CaltropRootSeconds = 2.5f;

    /// <summary>How much damage a glass trap does, once, and how many seconds it holds a zombie.</summary>
    public static readonly float GlassDamage = 8f;

    public static readonly float GlassRootSeconds = 1.5f;

    /// <summary>The damage, in damage a second, and the seconds of the cut a glass trap leaves.</summary>
    public static readonly float GlassBleedRate = 2.5f;

    public static readonly float GlassBleedSeconds = 6f;

    /// <summary>How much damage the jar of a fire trap does when it breaks, before the flames.</summary>
    public static readonly float FireDamage = 10f;

    /// <summary>How many seconds a wind-up alarm rings.</summary>
    public static readonly float NoiseSeconds = 20f;

    /// <summary>How far an alarm draws zombies from.</summary>
    public static readonly float NoiseRadius = 450f;

    /// <summary>How many seconds pass between the pulls of an alarm.</summary>
    public static readonly float NoisePulse = 2.5f;

    /// <summary>How far a set lantern draws wandering zombies from.</summary>
    public static readonly float LanternRadius = 200f;

    /// <summary>How many seconds pass between the pulls of a set lantern.</summary>
    public static readonly float LanternPulse = 3f;

    /// <summary>How many seconds a tripwire takes to be ready again after it goes off.</summary>
    public static readonly float TripwireRearm = 8f;

    /// <summary>How close the owner must be to pick a trap up.</summary>
    public static readonly float PickupReach = 26f;

    /// <summary>How far along the ground a zombie must be from a trap to set it off.</summary>
    public static readonly float TriggerX = 14f;

    /// <summary>How far across the ground a zombie must be from a trap to set it off.</summary>
    public static readonly float TriggerY = 10f;

    /// <summary>Returns the item that places a kind of trap.</summary>
    public static string ItemOf(TrapKind kind)
        => kind switch
        {
            TrapKind.Bear => "beartrap",
            TrapKind.Spike => "spiketrap",
            TrapKind.Noise => "noisetrap",
            TrapKind.Caltrops => "caltrops",
            TrapKind.Bedroll => "bedroll",
            TrapKind.Glass => "glasstrap",
            TrapKind.Fire => "firetrap",
            TrapKind.Lantern => "oillantern",
            _ => "tripwire",
        };

    /// <summary>Returns the kind of trap an item places, or null when it is not a trap.</summary>
    public static TrapKind? KindOf(string itemId)
        => itemId switch
        {
            "beartrap" => TrapKind.Bear,
            "spiketrap" => TrapKind.Spike,
            "noisetrap" => TrapKind.Noise,
            "tripwire" => TrapKind.Tripwire,
            "caltrops" => TrapKind.Caltrops,
            "bedroll" => TrapKind.Bedroll,
            "glasstrap" => TrapKind.Glass,
            "firetrap" => TrapKind.Fire,
            "oillantern" => TrapKind.Lantern,
            _ => null,
        };

    /// <summary>Returns whether a player with a number of traps out can set another.</summary>
    public static bool CanPlace(int active, bool shed = false, int extra = 0)
        => active < ProjectGoods.TrapLimit(shed) + extra;

    /// <summary>Returns whether traps can be set in a kind of zone: the street and the rooms.</summary>
    public static bool CanPlaceIn(ZoneKind zone)
        => zone is ZoneKind.Street or ZoneKind.Room;

    /// <summary>Returns the damage, hold and fate of a trap that goes off on a zombie.</summary>
    public static TrapEffect EffectOf(TrapKind kind)
        => kind switch
        {
            TrapKind.Bear => new TrapEffect(BearDamage, BearRootSeconds, true),
            TrapKind.Spike => new TrapEffect(SpikeDamage, 0f, true),
            TrapKind.Caltrops => new TrapEffect(CaltropDamage, CaltropRootSeconds, true),
            TrapKind.Glass => new TrapEffect(GlassDamage, GlassRootSeconds, true),
            TrapKind.Fire => new TrapEffect(FireDamage, 0f, true),
            _ => new TrapEffect(0f, 0f, false),
        };

    /// <summary>Returns whether a kind of trap goes off when a zombie walks over it. An alarm rings from the moment it is set.</summary>
    public static bool SteppedOn(TrapKind kind)
        => kind is not (TrapKind.Noise or TrapKind.Bedroll or TrapKind.Lantern);

    /// <summary>Returns whether a foot at a point is on a trap that goes off when walked over.</summary>
    public static bool UnderFoot(TrapKind kind, Vector2 trap, Vector2 foot)
        => SteppedOn(kind) && Math.Abs(foot.X - trap.X) <= TriggerX && Math.Abs(foot.Y - trap.Y) <= TriggerY;

    /// <summary>Returns whether a zombie standing at a point sets off a trap lying at another.</summary>
    public static bool Triggers(TrapKind kind, Vector2 trap, Vector2 zombie, ZombieKind zombieKind, ZombieState state)
        => UnderFoot(kind, trap, zombie)
            && zombieKind != ZombieKind.HiveMother
            && state is not (ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising);
}
