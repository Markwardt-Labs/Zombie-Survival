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
        partyBox.Position = new Vector2(560, roster.Position.Y + roster.GetCombinedMinimumSize().Y + 6f);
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
    }
}
