namespace Markwardt.ZombieSurvival;

/// <summary>How the keys move the focus over the controls of a page or a popup panel.</summary>
public static class FocusKeys
{
    /// <summary>Returns the controls under a node that the keys can land on, in tree order.</summary>
    public static List<Control> Focusables(Node root)
        => root.FindChildren("*", "Control", true, false).OfType<Control>().Where(c => c.FocusMode == Control.FocusModeEnum.All && c.IsVisibleInTree() && !(c is BaseButton { Disabled: true })).ToList();

    /// <summary>Returns the nearest live button beside a control on the same line of the same container, or null.</summary>
    public static Control? RowNeighbor(Control from, bool left)
        => from.GetParent()?.GetChildren().OfType<BaseButton>()
            .Where(c => c != from && !c.Disabled && c.FocusMode == Control.FocusModeEnum.All && c.IsVisibleInTree() && Math.Abs(c.GlobalPosition.Y - from.GlobalPosition.Y) < 1f && (left ? c.GlobalPosition.X < from.GlobalPosition.X : c.GlobalPosition.X > from.GlobalPosition.X))
            .MinBy(c => Math.Abs(c.GlobalPosition.X - from.GlobalPosition.X));

    /// <summary>Moves the focus one control up or down, passing a greyed button for a live one beside it.</summary>
    public static void Step(Control from, bool down)
    {
        Control? target = from.FindValidFocusNeighbor(down ? Side.Bottom : Side.Top) ?? (down ? from.FindNextValidFocus() : from.FindPrevValidFocus());
        if (target is BaseButton { Disabled: true })
        {
            target = RowNeighbor(target, true) ?? RowNeighbor(target, false) ?? target;
        }

        target?.GrabFocus();
    }
}
