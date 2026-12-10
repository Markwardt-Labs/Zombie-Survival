namespace Markwardt.ZombieSurvival;

/// <summary>The saved state of the supply flights: when the plane flies again and a call it has not yet answered.</summary>
public sealed record SignalData
{
    /// <summary>Gets the game second from which the plane flies again.</summary>
    public double ReadyAt { get; init; }

    /// <summary>Gets the seconds until the plane comes over for the last flare, or zero when nobody is waiting.</summary>
    public float Waiting { get; init; }

    public int Zone { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    /// <summary>Gets the kind of supply the crate on its way carries.</summary>
    public int Variant { get; init; }
}
