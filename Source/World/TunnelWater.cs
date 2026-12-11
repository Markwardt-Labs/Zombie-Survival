namespace Markwardt.ZombieSurvival;

/// <summary>Where the floor of a tunnel is water: the channel of a sewer and the open culvert between the two docks of a large sewer. Whatever stands there is shown standing in it, not on it.</summary>
public static class TunnelWater
{
    /// <summary>How far below the wall the channel of a sewer starts.</summary>
    public static readonly float ChannelTop = 36f;

    /// <summary>How wide the channel of a sewer is, from the ledge to the near walkway.</summary>
    public static readonly float ChannelDepth = 44f;

    /// <summary>How far below the wall the water of a large sewer starts.</summary>
    public static readonly float CulvertTop = 24f;

    /// <summary>The width of the dry dock at each end of a large sewer.</summary>
    public static readonly float Dock = 520f;

    /// <summary>Returns whether feet at a position of a zone stand in water.</summary>
    public static bool At(ZoneInfo zone, Vector2 foot)
    {
        if (zone.Kind != ZoneKind.Tunnel)
        {
            return false;
        }

        float depth = foot.Y - zone.Floor.Position.Y;
        return zone.Access switch
        {
            AccessType.Sewer => depth > ChannelTop && depth < ChannelTop + ChannelDepth,
            AccessType.LargeSewer => depth > CulvertTop + 2f && foot.X > Dock && foot.X < zone.Width - Dock,
            _ => false,
        };
    }
}
