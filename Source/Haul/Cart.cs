namespace Markwardt.ZombieSurvival;

/// <summary>One handcart standing or rolling in the city.</summary>
public sealed class Cart
{
    public required int Id { get; init; }

    public int Zone { get; set; }

    public Vector2 Position { get; set; }

    public bool FacingRight { get; set; } = true;

    /// <summary>Gets the loads on the bed, the last one on top.</summary>
    public List<SalvageKind> Loads { get; } = [];

    /// <summary>Gets or sets the peer who holds the handles, or zero. It is told to the other machines and never saved.</summary>
    public int Pusher { get; set; }

    /// <summary>Gets whether another load fits.</summary>
    public bool Room => Loads.Count < HaulRules.Capacity;

    /// <summary>Returns whether someone standing at a point can take hold of it.</summary>
    public bool Reaches(Vector2 point)
        => Math.Abs(point.X - Position.X) <= HaulRules.ReachX && Math.Abs(point.Y - Position.Y) <= HaulRules.ReachY;
}
