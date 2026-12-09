namespace Markwardt.ZombieSurvival;

public sealed partial class GameHud
{
    /// <summary>Returns where the parts of the heads up display are on the screen, in the units of the viewport, for the layout checks of scenarios: the hotbar, the other players, the party and the compass with its name. A part that is not showing is left out.</summary>
    public IReadOnlyDictionary<string, Rect2> AuditRects()
    {
        Dictionary<string, Rect2> rects = [];
        void Add(string name, Control? control)
        {
            if (control == null || !control.IsVisibleInTree() || control.GetCombinedMinimumSize().X <= 0f)
            {
                return;
            }

            // A box keeps the size it once had, but draws its rows from the top at their least size.
            Vector2 size = control is BoxContainer ? control.GetCombinedMinimumSize() : control.Size;
            Transform2D transform = control.GetGlobalTransformWithCanvas();
            Rect2 box = transform * new Rect2(Vector2.Zero, size);
            rects[name] = box;
        }

        Add("hotbar", hotbar.GetChildCount() > 0 ? hotbar : null);
        Add("roster", roster.GetChildCount() > 0 ? roster : null);
        Add("party", partyBox.Visible && partyBox.GetChildCount() > 0 ? partyBox : null);
        Add("compass", compass);
        Add("compassName", compassLabel.Text.Length > 0 ? compassLabel : null);
        return rects;
    }
}
