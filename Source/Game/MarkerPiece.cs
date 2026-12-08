namespace Markwardt.ZombieSurvival;

/// <summary>One thing drawn on or in front of a base or an outpost so it can be told from the street.</summary>
public enum MarkerPiece
{
    /// <summary>A faded banner hanging on the facade of the base.</summary>
    Banner,

    /// <summary>A line of sandbags on both sides of the door.</summary>
    Sandbags,

    /// <summary>A fence of sharpened timber along the frontage.</summary>
    Palisade,

    /// <summary>A wire fence with insulators along the frontage.</summary>
    Fence,

    /// <summary>Planter boxes of the garden beds.</summary>
    Planters,

    /// <summary>A lit lamp and a humming generator beside the door.</summary>
    Lamp,

    /// <summary>A turret on the roof.</summary>
    Turret,

    /// <summary>A lookout on the roof corner.</summary>
    WatchPost,

    /// <summary>A radio mast on the roof.</summary>
    Antenna,

    /// <summary>The tall lit alarm beacon on the roof.</summary>
    Beacon,

    /// <summary>The siren horns on the roof.</summary>
    Siren,

    /// <summary>A green sign with a white cross beside the door.</summary>
    CrossSign,

    /// <summary>A small flag of an outpost, green when manned and grey when not.</summary>
    Flag,

    /// <summary>A red cross over an outpost the enemy took.</summary>
    LostCross,

    /// <summary>A lantern on a post at a station or junction.</summary>
    Lantern,

    /// <summary>An amber flag of an outpost that is manned but cut off from the base.</summary>
    FlagCut,

    /// <summary>A red flag of an outpost on a blocked route.</summary>
    FlagBlocked,

    /// <summary>The keeper standing by the flag of a manned outpost.</summary>
    Keeper,

    /// <summary>A small lit sign by the door of a source building that is connected to the network.</summary>
    SourceSign,

    /// <summary>A pennant on a source building whose whole group is connected.</summary>
    SourceBanner,
    /// <summary>The sandbags of an outpost fortified to the second level, with planks nailed across them.</summary>
    SandbagsPlanked,

    /// <summary>The sandbags of an outpost fortified to the third level, with planks and a coil of wire.</summary>
    SandbagsWired,
}
