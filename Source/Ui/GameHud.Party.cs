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
        while (partyBox.GetChildCount() > members.Count)
        {
            Node child = partyBox.GetChild(partyBox.GetChildCount() - 1);
            partyBox.RemoveChild(child);
            child.QueueFree();
        }

        while (partyBox.GetChildCount() < members.Count)
        {
            VBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
            row.AddChild(UiKit.Label(string.Empty, 10, UiKit.Text, false, HorizontalAlignment.Right));
            row.AddChild(new StatBar(partyBar, new Vector2(70, 5)));
            partyBox.AddChild(row);
        }

        for (int i = 0; i < members.Count; i++)
        {
            VBoxContainer row = (VBoxContainer)partyBox.GetChild(i);
            Label label = (Label)row.GetChild(0);
            label.Text = members[i].Down ? $"{members[i].Name} (down)" : members[i].Holding ? $"{members[i].Name} (hold)" : members[i].Name;
            label.Modulate = members[i].Down ? new Color(1f, 0.55f, 0.5f) : Colors.White;
            ((StatBar)row.GetChild(1)).SetFraction(members[i].Fraction);
        }

        StackRightColumn();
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
