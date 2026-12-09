namespace Markwardt.ZombieSurvival;

/// <summary>An invisible node inside the Locations page that hands the keys of the list (up, down, track, archive) to the page while it is shown.</summary>
public sealed partial class LocationKeys : Control
{
    private readonly Func<InputEventKey, bool> handle;

    /// <summary>Creates the node. <paramref name="handle"/> gets every key press and returns whether it used it.</summary>
    public LocationKeys(Func<InputEventKey, bool> handle)
    {
        this.handle = handle;
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public override void _Input(InputEvent @event)
    {
        // The handler may redraw the page, which removes this node, so the viewport is taken first.
        Viewport viewport = GetViewport();
        if (@event is InputEventKey { Pressed: true } key && viewport.GuiGetFocusOwner() is not LineEdit && handle(key))
        {
            viewport.SetInputAsHandled();
        }
    }
}
