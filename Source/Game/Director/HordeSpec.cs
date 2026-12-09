namespace Markwardt.ZombieSurvival;

/// <summary>The character of a horde: what it is made of.</summary>
public enum HordeKind : byte
{
    /// <summary>The usual mix of the district.</summary>
    Mixed,

    /// <summary>Slow kinds only: a crowd that walks.</summary>
    Shamblers,

    /// <summary>Fast kinds only: a short, fast rush.</summary>
    Stampede,

    /// <summary>Tough kinds with the most health: brutes and armored dead.</summary>
    Heavy,

    /// <summary>Small, quick, fragile kinds in numbers: swarmers, crawlers and their like.</summary>
    Pack,
}

/// <summary>Where the zombies of a horde come from along the street.</summary>
public enum HordeArrival : byte
{
    /// <summary>All from the left of the player.</summary>
    Left,

    /// <summary>All from the right of the player.</summary>
    Right,

    /// <summary>Half from each side.</summary>
    Both,

    /// <summary>From the two ends of the street, out of an alley or gate end, however far away they are.</summary>
    Ends,

    /// <summary>Each from a random side.</summary>
    Scattered,
}

/// <summary>How tightly the zombies of a horde come together.</summary>
public enum HordeCohesion : byte
{
    /// <summary>A tight cluster.</summary>
    Tight,

    /// <summary>A body a few hundred pixels wide.</summary>
    Normal,

    /// <summary>A long thin stream.</summary>
    Stream,
}

/// <summary>Everything that was rolled for one horde when it was called: the kinds of its zombies, how many are active and how far they hunt, where they come from and when.</summary>
public sealed record HordeSpec
{
    /// <summary>The count from which a horde is large, which is announced by a low rumble as well as the roar.</summary>
    public static readonly int LargeCount = 30;

    /// <summary>The smallest share of a horde that is active.</summary>
    public static readonly float MinActiveShare = 0.25f;

    /// <summary>The largest share of a horde that is active.</summary>
    public static readonly float MaxActiveShare = 0.75f;

    /// <summary>Gets the number of the horde in this world, from zero.</summary>
    public required int Index { get; init; }

    /// <summary>Gets the tier the horde was rolled for.</summary>
    public required int Tier { get; init; }

    /// <summary>Gets the campaign group the horde was rolled for.</summary>
    public required int Group { get; init; }

    /// <summary>Gets what the horde is made of.</summary>
    public required HordeKind Kind { get; init; }

    /// <summary>Gets the kind of each zombie, in the order they are sent; the first is the leader when there is one.</summary>
    public required IReadOnlyList<ZombieKind> Kinds { get; init; }

    /// <summary>Gets how many of the zombies are active: they hunt players, up to the reach of the aggression. The rest roam the street as ordinary zombies.</summary>
    public required int Active { get; init; }

    /// <summary>Gets how far the active zombies hunt.</summary>
    public required HordeAggression Aggression { get; init; }

    /// <summary>Gets where the zombies come from.</summary>
    public required HordeArrival Arrival { get; init; }

    /// <summary>Gets how tightly they come together.</summary>
    public required HordeCohesion Cohesion { get; init; }

    /// <summary>Gets how many waves they come in, from one to four.</summary>
    public required int Waves { get; init; }

    /// <summary>Gets the seconds between waves.</summary>
    public required float WaveGap { get; init; }

    /// <summary>Gets whether the horde first goes to the loudest noise of the players before it hunts.</summary>
    public required bool Lure { get; init; }

    /// <summary>Gets the seconds the lured horde walks to the noise before its active zombies begin to hunt.</summary>
    public required float LureSeconds { get; init; }

    /// <summary>Gets whether the first zombie is a leader: when it dies the horde breaks up and its active zombies stop hunting.</summary>
    public required bool HasLeader { get; init; }

    /// <summary>Gets the seconds the horde phase lasts at most.</summary>
    public required float Duration { get; init; }

    /// <summary>Gets whether the horde is called at night.</summary>
    public bool Night { get; init; }

    /// <summary>Gets whether the horde comes in a storm.</summary>
    public bool Storm { get; init; }

    /// <summary>Gets the number of zombies.</summary>
    public int Count => Kinds.Count;

    /// <summary>Gets the share of the horde that is active.</summary>
    public float ActiveShare => Count == 0 ? 0f : Active / (float)Count;

    /// <summary>Gets whether the horde is large.</summary>
    public bool Large => Count >= LargeCount;

    /// <summary>Gets the leader kind, or null when there is none.</summary>
    public ZombieKind? Leader => HasLeader && Kinds.Count > 0 ? Kinds[0] : null;

    /// <summary>Returns the sounds of the warning before the horde, which is all the players get of it: the roar of the dead, by the kind a rising howl, a deep groan or a pack's moan, and a low rumble from far off when it is large.</summary>
    public IReadOnlyList<string> WarningSounds()
        => WarningSounds(Kind, Large);

    /// <summary>Returns the sounds of the warning for a character of horde and whether it is large; see <see cref="WarningSounds()"/>.</summary>
    public static IReadOnlyList<string> WarningSounds(HordeKind kind, bool large)
    {
        string main = kind switch
        {
            HordeKind.Stampede => "howlswell",
            HordeKind.Heavy => "rumble",
            HordeKind.Pack => "packmoan",
            _ => "roar",
        };
        return large && main != "rumble" ? [main, "rumble"] : [main];
    }

    /// <summary>Returns a short line for logs and automated runs.</summary>
    public string Describe()
        => $"#{Index} tier {Tier} {Kind} count {Count} active {Active} ({ActiveShare:P0}) aggression {Aggression} from {Arrival}/{Cohesion} waves {Waves} lure {Lure} leader {Leader?.ToString() ?? "none"} {Duration:0}s";
}
