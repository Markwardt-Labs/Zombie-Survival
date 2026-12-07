namespace Markwardt.ZombieSurvival;

/// <summary>A doorway opening that shows the room behind an open door. Whatever is attached to it is clipped to its rectangle.</summary>
public sealed partial class PeekWindow : Control
{
    public PeekWindow(int neighborZone, Rect2 rect, Vector2 neighborOrigin)
    {
        NeighborZone = neighborZone;
        Position = rect.Position;
        Size = rect.Size;
        NeighborOffset = neighborOrigin - rect.Position;
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
        ZIndex = 1;
    }

    /// <summary>Gets the zone shown through the window.</summary>
    public int NeighborZone { get; }

    /// <summary>Gets where the shown zone's origin lies relative to the window.</summary>
    public Vector2 NeighborOffset { get; }

    /// <summary>Gets the view currently shown through the window, if any.</summary>
    public ZoneView? Attached { get; set; }
}
