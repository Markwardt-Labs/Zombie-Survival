namespace Markwardt.ZombieSurvival;

/// <summary>Something a finished errand left standing in a street for good: a grave, a notice, a lantern or a mended hand pump.</summary>
public sealed class ErrandWork
{
    /// <summary>Gets or sets the errand that made it.</summary>
    public RequestKind Kind { get; set; }

    /// <summary>Gets or sets the street it stands in.</summary>
    public int Zone { get; set; }

    /// <summary>Gets or sets its foot across the street.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets its foot into the street.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets who it is about.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets whether a pump has been drawn and not yet filled again.</summary>
    public bool Dry { get; set; }

    /// <summary>Gets or sets the play time at which a drawn pump gives water again.</summary>
    public double ReadyAt { get; set; }

    /// <summary>Gets the point on the ground.</summary>
    [JsonIgnore]
    public Vector2 Point => new(X, Y);

    /// <summary>Returns a copy.</summary>
    public ErrandWork Copy()
        => new() { Kind = Kind, Zone = Zone, X = X, Y = Y, Subject = Subject, Dry = Dry, ReadyAt = ReadyAt };
}
