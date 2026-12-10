namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of thing a world event leaves in a street.</summary>
public enum EventSiteKind : byte
{
    Crate = 0,
    Cargo = 1,
    Wreck = 2,
    Signal = 3,
}

/// <summary>Something a world event left in a street: a supply crate, locked convoy cargo, a wreck or a flare marking a distress call.</summary>
public sealed class EventSite
{
    /// <summary>Gets how long a site stays, in seconds.</summary>
    public static readonly float Lifetime = 900f;

    /// <summary>The seed from which a crate is an airdrop: the number past it is the kind of supply.</summary>
    public static readonly int AirdropSeed = 1000;

    /// <summary>The seed from which a crate is a bag dropped by refugees.</summary>
    public static readonly int BagSeed = 2000;

    public required int Id { get; init; }

    public required EventSiteKind Kind { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    public required string Prop { get; init; }

    public required int Seed { get; init; }

    /// <summary>Gets or sets whether the crate was opened.</summary>
    public bool Opened { get; set; }

    /// <summary>Gets or sets the seconds since the site appeared.</summary>
    public float Age { get; set; }

    /// <summary>Gets or sets the node that draws the site.</summary>
    public Node2D? View { get; set; }

    /// <summary>Gets whether a player can open this site.</summary>
    public bool CanOpen => Kind is EventSiteKind.Crate or EventSiteKind.Cargo && !Opened && !Falling;

    /// <summary>Gets whether the crate of the site is still on its way down from a plane.</summary>
    public bool Falling => SignalRules.Falls(Kind, Seed) && Age < SignalRules.LandSeconds;
}
