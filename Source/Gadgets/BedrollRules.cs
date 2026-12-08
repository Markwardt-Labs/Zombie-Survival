namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the rolled out bedroll: where it can be laid, what resting on it gives and what finds it.</summary>
public static class BedrollRules
{
    /// <summary>The respawn value a player has while their bedroll is where they wake after dying.</summary>
    public static readonly int RespawnMarker = -2;

    /// <summary>How near an awake zombie must come to find a bedroll and tear it apart.</summary>
    public static readonly float FindRadius = 60f;

    /// <summary>How near the owner must stand to rest on it or roll it up.</summary>
    public static readonly float Reach = 34f;

    /// <summary>Returns whether a bedroll can be laid in a kind of zone: the street and the rooms.</summary>
    public static bool CanLayIn(ZoneKind zone)
        => zone is ZoneKind.Street or ZoneKind.Room;

    /// <summary>Returns whether a bedroll can be laid or rested on: nothing awake within the rest distance.</summary>
    public static bool Quiet(float nearestAwake)
        => nearestAwake > FieldRules.RestDistance;

    /// <summary>Returns whether a zombie finds a bedroll lying at a point.</summary>
    public static bool Finds(Vector2 bedroll, Vector2 zombie, ZombieState state)
        => state is not (ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising) && bedroll.DistanceTo(zombie) <= FindRadius;

    /// <summary>Returns whether a player at a point is close enough to use their bedroll.</summary>
    public static bool InReach(Vector2 bedroll, Vector2 player)
        => Math.Abs(bedroll.X - player.X) <= Reach && Math.Abs(bedroll.Y - player.Y) <= 22f;

    /// <summary>Returns the save of a bedroll, or null when the player has none out.</summary>
    public static BedrollSave? ToSave(TrapState? bedroll)
        => bedroll == null ? null : new BedrollSave { Zone = bedroll.Zone, X = bedroll.Position.X, Y = bedroll.Position.Y };
}

/// <summary>Where a player's bedroll lies, as it is kept in their save.</summary>
public sealed record BedrollSave
{
    /// <summary>Gets the zone of the bedroll.</summary>
    public int Zone { get; init; }

    /// <summary>Gets the x of the bedroll.</summary>
    public float X { get; init; }

    /// <summary>Gets the y of the bedroll.</summary>
    public float Y { get; init; }
}
