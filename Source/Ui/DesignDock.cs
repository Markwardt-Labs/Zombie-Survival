namespace Markwardt.ZombieSurvival;

/// <summary>A block laid out for the 640x360 base canvas that sits against an edge or the centre of its parent control wherever the parent's size is, so interface parts keep their design coordinates yet hug the real window edges.</summary>
public sealed partial class DesignDock : Control
{
    private readonly DockAlign horizontal;

    private readonly DockAlign vertical;

    private Control? parent;

    /// <summary>Creates a dock aligned to an edge or the centre on each axis.</summary>
    public DesignDock(DockAlign horizontal, DockAlign vertical)
    {
        this.horizontal = horizontal;
        this.vertical = vertical;
        MouseFilter = MouseFilterEnum.Ignore;
        Size = UiMetrics.BaseSize;
        CustomMinimumSize = UiMetrics.BaseSize;
    }

    public override void _EnterTree()
    {
        parent = GetParentOrNull<Control>();
        if (parent != null)
        {
            parent.Resized += Place;
        }

        Place();
    }

    public override void _ExitTree()
    {
        if (parent != null && GodotObject.IsInstanceValid(parent))
        {
            parent.Resized -= Place;
        }

        parent = null;
    }

    private void Place()
    {
        if (parent != null)
        {
            Position = UiMetrics.DockOffset(parent.Size, UiMetrics.BaseSize, horizontal, vertical);
        }
    }
}
