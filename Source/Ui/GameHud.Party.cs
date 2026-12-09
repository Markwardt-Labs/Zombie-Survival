namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color partyBar = new(0.35f, 0.72f, 0.4f);

    private readonly VBoxContainer partyBox = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    /// <summary>Shows a health line for each member of the local party under the other players, or nothing without a party.</summary>
    public void SetParty(IReadOnlyList<(string Name, float Fraction, bool Down, bool Holding)> members)
    {
        if (partyBox.GetParent() == null)
        {
            topRight.AddChild(partyBox);
        }

        partyBox.Visible = members.Count > 0;
        partyBox.CustomMinimumSize = new Vector2(76, 0);
        float rosterHeight = roster.GetChildCount() > 0 ? roster.GetCombinedMinimumSize().Y : 0f;
        HudLayout.RowPlan plan = HudLayout.PlanRows(members.Count, ColumnBudget(partyBox) - rosterHeight - HudLayout.Gap, rowFull, rowCompact, rowMore);
        ShapeRows(partyBox, plan, partyBar);
        for (int i = 0; i < plan.Shown; i++)
        {
            VBoxContainer row = (VBoxContainer)partyBox.GetChild(i);
            Label label = (Label)row.GetChild(0);
            label.Text = members[i].Down ? $"{members[i].Name} (down)" : members[i].Holding ? $"{members[i].Name} (hold)" : members[i].Name;
            label.Modulate = members[i].Down ? new Color(1f, 0.55f, 0.5f) : Colors.White;
            ((StatBar)row.GetChild(1)).SetFraction(members[i].Fraction);
        }

        StackRightColumn();
    }

    // The height the column may take in its own units: the canvas height seen through the scale of the interface layer.
    private static float ColumnBudget(Control box)
        => HudLayout.ColumnBudget(box.GetViewportRect().Size.Y / Math.Max(0.25f, box.GetGlobalTransformWithCanvas().Scale.Y));

    // The heights of a full row, a thin row and the plus line as the interface really lays them out; the first values are a guess that the first frame replaces with what it measures.
    private static float rowFull = 28f;

    private static float rowCompact = 19f;

    private static float rowMore = 14f;

    // Builds the rows of a list of players or party members: the planned count of rows, thin ones when the list is long, and a small plus line for the rows left out.
    private static void ShapeRows(VBoxContainer box, HudLayout.RowPlan plan, Color bar)
    {
        // The plus line is replaced only when its text changes, since the lists are shaped every frame.
        string moreText = plan.Hidden > 0 ? $"+{plan.Hidden}" : string.Empty;
        Label? more = box.GetChildren().OfType<Label>().FirstOrDefault();
        if (more != null && more.Text != moreText)
        {
            box.RemoveChild(more);
            more.QueueFree();
            more = null;
        }

        while (box.GetChildCount() - (more != null ? 1 : 0) > plan.Shown)
        {
            Node child = box.GetChild(plan.Shown);
            box.RemoveChild(child);
            child.QueueFree();
        }

        while (box.GetChildCount() - (more != null ? 1 : 0) < plan.Shown)
        {
            VBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 0);
            Label name = UiKit.Label(string.Empty, 10, UiKit.Text, false, HorizontalAlignment.Right);
            // A long name is cut with dots at the width of the column instead of pushing the rows off the edge of the screen.
            name.ClipText = true;
            name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            name.CustomMinimumSize = new Vector2(76, 0);
            Outline(name);
            row.AddChild(name);
            row.AddChild(new StatBar(bar, new Vector2(70, 5)));
            box.AddChild(row);
            if (more != null)
            {
                box.MoveChild(more, -1);
            }
        }

        for (int i = 0; i < plan.Shown; i++)
        {
            VBoxContainer row = (VBoxContainer)box.GetChild(i);
            Label name = (Label)row.GetChild(0);
            int size = plan.Compact ? 8 : 10;
            if (!name.HasMeta("base_size") || (int)name.GetMeta("base_size") != UiText.Font(size))
            {
                UiKit.SetSize(name, size);
            }

            ((StatBar)row.GetChild(1)).CustomMinimumSize = new Vector2(70, plan.Compact ? 3 : 5);
        }

        if (plan.Hidden > 0 && more == null)
        {
            Label rest = UiKit.Label(moreText, 8, UiKit.Muted, false, HorizontalAlignment.Right);
            Outline(rest);
            box.AddChild(rest);
        }

        if (plan.Shown > 0)
        {
            float height = ((Control)box.GetChild(0)).GetCombinedMinimumSize().Y;
            if (height > 1f)
            {
                if (plan.Compact)
                {
                    rowCompact = height;
                }
                else
                {
                    rowFull = height;
                }
            }
        }

        if (more != null && more.GetCombinedMinimumSize().Y > 1f)
        {
            rowMore = more.GetCombinedMinimumSize().Y;
        }
    }

    // The right column is stacked top down (other players, the party, then the compass and its label).
    private void StackRightColumn()
    {
        float rosterHeight = roster.GetChildCount() > 0 ? roster.GetCombinedMinimumSize().Y : 0f;
        float partyHeight = partyBox.Visible && partyBox.GetChildCount() > 0 ? partyBox.GetCombinedMinimumSize().Y : 0f;
        (float partyY, float compassY) = HudLayout.RightColumn(rosterHeight, partyHeight);
        roster.Position = new Vector2(560, HudLayout.Top);
        partyBox.Position = new Vector2(560, partyY);
        compass.Position = new Vector2(MenuMetrics.Fit(594), compassY);
        compassLabel.Position = new Vector2(MenuMetrics.Fit(480), compassY + 42f);
    }
}
