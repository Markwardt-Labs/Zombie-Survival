namespace Markwardt.ZombieSurvival;

/// <summary>What the note about newly learned locations says: the kind of the one location it names (null for several), the caption over the name and the name, or the count of the rest.</summary>
public sealed record LocationNotice(LocationKind? Kind, string Caption, string Name)
{
    /// <summary>The caption of a note about one location.</summary>
    public static readonly string One = "New location";

    /// <summary>The caption of a note that sums up several.</summary>
    public static readonly string Many = "New locations";

    /// <summary>Returns the note the HUD shows: the kind icon of the Locations page (the map for a sum of several), the caption and the name.</summary>
    public HudNote ToNote()
        => new(Kind?.ToString().ToLowerInvariant() ?? "locations", Caption, Name);
}
