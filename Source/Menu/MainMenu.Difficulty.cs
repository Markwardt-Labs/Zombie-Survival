namespace Markwardt.ZombieSurvival;

public partial class MainMenu
{
    private DifficultyLevel startDifficulty = DifficultyLevel.Normal;

    /// <summary>Adds the difficulty choice of a new game: one button per level, the button that begins at the end of the row, and the description of the chosen level, which is also the tooltip of every button.</summary>
    private void AddDifficultyRow(VBoxContainer box, Button begin)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 4);
        row.AddChild(UiKit.Label("Difficulty", 12));
        Label description = UiKit.Label(DifficultyRules.For(startDifficulty).Description, 10, UiKit.Muted);
        description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        description.CustomMinimumSize = new Vector2(CharacterEditor.FullWidth, 26);
        List<Button> buttons = [];
        foreach (DifficultyRules rules in DifficultyRules.All)
        {
            Button button = UiKit.Button(rules.Name, () => ChooseDifficulty(rules.Level, buttons, description), 54, 22);
            button.TooltipText = rules.Description;
            buttons.Add(button);
            row.AddChild(button);
        }

        row.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        row.AddChild(begin);
        box.AddChild(row);
        box.AddChild(description);
        ChooseDifficulty(startDifficulty, buttons, description);
    }

    /// <summary>Opens the new game dialog with a difficulty chosen, for automated runs.</summary>
    public void DebugOpenStart(DifficultyLevel level)
    {
        startDifficulty = level;
        OpenStart();
    }

    private void ChooseDifficulty(DifficultyLevel level, List<Button> buttons, Label description)
    {
        startDifficulty = level;
        description.Text = DifficultyRules.For(level).Description;
        for (int i = 0; i < buttons.Count; i++)
        {
            bool chosen = DifficultyRules.All[i].Level == level;
            buttons[i].AddThemeColorOverride("font_color", chosen ? UiKit.Accent : UiKit.Text);
            if (chosen)
            {
                buttons[i].AddThemeStyleboxOverride("normal", UiKit.Box(new Color(0.3f, 0.2f, 0.14f), UiKit.Accent, 2, 6));
            }
            else
            {
                buttons[i].RemoveThemeStyleboxOverride("normal");
            }
        }
    }
}
