namespace Markwardt.ZombieSurvival;

/// <summary>One heap of bulky goods on a pallet at a fixed spot of a street.</summary>
public sealed class SalvagePile
{
    public required int Id { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    public required SalvageKind Kind { get; set; }

    /// <summary>Gets or sets the second of play at which a taken pile has gathered again, or zero while it lies there.</summary>
    public double ReturnsAt { get; set; }

    /// <summary>Gets how often the pile has been taken, which decides what comes next.</summary>
    public int Taken { get; set; }

    /// <summary>Gets whether goods lie there to be taken; a bare pallet otherwise.</summary>
    public bool Present => ReturnsAt <= 0.0;

    /// <summary>Returns whether someone standing at a point is at the pile.</summary>
    public bool Reaches(Vector2 point)
        => Math.Abs(point.X - Position.X) <= HaulRules.ReachX && Math.Abs(point.Y - Position.Y) <= HaulRules.ReachY + 4f;
}
