namespace Markwardt.ZombieSurvival;

/// <summary>A place in a street that a contract sends the players to: a survey stop or a wreck to strip.</summary>
public sealed class ContractSpot
{
    public int Zone { get; set; }

    public float X { get; set; }

    public float Y { get; set; }

    /// <summary>Gets or sets whether the spot was visited or stripped.</summary>
    public bool Done { get; set; }

    /// <summary>Gets the point on the ground.</summary>
    [JsonIgnore]
    public Vector2 Point => new(X, Y);

    /// <summary>Returns a copy.</summary>
    public ContractSpot Copy()
        => new() { Zone = Zone, X = X, Y = Y, Done = Done };
}
